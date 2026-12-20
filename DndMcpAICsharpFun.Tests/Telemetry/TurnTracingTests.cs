using System.Diagnostics;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Infrastructure;
using DndMcpAICsharpFun.Infrastructure.Telemetry;

using Microsoft.Extensions.AI;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Telemetry;

public sealed class TurnTracingTests : IDisposable
{
    private static readonly ActivitySource Other = new("TurnTracingTests.Other");
    private readonly ActivityListener _listener;
    private readonly List<Activity> _started = [];

    public TurnTracingTests()
    {
        _listener = new ActivityListener
        {
            ShouldListenTo = s => s.Name == AiTelemetry.SourceName || s.Name == "TurnTracingTests.Other",
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
            ActivityStarted = a => { lock (_started) _started.Add(a); new TraceGroupingProcessor().OnStart(a); },
        };
        ActivitySource.AddActivityListener(_listener);
    }

    public void Dispose() => _listener.Dispose();

    private static TraceGrouping Group(string session) => new(session, "1", ["t"]);

    [Fact]
    public void StartTurn_names_trace_after_question_trimmed_to_200()
    {
        using var turn = TurnTracing.StartTurn("chat turn", new string('q', 250), Group("s"), true);
        turn.Should().NotBeNull();
        turn!.Activity.GetTagItem("langfuse.trace.name").Should().Be(new string('q', 200));
        turn.Activity.GetTagItem("langfuse.observation.type").Should().Be("chain");
        turn.Activity.Parent.Should().BeNull();
    }

    [Fact]
    public void Flag_off_names_trace_after_span_and_keeps_question_out_of_tags()
    {
        using var turn = TurnTracing.StartTurn("chat turn", "secret question", Group("s"), false);
        turn!.Activity.GetTagItem("langfuse.trace.name").Should().Be("chat turn");
        turn.Activity.TagObjects.Select(t => t.Value?.ToString()).Should().NotContain(v => v != null && v.Contains("secret"));
    }

    [Fact]
    public void Null_user_is_unknown()
    {
        var g = TurnTracing.Chat(null, DateTimeOffset.Parse("2026-12-21T10:00:00Z"));
        g.SessionId.Should().Be("chat-unknown-2026-12-21");
        g.UserId.Should().Be("unknown");
    }

    [Fact]
    public async Task Work_started_with_suppressed_flow_gets_its_own_trace_and_keeps_grouping()
    {
        using var turn = TurnTracing.StartTurn("chat turn", "q", Group("s"), false);
        Task<(ActivityTraceId Trace, object? Session)> work;
        using (ExecutionContext.SuppressFlow())
            work = Task.Run(() =>
            {
                using var root = TurnTracing.StartTurn("conversation notes", "", TurnTracing.Chat(5, DateTimeOffset.UtcNow), false);
                return (root!.Activity.TraceId, root.Activity.GetTagItem("langfuse.session.id"));
            });
        var notes = await work;
        notes.Trace.Should().NotBe(turn!.Activity.TraceId);
        notes.Session.Should().BeOfType<string>().Which.Should().StartWith("chat-5-");
    }

    [Fact]
    public void StartTurn_is_a_real_root_and_restores_the_outer_activity()
    {
        using var outer = Other.StartActivity("outer")!;
        Activity.Current.Should().BeSameAs(outer);
        var turn = TurnTracing.StartTurn("chat turn", "q", Group("s"), false);
        turn!.Activity.TraceId.Should().NotBe(outer.TraceId);
        turn.Activity.Parent.Should().BeNull();
        turn.Activity.ParentId.Should().BeNull();
        turn.Dispose();
        Activity.Current.Should().BeSameAs(outer);
    }

    [Fact]
    public void Child_spans_get_the_trace_name()
    {
        using var turn = TurnTracing.StartTurn("chat turn", "what is fireball", Group("s"), true);
        using var child = Other.StartActivity("child");
        child!.GetTagItem("langfuse.trace.name").Should().Be("what is fireball");
        turn!.Dispose();
    }

    [Fact]
    public void Child_spans_get_the_span_name_when_text_is_off()
    {
        using var turn = TurnTracing.StartTurn("chat turn", "secret", Group("s"), false);
        using var child = Other.StartActivity("child");
        child!.GetTagItem("langfuse.trace.name").Should().Be("chat turn");
    }

    [Fact]
    public void Child_spans_get_grouping_attributes()
    {
        using var turn = TurnTracing.StartTurn("chat turn", "hi", Group("sess-child"), true);
        using var child = Other.StartActivity("child");
        child!.GetTagItem("langfuse.session.id").Should().Be("sess-child");
        child.GetTagItem("langfuse.user.id").Should().Be("1");
        child.GetTagItem("langfuse.trace.tags").Should().BeEquivalentTo(new[] { "t" });
        child.TraceId.Should().Be(turn!.Activity.TraceId);
    }

