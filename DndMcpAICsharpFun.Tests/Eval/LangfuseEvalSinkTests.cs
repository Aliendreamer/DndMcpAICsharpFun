using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval;
using DndMcpAICsharpFun.Features.Eval.Runner;
using DndMcpAICsharpFun.Infrastructure.Langfuse;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace DndMcpAICsharpFun.Tests.Eval;

public sealed class LangfuseEvalSinkTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    internal sealed class RecordingApi : ILangfuseApi
    {
        public List<string> Calls { get; } = [];
        public bool Throw { get; set; }
        public bool Timeout { get; set; }

        private Task Record(string call)
        {
            Calls.Add(call);
            if (Timeout)
                throw new TaskCanceledException("timeout");
            return Throw ? throw new HttpRequestException("down") : Task.CompletedTask;
        }

        public Task ScoreAsync(string traceId, string name, double value, CancellationToken ct, string? observationId = null) => Record($"score:{traceId}:{name}:{value}{(observationId is null ? "" : "@" + observationId)}");

        public Task ScoreAsync(string traceId, string name, string category, CancellationToken ct, string? observationId = null) => Record($"score:{traceId}:{name}:{category}{(observationId is null ? "" : "@" + observationId)}");

        public Task UpsertDatasetItemAsync(string dataset, string itemId, string input, string? expected, CancellationToken ct) =>
            Record($"item:{dataset}:{itemId}:{input}:{expected}");

        public Task<string?> GetDatasetIdAsync(string name, CancellationToken ct) => Task.FromResult<string?>(null);

        public Task<int> DeleteTracesOlderThanAsync(DateTimeOffset cutoff, CancellationToken ct) => Task.FromResult(0);
    }

    internal sealed class CountingLogger : ILogger<LangfuseEvalSink>
    {
        public int Warnings;

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (logLevel == LogLevel.Warning)
                Warnings++;
        }
    }

    private static EvalCase Case(string id, string prompt) =>
        new(id, "spell", "manual", prompt, ["get_entity"], null, [new Fact(["3d6"]), new Fact(["fire"])]);

    private static EvalCaseResult Result(string id, bool passed, string outcome, string? trace) =>
        new() { CaseId = id, Category = "spell", Tag = "manual", Passed = passed, Outcomes = [outcome], TraceId = trace };

    [Fact]
    public async Task A_run_sends_its_items_and_scores_and_a_dead_server_is_logged_once_and_left()
    {
        await Start_upserts_one_item_per_case_into_set_dataset();
        await Graded_case_sends_passed_and_outcome_scores();
        await Scores_carry_the_root_span_id_when_known();
        await Case_without_trace_id_sends_nothing();
        await Failure_logs_once_and_skips_the_rest_of_the_run();
        await Timeout_while_run_is_live_counts_as_failure();
        await Api_is_resolved_once_per_run_and_released_at_end();
        await NoOp_api_when_keys_missing_makes_no_calls();
    }

    private static async Task Start_upserts_one_item_per_case_into_set_dataset()
    {
        var api = new RecordingApi();
        var sink = new LangfuseEvalSink(api, NullLogger<LangfuseEvalSink>.Instance);

        await sink.StartRunAsync(41, EvalSet.Reference, [Case("ref.spell.fireball", "What is fireball?"), Case("b", "q2")], Ct);

        api.Calls.Should().Equal(
            "item:dnd-eval-reference:ref.spell.fireball:What is fireball?:3d6\nfire",
            "item:dnd-eval-reference:b:q2:3d6\nfire");
    }

    private static async Task Graded_case_sends_passed_and_outcome_scores()
    {
        var api = new RecordingApi();
        var sink = new LangfuseEvalSink(api, NullLogger<LangfuseEvalSink>.Instance);

        await sink.CaseGradedAsync(41, EvalSet.Reference, Result("c", true, "pass", "t1"), null, Ct);
        await sink.CaseGradedAsync(41, EvalSet.Reference, Result("d", false, "wrong-tool:x", "t2"), null, Ct);

        api.Calls.Should().Contain("score:t1:passed:1").And.Contain("score:t1:outcome:pass");
        api.Calls.Should().Contain("score:t2:passed:0").And.Contain("score:t2:outcome:wrong-tool");
    }

    private static async Task Scores_carry_the_root_span_id_when_known()
    {
        var api = new RecordingApi();
        var sink = new LangfuseEvalSink(api, NullLogger<LangfuseEvalSink>.Instance);

        await sink.CaseGradedAsync(41, EvalSet.Reference, Result("c", true, "pass", "t1"), "root1", Ct);

        api.Calls.Should().Equal("score:t1:passed:1@root1", "score:t1:outcome:pass@root1");
    }

    private static async Task Case_without_trace_id_sends_nothing()
    {
        var api = new RecordingApi();
        var sink = new LangfuseEvalSink(api, NullLogger<LangfuseEvalSink>.Instance);

        await sink.CaseGradedAsync(41, EvalSet.Reference, Result("c", true, "pass", null), null, Ct);

        api.Calls.Should().BeEmpty();
    }

    private static async Task Failure_logs_once_and_skips_the_rest_of_the_run()
    {
        var api = new RecordingApi { Throw = true };
        var log = new CountingLogger();
        var sink = new LangfuseEvalSink(api, log);

        await sink.StartRunAsync(41, EvalSet.Reference, [Case("a", "p"), Case("b", "p")], Ct);
        await sink.CaseGradedAsync(41, EvalSet.Reference, Result("a", true, "pass", "t1"), null, Ct);
        await sink.CaseGradedAsync(41, EvalSet.Reference, Result("b", true, "pass", "t2"), null, Ct);

        api.Calls.Should().HaveCount(1);
        log.Warnings.Should().Be(1);
    }

    private static async Task Timeout_while_run_is_live_counts_as_failure()
    {
        var api = new RecordingApi { Timeout = true };
        var log = new CountingLogger();
        var sink = new LangfuseEvalSink(api, log);

        await sink.StartRunAsync(41, EvalSet.Reference, [Case("a", "p"), Case("b", "p")], Ct);
        await sink.CaseGradedAsync(41, EvalSet.Reference, Result("a", true, "pass", "t1"), null, Ct);

        api.Calls.Should().HaveCount(1);
        log.Warnings.Should().Be(1);
    }

    private static async Task Api_is_resolved_once_per_run_and_released_at_end()
    {
        var resolved = 0;
        var sink = new LangfuseEvalSink(() => { resolved++; return new RecordingApi(); }, NullLogger<LangfuseEvalSink>.Instance);

        await sink.StartRunAsync(1, EvalSet.Core, [Case("a", "p")], Ct);
        await sink.CaseGradedAsync(1, EvalSet.Core, Result("a", true, "pass", "t"), null, Ct);
        sink.EndRun(1);
        await sink.StartRunAsync(2, EvalSet.Core, [Case("a", "p")], Ct);

        resolved.Should().Be(2);
    }

    private static async Task NoOp_api_when_keys_missing_makes_no_calls()
    {
        var sink = new LangfuseEvalSink(new NoOpLangfuseApi(), NullLogger<LangfuseEvalSink>.Instance);

        var act = async () =>
        {
            await sink.StartRunAsync(1, EvalSet.Core, [Case("a", "p")], Ct);
            await sink.CaseGradedAsync(1, EvalSet.Core, Result("a", true, "pass", "t"), null, Ct);
        };

        await act.Should().NotThrowAsync();
    }
}
