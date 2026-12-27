using System.Collections.Concurrent;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Eval.Runner;
using DndMcpAICsharpFun.Infrastructure.Langfuse;

namespace DndMcpAICsharpFun.Features.Eval;

/// <summary>
/// Sends an eval run to Langfuse: one dataset per eval set (<c>dnd-eval-{set}</c>), and the <c>passed</c> / <c>outcome</c>
/// scores on each case's trace (on the item's root observation when known). The run itself is recorded by the traces as an
/// experiment. Never throws; after the first failure in a run it logs one warning and skips the rest of that run's calls. Nothing sensitive (prompts, keys) is logged.
/// </summary>
internal sealed partial class LangfuseEvalSink(Func<ILangfuseApi> apiFactory, ILogger<LangfuseEvalSink> log)
{
    /// <summary>The API instance for one run (resolved once, dropped at <see cref="EndRun"/>) and whether it has failed.</summary>
    private sealed class RunState(ILangfuseApi api)
    {
        public ILangfuseApi Api { get; } = api;

        public volatile bool Failed;
    }

    private readonly ConcurrentDictionary<long, RunState> _runs = new();

    public LangfuseEvalSink(ILangfuseApi api, ILogger<LangfuseEvalSink> log) : this(() => api, log)
    {
    }

    private RunState State(long runId) => _runs.GetOrAdd(runId, _ => new RunState(apiFactory()));

    internal static string DatasetName(EvalSet set) => DatasetName(set.ToString());

    /// <summary>The dataset for a set name in any case.</summary>
    internal static string DatasetName(string set) => $"dnd-eval-{set.ToLowerInvariant()}";

    /// <summary>
    /// The case's expected answer as one text. First variant per fact: the item shows the main expected fact;
    /// the app's grader holds the full set.
    /// </summary>
    internal static string? ExpectedText(EvalCase c) =>
        c.AnswerFacts.Count == 0
            ? null
            : string.Join("\n", c.AnswerFacts.Select(f => f.Variants.FirstOrDefault() ?? string.Empty));

    public async Task StartRunAsync(long runId, EvalSet set, IReadOnlyList<EvalCase> cases, CancellationToken ct)
    {
        // A Cosmere question and its facts come from the books: no dataset items.
        if (EvalSetInfo.Game(set) == GameSystem.Cosmere)
            return;
        var dataset = DatasetName(set);
        foreach (var c in cases)
        {
            var expected = ExpectedText(c) ?? string.Empty;
            if (!await TryAsync(runId, ct, api => api.UpsertDatasetItemAsync(dataset, c.Id, c.Prompt, expected, ct)))
                return;
        }
    }

    public async Task CaseGradedAsync(long runId, EvalSet set, EvalCaseResult result, string? rootSpanId, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(result.TraceId))
            return;
        var traceId = result.TraceId;
        var label = result.Outcomes.FirstOrDefault() ?? (result.Passed ? "pass" : "unknown");
        var cut = label.IndexOf(':', StringComparison.Ordinal);
        var outcome = cut >= 0 ? label[..cut] : label;

        if (!await TryAsync(runId, ct, api => api.ScoreAsync(traceId, "passed", result.Passed ? 1 : 0, ct, rootSpanId)))
            return;
        await TryAsync(runId, ct, api => api.ScoreAsync(traceId, "outcome", outcome, ct, rootSpanId));
    }

    /// <summary>Forgets the run's failure flag once it has ended.</summary>
    public void EndRun(long runId) => _runs.TryRemove(runId, out _);

    private async Task<bool> TryAsync(long runId, CancellationToken ct, Func<ILangfuseApi, Task> call)
    {
        RunState state;
        try
        {
            state = State(runId);
        }
        catch (Exception ex)
        {
            LogFailed(log, runId, ex.GetType().Name);
            return false;
        }

        if (state.Failed)
            return false;
        try
        {
            await call(state.Api);
            return true;
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // the run itself was cancelled
            return false;
        }
        catch (Exception ex)
        {
            // includes HttpClient/Polly timeouts (TaskCanceledException, TimeoutRejectedException) while the run is still live
            state.Failed = true;
            LogFailed(log, runId, ex.GetType().Name);
            return false;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Langfuse call failed for eval run {RunId} ({Error}); skipping Langfuse for the rest of this run")]
    private static partial void LogFailed(ILogger logger, long runId, string error);
}
