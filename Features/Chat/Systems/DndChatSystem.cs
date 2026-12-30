using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat.Tools;
using DndMcpAICsharpFun.Features.Retrieval;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Systems;

/// <summary>The D&amp;D chat: the edition, "which book?", the lookup and companion tools behind the query router, sources and cards.</summary>
public sealed class DndChatSystem(
    IChatClient chatClient,
    IMcpToolsProvider toolsProvider,
    CompanionToolset companionToolset,
    Routing.QueryRouter queryRouter,
    IBookVersions? bookVersions = null,
    ILogger<DndChatSystem>? logger = null) : IChatSystem
{
    public GameSystem Game => GameSystem.Dnd;

    public string Greeting => "Hello, adventurer! Ask me anything about D&D rules, spells, monsters, and lore.";

    public string Placeholder => "Ask about D&D rules, spells, monsters...";

    public IChatClient Client => chatClient;

    public bool TextMayBeTraced => true;

    public async Task<ChatTurnPlan> PrepareAsync(
        IReadOnlyList<ChatMessage> conversation, long? userId, bool allowWebSearch, CancellationToken ct)
    {
        var effective = BookChoice.WithQuestionRestored(conversation);
        var edition = ChatEdition.Resolve(effective);
        if (await AskWhichBookAsync(conversation, edition, ct) is { } asked)
            return ChatTurnPlan.Answered(asked.Question, asked.Books, effective);

        // The model path is pinned per request by EditionPinningChatClient; the app's own lookups invoke tools directly.
        var toolList = await BuildToolsAsync(userId, allowWebSearch, edition, ct);
        var pinnedTools = EditionPinnedTools.Pin(toolList, edition);

        var notes = new List<string>();
        if (BookChoice.ChoiceNote(conversation) is { } choiceNote)
            notes.Add(choiceNote);
        // After a book pick the last message is the question it answered plus the chosen title (model pipeline only).
        notes.Add(ChatEdition.Note(edition));

        var lastUser = effective.LastOrDefault(m => m.Role == ChatRole.User)?.Text ?? string.Empty;

        // chat-query-router: narrow the offered tools to the query's tool group (safe full-set
        // fallback on low confidence), so the model chooses over a smaller, on-topic surface.
        var offeredTools = await queryRouter.RouteAsync(lastUser, toolList, ct);

        return new ChatTurnPlan
        {
            Conversation = effective,
            Notes = notes,
            Tools = toolList,
            Offered = offeredTools,
            Callable = pinnedTools,
            Properties = new Dictionary<string, object?> { [NamedEntityBackstopChatClient.EditionKey] = edition },
            Lookups = static question =>
            [
                ("search_entities", new Dictionary<string, object?> { ["query"] = question }),
                (RulesTool.Name, new Dictionary<string, object?> { ["question"] = question }),
            ],
            Cite = (text, toolCalls) => (ChatSources.Pick(text, toolCalls, ChatSources.DndBook), ChatCards.Pick(text, toolCalls, edition)),
        };
    }

    public async Task<IReadOnlyList<AITool>> ReplayToolsAsync(long? userId, DndVersion edition, CancellationToken ct) =>
        EditionPinnedTools.Pin(await BuildToolsAsync(userId, allowWebSearch: false, edition, ct), edition);

    /// <summary>
    /// The app's own "which book?" question when the last user message names a thing that exists in several
    /// books with differing text and no book has been named or just asked about; otherwise null. A failed
    /// lookup is logged and treated as nothing to ask.
    /// </summary>
    private async Task<(string Question, IReadOnlyList<AskedBook> Books)?> AskWhichBookAsync(
        IReadOnlyList<ChatMessage> conversation, DndVersion edition, CancellationToken ct)
    {
        if (bookVersions is null || conversation.Count == 0 || conversation[^1].Role != ChatRole.User)
            return null;
        if (conversation.Count >= 2 && BookChoice.IsQuestion(conversation[^2].Text))
            return null;

        try
        {
            var versions = await bookVersions.FindAsync(conversation[^1].Text ?? string.Empty, ct);
            if (versions.Count == 0)
                return null;
            // Another edition's copy is not a choice: the chat's edition already decides between PHB and XPHB.
            versions = [.. versions.Where(v => BookCatalog.EditionOf(v.SourceBook) is not { } e || e == edition)];
            if (versions.Count == 0)
                return null;
            var books = BookChoice.Books(versions);
            if (books.Count < 2)
                return null;

            var named = books.Select(b => b.Key).ToHashSet();
            var mentioned = conversation
                .Where(m => m.Role == ChatRole.User)
                .SelectMany(m => BookMentions.Find(m.Text ?? string.Empty));
            if (mentioned.Any(b => named.Contains(b.Key)))
                return null;

            return (BookChoice.Question(versions[0].Name, books), books);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger?.LogWarning(ex, "Looking up the named thing's book versions failed; answering without asking.");
            return null;
        }
    }

    private async Task<List<AITool>> BuildToolsAsync(
        long? userId, bool allowWebSearch, DndVersion edition, CancellationToken ct) =>
        await companionToolset.BuildAsync(await toolsProvider.GetToolsAsync(ct), userId, allowWebSearch, edition, ct);
}