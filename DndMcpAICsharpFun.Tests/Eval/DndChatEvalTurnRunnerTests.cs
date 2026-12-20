using System.Diagnostics;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Infrastructure;
using DndMcpAICsharpFun.Infrastructure.Langfuse;
using DndMcpAICsharpFun.Infrastructure.Ollama;
using DndMcpAICsharpFun.Infrastructure.Telemetry;

using Microsoft.Extensions.Options;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Eval;

public sealed class DndChatEvalTurnRunnerTests : IDisposable
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;
    private readonly ActivityListener _listener;
    private readonly List<Activity> _started = [];

    public DndChatEvalTurnRunnerTests()
    {
        _listener = new ActivityListener
        {
            ShouldListenTo = s => s.Name == AiTelemetry.SourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
            ActivityStarted = a => { lock (_started) _started.Add(a); new TraceGroupingProcessor().OnStart(a); },
        };
        ActivitySource.AddActivityListener(_listener);
    }

    public void Dispose() => _listener.Dispose();

    private sealed class StubApi(string? id) : ILangfuseApi
    {
        public Task ScoreAsync(string traceId, string name, double value, CancellationToken ct, string? observationId = null) => Task.CompletedTask;

        public Task ScoreAsync(string traceId, string name, string category, CancellationToken ct, string? observationId = null) => Task.CompletedTask;

        public Task UpsertDatasetItemAsync(string dataset, string itemId, string input, string? expected, CancellationToken ct) => Task.CompletedTask;

        public Task<string?> GetDatasetIdAsync(string name, CancellationToken ct) => Task.FromResult(id);

        public Task<int> DeleteTracesOlderThanAsync(DateTimeOffset cutoff, CancellationToken ct) => Task.FromResult(0);
    }

    private sealed class OneCache : IFusionCacheProvider
    {
        private readonly FusionCache _cache = new(new FusionCacheOptions());

        public IFusionCache GetCache(string cacheName) => _cache;

        public IFusionCache? GetCacheOrNull(string cacheName) => _cache;
    }

    private static DndChatEvalTurnRunner Runner() =>
        new(null!, null!, new LangfuseDatasetIds(new StubApi("ds-123"), new OneCache()),
            Options.Create(new OllamaOptions { ChatModel = "qwen" }));

    [Fact]
    public async Task Tagged_turn_is_an_experiment_item_with_text_when_sensitive_is_on()
    {
        var tag = new EvalTraceTag("eval-9", "ref.spell.fireball", "reference", "3d6\nfire");

        using var span = await Runner().BeginTurnAsync("What is fireball?", 5, tag, true, Ct);

        span.Should().NotBeNull();
        var a = span!.Activity;
        a.GetTagItem(TurnTracing.ExperimentIdKey).Should().Be("eval-9");
        a.GetTagItem(TurnTracing.ExperimentNameKey).Should().Be("eval-9 \u00b7 reference \u00b7 qwen");
        a.GetTagItem(TurnTracing.ExperimentDatasetIdKey).Should().Be("ds-123");
        a.GetTagItem(TurnTracing.ExperimentItemIdKey).Should().Be("ref.spell.fireball");
        a.GetTagItem(TurnTracing.ObservationInputKey).Should().Be("What is fireball?");
        a.GetTagItem(TurnTracing.ExperimentItemExpectedOutputKey).Should().Be("3d6\nfire");

        DndChatEvalTurnRunner.EndTurn(span, new ChatTurnResult("it burns", [], [], 1), true);
        a.GetTagItem(TurnTracing.ObservationOutputKey).Should().Be("it burns");
    }

    [Fact]
    public async Task Sensitive_off_keeps_expected_output_but_no_input_or_output()
    {
        var tag = new EvalTraceTag("eval-9", "c1", "core", "x");

        using var span = await Runner().BeginTurnAsync("secret prompt", 5, tag, false, Ct);
        DndChatEvalTurnRunner.EndTurn(span, new ChatTurnResult("secret reply", [], [], 1), false);

        var a = span!.Activity;
        a.GetTagItem(TurnTracing.ObservationInputKey).Should().BeNull();
        a.GetTagItem(TurnTracing.ObservationOutputKey).Should().BeNull();
        a.GetTagItem(TurnTracing.ExperimentItemExpectedOutputKey).Should().Be("x");
    }

    [Fact]
    public async Task Turn_without_a_tag_has_no_experiment_keys()
    {
        using var span = await Runner().BeginTurnAsync("q", 5, null, true, Ct);

        span!.Activity.TagObjects.Select(t => t.Key).Should().NotContain(k => k.StartsWith("langfuse.experiment."));
    }

    [Fact]
    public async Task Result_carries_the_root_span_id()
    {
        using var span = await Runner().BeginTurnAsync("q", 5, new EvalTraceTag("s", "c", "core"), false, Ct);

        var result = DndChatEvalTurnRunner.EndTurn(span, new ChatTurnResult("a", [], [], 1), false);

        result.RootSpanId.Should().Be(span!.RootSpanId).And.NotBeNullOrEmpty();
        result.TraceId.Should().Be(span.TraceId.ToHexString());
    }
}
