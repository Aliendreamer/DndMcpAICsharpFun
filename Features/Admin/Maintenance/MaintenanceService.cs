using System.Text;

using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup;

namespace DndMcpAICsharpFun.Features.Admin.Maintenance;

public enum MaintenanceAction
{
    RebuildBm25,
    FindDuplicates,
    CompactDuplicates,
    BackfillSourceKeys,
    ValidateCanonical,
    ImportFivetools,
    ReconcileRegistry,
}

/// <summary>
/// Outcome of one maintenance action. <see cref="IsBusy"/> means another action held the gate and nothing ran;
/// <see cref="Notice"/> marks a successful run with findings worth a look (shown as a warning, not an error).
/// </summary>
public sealed record MaintenanceResult(bool Ok, string Summary, string? Detail = null, bool IsBusy = false, bool Notice = false)
{
    public static MaintenanceResult Busy(MaintenanceAction running) =>
        new(false, $"Another maintenance action is running: {MaintenanceService.Label(running)}.", null, true);
}

/// <summary>Singleton: only one maintenance action runs at a time across all admins; remembers the last outcome.</summary>
public sealed class MaintenanceGate(TimeProvider time)
{
    private readonly Lock _lock = new();
    private MaintenanceAction? _current;
    private MaintenanceAction? _lastAction;
    private MaintenanceResult? _lastResult;
    private DateTimeOffset? _lastFinishedAt;

    public event Action? Changed;

    public bool IsBusy { get { lock (_lock) return _current is not null; } }

    public MaintenanceAction? Current { get { lock (_lock) return _current; } }

    public MaintenanceAction? LastAction { get { lock (_lock) return _lastAction; } }

    public MaintenanceResult? LastResult { get { lock (_lock) return _lastResult; } }

    public DateTimeOffset? LastFinishedAt { get { lock (_lock) return _lastFinishedAt; } }

    public bool TryEnter(MaintenanceAction action, out MaintenanceAction running)
    {
        lock (_lock)
        {
            if (_current is { } c)
            {
                running = c;
                return false;
            }
            _current = action;
            running = action;
        }
        RaiseChanged();
        return true;
    }

    public void Exit(MaintenanceAction action, MaintenanceResult result)
    {
        lock (_lock)
        {
            _current = null;
            _lastAction = action;
            _lastResult = result;
            _lastFinishedAt = time.GetUtcNow();
        }
        RaiseChanged();
    }

    // A throwing subscriber (a disposed circuit) must never escape into the action's finally block.
    private void RaiseChanged()
    {
        foreach (var handler in (Changed?.GetInvocationList() ?? []).Cast<Action>())
        {
            try { handler(); }
            catch { /* subscriber's problem */ }
        }
    }
}

