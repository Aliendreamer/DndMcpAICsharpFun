using DndMcpAICsharpFun.Features.Eval.Runner;
using DndMcpAICsharpFun.Tools.ModelEval.Full;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Reporting;

namespace DndMcpAICsharpFun.Tools.ModelEval.Trend;

/// <summary>Maps a saved eval report onto Microsoft.Extensions.AI.Evaluation scenario results (no judge, no network).</summary>
internal static class TrendMapper
{
    public const string Passed = "Passed";
    public const string Outcome = "Outcome";
    public const string ToolsChosen = "Tools chosen";
    public const string Evidence = "Evidence in tool data";
    public const string AnswerFacts = "Answer facts";
    public const string ToolsCalled = "Tools called";

    public static IReadOnlyList<ScenarioRunResult> Map(
        EvalReport report, string executionName, IReadOnlyDictionary<string, string> promptsById)
    {
        var results = new List<ScenarioRunResult>();
        foreach (var c in report.Cases)
        {
            for (var i = 0; i < c.Runs; i++)
            {
                var label = i < c.Outcomes.Count ? c.Outcomes[i] : "infra-error";
                var detail = c.RunDetails is not null && i < c.RunDetails.Count ? c.RunDetails[i] : null;
                var messages = new List<ChatMessage>();
                if (promptsById.TryGetValue(c.Id, out var prompt))
                    messages.Add(new ChatMessage(ChatRole.User, prompt));
                var response = new ChatResponse(new ChatMessage(ChatRole.Assistant, detail?.Text ?? string.Empty));
                results.Add(new ScenarioRunResult(
                    c.Id, (i + 1).ToString(), executionName, report.UtcTimestamp,
                    messages, response, BuildResult(label, detail),
                    chatDetails: null, tags: null, formatVersion: null));
            }
        }
        return results;
    }

    private static EvaluationResult BuildResult(string label, RunDetail? detail)
    {
        var pass = label == "pass";
        var passed = new BooleanMetric(Passed, pass)
        {
            Interpretation = new EvaluationMetricInterpretation(
                pass ? EvaluationRating.Good : EvaluationRating.Unacceptable, failed: !pass),
        };
        var metrics = new List<EvaluationMetric> { passed, new StringMetric(Outcome, label) };

        var layers = Layers(label);
        if (layers is { } l)
        {
            metrics.Add(new BooleanMetric(ToolsChosen, l.Tools));
            metrics.Add(new BooleanMetric(Evidence, l.Evidence));
            metrics.Add(new BooleanMetric(AnswerFacts, l.Answer));
        }
        if (detail is not null)
            metrics.Add(new StringMetric(ToolsCalled, string.Join(", ", detail.CalledTools)));
        return new EvaluationResult(metrics);
    }

    private static (bool Tools, bool Evidence, bool Answer)? Layers(string label) => label switch
    {
        "pass" => (true, true, true),
        "bind-error" => (false, false, false),
        "wrong-tool-data" or "wrong-tool-data:not-found" => (true, false, false),
        "wrong-answer" => (true, true, false),
        _ when label.StartsWith("wrong-tool:", StringComparison.Ordinal) => (false, false, false),
        _ => null,
    };
}
