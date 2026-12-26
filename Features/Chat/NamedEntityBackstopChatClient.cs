using System.Runtime.CompilerServices;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// When a request ends in tool results and none of them holds the entry the player's last message names, adds that
/// entry as an app-made <c>get_entity</c> call and result. ministral rewrote "Devour Intellect" into a spell question
/// and never saw the Intellect Devourer entry; the player's own words name it. The function-invocation loop keeps its
/// own message list, so the pair is re-added to every request while the model's results still miss the entry; the
/// fetch is cached so a turn fetches once. Only the request sent to the model changes.
/// </summary>
public sealed class NamedEntityBackstopChatClient(
    IChatClient inner,
    Func<string, CancellationToken, Task<IReadOnlyList<NamedMatch>>> namedEntityIds,
    int maxChars = 14000,
    ILogger<NamedEntityBackstopChatClient>? logger = null,
    bool sensitiveData = false,
    Func<string, DndVersion, CancellationToken, Task<string?>>? namedRuleId = null) : DelegatingChatClient(inner)
{
    internal const string CallId = "app-backstop-get_entity";
    internal const string RuleCallId = "app-backstop-rule";
    private const string ToolName = "get_entity";
    // The tools that look up things; every other one brings rules, lore or numbers of its own.
    private static readonly string[] ThingTools = ["search_entities", ToolName, "list_entities"];
    private static readonly System.Diagnostics.ActivitySource Source = new(DndMcpAICsharpFun.Infrastructure.AiTelemetry.SourceName);

    /// <summary>ChatOptions.AdditionalProperties key holding a List&lt;ChatMessage&gt; the client adds its pair to, for the turn trace.</summary>
    internal const string AddedKey = "dnd.backstop.added";

    /// <summary>
    /// The ids tied at the top rank once rule and lore pages (generic wording, not a specific named thing) are dropped.
    /// Ids look like book.type.slug.
    /// </summary>
    internal static IReadOnlyList<string> TopNamedIds(IReadOnlyList<(string Id, int NameLength)> found)
    {
        // Rule and lore sections are the model's own search's job; the strongest remaining named match is added.
        var kept = found.Where(f => f.Id.Split('.') is not [_, "rule" or "lore", ..]).ToList();
        if (kept.Count == 0) return [];
        var top = kept[0].NameLength;
        return [.. kept.Where(f => f.NameLength == top).Select(f => f.Id)];
    }

    /// <summary>The strongest named matches (rule and lore pages dropped), keeping each match's heading.</summary>
    internal static IReadOnlyList<NamedMatch> TopNamedMatches(IReadOnlyList<NamedMatch> found)
    {
        var kept = found.Where(f => f.Id.Split('.') is not [_, "rule" or "lore", ..]).ToList();
        if (kept.Count == 0) return [];
        var top = kept[0].Rank;
        return [.. kept.Where(f => f.Rank == top)];
    }

    /// <summary>ChatOptions.AdditionalProperties key holding the chat's <see cref="DndVersion"/>; tied matches from that edition come first.</summary>
    public const string EditionKey = "dnd.edition";

    /// <summary>Stable reorder: ids from books of <paramref name="edition"/> first; ids of unknown books keep their place after them.</summary>
    internal static IReadOnlyList<string> PreferEdition(IReadOnlyList<string> ids, DndVersion edition) =>
        [.. ids.OrderBy(id => EditionOfId(id) == edition ? 0 : 1)];

    internal static IReadOnlyList<NamedMatch> PreferEdition(IReadOnlyList<NamedMatch> matches, DndVersion edition) =>
        [.. matches.OrderBy(m => EditionOfId(m.Id) == edition ? 0 : 1)];

    internal static DndVersion? EditionOfId(string id) =>
        id.Split('.')[0] is { Length: > 0 } slug
            ? EntityIdSlug.BookKeysFor(slug).Select(BookCatalog.EditionOf).FirstOrDefault(e => e is not null)
            : null;

    /// <summary>
    /// True when the candidate is of another edition than the chat's and the full match list holds a name match
    /// (rank of a name or better) of the chat edition, with the same slug, at or above the candidate's rank.
    /// </summary>
    private static bool HasChatEditionNameMatch(IReadOnlyList<NamedMatch> full, NamedMatch candidate, DndVersion edition)
    {
        const int NameRank = 1000;
        var candidateEdition = EditionOfId(candidate.Id);
        if (candidateEdition is null || candidateEdition == edition) return false;
        var slug = candidate.Id.Split('.')[^1];
        return full.Any(m => m.Rank >= NameRank && m.Rank >= candidate.Rank
            && EditionOfId(m.Id) == edition
            && string.Equals(m.Id.Split('.')[^1], slug, StringComparison.OrdinalIgnoreCase));
    }

    private sealed record Fetched(string Question, string Id, string? Section, string? Text);

    private Fetched? _cached;
    private Fetched? _cachedRule;

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        await base.GetResponseAsync(await WithNamedAsync(messages, options, cancellationToken), options, cancellationToken);

    public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var withNamed = await WithNamedAsync(messages, options, cancellationToken);
        await foreach (var update in base.GetStreamingResponseAsync(withNamed, options, cancellationToken))
            yield return update;
    }

    private async Task<IReadOnlyList<ChatMessage>> WithNamedAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options, CancellationToken ct) =>
        await WithNamedRuleAsync(await WithNamedEntryAsync(messages, options, ct), options, ct);

    private async Task<IReadOnlyList<ChatMessage>> WithNamedEntryAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options, CancellationToken ct)
    {
        var list = messages as IReadOnlyList<ChatMessage> ?? [.. messages];
        if (list.Count == 0 || list[^1].Role != ChatRole.Tool) return list;

        var lastUser = -1;
        for (var i = list.Count - 1; i >= 0; i--)
            if (list[i].Role == ChatRole.User) { lastUser = i; break; }
        if (lastUser < 0) return list;
        var question = list[lastUser].Text;
        if (string.IsNullOrWhiteSpace(question)) return list;

        if (list.Any(m => m.Contents.OfType<FunctionCallContent>().Any(c => c.CallId == CallId))) return list;

        var tool = options?.Tools?.OfType<AIFunction>().FirstOrDefault(t => t.Name == ToolName);
        if (tool is null) return list;

        try
        {
            var full = await namedEntityIds(question, ct);
            var matches = TopNamedMatches(full);
            if (options?.AdditionalProperties?.TryGetValue(EditionKey, out var chatEdition) == true && chatEdition is DndVersion edition)
            {
                matches = PreferEdition(matches, edition);
                // A rule or lore page of the chat edition with the candidate's name was skipped above: the other
                // edition's entry of that name is not what this chat is about.
                if (matches.Count > 0 && HasChatEditionNameMatch(full, matches[0], edition)) return list;
            }
            if (matches.Count == 0 || string.IsNullOrWhiteSpace(matches[0].Id)) return list;
            var ids = matches.Select(m => m.Id).ToList();
            var id = matches[0].Id;
            var section = string.IsNullOrWhiteSpace(matches[0].Heading) ? null : matches[0].Heading;
            var includeLore = LoreQuestions.IsLoreQuestion(question);

            for (var i = lastUser + 1; i < list.Count; i++)
                if (list[i].Contents.OfType<FunctionResultContent>().Any(r => ids.Any(x => HoldsId(r.Result?.ToString(), x))))
                    return list;

            var text = _cached is { } c && c.Question == question && c.Id == id && c.Section == section
                ? c.Text
                : (_cached = new Fetched(question, id, section, await FetchAsync(tool, CallArguments(id, section, includeLore), ct))).Text;
            if (text is null) return list;

            logger?.LogInformation("Backstop added the named entry {EntityId} to the tool results", id);
            return WithPair(list, options, CallId, CallArguments(id, section, includeLore), text);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger?.LogWarning(ex, "Named-entry backstop failed; the request goes on unchanged");
            return list;
        }
    }

    /// <summary>
    /// Adds the rule the question names when the model looked up only things: asked about "concentrating on Haste" it
    /// read the spell, never the Concentration rule, and made the DC up. A model that asked for rules is left alone.
    /// </summary>
    private async Task<IReadOnlyList<ChatMessage>> WithNamedRuleAsync(
        IReadOnlyList<ChatMessage> list, ChatOptions? options, CancellationToken ct)
    {
        if (namedRuleId is null || list.Count == 0 || list[^1].Role != ChatRole.Tool) return list;
        var turn = list.Reverse().TakeWhile(m => m.Role != ChatRole.User).SelectMany(m => m.Contents).ToList();
        if (turn.Count == 0 || turn.OfType<FunctionCallContent>().Any(c => !ThingTools.Contains(c.Name) || c.CallId == RuleCallId))
            return list;
        var question = list.LastOrDefault(m => m.Role == ChatRole.User)?.Text;
        var tool = options?.Tools?.OfType<AIFunction>().FirstOrDefault(t => t.Name == ToolName);
        if (tool is null || string.IsNullOrWhiteSpace(question)) return list;

        try
        {
            var edition = options?.AdditionalProperties?.TryGetValue(EditionKey, out var chat) == true && chat is DndVersion e
                ? e : DndVersion.Edition2014;
            if (await namedRuleId(question, edition, ct) is not { } id
                || turn.OfType<FunctionResultContent>().Any(r => HoldsId(r.Result?.ToString(), id)))
                return list;
            var text = _cachedRule is { } c && c.Question == question && c.Id == id
                ? c.Text
                : (_cachedRule = new Fetched(question, id, null, await FetchAsync(tool, CallArguments(id, null, false), ct))).Text;
            if (text is null) return list;

            logger?.LogInformation("Backstop added the named rule {EntityId} to the tool results", id);
            return WithPair(list, options, RuleCallId, CallArguments(id, null, false), text);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger?.LogWarning(ex, "Named-rule backstop failed; the request goes on unchanged");
            return list;
        }
    }

    /// <summary>The tool's answer, cut to the longest one allowed; null when there is no such entry.</summary>
    private async Task<string?> FetchAsync(AIFunction tool, Dictionary<string, object?> callArgs, CancellationToken ct)
    {
        using var span = Source.StartActivity(ToolName);
        span?.SetTag("langfuse.observation.type", "tool");
        span?.SetTag("gen_ai.tool.name", ToolName);
        if (sensitiveData) span?.SetTag("gen_ai.tool.call.arguments", System.Text.Json.JsonSerializer.Serialize(callArgs));
        string? raw;
        try
        {
            raw = (await tool.InvokeAsync(new AIFunctionArguments(callArgs), ct))?.ToString();
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            span?.SetStatus(System.Diagnostics.ActivityStatusCode.Error);
            throw;
        }
        if (sensitiveData) span?.SetTag("gen_ai.tool.call.result", raw);
        return string.IsNullOrWhiteSpace(raw) || raw.StartsWith("Entity not found", StringComparison.OrdinalIgnoreCase)
            ? null
            : raw.Length > maxChars ? raw[..Math.Max(0, maxChars - 1)] + "…" : raw;
    }

    /// <summary>The list with the app-made call and its result; the turn's trace gets the pair once.</summary>
    private static IReadOnlyList<ChatMessage> WithPair(
        IReadOnlyList<ChatMessage> list, ChatOptions? options, string callId, Dictionary<string, object?> callArgs, string text)
    {
        ChatMessage[] pair =
        [
            new(ChatRole.Assistant, [new FunctionCallContent(callId, ToolName, callArgs)]),
            new(ChatRole.Tool, [new FunctionResultContent(callId, text)]),
        ];
        if (options?.AdditionalProperties?.TryGetValue(AddedKey, out var held) == true
            && held is List<ChatMessage> added
            && !added.Any(m => m.Contents.OfType<FunctionCallContent>().Any(c => c.CallId == callId)))
            added.AddRange(pair);
        return [.. list, .. pair];
    }

    private static Dictionary<string, object?> CallArguments(string id, string? section, bool includeLore)
    {
        var args = new Dictionary<string, object?> { ["id"] = id };
        if (section is not null) args["section"] = section;
        // An entity with no lore answers the same with or without the flag.
        if (includeLore) args["includeLore"] = true;
        return args;
    }

    /// <summary>True when the text holds the whole id: not as the start of a longer id (shield / shield-of-faith).</summary>
    private static bool HoldsId(string? text, string id)
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(id)) return false;
        for (var at = text.IndexOf(id, StringComparison.Ordinal); at >= 0; at = text.IndexOf(id, at + 1, StringComparison.Ordinal))
        {
            var end = at + id.Length;
            if (end == text.Length) return true;
            var next = text[end];
            if (!char.IsLetterOrDigit(next) && next != '-' && next != '.') return true;
        }
        return false;
    }
}