/// <summary>
/// Runs the whole-index one-off actions behind the same services the <c>/admin</c> routes use. Each action runs
/// in its own DI scope so a circuit teardown cannot dispose the services mid-run.
/// </summary>
public sealed class MaintenanceService(
    MaintenanceGate gate,
    IServiceScopeFactory scopes,
    UserStatusCache status,
    ILogger<MaintenanceService> logger)
{
    internal const int MaxDetailLines = 200;

    public static string Label(MaintenanceAction action) => action switch
    {
        MaintenanceAction.RebuildBm25 => "Rebuild BM25 statistics",
        MaintenanceAction.FindDuplicates => "Find duplicate entities",
        MaintenanceAction.CompactDuplicates => "Compact duplicate entities",
        MaintenanceAction.BackfillSourceKeys => "Backfill block source keys",
        MaintenanceAction.ValidateCanonical => "Validate canonical files",
        MaintenanceAction.ImportFivetools => "Import 5etools data",
        MaintenanceAction.ReconcileRegistry => "Reconcile book registry",
        _ => action.ToString(),
    };

    public Task<MaintenanceResult> RebuildBm25Async(long actingUserId) =>
        RunAsync(MaintenanceAction.RebuildBm25, actingUserId, async (sp, ct) =>
        {
            await sp.GetRequiredService<IBm25CorpusStats>().RebuildAsync(ct);
            return new MaintenanceResult(true, "BM25 statistics rebuilt.");
        });

    public Task<MaintenanceResult> FindDuplicatesAsync(long actingUserId) =>
        RunAsync(MaintenanceAction.FindDuplicates, actingUserId, async (sp, ct) =>
            DescribeDuplicates(await sp.GetRequiredService<EntityDuplicateService>().FindDuplicatesAsync(ct), applied: false));

    public Task<MaintenanceResult> CompactDuplicatesAsync(long actingUserId) =>
        RunAsync(MaintenanceAction.CompactDuplicates, actingUserId, async (sp, ct) =>
            DescribeDuplicates(await sp.GetRequiredService<EntityDuplicateService>().CompactAsync(true, ct), applied: true));

    public Task<MaintenanceResult> BackfillSourceKeysAsync(long actingUserId) =>
        RunAsync(MaintenanceAction.BackfillSourceKeys, actingUserId, async (sp, ct) =>
            DescribeBackfill(await sp.GetRequiredService<RetrievalBackfillService>().BackfillAsync(ct)));

    public Task<MaintenanceResult> ValidateCanonicalAsync(long actingUserId) =>
        RunAsync(MaintenanceAction.ValidateCanonical, actingUserId, async (sp, ct) =>
            DescribeValidation(await sp.GetRequiredService<CanonicalValidationService>().ValidateAsync(ct)));

    public Task<MaintenanceResult> ImportFivetoolsAsync(long actingUserId) =>
        RunAsync(MaintenanceAction.ImportFivetools, actingUserId, async (sp, ct) =>
            DescribeImport(await sp.GetRequiredService<FivetoolsIngestionService>().ImportAllAsync(ct)));

    public Task<MaintenanceResult> ReconcileRegistryAsync(long actingUserId) =>
        RunAsync(MaintenanceAction.ReconcileRegistry, actingUserId, async (sp, ct) =>
            DescribeReconcile(await sp.GetRequiredService<RegistryReconcileService>().ReconcileAsync(ct)));

    /// <summary>Takes the gate, runs the body in a fresh scope, turns an exception into an error result, always releases the gate.</summary>
    internal async Task<MaintenanceResult> RunAsync(
        MaintenanceAction action, long actingUserId, Func<IServiceProvider, CancellationToken, Task<MaintenanceResult>> body)
    {
        // Defence in depth: the page's circuit may outlive the admin's access.
        if (!await status.IsActiveAsync(actingUserId, CancellationToken.None))
            return new MaintenanceResult(false, "Your account is no longer active; nothing was run.");
        if (!gate.TryEnter(action, out var running))
            return MaintenanceResult.Busy(running);

        MaintenanceResult result;
        try
        {
            // The scope belongs to the run, not to the circuit; an admin navigating away must not cancel it.
            await using var scope = scopes.CreateAsyncScope();
            result = await body(scope.ServiceProvider, CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Maintenance action {Action} failed", action);
            result = new MaintenanceResult(false, $"{Label(action)} failed: {ex.Message}");
        }
        gate.Exit(action, result);
        return result;
    }

    /// <summary>Joins at most <see cref="MaxDetailLines"/> lines, noting how many were left out.</summary>
    internal static string? CapDetail(IReadOnlyList<string> lines)
    {
        if (lines.Count == 0) return null;
        var sb = new StringBuilder();
        foreach (var line in lines.Take(MaxDetailLines))
            sb.AppendLine(line);
        if (lines.Count > MaxDetailLines)
            sb.AppendLine($"... {lines.Count - MaxDetailLines} more not shown");
        return sb.ToString();
    }

    internal static MaintenanceResult DescribeDuplicates(DuplicateReport report, bool applied)
    {
        if (report.GroupCount == 0)
            return new MaintenanceResult(true, "No duplicates found.");

        var summary = applied
            ? $"Compacted {report.GroupCount} duplicate group(s), removing {report.LoserCount} losers."
            : $"Found {report.GroupCount} duplicate group(s) with {report.LoserCount} losers.";
        var lines = report.Groups
            .Select(g => $"{g.Key}: keep {g.WinnerId}, drop {string.Join(", ", g.LoserIds)}")
            .ToList();
        return new MaintenanceResult(true, summary, CapDetail(lines));
    }

    internal static MaintenanceResult DescribeBackfill(IReadOnlyDictionary<string, long> perBook)
    {
        var total = perBook.Values.Sum();
        var lines = perBook.OrderBy(kv => kv.Key, StringComparer.Ordinal).Select(kv => $"{kv.Key}: {kv.Value}").ToList();
        return new MaintenanceResult(true, $"Backfilled source keys on {total} blocks across {perBook.Count} book(s).", CapDetail(lines));
    }

    internal static MaintenanceResult DescribeValidation(CanonicalValidationReport report)
    {
        var ok = report.Failures.Count == 0;
        var notice = ok && (report.NeedsReview.Count > 0 || report.Warnings.Count > 0);
        var summary = $"Scanned {report.FilesScanned} file(s), {report.TotalEntities} entities: "
            + $"{report.Failures.Count} failure(s), {report.Warnings.Count} warning(s), {report.NeedsReview.Count} needing review.";
        var lines = new List<string>();
        lines.AddRange(report.Failures.Select(f => $"FAIL {f.File} [{f.Kind}] {f.Detail}"));
        lines.AddRange(report.Warnings.Select(w => $"WARN {w.File} {w.SourceEntityId} {w.FieldPath} -> missing {w.MissingTargetId}"));
        lines.AddRange(report.NeedsReview.Select(n => $"REVIEW {n.File}: {n.Count}"));
        lines.AddRange(report.Coverage.Select(c => $"COVERAGE {c.File} ({c.SourceKey}): {c.CoveragePct:0.#}%, {c.TotalMissing} missing"));
        return new MaintenanceResult(ok, summary, CapDetail(lines), Notice: notice);
    }

    internal static MaintenanceResult DescribeImport(FivetoolsImportResult r)
    {
        var detail = r.ProgrammaticBooks.Count == 0 ? null : "Skipped programmatic books: " + string.Join(", ", r.ProgrammaticBooks);
        return new MaintenanceResult(true,
            $"Upserted {r.Upserted} of {r.Mapped} mapped entities ({r.SkippedProgrammaticBook} skipped for programmatic books, {r.SkippedExisting} already present).",
            detail);
    }

    internal static MaintenanceResult DescribeReconcile(IReadOnlyList<string> created) =>
        created.Count == 0
            ? new MaintenanceResult(true, "Nothing to reconcile; the registry matches the index.")
            : new MaintenanceResult(true, $"Created {created.Count} registry record(s).", CapDetail(created));
}