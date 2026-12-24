using System.Net;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval.Runner;
using DndMcpAICsharpFun.Tools.ModelEval;

namespace DndMcpAICsharpFun.Tests.ModelEval;

public class FullChainRunnerTests
{
    private sealed class FakeClient(Func<int, TurnDto> onCall) : IEvalTurnClient
    {
        public int Calls;
        public List<EvalTurnTag?> Tags { get; } = [];
        public List<(string Prompt, IReadOnlyList<(string Role, string Text)>? History)> Sent { get; } = [];

        public Task<TurnDto> RunAsync(string prompt, CancellationToken ct, IReadOnlyList<(string Role, string Text)>? history = null, EvalTurnTag? tag = null)
        {
            Tags.Add(tag);
            Sent.Add((prompt, history));
            return Task.FromResult(onCall(++Calls));
        }
    }

    private static EvalCase EvidenceCase() => new(
        "c2", "monster", "manual", "Tell me about the shadar-kai.", new[] { "t" }, null, new[] { new Fact(new[] { "second" }) },
        new[] { "mtf.monster.shadar-kai" });

    private static TurnDto Asked() => new("qwen", "Which book?", new() { "t" }, new() { new ToolCallDto("t", "{}", "r", null) }, 7,
        new() { new AskedBookDto("vgm", "Volo's Guide to Monsters", "vgm.monster.shadar-kai"), new AskedBookDto("mtf", "Mordenkainen's Tome of Foes", "mtf.monster.shadar-kai") });

    [Fact]
    public async Task A_case_runs_answers_the_book_question_and_records_each_run()
    {
        await FullChainRunner_passes_tag_to_client();
        await Book_question_is_answered_from_the_evidence_book();
        await The_first_evidence_entry_among_the_asked_books_decides();
        await Book_question_without_matching_evidence_scores_the_first_reply();
        await OnCaseDone_is_called_once_per_case_in_order_with_index_and_total();
        await Report_RecordsRunDetail();
        A_tool_call_keeps_its_arguments_and_the_start_of_a_long_result();
        A_search_made_by_the_app_is_in_the_run_detail(true);
        A_search_made_by_the_app_is_in_the_run_detail(false);
        await Majority_Passed();
    }

    [Fact]
    public async Task An_unreachable_app_stops_the_run_a_later_failure_marks_the_run_and_cancel_propagates()
    {
        await An_error_on_the_book_answer_turn_is_an_infra_error_run();
        await InfraErrorRun_RecordsEmptyToolsAndErrorText();
        await FirstCallUnreachable_ThrowsInfra();
        await FirstCall401_ThrowsInfra();
        await MidRunTimeout_InfraErrorRun();
        await CallerCancellation_Propagates();
        await Cancellation_after_a_case_keeps_earlier_callbacks_and_throws();
    }

    private static async Task FullChainRunner_passes_tag_to_client()
    {
        var client = new FakeClient(_ => new TurnDto("qwen", "second", new() { "t" }, new(), 5, TraceId: "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb"));
        var (_, results) = await FullChainRunner.RunAsync(
            [EvidenceCase()], 1, client, TestContext.Current.CancellationToken,
            tagFor: c => new EvalTurnTag("eval-1", c.Id, "reference"));

        client.Tags.Should().OnlyContain(t => t == new EvalTurnTag("eval-1", "c2", "reference"));
        results.Single().Runs.Single().TraceId.Should().Be("bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb");
    }

    private static async Task Book_question_is_answered_from_the_evidence_book()
    {
        var client = new FakeClient(n => n == 1 ? Asked() : new TurnDto("qwen", "the second reply", new() { "t" }, new(), 5));

        var (_, results) = await FullChainRunner.RunAsync(new[] { EvidenceCase() }, 1, client, CancellationToken.None);

        client.Calls.Should().Be(2);
        client.Sent[1].Prompt.Should().Be("Mordenkainen's Tome of Foes");
        client.Sent[1].History.Should().Equal(("user", "Tell me about the shadar-kai."), ("assistant", "Which book?"));
        results[0].Runs[0].Outcome.Should().Be(RunOutcome.Pass);
        results[0].Runs[0].LatencyMs.Should().Be(12);
    }

