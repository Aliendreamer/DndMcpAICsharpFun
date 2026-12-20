using System.Collections.Concurrent;

using DndMcpAICsharpFun.Features.Eval.Runner;
using DndMcpAICsharpFun.Infrastructure.Langfuse;

namespace DndMcpAICsharpFun.Features.Eval;

/// <summary>
/// Sends an eval run to Langfuse: one dataset per eval set (<c>dnd-eval-{set}</c>), a dataset run <c>eval-{runId}</c>,
/// and the <c>passed</c> / <c>outcome</c> scores on each case's trace. Never throws; after the first failure in a run it
/// logs one warning and skips the rest of that run's calls. Nothing sensitive (prompts, keys) is logged.
/// </summary>
internal sealed partial class LangfuseEvalSink(ILangfuseApi api, ILogger<LangfuseEvalSink> log)
{
    private readonly ConcurrentDictionary<long, bool> _failedRuns = new();

    internal static string DatasetName(EvalSet set) => $"dnd-eval-{set.ToString().ToLowerInvariant()}";

    internal static string RunName(long runId) => $"eval-{runId}";

    public async Task StartRunAsync(long runId, EvalSet set, IReadOnlyList<EvalCase> cases, CancellationToken ct)
    {
        var dataset = DatasetName(set);
        foreach (var c in cases)
        {
            var expected = string.Join("\n", c.AnswerFacts.Select(f => f.Variants.FirstOrDefault() ?? string.Empty));
            if (!await TryAsync(runId, () => api.UpsertDatasetItemAsync(dataset, c.Id, c.Prompt, expected, ct)))
                return;
        }
    }

    public async Task CaseGradedAsync(long runId, EvalSet set, EvalCaseResult result, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(result.TraceId))
            return;
        var traceId = result.TraceId;
        var label = result.Outcomes.FirstOrDefault() ?? (result.Passed ? "pass" : "unknown");
        var cut = label.IndexOf(':', StringComparison.Ordinal);
        var outcome = cut >= 0 ? label[..cut] : label;

        if (!await TryAsync(runId, () => api.ScoreAsync(traceId, "passed", result.Passed ? 1 : 0, ct)))
            return;
        if (!await TryAsync(runId, () => api.ScoreAsync(traceId, "outcome", outcome, ct)))
            return;
        await TryAsync(runId, () => api.LinkDatasetRunItemAsync(DatasetName(set), RunName(runId), result.CaseId, traceId, ct));
    }

    /// <summary>Forgets the run's failure flag once it has ended.</summary>
    public void EndRun(long runId) => _failedRuns.TryRemove(runId, out _);

    private async Task<bool> TryAsync(long runId, Func<Task> call)
    {
        if (_failedRuns.ContainsKey(runId))
            return false;
        try
        {
            await call();
            return true;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            if (_failedRuns.TryAdd(runId, true))
                LogFailed(log, runId, ex.GetType().Name);
            return false;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Langfuse call failed for eval run {RunId} ({Error}); skipping Langfuse for the rest of this run")]
    private static partial void LogFailed(ILogger logger, long runId, string error);
}