    [Fact]
    public void Experiment_attributes_on_root_and_children()
    {
        var experiment = new ExperimentContext("eval-41", "eval-41 · reference · m", "ds1", "ref.x");
        using var turn = TurnTracing.StartTurn("eval turn", "q", new TraceGrouping("eval-41", "7", ["eval"], experiment), true);
        using var child = Other.StartActivity("child");
        var rootId = turn!.Activity.SpanId.ToHexString();
        turn.RootSpanId.Should().Be(rootId);
        foreach (var span in new[] { turn.Activity, child! })
        {
            span.GetTagItem("langfuse.experiment.id").Should().Be("eval-41");
            span.GetTagItem("langfuse.experiment.name").Should().Be("eval-41 · reference · m");
            span.GetTagItem("langfuse.experiment.dataset.id").Should().Be("ds1");
            span.GetTagItem("langfuse.experiment.item.id").Should().Be("ref.x");
            span.GetTagItem("langfuse.experiment.item.root_observation_id").Should().Be(rootId);
        }
    }

    [Fact]
    public void No_experiment_attributes_without_context()
    {
        using var turn = TurnTracing.StartTurn("chat turn", "q", TurnTracing.Chat(5, DateTimeOffset.UtcNow), true);
        using var child = Other.StartActivity("child");
        foreach (var span in new[] { turn!.Activity, child! })
            span.TagObjects.Select(t => t.Key).Should().NotContain(k => k.StartsWith("langfuse.experiment"));
    }

    [Fact]
    public void Root_io_setters_write_root_only()
    {
        using var turn = TurnTracing.StartTurn("eval turn", "q", Group("s"), true);
        using var before = Other.StartActivity("before");
        turn!.SetInput("q");
        turn.SetOutput("a");
        turn.SetExpectedOutput("e");
        using var after = Other.StartActivity("after");
        turn.Activity.GetTagItem("langfuse.observation.input").Should().Be("q");
        turn.Activity.GetTagItem("langfuse.observation.output").Should().Be("a");
        turn.Activity.GetTagItem("langfuse.experiment.item.expected_output").Should().Be("e");
        foreach (var span in new[] { before!, after! })
            span.TagObjects.Select(t => t.Key).Should().NotContain(
                ["langfuse.observation.input", "langfuse.observation.output", "langfuse.experiment.item.expected_output"]);
    }

    [Fact]
    public void Chat_grouping_is_user_and_utc_day()
    {
        var g = TurnTracing.Chat(7, DateTimeOffset.Parse("2026-12-21T23:30:00Z"));
        g.SessionId.Should().Be("chat-7-2026-12-21");
        g.UserId.Should().Be("7");
        g.Tags.Should().Equal("chat");
    }

    [Fact]
    public void Eval_grouping_tags_case_and_set()
    {
        var g = TurnTracing.Eval("eval-41", "ref.spell.fireball", "reference", 3);
        g.SessionId.Should().Be("eval-41");
        g.UserId.Should().Be("3");
        g.Tags.Should().Equal("eval", "case:ref.spell.fireball", "set:reference");
    }

    [Fact]
    public async Task Concurrent_turns_do_not_share_grouping()
    {
        static async Task<string?> Run(string session)
        {
            using var turn = TurnTracing.StartTurn("chat turn", "q", Group(session), false);
            await Task.Delay(50, TestContext.Current.CancellationToken);
            using var child = Other.StartActivity("c");
            return child!.GetTagItem("langfuse.session.id") as string;
        }
        var results = await Task.WhenAll(Task.Run(() => Run("A")), Task.Run(() => Run("B")));
        results.Should().Equal("A", "B");
    }

    [Fact]
    public void Grouping_cleared_after_turn()
    {
        var turn = TurnTracing.StartTurn("chat turn", "q", Group("s"), true);
        TurnTracing.Current.Should().NotBeNull();
        turn!.Dispose();
        TurnTracing.Current.Should().BeNull();
    }

    [Fact]
    public async Task Backstop_addition_is_a_get_entity_span()
    {
        var tool = AIFunctionFactory.Create((string id, string? section = null, bool includeLore = false) => "{\"id\":\"" + id + "\"}", "get_entity");
        List<ChatMessage> messages =
        [
            new(ChatRole.User, "What does Devour Intellect do?"),
            new(ChatRole.Assistant, [new FunctionCallContent("c1", "search_entities", new Dictionary<string, object?>())]),
            new(ChatRole.Tool, [new FunctionResultContent("c1", "nothing")]),
        ];
        var client = new NamedEntityBackstopChatClient(
            new NullClient(),
            (_, _) => Task.FromResult<IReadOnlyList<NamedMatch>>([new NamedMatch("zz99.monster.unique-turn-test", 1, null)]),
            sensitiveData: true);

        await client.GetResponseAsync(messages, new ChatOptions { Tools = [tool] }, TestContext.Current.CancellationToken);

        Activity span;
        lock (_started) span = _started.Single(a => a.OperationName == "get_entity" && (a.GetTagItem("gen_ai.tool.call.arguments") as string)?.Contains("unique-turn-test") == true);
        span.GetTagItem("langfuse.observation.type").Should().Be("tool");
        span.GetTagItem("gen_ai.tool.call.result").Should().NotBeNull();
    }

    private sealed class NullClient : IChatClient
    {
        public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, "ok")));
        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }
}
