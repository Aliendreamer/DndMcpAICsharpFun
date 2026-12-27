using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Tests.Chat;

/// <summary>The chat's calls for the D&amp;D tab, for the tests that are about no other game.</summary>
internal static class DndChatServiceTestCalls
{
    public static Task<ChatTurnResult> RunTurnAsync(
        this DndChatService service, IReadOnlyList<ChatMessage> conversation, long? userId, bool allowWebSearch,
        CancellationToken ct, string? notes = null, int coveredMessages = 0) =>
        service.RunTurnAsync(GameSystem.Dnd, conversation, userId, allowWebSearch, ct, notes, coveredMessages);
}