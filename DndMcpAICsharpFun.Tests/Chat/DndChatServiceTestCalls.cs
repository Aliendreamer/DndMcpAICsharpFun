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

    public static Task<bool> SendAsync(this DndChatService service, string message, bool allowWebSearch, CancellationToken ct) =>
        service.SendAsync(GameSystem.Dnd, message, allowWebSearch, ct);

    public static Task LoadHistoryAsync(this DndChatService service, int maxTurns = 40) =>
        service.LoadHistoryAsync(GameSystem.Dnd, maxTurns);

    public static void AddGreeting(this DndChatService service) => service.AddGreeting(GameSystem.Dnd);

    public static Task ClearAsync(this DndChatService service) => service.ClearAsync(GameSystem.Dnd);

    extension(DndChatService service)
    {
        public List<ChatMessage> History => service.HistoryOf(GameSystem.Dnd);

        public string? Notes => service.NotesOf(GameSystem.Dnd);

        public Task? NotesTask => service.NotesTaskOf(GameSystem.Dnd);
    }
}