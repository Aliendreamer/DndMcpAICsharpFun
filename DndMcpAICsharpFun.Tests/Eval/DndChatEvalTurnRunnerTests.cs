using System.Diagnostics;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Infrastructure;
using DndMcpAICsharpFun.Infrastructure.Chat;
using DndMcpAICsharpFun.Infrastructure.Langfuse;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Infrastructure.Telemetry;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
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

    private sealed class StubApi(string? id, bool yield = false) : ILangfuseApi
    {
        public Task ScoreAsync(string traceId, string name, double value, CancellationToken ct, string? observationId = null) => Task.CompletedTask;

        public Task ScoreAsync(string traceId, string name, string category, CancellationToken ct, string? observationId = null) => Task.CompletedTask;

        public Task UpsertDatasetItemAsync(string dataset, string itemId, string input, string? expected, CancellationToken ct) => Task.CompletedTask;

        public async Task<string?> GetDatasetIdAsync(string name, CancellationToken ct)
        {
            if (yield)
                await Task.Yield();
            return id;
        }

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
            Options.Create(new ChatModelOptions { Model = "qwen" }));

    [Fact]
    public async Task An_eval_turn_has_its_own_root_span_with_experiment_keys_and_text_only_when_allowed()
    {
        await Tagged_turn_is_an_experiment_item_with_text_when_sensitive_is_on();
        await Sensitive_off_keeps_expected_output_but_no_input_or_output();
        await Turn_without_a_tag_has_no_experiment_keys();
        await Result_carries_the_root_span_id();
        await Cold_async_dataset_lookup_still_leaves_the_root_span_ambient_for_the_turn();
        await RunAsync_with_a_cold_lookup_runs_the_chat_turn_inside_the_root_span();
        await A_quiet_game_is_asked_and_leaves_no_text_and_no_dataset_item();
        await A_Cosmere_turn_reads_as_an_admin_and_a_DnD_turn_does_not();
    }

    // The set "Cosmere" asks about the adventures too; only admins start it and see it.
    private async Task A_Cosmere_turn_reads_as_an_admin_and_a_DnD_turn_does_not()
    {
        var session = new DbSessionContext(NullLogger<DbSessionContext>.Instance);
        var asAdmin = new List<(GameSystem, bool)>();
        var runner = new DndChatEvalTurnRunner(
            null!, session, new LangfuseDatasetIds(new StubApi("ds-7"), new OneCache()),
            Options.Create(new ChatModelOptions { Model = "qwen" }), null,
            (game, _, _, _, _) =>
            {
                asAdmin.Add((game, CosmereAdventures.VisibleTo(session.Current)));
                return Task.FromResult(new ChatTurnResult("a", [], [], 1));
            },
            _ => false);

        foreach (var game in new[] { GameSystem.Cosmere, GameSystem.Dnd })
            await runner.RunAsync("q", 5, false, Ct, null, new EvalTraceTag("eval-6", "c1", "core") { Game = game });

        asAdmin.Should().Equal((GameSystem.Cosmere, true), (GameSystem.Dnd, false));
    }

    private async Task A_quiet_game_is_asked_and_leaves_no_text_and_no_dataset_item()
    {
        GameSystem? asked = null;
        var api = new StubApi("ds-7");
        var runner = new DndChatEvalTurnRunner(
            null!, new DbSessionContext(NullLogger<DbSessionContext>.Instance),
            new LangfuseDatasetIds(api, new OneCache()), Options.Create(new ChatModelOptions { Model = "qwen" }),
            new ConfigurationBuilder().AddInMemoryCollection(
                new Dictionary<string, string?> { ["OpenTelemetry:AiSensitiveData"] = "true" }).Build(),
            (game, _, _, _, _) =>
            {
                asked = game;
                return Task.FromResult(new ChatTurnResult("made up answer", [], [], 1));
            },
            game => game != GameSystem.Cosmere);
        var before = _started.Count;

        await runner.RunAsync("made up question", 5, false, Ct, null,
            new EvalTraceTag("eval-5", "c1", "cosmere", "made up fact") { Game = GameSystem.Cosmere });

        asked.Should().Be(GameSystem.Cosmere);
        var tags = _started.Skip(before).Single(a => a.OperationName == "eval turn").TagObjects.ToList();
        tags.Select(t => t.Value?.ToString()).Should().NotContain(v => v!.Contains("made up"));
        tags.Select(t => t.Key).Should().NotContain(k => k.StartsWith("langfuse.experiment."));
    }

    private async Task Tagged_turn_is_an_experiment_item_with_text_when_sensitive_is_on()
    {
        var tag = new EvalTraceTag("eval-9", "ref.spell.fireball", "reference", "3d6\nfire");

        var runner = Runner();
        using var span = DndChatEvalTurnRunner.BeginTurn("What is fireball?", 5, tag, await runner.ResolveExperimentAsync(tag, Ct), true);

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

    private async Task Sensitive_off_keeps_expected_output_but_no_input_or_output()
    {
        var tag = new EvalTraceTag("eval-9", "c1", "core", "x");

        var runner = Runner();
        using var span = DndChatEvalTurnRunner.BeginTurn("secret prompt", 5, tag, await runner.ResolveExperimentAsync(tag, Ct), false);
        DndChatEvalTurnRunner.EndTurn(span, new ChatTurnResult("secret reply", [], [], 1), false);

        var a = span!.Activity;
        a.GetTagItem(TurnTracing.ObservationInputKey).Should().BeNull();
        a.GetTagItem(TurnTracing.ObservationOutputKey).Should().BeNull();
        a.GetTagItem(TurnTracing.ExperimentItemExpectedOutputKey).Should().Be("x");
    }

    private async Task Turn_without_a_tag_has_no_experiment_keys()
    {
        var runner = Runner();
        using var span = DndChatEvalTurnRunner.BeginTurn("q", 5, null, await runner.ResolveExperimentAsync(null, Ct), true);

        span!.Activity.TagObjects.Select(t => t.Key).Should().NotContain(k => k.StartsWith("langfuse.experiment."));
    }

    private async Task Result_carries_the_root_span_id()
    {
        var runner = Runner();
        using var span = DndChatEvalTurnRunner.BeginTurn("q", 5, new EvalTraceTag("s", "c", "core"), await runner.ResolveExperimentAsync(new EvalTraceTag("s", "c", "core"), Ct), false);

        var result = DndChatEvalTurnRunner.EndTurn(span, new ChatTurnResult("a", [], [], 1), false);

        result.RootSpanId.Should().Be(span!.RootSpanId).And.NotBeNullOrEmpty();
        result.TraceId.Should().Be(span.TraceId.ToHexString());
    }

    private async Task Cold_async_dataset_lookup_still_leaves_the_root_span_ambient_for_the_turn()
    {
        var runner = new DndChatEvalTurnRunner(null!, null!, new LangfuseDatasetIds(new StubApi("ds-9", yield: true), new OneCache()),
            Options.Create(new ChatModelOptions { Model = "qwen" }));
        var tag = new EvalTraceTag("eval-3", "c1", "core");

        // The same sequence RunAsync uses: await the lookup, then begin the span in this flow.
        var experiment = await runner.ResolveExperimentAsync(tag, Ct);
        using var span = DndChatEvalTurnRunner.BeginTurn("q", 5, tag, experiment, false);

        Activity.Current.Should().BeSameAs(span!.Activity);
        TurnTracing.Current!.Experiment!.DatasetId.Should().Be("ds-9");
    }

    private async Task RunAsync_with_a_cold_lookup_runs_the_chat_turn_inside_the_root_span()
    {
        string? spanName = null;
        ExperimentContext? experiment = null;
        Activity? current = null;
        var runner = new DndChatEvalTurnRunner(
            null!, new DbSessionContext(NullLogger<DbSessionContext>.Instance),
            new LangfuseDatasetIds(new StubApi("ds-7", yield: true), new OneCache()),
            Options.Create(new ChatModelOptions { Model = "qwen" }), null,
            (_, _, _, _, _) =>
            {
                current = Activity.Current;
                spanName = current?.OperationName;
                experiment = TurnTracing.Current?.Experiment;
                return Task.FromResult(new ChatTurnResult("a", [], [], 1));
            },
            _ => true);

        var result = await runner.RunAsync("q", 5, false, Ct, null, new EvalTraceTag("eval-4", "c1", "core"));

        spanName.Should().Be("eval turn");
        current.Should().NotBeNull();
        current!.Parent.Should().BeNull();
        experiment.Should().NotBeNull();
        experiment!.DatasetId.Should().Be("ds-7");
        result.RootSpanId.Should().Be(current.SpanId.ToHexString());
    }
}