using System.Text;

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

/// <summary>Outcome of one maintenance action. <see cref="IsBusy"/> means another action held the gate and nothing ran.</summary>
public sealed record MaintenanceResult(bool Ok, string Summary, string? Detail = null, bool IsBusy = false)
{
    public static MaintenanceResult Busy(MaintenanceAction running) =>
        new(false, $"Another maintenance action is running: {MaintenanceService.Label(running)}.", null, true);
}

/// <summary>Singleton: only one maintenance action runs at a time across all admins.</summary>
public sealed class MaintenanceGate
{
    private readonly Lock _lock = new();
    private MaintenanceAction? _current;

    public event Action? Changed;

    public bool IsBusy { get { lock (_lock) return _current is not null; } }

    public MaintenanceAction? Current { get { lock (_lock) return _current; } }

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
        Changed?.Invoke();
        return true;
    }

    public void Exit()
    {
        lock (_lock) _current = null;
        Changed?.Invoke();
    }
}

/// <summary>Runs the whole-index one-off actions behind the same services the <c>/admin</c> routes use.</summary>
public sealed class MaintenanceService(
    MaintenanceGate gate,
    IBm25CorpusStats bm25,
    EntityDuplicateService duplicates,
    RetrievalBackfillService backfill,
    CanonicalValidationService validation,
    FivetoolsIngestionService fivetools,
    RegistryReconcileService reconcile,
    ILogger<MaintenanceService> logger)
{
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

    public Task<MaintenanceResult> RebuildBm25Async() =>
        RunAsync(MaintenanceAction.RebuildBm25, async ct =>
        {
            await bm25.RebuildAsync(ct);
            return new MaintenanceResult(true, "BM25 statistics rebuilt.");
        });

    public Task<MaintenanceResult> FindDuplicatesAsync() =>
        RunAsync(MaintenanceAction.FindDuplicates, async ct =>
            DescribeDuplicates(await duplicates.FindDuplicatesAsync(ct), applied: false));

    public Task<MaintenanceResult> CompactDuplicatesAsync() =>
        RunAsync(MaintenanceAction.CompactDuplicates, async ct =>
            DescribeDuplicates(await duplicates.CompactAsync(true, ct), applied: true));

    public Task<MaintenanceResult> BackfillSourceKeysAsync() =>
        RunAsync(MaintenanceAction.BackfillSourceKeys, async ct =>
            DescribeBackfill(await backfill.BackfillAsync(ct)));

    public Task<MaintenanceResult> ValidateCanonicalAsync() =>
        RunAsync(MaintenanceAction.ValidateCanonical, async ct =>
            DescribeValidation(await validation.ValidateAsync(ct)));

    public Task<MaintenanceResult> ImportFivetoolsAsync() =>
        RunAsync(MaintenanceAction.ImportFivetools, async ct =>
            DescribeImport(await fivetools.ImportAllAsync(ct)));

    public Task<MaintenanceResult> ReconcileRegistryAsync() =>
        RunAsync(MaintenanceAction.ReconcileRegistry, async ct =>
            DescribeReconcile(await reconcile.ReconcileAsync(ct)));

    /// <summary>Takes the gate, runs the body, turns an exception into an error result, always releases the gate.</summary>
    internal async Task<MaintenanceResult> RunAsync(MaintenanceAction action, Func<CancellationToken, Task<MaintenanceResult>> body)
    {
        if (!gate.TryEnter(action, out var running))
            return MaintenanceResult.Busy(running);
        try
        {
            // An admin navigating away must not cancel a whole-index action half way.
            return await body(CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Maintenance action {Action} failed", action);
            return new MaintenanceResult(false, $"{Label(action)} failed: {ex.Message}");
        }
        finally
        {
            gate.Exit();
        }
    }

    internal static MaintenanceResult DescribeDuplicates(DuplicateReport report, bool applied)
    {
        if (report.GroupCount == 0)
            return new MaintenanceResult(true, "No duplicates found.");

        var summary = applied
            ? $"Compacted {report.GroupCount} duplicate group(s), removing {report.LoserCount} losers."
            : $"Found {report.GroupCount} duplicate group(s) with {report.LoserCount} losers.";
        var sb = new StringBuilder();
        foreach (var g in report.Groups)
            sb.AppendLine($"{g.Key}: keep {g.WinnerId}, drop {string.Join(", ", g.LoserIds)}");
        return new MaintenanceResult(true, summary, sb.Length == 0 ? null : sb.ToString());
    }

    internal static MaintenanceResult DescribeBackfill(IReadOnlyDictionary<string, long> perBook)
    {
        var total = perBook.Values.Sum();
        var detail = perBook.Count == 0
            ? null
            : string.Join(Environment.NewLine, perBook.OrderBy(kv => kv.Key, StringComparer.Ordinal).Select(kv => $"{kv.Key}: {kv.Value}"));
        return new MaintenanceResult(true, $"Backfilled source keys on {total} blocks across {perBook.Count} book(s).", detail);
    }

    internal static MaintenanceResult DescribeValidation(CanonicalValidationReport report)
    {
        var ok = report.Failures.Count == 0 && report.NeedsReview.Count == 0;
        var summary = $"Scanned {report.FilesScanned} file(s), {report.TotalEntities} entities: "
            + $"{report.Failures.Count} failure(s), {report.Warnings.Count} warning(s), {report.NeedsReview.Count} needing review.";
        var sb = new StringBuilder();
        foreach (var f in report.Failures)
            sb.AppendLine($"FAIL {f.File} [{f.Kind}] {f.Detail}");
        foreach (var w in report.Warnings)
            sb.AppendLine($"WARN {w.File} {w.SourceEntityId} {w.FieldPath} -> missing {w.MissingTargetId}");
        foreach (var n in report.NeedsReview)
            sb.AppendLine($"REVIEW {n.File}: {n.Count}");
        foreach (var c in report.Coverage)
            sb.AppendLine($"COVERAGE {c.File} ({c.SourceKey}): {c.CoveragePct:0.#}%, {c.TotalMissing} missing");
        return new MaintenanceResult(ok, summary, sb.Length == 0 ? null : sb.ToString());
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
            : new MaintenanceResult(true, $"Created {created.Count} registry record(s).", string.Join(Environment.NewLine, created));
}