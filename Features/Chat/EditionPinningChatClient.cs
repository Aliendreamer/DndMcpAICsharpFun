using DndMcpAICsharpFun.Domain;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// Pins the edition on the search tools of every request: reads the chat's <see cref="DndVersion"/> from
/// <see cref="ChatOptions.AdditionalProperties"/> and swaps <see cref="ChatOptions.Tools"/> for
/// <see cref="EditionPinnedTools.Pin"/>'s wrappers. It must sit outside function invocation: that client takes the
/// functions it runs from the options it receives, so the wrapped functions are what both the model sees and gets invoked.
/// </summary>
public sealed class EditionPinningChatClient(IChatClient inner) : DelegatingChatClient(inner)
{
    /// <summary>The same key the named-entity backstop reads; the value is the chat's <see cref="DndVersion"/>.</summary>
    public const string EditionKey = NamedEntityBackstopChatClient.EditionKey;

    public override Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        base.GetResponseAsync(messages, Pinned(options), cancellationToken);

    public override IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        base.GetStreamingResponseAsync(messages, Pinned(options), cancellationToken);

    private static ChatOptions? Pinned(ChatOptions? options)
    {
        if (options?.Tools is not { Count: > 0 } tools
            || options.AdditionalProperties?.TryGetValue(EditionKey, out var value) != true
            || value is not DndVersion edition)
            return options;
        var clone = options.Clone();
        clone.Tools = [.. EditionPinnedTools.Pin([.. tools], edition)];
        return clone;
    }
}
