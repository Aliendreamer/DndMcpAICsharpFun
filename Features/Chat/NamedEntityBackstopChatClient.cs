using System.Runtime.CompilerServices;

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
    Func<string, CancellationToken, Task<IReadOnlyList<string>>> namedEntityIds,
    int maxChars = 14000,
    ILogger<NamedEntityBackstopChatClient>? logger = null) : DelegatingChatClient(inner)
{
    internal const string CallId = "app-backstop-get_entity";
    private const string ToolName = "get_entity";

    private sealed record Fetched(string Question, string Id, string? Text);

    private Fetched? _cached;

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        await base.GetResponseAsync(await WithNamedEntryAsync(messages, options, cancellationToken), options, cancellationToken);

    public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var withEntry = await WithNamedEntryAsync(messages, options, cancellationToken);
        await foreach (var update in base.GetStreamingResponseAsync(withEntry, options, cancellationToken))
            yield return update;
    }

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
            var ids = await namedEntityIds(question, ct);
            if (ids.Count == 0 || string.IsNullOrWhiteSpace(ids[0])) return list;
            var id = ids[0];

            for (var i = lastUser + 1; i < list.Count; i++)
                if (list[i].Contents.OfType<FunctionResultContent>().Any(r => ids.Any(x => HoldsId(r.Result?.ToString(), x))))
                    return list;

            var snapshot = _cached;
            string? text;
            if (snapshot is not null && snapshot.Question == question && snapshot.Id == id)
                text = snapshot.Text;
            else
            {
                var raw = (await tool.InvokeAsync(new AIFunctionArguments(new Dictionary<string, object?> { ["id"] = id }), ct))?.ToString();
                text = string.IsNullOrWhiteSpace(raw) || raw.StartsWith("Entity not found", StringComparison.OrdinalIgnoreCase)
                    ? null
                    : raw.Length > maxChars ? raw[..Math.Max(0, maxChars - 1)] + "…" : raw;
                _cached = new Fetched(question, id, text);
            }
            if (text is null) return list;

            logger?.LogInformation("Backstop added the named entry {EntityId} to the tool results", id);
            return
            [
                .. list,
                new ChatMessage(ChatRole.Assistant, [new FunctionCallContent(CallId, ToolName, new Dictionary<string, object?> { ["id"] = id })]),
                new ChatMessage(ChatRole.Tool, [new FunctionResultContent(CallId, text)]),
            ];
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