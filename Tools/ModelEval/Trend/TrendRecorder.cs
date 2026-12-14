using DndMcpAICsharpFun.Features.Eval.Runner;
using DndMcpAICsharpFun.Tools.ModelEval.Full;
using Microsoft.Extensions.AI.Evaluation.Reporting.Storage;

namespace DndMcpAICsharpFun.Tools.ModelEval.Trend;

internal static class TrendRecorder
{
    public static async Task RecordAsync(string reportPath, TrendSet set, CancellationToken ct)
    {
        var report = EvalReportStore.Load(reportPath)
            ?? throw new InvalidDataException($"Report {reportPath} is empty.");
        await WriteAsync(reportPath, report, set, Prompts(set), ct);
    }

    public static async Task<int> RebuildAsync(TrendSet set, TextWriter log, CancellationToken ct)
    {
        var prompts = Prompts(set);
        if (Directory.Exists(set.StoreDir)) Directory.Delete(set.StoreDir, recursive: true);
        if (!Directory.Exists(set.ReportsDir)) return 0;

        var loaded = 0;
        foreach (var f in Directory.GetFiles(set.ReportsDir, "*-full.json").OrderBy(Path.GetFileName, StringComparer.Ordinal))
        {
            EvalReport? r;
            try { r = EvalReportStore.Load(f); }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                log.WriteLine($"[trend] skipping unreadable report {f}: {ex.Message}");
                continue;
            }
            if (r is null) continue;
            await WriteAsync(f, r, set, prompts, ct);
            loaded++;
        }
        return loaded;
    }

    private static async Task WriteAsync(
        string reportPath, EvalReport report, TrendSet set, IReadOnlyDictionary<string, string> prompts, CancellationToken ct)
    {
        var execution = Path.GetFileNameWithoutExtension(reportPath);
        var results = TrendMapper.Map(report, execution, prompts);
        var store = new DiskBasedResultStore(set.StoreDir);
        // The store does not replace an existing execution; clear it first so recording twice is idempotent.
        await store.DeleteResultsAsync(executionName: execution, cancellationToken: ct);
        await store.WriteResultsAsync(results, ct);
    }

    private static IReadOnlyDictionary<string, string> Prompts(TrendSet set) =>
        ManualCases.Load(set.CasesPath)
            .GroupBy(c => c.Id)
            .ToDictionary(g => g.Key, g => g.First().Prompt);
}
