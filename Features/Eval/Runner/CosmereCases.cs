using System.Text.Json;

using DndMcpAICsharpFun.Features.Cosmere.Search;

namespace DndMcpAICsharpFun.Features.Eval.Runner;

/// <summary>The questions about the Cosmere books. The file is made from the books, so it lies with their files.</summary>
internal static class CosmereCases
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    private sealed record Question(string? Id, string? Category, string? Prompt, IReadOnlyList<Fact>? AnswerFacts);

    public static IReadOnlyList<EvalCase> Load(string path)
    {
        if (!File.Exists(path)) return [];

        var raw = JsonSerializer.Deserialize<List<Question?>>(File.ReadAllText(path), Options) ?? [];
        return [.. raw.Select((q, i) =>
        {
            if (q is null || string.IsNullOrWhiteSpace(q.Id))
                throw new InvalidDataException($"Question #{i} is missing 'id'");
            if (string.IsNullOrWhiteSpace(q.Prompt))
                throw new InvalidDataException($"Question '{q.Id}' is missing 'prompt'");
            if (q.AnswerFacts is null)
                throw new InvalidDataException($"Question '{q.Id}' is missing 'answerFacts'");
            ManualCases.ValidateFacts(q.Id, "answerFacts", q.AnswerFacts, allowEmptyList: false);
            return new EvalCase(
                q.Id, q.Category ?? "cosmere", "manual", q.Prompt,
                [CosmereTools.SearchName, CosmereTools.GetName, CosmereTools.ListName],
                ToolDataFacts: null, q.AnswerFacts, ExplainMiss: true);
        })];
    }
}