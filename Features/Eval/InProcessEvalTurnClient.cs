using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Eval.Runner;
using DndMcpAICsharpFun.Infrastructure.Chat;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Eval;

/// <summary>Runs eval turns through the chat in this process, as the seeded <c>eval</c> user, with web search off.</summary>
internal sealed class InProcessEvalTurnClient(
    IEvalTurnRunner runner, IEvalUserResolver users, IOptions<ChatModelOptions> chatModel) : IEvalTurnClient
{
    private long? _userId;

    public async Task<TurnDto> RunAsync(
        string prompt, CancellationToken ct, IReadOnlyList<(string Role, string Text)>? history = null,
        EvalTurnTag? tag = null)
    {
        _userId ??= await users.ResolveTestUserAsync(ct)
            ?? throw new EvalInfraException("The seeded 'eval' user was not found.");

        var messages = history?.Select(h => new EvalMessage(h.Role, h.Text)).ToList();
        var turn = await runner.RunAsync(prompt, _userId.Value, allowWebSearch: false, ct, messages, 
            tag is null ? null : new(tag.Session, tag.CaseId, tag.Set, tag.Expected) { Game = tag.Game });

        return new TurnDto(
            chatModel.Value.Model,
            turn.Text,
            [.. turn.OfferedTools],
            [.. turn.ToolCalls.Select(t => new ToolCallDto(t.Name, t.ArgumentsJson, t.Result, t.Error, t.ByApp))],
            turn.LatencyMs,
            turn.AskedBooks is null ? null : [.. turn.AskedBooks.Select(b => new AskedBookDto(b.Key, b.Title, b.EntityId))],
            turn.TraceId,
            turn.RootSpanId);
    }
}