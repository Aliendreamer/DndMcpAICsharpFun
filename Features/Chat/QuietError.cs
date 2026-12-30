using System.Runtime.CompilerServices;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// Errors without their text, for the chat client whose text may not leave a trace: the spans around it record an
/// error's message, and a model server or a tool can repeat in it what was said.
/// </summary>
internal static class QuietError
{
    /// <summary>
    /// An error with a fixed message and no inner one. A HTTP failure stays one, with its status, since the chat
    /// decides on it.
    /// </summary>
    private static Exception Of(Exception error, string what)
    {
        var message = $"{what} failed ({error.GetType().Name}); its text is not kept.";
        return error is HttpRequestException http
            ? new HttpRequestException(http.HttpRequestError, message, inner: null, http.StatusCode)
            : new InvalidOperationException(message);
    }

    /// <summary>Cancellation and timeouts carry no text of the request and keep their type.</summary>
    private static bool CanQuote(Exception error) =>
        error is not (OperationCanceledException or TimeoutException or Polly.ExecutionRejectedException);

    /// <summary>Stands directly over the model server's client, under the telemetry.</summary>
    internal sealed class ModelClient(IChatClient inner) : DelegatingChatClient(inner)
    {
        public override async Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return await base.GetResponseAsync(messages, options, cancellationToken);
            }
            catch (Exception ex) when (CanQuote(ex))
            {
                throw Of(ex, "The model request");
            }
        }

        public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await using var updates = base.GetStreamingResponseAsync(messages, options, cancellationToken)
                .GetAsyncEnumerator(cancellationToken);
            while (true)
            {
                try
                {
                    if (!await updates.MoveNextAsync()) yield break;
                }
                catch (Exception ex) when (CanQuote(ex))
                {
                    throw Of(ex, "The model request");
                }

                yield return updates.Current;
            }
        }
    }

    /// <summary>Stands over function invocation, so the tools it invokes are the quiet ones.</summary>
    internal sealed class ToolsClient(IChatClient inner) : DelegatingChatClient(inner)
    {
        public override Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            base.GetResponseAsync(messages, Quiet(options), cancellationToken);

        public override IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            base.GetStreamingResponseAsync(messages, Quiet(options), cancellationToken);

        private static ChatOptions? Quiet(ChatOptions? options)
        {
            if (options?.Tools is not { Count: > 0 } tools) return options;
            var quiet = options.Clone();
            quiet.Tools = [.. tools.Select(t => t is AIFunction function ? new Function(function) : t)];
            return quiet;
        }
    }

    private sealed class Function(AIFunction inner) : DelegatingAIFunction(inner)
    {
        protected override async ValueTask<object?> InvokeCoreAsync(
            AIFunctionArguments arguments, CancellationToken cancellationToken)
        {
            try
            {
                return await base.InvokeCoreAsync(arguments, cancellationToken);
            }
            catch (Exception ex) when (CanQuote(ex))
            {
                throw Of(ex, "The tool");
            }
        }
    }
}