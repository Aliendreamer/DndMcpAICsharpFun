using System.ComponentModel;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Cosmere.Search;
using DndMcpAICsharpFun.Features.Search;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Systems;

/// <summary>
/// The Cosmere chat: its three lookups and, when ticked, the web search. Its results are book text, so it has the client
/// that records nothing.
/// </summary>
public sealed class CosmereChatSystem(
    [FromKeyedServices(ChatExtensions.QuietChatKey)] IChatClient chatClient,
    CosmereTools tools,
    SearXNGClient web,
    ICosmereCatalog catalog) : IChatSystem
{
    public const string WebSearchName = "search_web";

    public GameSystem Game => GameSystem.Cosmere;

    public string Greeting => "Hello! Ask me anything about the Cosmere books: rules, talents, gear and the worlds.";

    public string Placeholder => "Ask about Cosmere rules, talents, gear...";

    public IChatClient Client => chatClient;

    public bool TextMayBeTraced => false;

    public async Task<ChatTurnPlan> PrepareAsync(
        IReadOnlyList<ChatMessage> conversation, long? userId, bool allowWebSearch, CancellationToken ct)
    {
        var offered = Tools(allowWebSearch, conversation.LastOrDefault(m => m.Role == ChatRole.User)?.Text ?? "");
        // Results name a book by its title; the page links need its slug.
        var slugs = (await catalog.AllAsync(ct))
            .DistinctBy(e => e.Book)
            .ToDictionary(e => e.Book, e => e.Slug, StringComparer.Ordinal);
        return new ChatTurnPlan
        {
            Conversation = conversation,
            Notes = [],
            Tools = offered,
            Offered = offered,
            Callable = offered,
            Properties = new Dictionary<string, object?>(),
            Lookups = static question =>
                [(CosmereTools.SearchName, new Dictionary<string, object?> { ["query"] = question })],
            Cite = (text, toolCalls) => (
                ChatSources.Pick(text, toolCalls, title => slugs.TryGetValue(title, out var slug) ? (slug, title) : null),
                []),
        };
    }

    public Task<IReadOnlyList<AITool>> ReplayToolsAsync(long? userId, DndVersion edition, CancellationToken ct) =>
        Task.FromResult(Tools(allowWebSearch: false, question: ""));

    // No router: there are three lookups, and the web search only when the player ticked it. The web search is the
    // tab's own, in this process: the MCP one is described and limited for D&D.
    private IReadOnlyList<AITool> Tools(bool allowWebSearch, string question)
    {
        List<AITool> offered = [.. tools.Create(question)];
        if (allowWebSearch)
            offered.Add(AIFunctionFactory.Create(SearchWebAsync, WebSearchName,
                "Search the live web about the Cosmere RPG and the Cosmere worlds, for what the books don't have. " +
                "Only call this when the user explicitly asks to search the web."));
        return offered;
    }

    private async Task<string> SearchWebAsync(
        [Description("Search query")] string query, CancellationToken ct = default) =>
        SearchWebTool.Format(await web.SearchCosmereAsync(query, ct));
}