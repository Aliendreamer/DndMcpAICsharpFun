using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Chat.Systems;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Tests.Chat;

/// <summary>
/// A second game for the chat: its tools are offered and callable, and it asks no lookups of its own unless a test
/// names the tool to look a question up with.
/// </summary>
internal sealed class FakeChatSystem(
    GameSystem game, IChatClient client, IReadOnlyList<AITool>? tools = null, bool textMayBeTraced = true,
    string? lookupTool = null) : IChatSystem
{
    private readonly IReadOnlyList<AITool> _tools = tools ?? [];

    public GameSystem Game => game;

    public string Greeting => $"Hello from {game.Title()}.";

    public string Placeholder => $"Ask about {game.Title()}...";

    public IChatClient Client => client;

    public bool TextMayBeTraced => textMayBeTraced;

    public Task<ChatTurnPlan> PrepareAsync(
        IReadOnlyList<ChatMessage> conversation, long? userId, bool allowWebSearch, CancellationToken ct) =>
        Task.FromResult(new ChatTurnPlan
        {
            Conversation = conversation,
            Notes = [],
            Tools = _tools,
            Offered = _tools,
            Callable = _tools,
            Properties = new Dictionary<string, object?>(),
            Lookups = _ => lookupTool is null ? [] : [(lookupTool, [])],
            Cite = static (_, _) => ([], []),
        });

    public Task<IReadOnlyList<AITool>> ReplayToolsAsync(long? userId, DndVersion edition, CancellationToken ct) =>
        Task.FromResult(_tools);
}