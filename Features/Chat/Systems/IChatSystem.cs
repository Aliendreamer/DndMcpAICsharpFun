using DndMcpAICsharpFun.Domain;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Systems;

/// <summary>What one game brings to the chat; what is the same for every game stays in <see cref="DndChatService"/>.</summary>
public interface IChatSystem
{
    GameSystem Game { get; }

    string Greeting { get; }

    /// <summary>The placeholder of the empty message box.</summary>
    string Placeholder { get; }

    IChatClient Client { get; }

    /// <summary>False: nothing of a turn's text is in a trace, whatever <c>AiSensitiveData</c> says.</summary>
    bool TextMayBeTraced { get; }

    Task<ChatTurnPlan> PrepareAsync(
        IReadOnlyList<ChatMessage> conversation, long? userId, bool allowWebSearch, CancellationToken ct);

    /// <summary>The tools a saved eval turn's call is run again with; a game without editions ignores it.</summary>
    Task<IReadOnlyList<AITool>> ReplayToolsAsync(long? userId, DndVersion edition, CancellationToken ct);
}