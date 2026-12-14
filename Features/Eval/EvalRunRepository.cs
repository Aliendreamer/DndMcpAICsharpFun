using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Eval;

internal sealed record EvalRunSummary(
    long Id, EvalSet Set, EvalRunSource Source, EvalRunStatus Status, string Model,
    DateTimeOffset StartedAt, int Passed, int Total, int InfraErrors)
{
    public double Percent => Total == 0 ? 0 : 100.0 * Passed / Total;
}

internal sealed record EvalRunPage(IReadOnlyList<EvalRunSummary> Items, int Total);

internal sealed record EvalFailedCase(string CaseId, string Category, IReadOnlyList<string> Outcomes);

internal sealed record EvalSeriesPoint(EvalSet Set, DateTimeOffset At, double Percent, int Passed = 0, int Total = 0);

internal sealed class EvalRunRepository(IDbContextFactory<AppDbContext> dbs)
{
    private const int MaxErrorChars = 500;
    private const int MaxSeriesPoints = 500;

    public async Task<long> CreateRunAsync(
        EvalSet set, EvalRunSource source, string model, long? startedByUserId, DateTimeOffset at, CancellationToken ct)
    {
        await using var db = await dbs.CreateDbContextAsync(ct);
        var run = new EvalRun
        {
            Set = set,
            Source = source,
            Status = EvalRunStatus.Running,
            Model = model,
            StartedAt = at,
            StartedByUserId = startedByUserId,
        };
        db.EvalRuns.Add(run);
        await db.SaveChangesAsync(ct);
        return run.Id;
    }

    public async Task AddCaseResultAsync(long runId, EvalCaseResult result, CancellationToken ct)
    {
        await using var db = await dbs.CreateDbContextAsync(ct);
        result.RunId = runId;
        db.EvalCaseResults.Add(result);
        await db.SaveChangesAsync(ct);
    }

    public async Task FinishRunAsync(
        long runId, EvalRunStatus status, int passed, int total, int infraErrors,
        string? caseSetHash, string? error, DateTimeOffset at, CancellationToken ct)
    {
        await using var db = await dbs.CreateDbContextAsync(ct);
        var run = await db.EvalRuns.FirstAsync(r => r.Id == runId, ct);
        run.Status = status;
        run.Passed = passed;
        run.Total = total;
        run.InfraErrors = infraErrors;
        run.CaseSetHash = caseSetHash;
        run.Error = error is { Length: > MaxErrorChars } ? error[..MaxErrorChars] : error;
        run.FinishedAt = at;
        await db.SaveChangesAsync(ct);
    }

    public async Task<int> MarkRunningInterruptedAsync(DateTimeOffset at, CancellationToken ct)
    {
        await using var db = await dbs.CreateDbContextAsync(ct);
        return await db.EvalRuns
            .Where(r => r.Status == EvalRunStatus.Running)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.Status, EvalRunStatus.Interrupted)
                .SetProperty(r => r.FinishedAt, at), ct);
    }

    public async Task<bool> AnyAsync(CancellationToken ct)
    {
        await using var db = await dbs.CreateDbContextAsync(ct);
        return await db.EvalRuns.AnyAsync(ct);
    }

    public async Task<bool> ReportImportedAsync(string reportFileName, CancellationToken ct)
    {
        await using var db = await dbs.CreateDbContextAsync(ct);
        return await db.EvalRuns.AnyAsync(r => r.ReportFileName == reportFileName, ct);
    }

    public async Task AddImportedRunAsync(EvalRun run, CancellationToken ct)
    {
        await using var db = await dbs.CreateDbContextAsync(ct);
        db.EvalRuns.Add(run);
        await db.SaveChangesAsync(ct);
    }

    public async Task<EvalRunPage> GetPageAsync(int page, int pageSize, CancellationToken ct)
    {
        await using var db = await dbs.CreateDbContextAsync(ct);
        var total = await db.EvalRuns.CountAsync(ct);
        var items = await db.EvalRuns.AsNoTracking()
            .OrderByDescending(r => r.StartedAt).ThenByDescending(r => r.Id)
            .Skip(page * pageSize).Take(pageSize)
            .Select(r => new EvalRunSummary(
                r.Id, r.Set, r.Source, r.Status, r.Model, r.StartedAt, r.Passed, r.Total, r.InfraErrors))
            .ToListAsync(ct);
        return new EvalRunPage(items, total);
    }

    public async Task<IReadOnlyDictionary<EvalSet, EvalRunSummary>> GetLatestPerSetAsync(CancellationToken ct)
    {
        await using var db = await dbs.CreateDbContextAsync(ct);
        var rows = await db.EvalRuns.AsNoTracking()
            .Where(r => r.Status == EvalRunStatus.Completed
                && r.Id == db.EvalRuns
                    .Where(o => o.Status == EvalRunStatus.Completed && o.Set == r.Set)
                    .OrderByDescending(o => o.StartedAt).ThenByDescending(o => o.Id)
                    .Select(o => o.Id)
                    .First())
            .Select(r => new EvalRunSummary(
                r.Id, r.Set, r.Source, r.Status, r.Model, r.StartedAt, r.Passed, r.Total, r.InfraErrors))
            .ToListAsync(ct);
        return rows.ToDictionary(r => r.Set);
    }

    public async Task<IReadOnlyList<EvalSeriesPoint>> GetSeriesAsync(CancellationToken ct)
    {
        await using var db = await dbs.CreateDbContextAsync(ct);
        var rows = await db.EvalRuns.AsNoTracking()
            .Where(r => r.Status == EvalRunStatus.Completed)
            .OrderByDescending(r => r.StartedAt).ThenByDescending(r => r.Id)
            .Take(MaxSeriesPoints)
            .Select(r => new { r.Set, r.StartedAt, r.Passed, r.Total })
            .ToListAsync(ct);
        return rows
            .OrderBy(r => r.StartedAt)
            .Select(r => new EvalSeriesPoint(r.Set, r.StartedAt, r.Total == 0 ? 0 : 100.0 * r.Passed / r.Total, r.Passed, r.Total))
            .ToList();
    }

    public async Task<IReadOnlyList<EvalFailedCase>> GetFailedCasesAsync(long runId, CancellationToken ct)
    {
        await using var db = await dbs.CreateDbContextAsync(ct);
        var rows = await db.EvalCaseResults.AsNoTracking()
            .Where(c => c.RunId == runId && !c.Passed)
            .OrderBy(c => c.Id)
            .Select(c => new { c.CaseId, c.Category, c.Outcomes })
            .ToListAsync(ct);
        return rows.Select(c => new EvalFailedCase(c.CaseId, c.Category, c.Outcomes)).ToList();
    }
}