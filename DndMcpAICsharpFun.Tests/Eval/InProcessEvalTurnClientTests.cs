using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Eval;
using DndMcpAICsharpFun.Features.Eval.Runner;
using DndMcpAICsharpFun.Infrastructure.Chat;

using Microsoft.Extensions.Options;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.Eval;

public sealed class InProcessEvalTurnClientTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static (InProcessEvalTurnClient Client, IEvalTurnRunner Runner) Build(long? userId = 9, ChatTurnResult? turn = null)
    {
        var runner = Substitute.For<IEvalTurnRunner>();
        runner.RunAsync(default!, default, default, default, default)
            .ReturnsForAnyArgs(turn ?? new ChatTurnResult("answer", ["get_entity"], [], 5));
        var users = Substitute.For<IEvalUserResolver>();
        users.ResolveTestUserAsync(Arg.Any<CancellationToken>()).Returns(userId);
        var client = new InProcessEvalTurnClient(runner, users, Options.Create(new ChatModelOptions { Model = "test-model" }));
        return (client, runner);
    }

    [Fact]
    public async Task Maps_the_chat_turn_to_a_TurnDto_with_the_configured_model()
    {
        var turn = new ChatTurnResult(
            "the text", ["get_entity", "search_dnd"],
            [new ToolCallTrace("get_entity", "{}", "res", null, ByApp: true)], 1234,
            [new AskedBook("phb14", "PHB", "e1")]);
        var (client, _) = Build(turn: turn);

        var dto = await client.RunAsync("q", Ct);

        dto.Model.Should().Be("test-model");
        dto.Text.Should().Be("the text");
        dto.OfferedTools.Should().Equal("get_entity", "search_dnd");
        dto.LatencyMs.Should().Be(1234);
        dto.ToolCalls.Should().ContainSingle().Which.Should().Be(new ToolCallDto("get_entity", "{}", "res", null, true));
        dto.AskedBooks.Should().ContainSingle().Which.Should().Be(new AskedBookDto("phb14", "PHB", "e1"));
    }

    [Theory]
    [InlineData(ChatProvider.Ollama, "ministral-3-text:8b")]
    [InlineData(ChatProvider.OpenAI, "qwen4-35b-a3b")]
    public async Task Reports_the_model_of_the_chosen_provider(ChatProvider provider, string model)
    {
        var (_, runner) = Build();
        var users = Substitute.For<IEvalUserResolver>();
        users.ResolveTestUserAsync(Arg.Any<CancellationToken>()).Returns(9L);
        var client = new InProcessEvalTurnClient(runner, users, Options.Create(new ChatModelOptions { Provider = provider, Model = model }));

        (await client.RunAsync("q", Ct)).Model.Should().Be(model);
    }

    [Fact]
    public async Task Calls_the_runner_with_web_search_off_and_the_eval_user()
    {
        var (client, runner) = Build(userId: 42);

        await client.RunAsync("hello", Ct);

        await runner.Received(1).RunAsync("hello", 42, false, Arg.Any<CancellationToken>(), Arg.Any<IReadOnlyList<EvalMessage>?>());
    }

    [Fact]
    public async Task History_pairs_become_eval_messages_in_order()
    {
        var (client, runner) = Build();

        await client.RunAsync("now", Ct, [("user", "a"), ("assistant", "b")]);

        await runner.Received(1).RunAsync("now", 9, false, Arg.Any<CancellationToken>(),
            Arg.Is<IReadOnlyList<EvalMessage>?>(m => m != null && m.SequenceEqual(new[]
            {
                new EvalMessage("user", "a"), new EvalMessage("assistant", "b"),
            })));
    }

    [Fact]
    public async Task Missing_eval_user_throws_EvalInfraException()
    {
        var (client, _) = Build(userId: null);

        var act = () => client.RunAsync("q", Ct);

        (await act.Should().ThrowAsync<EvalInfraException>()).WithMessage("The seeded 'eval' user was not found.");
    }
}