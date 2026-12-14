namespace DndMcpAICsharpFun.Features.Eval.Runner;

internal sealed record ToolCallDto(string Name, string ArgumentsJson, string? Result, string? Error, bool ByApp = false);

internal sealed record AskedBookDto(string Key, string Title, string EntityId);

internal sealed record TurnDto(
    string Model, string Text, List<string> OfferedTools, List<ToolCallDto> ToolCalls, long LatencyMs,
    List<AskedBookDto>? AskedBooks = null);

internal interface IEvalTurnClient
{
    Task<TurnDto> RunAsync(string prompt, CancellationToken ct, IReadOnlyList<(string Role, string Text)>? history = null);
}