    private static async Task The_first_evidence_entry_among_the_asked_books_decides()
    {
        var c = new EvalCase("c3", "monster", "manual", "Tell me about the shadar-kai.", new[] { "t" }, null,
            new[] { new Fact(new[] { "second" }) }, new[] { "mpmm.monster.shadar-kai", "mtf.monster.shadar-kai" });
        var asked = new TurnDto("qwen", "Which book?", new() { "t" }, new() { new ToolCallDto("t", "{}", "r", null) }, 7,
            new() { new AskedBookDto("mtf", "Mordenkainen's Tome of Foes", "mtf.monster.shadar-kai"),
                    new AskedBookDto("mpmm", "Monsters of the Multiverse", "mpmm.monster.shadar-kai") });
        var client = new FakeClient(n => n == 1 ? asked : new TurnDto("qwen", "the second reply", new() { "t" }, new(), 5));

        await FullChainRunner.RunAsync(new[] { c }, 1, client, CancellationToken.None);

        client.Sent[1].Prompt.Should().Be("Monsters of the Multiverse");
    }

    private static async Task Book_question_without_matching_evidence_scores_the_first_reply()
    {
        var other = new TurnDto("qwen", "second", new() { "t" }, new() { new ToolCallDto("t", "{}", "r", null) }, 7,
            new() { new AskedBookDto("vgm", "Volo's Guide to Monsters", "vgm.monster.shadar-kai") });
        var client = new FakeClient(_ => other);

        var (_, results) = await FullChainRunner.RunAsync(new[] { EvidenceCase() }, 1, client, CancellationToken.None);

        client.Calls.Should().Be(1);
        results[0].Runs[0].LatencyMs.Should().Be(7);
    }

    private static async Task An_error_on_the_book_answer_turn_is_an_infra_error_run()
    {
        // Run 1 is the pre-flight (no ask); run 2 asks, and its answer turn fails.
        var client = new FakeClient(n => n == 2 ? Asked() : n == 3 ? throw new HttpRequestException("boom") : Good());

        var (_, results) = await FullChainRunner.RunAsync(new[] { EvidenceCase() }, 2, client, CancellationToken.None);

        results[0].Runs[1].Outcome.Should().Be(RunOutcome.InfraError);
    }

    private static EvalCase Case(string id = "c1") => new(
        id, "spell", "manual", "p", new[] { "t" }, null, new[] { new Fact(new[] { "ok" }) });

    private static TurnDto Good() => new("qwen", "ok", new() { "t" }, new() { new ToolCallDto("t", "{}", "r", null) }, 10);
    private static TurnDto Bad() => new("qwen", "nope", new() { "t" }, new() { new ToolCallDto("t", "{}", "r", null) }, 10);

    private static async Task OnCaseDone_is_called_once_per_case_in_order_with_index_and_total()
    {
        var client = new FakeClient(_ => Good());
        var seen = new List<(int Index, int Total, string Id)>();

        await FullChainRunner.RunAsync(new[] { Case("c1"), Case("c2") }, 1, client, CancellationToken.None,
            (i, n, r) =>
            {
                seen.Add((i, n, r.Case.Id));
                return Task.CompletedTask;
            });

        seen.Should().Equal([(0, 2, "c1"), (1, 2, "c2")]);
    }

    private static async Task Cancellation_after_a_case_keeps_earlier_callbacks_and_throws()
    {
        using var cts = new CancellationTokenSource();
        var client = new FakeClient(_ => Good());
        var seen = new List<string>();

        var act = () => FullChainRunner.RunAsync(new[] { Case("c1"), Case("c2") }, 1, client, cts.Token,
            (_, _, r) =>
            {
                seen.Add(r.Case.Id);
                cts.Cancel();
                return Task.CompletedTask;
            });

        await act.Should().ThrowAsync<OperationCanceledException>();
        seen.Should().Equal("c1");
    }

