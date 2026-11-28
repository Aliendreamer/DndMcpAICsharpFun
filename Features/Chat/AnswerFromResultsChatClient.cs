using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// After tool results, asks the user's question once more with a reminder to answer from the results as printed.
/// qwen3 read long results loosely (a house's other mark, a dropped rule); in replays of saved eval turns this
/// closing message beat the persona alone (12/14 vs 10/14). Only the request sent to the model changes.
/// </summary>
public sealed class AnswerFromResultsChatClient(IChatClient inner) : DelegatingChatClient(inner)
{
    internal const string Closing =
        "Using only the tool results above, answer my question: {0}\n" +
        "Copy every number, die, name and condition exactly as printed there, and answer each part of the question.";

    public override Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        base.GetResponseAsync(WithClosing(messages), options, cancellationToken);

    public override IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        base.GetStreamingResponseAsync(WithClosing(messages), options, cancellationToken);

    private static IEnumerable<ChatMessage> WithClosing(IEnumerable<ChatMessage> messages)
    {
        var list = messages as IReadOnlyList<ChatMessage> ?? [.. messages];
        if (list.Count == 0 || list[^1].Role != ChatRole.Tool) return list;
        var question = list.LastOrDefault(m => m.Role == ChatRole.User)?.Text;
        if (string.IsNullOrWhiteSpace(question)) return list;
        return [.. list, new ChatMessage(ChatRole.User, string.Format(System.Globalization.CultureInfo.InvariantCulture, Closing, question))];
    }
}