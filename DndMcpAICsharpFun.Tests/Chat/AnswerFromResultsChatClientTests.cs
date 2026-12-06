using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Chat;

using Microsoft.Extensions.AI;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class AnswerFromResultsChatClientTests
{
    private sealed class Recorder : IChatClient
    {
        public List<ChatMessage> Seen = [];
        public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            Seen = [.. messages];
            return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, "ok")));
        }
        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }

    private static List<ChatMessage> AfterToolResult() =>
    [
        new(ChatRole.System, "persona"),
        new(ChatRole.User, "How far does Aura of Protection reach?"),
        new(ChatRole.Assistant, [new FunctionCallContent("c1", "search_entities", new Dictionary<string, object?> { ["query"] = "Aura" })]),
        new(ChatRole.Tool, [new FunctionResultContent("c1", "Aura of Protection. … within 10 feet …")]),
    ];

    [Fact]
    public async Task After_a_tool_result_the_question_is_asked_again_with_a_reminder_to_answer_from_the_results()
    {
        var inner = new Recorder();
        var messages = AfterToolResult();

        await new AnswerFromResultsChatClient(inner).GetResponseAsync(messages, cancellationToken: TestContext.Current.CancellationToken);

        inner.Seen.Should().HaveCount(5);
        inner.Seen[^1].Role.Should().Be(ChatRole.User);
        inner.Seen[^1].Text.Should().Contain("How far does Aura of Protection reach?").And.Contain("tool results above");
        messages.Should().HaveCount(4, "the caller's list is not changed");
    }

    [Fact]
    public async Task Without_a_tool_result_last_the_messages_pass_unchanged()
    {
        var inner = new Recorder();
        List<ChatMessage> messages = [new(ChatRole.System, "persona"), new(ChatRole.User, "hello")];

        await new AnswerFromResultsChatClient(inner).GetResponseAsync(messages, cancellationToken: TestContext.Current.CancellationToken);

        inner.Seen.Should().Equal(messages);
    }
}