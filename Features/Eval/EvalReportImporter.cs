using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Eval.Runner;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Eval;

internal sealed record EvalImportResult(int Imported, int Skipped, int Unreadable);

/// <summary>Imports the old JSON eval reports as runs. Idempotent by report key; a bad file never throws.</summary>
internal sealed partial class EvalReportImporter(
    EvalRunRepository runs, IOptions<EvalOptions> options, ILogger<EvalReportImporter> log)
{
    private const string FullMode = "full";

    private readonly SemaphoreSlim _importLock = new(1, 1);

    /// <summary>Imports one pass at a time, so the startup import and the admin button cannot race.</summary>
    public async Task<EvalImportResult> ImportAsync(CancellationToken ct)
    {
        await _importLock.WaitAsync(ct);
        try
        {
            return await ImportCoreAsync(ct);
        }
        finally
        {
            _importLock.Release();
        }
    }

    private async Task<EvalImportResult> ImportCoreAsync(CancellationToken ct)
    {
        var root = options.Value.ReportsDir;
        if (!Directory.Exists(root))
            return new EvalImportResult(0, 0, 0);

        int imported = 0, skipped = 0, unreadable = 0;
        foreach (var (set, key, path) in Candidates(root))
        {
            ct.ThrowIfCancellationRequested();
            if (await runs.ReportImportedAsync(key, ct))
            {
                skipped++;
                continue;
            }

            var run = TryBuildRun(set, key, path);
            if (run is null)
            {
                unreadable++;
                continue;
            }

            try
            {
                await runs.AddImportedRunAsync(run, ct);
                imported++;
            }
            catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException { SqlState: Npgsql.PostgresErrorCodes.UniqueViolation })
            {
                skipped++;
            }
            catch (DbUpdateException ex)
            {
                LogUnreadable(key, ex.InnerException?.Message ?? ex.Message);
                unreadable++;
            }
        }

        LogSummary(imported, skipped, unreadable);
        return new EvalImportResult(imported, skipped, unreadable);
    }

    private IEnumerable<(EvalSet Set, string Key, string Path)> Candidates(string root)
    {
        // Only the D&D sets ever wrote report files.
        foreach (var set in Enum.GetValues<EvalSet>().Where(s => EvalSetInfo.Game(s) == GameSystem.Dnd))
        {
            var folder = EvalSetInfo.ReportFolder(set);
            var dir = folder is null ? root : Path.Combine(root, folder);
            string[] files;
            try
            {
                files = Directory.Exists(dir) ? Directory.GetFiles(dir, "*.json") : [];
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                LogDirectoryUnreadable(dir, ex.Message);
                continue;
            }

            foreach (var file in files.OrderBy(f => f, StringComparer.Ordinal))
            {
                var name = Path.GetFileName(file);
                yield return (set, folder is null ? name : $"{folder}/{name}", file);
            }
        }
    }

    private EvalRun? TryBuildRun(EvalSet set, string key, string path)
    {
        EvalReport? report;
        try
        {
            report = EvalReportStore.Load(path);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            LogUnreadable(key, ex.Message);
            return null;
        }

        if (report is null || report.Mode != FullMode)
        {
            LogUnreadable(key, "not a full report");
            return null;
        }

        if (string.IsNullOrWhiteSpace(report.Model) || report.UtcTimestamp == default
            || report.Cases is null || report.Cases.Any(c => c is null || string.IsNullOrEmpty(c.Id) || c.Outcomes is null))
        {
            LogUnreadable(key, "missing required members (model, timestamp, or a case id/outcomes)");
            return null;
        }

        var startedAt = new DateTimeOffset(DateTime.SpecifyKind(report.UtcTimestamp, DateTimeKind.Utc));
        return new EvalRun
        {
            Set = set,
            Source = EvalRunSource.Imported,
            Status = EvalRunStatus.Completed,
            Model = report.Model,
            StartedAt = startedAt,
            FinishedAt = startedAt,
            Passed = report.Cases.Count(c => c.Passed),
            Total = report.Cases.Count,
            InfraErrors = report.InfraErrors,
            ReportFileName = key,
            CaseSetHash = report.CaseSetHash,
            Cases = report.Cases.Select(c => new EvalCaseResult
            {
                CaseId = c.Id,
                Category = c.Category,
                Tag = c.Tag,
                Passed = c.Passed,
                Outcomes = c.Outcomes.ToList(),
                Detail = EvalDetailCap.Cap(c.RunDetails),
            }).ToList(),
        };
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Eval report {Key} skipped as unreadable: {Reason}")]
    private partial void LogUnreadable(string key, string reason);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Eval reports directory {Dir} could not be read: {Reason}")]
    private partial void LogDirectoryUnreadable(string dir, string reason);

    [LoggerMessage(Level = LogLevel.Information, Message = "Eval report import: {Imported} imported, {Skipped} skipped, {Unreadable} unreadable")]
    private partial void LogSummary(int imported, int skipped, int unreadable);
}