    private static async Task Report_RecordsRunDetail()
    {
        var c = new EvalCase("c1", "spell", "manual", "p", new[] { "get_entity" }, null, new[] { new Fact(new[] { "zzz" }) });
        var client = new FakeClient(_ => new TurnDto("qwen", new string('a', 1000), new() { "get_entity" },
            new() { new ToolCallDto("get_entity", "{}", "r", null) }, 10));

        var (model, results) = await FullChainRunner.RunAsync(new[] { c }, 1, client, CancellationToken.None);
        var report = EvalReport.Build(model, DateTime.UtcNow, 1, ["phb14"], "h", results);

        var d = report.Cases[0].RunDetails!;
        d[0].CalledTools.Should().Equal("get_entity");
        d[0].Tools.Should().ContainSingle().Which.Name.Should().Be("get_entity");
        d[0].Text.Length.Should().Be(600);
    }

    private static void A_tool_call_keeps_its_arguments_and_the_start_of_a_long_result()
    {
        var call = new ToolCallDto("search_entities", """{"query":"mystic arcanum"}""", new string('r', 9000), null, true);
        var t = RunDetail.From(new TurnDto("qwen", "ok", new(), new() { call }, 10)).Tools!.Single();

        t.Arguments.Should().Be("""{"query":"mystic arcanum"}""");
        t.Result!.Length.Should().Be(ToolTrace.MaxResultLength);
        t.ResultLength.Should().Be(9000);
        t.ByApp.Should().BeTrue();
    }

    private static void A_search_made_by_the_app_is_in_the_run_detail(bool byApp) =>
        RunDetail.From(new TurnDto("qwen", "ok", new(), new() { new ToolCallDto("ask_rules", "{}", "r", null, byApp) }, 10))
            .AppSearched.Should().Be(byApp);

    private static async Task InfraErrorRun_RecordsEmptyToolsAndErrorText()
    {
        var client = new FakeClient(n => n == 1 ? Good() : throw new HttpRequestException("refused"));
        var (model, results) = await FullChainRunner.RunAsync(new[] { Case() }, 2, client, CancellationToken.None);
        var d = EvalReport.Build(model, DateTime.UtcNow, 1, [], "h", results).Cases[0].RunDetails!;

        d[1].CalledTools.Should().BeEmpty();
        d[1].Text.Should().Contain("refused");
    }

    private static async Task FirstCallUnreachable_ThrowsInfra()
    {
        var client = new FakeClient(_ => throw new HttpRequestException("refused"));
        var act = () => FullChainRunner.RunAsync(new[] { Case() }, 3, client, CancellationToken.None);
        await act.Should().ThrowAsync<EvalInfraException>().WithMessage("*refused*");
    }

    private static async Task FirstCall401_ThrowsInfra()
    {
        var client = new FakeClient(_ => throw new HttpRequestException("HTTP 401", null, HttpStatusCode.Unauthorized));
        var act = () => FullChainRunner.RunAsync(new[] { Case() }, 3, client, CancellationToken.None);
        await act.Should().ThrowAsync<EvalInfraException>().WithMessage("*401*");
    }

    private static async Task MidRunTimeout_InfraErrorRun()
    {
        var client = new FakeClient(n => n == 3 ? throw new TaskCanceledException("timeout") : Good());
        var (model, results) = await FullChainRunner.RunAsync(new[] { Case() }, 3, client, CancellationToken.None);
        model.Should().Be("qwen");
        results.Should().ContainSingle();
        var runs = results[0].Runs;
        runs.Should().HaveCount(3);
        runs[2].Outcome.Should().Be(RunOutcome.InfraError);
        runs[0].Outcome.Should().Be(RunOutcome.Pass);
        client.Calls.Should().Be(3);
    }

    private static async Task CallerCancellation_Propagates()
    {
        using var cts = new CancellationTokenSource();
        var client = new FakeClient(n =>
        {
            if (n == 2) { cts.Cancel(); throw new OperationCanceledException(cts.Token); }
            return Good();
        });
        var act = () => FullChainRunner.RunAsync(new[] { Case() }, 3, client, cts.Token);
        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    private static async Task Majority_Passed()
    {
        var two = new FakeClient(n => n == 2 ? Bad() : Good());
        var (_, r2) = await FullChainRunner.RunAsync(new[] { Case() }, 3, two, CancellationToken.None);
        r2[0].Passed.Should().BeTrue();

        var one = new FakeClient(n => n == 1 ? Good() : Bad());
        var (_, r1) = await FullChainRunner.RunAsync(new[] { Case() }, 3, one, CancellationToken.None);
        r1[0].Passed.Should().BeFalse();
    }

}