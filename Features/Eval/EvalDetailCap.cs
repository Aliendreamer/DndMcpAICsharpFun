using System.Text.Json;

using DndMcpAICsharpFun.Features.Eval.Runner;

namespace DndMcpAICsharpFun.Features.Eval;

internal static class EvalDetailCap
{
    public const int MaxChars = 16_000;

    public static string? Cap(IReadOnlyList<RunDetail>? details)
    {
        if (details is null || details.Count == 0)
            return null;

        var json = JsonSerializer.Serialize(details);
        if (json.Length <= MaxChars)
            return json;

        var slim = details.Select(d => d with { Tools = null }).ToList();
        json = JsonSerializer.Serialize(slim);
        return json.Length <= MaxChars ? json : null;
    }
}