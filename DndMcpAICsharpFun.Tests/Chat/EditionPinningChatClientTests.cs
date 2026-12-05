using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat;

using FluentAssertions;

using Microsoft.Extensions.AI;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class EditionPinningChatClientTests
{
    private static AIFunction Search(List<string?> seen) =>
        AIFunctionFactory.Create((string query, string? edition = null) => { seen.Add(edition); return query; }, "search_entities");

    /// <summary>Asks for the tool twice (model passing the wrong edition), then answers; records the tools each request carried.</summary>
    private sealed class ToolCallingClient(List<IList<AITool>?> toolsSeen) : IChatClient
    {
        private int _calls;

        public Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            toolsSeen.Add(options?.Tools);
            var call = _calls++;
            ChatMessage reply = call < 2
                ? new(ChatRole.Assistant, [new FunctionCallContent($"c{call}", "search_entities",
                    new Dictionary<string, object?> { ["query"] = "fireball", ["edition"] = "2024" })])
                : new(ChatRole.Assistant, "done");
            return Task.FromResult(new ChatResponse(reply));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }

    private static IChatClient Pipeline(List<IList<AITool>?> toolsSeen) =>
        new ToolCallingClient(toolsSeen).AsBuilder()
            .UseFunctionInvocation()
            .Build()
            .AsBuilder()
            .Use(c => new EditionPinningChatClient(c))
            .Build();

    [Fact]
    public async Task EveryFunctionInvocationRound_UsesThePinnedTools()
    {
        var seen = new List<string?>();
        var toolsSeen = new List<IList<AITool>?>();
        var original = Search(seen);
        var options = new ChatOptions
        {
            Tools = [original],
            AdditionalProperties = new AdditionalPropertiesDictionary { [EditionPinningChatClient.EditionKey] = DndVersion.Edition2014 },
        };

        await Pipeline(toolsSeen).GetResponseAsync([new ChatMessage(ChatRole.User, "fireball")], options, TestContext.Current.CancellationToken);

        seen.Should().Equal("2014", "2014");
        toolsSeen.Should().HaveCount(3);
        foreach (var tools in toolsSeen)
        {
            var fn = tools!.OfType<AIFunction>().Single();
            fn.Should().NotBeSameAs(original);
            fn.Name.Should().Be(original.Name);
            fn.JsonSchema.ToString().Should().Be(original.JsonSchema.ToString());
        }
    }

    [Fact]
    public async Task NoEditionProperty_LeavesToolsUntouched()
    {
        var seen = new List<string?>();
        var toolsSeen = new List<IList<AITool>?>();
        var original = Search(seen);

        await Pipeline(toolsSeen).GetResponseAsync([new ChatMessage(ChatRole.User, "x")], new ChatOptions { Tools = [original] }, TestContext.Current.CancellationToken);

        seen.Should().Equal("2024", "2024");
        toolsSeen.Should().OnlyContain(t => ReferenceEquals(t!.Single(), original));
    }

    [Fact]
    public async Task CallersOptions_AreNotMutated()
    {
        var toolsSeen = new List<IList<AITool>?>();
        var original = Search([]);
        var options = new ChatOptions
        {
            Tools = [original],
            AdditionalProperties = new AdditionalPropertiesDictionary { [EditionPinningChatClient.EditionKey] = DndVersion.Edition2024 },
        };

        await Pipeline(toolsSeen).GetResponseAsync([new ChatMessage(ChatRole.User, "x")], options, TestContext.Current.CancellationToken);

        options.Tools.Should().ContainSingle().Which.Should().BeSameAs(original);
    }
}
