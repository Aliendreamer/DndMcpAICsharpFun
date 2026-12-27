using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Cosmere.Search;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Systems;

/// <summary>
/// The Cosmere chat: its three lookups and, when ticked, the web search. Its results are book text, so it has the client
/// that records nothing.
/// </summary>
public sealed class CosmereChatSystem(
    [FromKeyedServices(ChatExtensions.QuietChatKey)] IChatClient chatClient,
    CosmereTools tools,
    IMcpToolsProvider toolsProvider,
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
        var offered = await ToolsAsync(allowWebSearch, ct);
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
        ToolsAsync(allowWebSearch: false, ct);

    // No router: there are three lookups, and the web search only when the player ticked it.
    private async Task<IReadOnlyList<AITool>> ToolsAsync(bool allowWebSearch, CancellationToken ct)
    {
        List<AITool> offered = [.. tools.Create()];
        if (allowWebSearch)
            offered.AddRange((await toolsProvider.GetToolsAsync(ct)).Where(t => t.Name == WebSearchName));
        return offered;
    }
}