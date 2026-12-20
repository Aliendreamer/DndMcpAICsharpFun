namespace DndMcpAICsharpFun.Features.Eval.Runner;

internal sealed record ToolCallDto(string Name, string ArgumentsJson, string? Result, string? Error, bool ByApp = false);

internal sealed record AskedBookDto(string Key, string Title, string EntityId);

internal sealed record TurnDto(
    string Model, string Text, List<string> OfferedTools, List<ToolCallDto> ToolCalls, long LatencyMs,
    List<AskedBookDto>? AskedBooks = null, string? TraceId = null);

/// <summary>Where an eval turn is grouped in Langfuse: the session, the case and the set (lower-case).</summary>
internal sealed record EvalTurnTag(string Session, string CaseId, string Set);

internal interface IEvalTurnClient
{
    Task<TurnDto> RunAsync(string prompt, CancellationToken ct, IReadOnlyList<(string Role, string Text)>? history = null,
        EvalTurnTag? tag = null);
}