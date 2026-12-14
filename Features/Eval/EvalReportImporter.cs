using System.Text.Json;

using DndMcpAICsharpFun.Features.Eval.Runner;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Eval;

internal sealed record EvalImportResult(int Imported, int Skipped, int Unreadable);

/// <summary>Imports the old JSON eval reports as runs. Idempotent by report key; a bad file never throws.</summary>
internal sealed partial class EvalReportImporter(
    EvalRunRepository runs, IOptions<EvalOptions> options, ILogger<EvalReportImporter> log)
{
    private const string FullMode = "full";

    public async Task<EvalImportResult> ImportAsync(CancellationToken ct)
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

            await runs.AddImportedRunAsync(run, ct);
            imported++;
        }

        return new EvalImportResult(imported, skipped, unreadable);
    }

    private static IEnumerable<(EvalSet Set, string Key, string Path)> Candidates(string root)
    {
        foreach (var set in Enum.GetValues<EvalSet>())
        {
            var folder = EvalSetInfo.ReportFolder(set);
            var dir = folder is null ? root : Path.Combine(root, folder);
            if (!Directory.Exists(dir))
                continue;

            foreach (var file in Directory.GetFiles(dir, "*.json").OrderBy(f => f, StringComparer.Ordinal))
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

        if (report is null || report.Mode != FullMode || report.Cases is null)
        {
            LogUnreadable(key, "not a full report");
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
}