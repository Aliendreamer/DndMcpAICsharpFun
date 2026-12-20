using System.Diagnostics;

namespace DndMcpAICsharpFun.Features.Eval.Runner;

internal sealed record CaseResult(EvalCase Case, IReadOnlyList<RunScore> Runs)
{
    public bool Passed => Runs.Count(r => r.Outcome == RunOutcome.Pass) * 2 > Runs.Count;
}

internal static class FullChainRunner
{
    public static async Task<(string Model, IReadOnlyList<CaseResult> Results)> RunAsync(
        IReadOnlyList<EvalCase> cases, int runs, IEvalTurnClient client, CancellationToken ct,
        Func<int, int, CaseResult, Task>? onCaseDone = null,
        Func<EvalCase, EvalTurnTag>? tagFor = null)
    {
        var model = "unknown";
        var results = new List<CaseResult>();
        TurnDto? preflight = null;

        if (cases.Count > 0 && runs > 0)
        {
            try
            {
                preflight = await TakeTurnAsync(cases[0], client, tagFor, ct);
                model = preflight.Model;
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new EvalInfraException($"Pre-flight failed: {ex.Message}", ex);
            }
        }

        for (var ci = 0; ci < cases.Count; ci++)
        {
            ct.ThrowIfCancellationRequested();
            var c = cases[ci];
            var scores = new List<RunScore>();
            for (var r = 0; r < runs; r++)
            {
                if (ci == 0 && r == 0 && preflight is not null)
                {
                    scores.Add(Attribution.Score(c, preflight) with { TraceId = preflight.TraceId, RootSpanId = preflight.RootSpanId });
                    continue;
                }

                var sw = Stopwatch.StartNew();
                try
                {
                    var turn = await TakeTurnAsync(c, client, tagFor, ct);
                    if (model == "unknown") model = turn.Model;
                    scores.Add(Attribution.Score(c, turn) with { TraceId = turn.TraceId, RootSpanId = turn.RootSpanId });
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    scores.Add(new RunScore(RunOutcome.InfraError, ex.Message, sw.ElapsedMilliseconds, RunDetail.Infra(ex.Message)));
                }
            }
            var result = new CaseResult(c, scores);
            results.Add(result);
            if (onCaseDone is not null) await onCaseDone(ci, cases.Count, result);
        }

        return (model, results);
    }

    /// <summary>
    /// One case turn. When the app asks which book, answer with the asked book that the case's evidence names and
    /// return the second turn (latency summed, tool calls of both turns concatenated). Otherwise the first turn.
    /// </summary>
    private static async Task<TurnDto> TakeTurnAsync(
        EvalCase c, IEvalTurnClient client, Func<EvalCase, EvalTurnTag>? tagFor, CancellationToken ct)
    {
        var tag = tagFor?.Invoke(c);
        var first = await client.RunAsync(c.Prompt, ct, tag: tag);
        // The first evidence entry that is among the asked books decides; later entries only break no ties.
        var pick = c.Evidence?
            .Select(e => first.AskedBooks?.FirstOrDefault(b => BookOf(b.EntityId) == BookOf(e)))
            .FirstOrDefault(b => b is not null);
        if (pick is null) return first;

        var history = new List<(string Role, string Text)> { ("user", c.Prompt), ("assistant", first.Text) };
        var second = await client.RunAsync(pick.Title, ct, history, tag);
        return second with
        {
            LatencyMs = first.LatencyMs + second.LatencyMs,
            ToolCalls = [.. first.ToolCalls, .. second.ToolCalls],
        };
    }

    private static string BookOf(string entityId)
    {
        var dot = entityId.IndexOf('.');
        return dot < 0 ? entityId : entityId[..dot];
    }
}