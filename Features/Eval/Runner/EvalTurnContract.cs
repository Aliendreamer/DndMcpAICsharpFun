using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Eval.Runner;

internal sealed record ToolCallDto(string Name, string ArgumentsJson, string? Result, string? Error, bool ByApp = false);

internal sealed record AskedBookDto(string Key, string Title, string EntityId);

internal sealed record TurnDto(
    string Model, string Text, List<string> OfferedTools, List<ToolCallDto> ToolCalls, long LatencyMs,
    List<AskedBookDto>? AskedBooks = null, string? TraceId = null, string? RootSpanId = null);

/// <summary>Where an eval turn is grouped in Langfuse: the session, the case and the set (lower-case), and the case's expected answer text.</summary>
internal sealed record EvalTurnTag(string Session, string CaseId, string Set, string? Expected = null)
{
    /// <summary>The game whose chat answers.</summary>
    public GameSystem Game { get; init; } = GameSystem.Dnd;
}

internal interface IEvalTurnClient
{
    Task<TurnDto> RunAsync(string prompt, CancellationToken ct, IReadOnlyList<(string Role, string Text)>? history = null,
        EvalTurnTag? tag = null);
}