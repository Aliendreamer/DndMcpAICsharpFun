using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval.Runner;
using DndMcpAICsharpFun.Tools.ModelEval.Full;
using DndMcpAICsharpFun.Tools.ModelEval.Trend;

using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Reporting;

namespace DndMcpAICsharpFun.Tests.ModelEval;

public class TrendMapperTests
{
    private static readonly DateTime Ts = new(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc);
    private static readonly IReadOnlyDictionary<string, string> NoPrompts = new Dictionary<string, string>();

    private static CaseReport Case(string outcome, RunDetail? detail = null) =>
        new("c1", "cat", "tag", outcome == "pass" ? 1 : 0, 1, outcome == "pass", [outcome],
            detail is null ? null : [detail]);

    private static ScenarioRunResult One(CaseReport c, IReadOnlyDictionary<string, string>? prompts = null) =>
        TrendMapper.Map(EvalReportTests.Report("m", Ts, c), "exec", prompts ?? NoPrompts).Single();

    private static bool Bool(ScenarioRunResult r, string name) => ((BooleanMetric)r.EvaluationResult.Metrics[name]).Value!.Value;

    private static string Str(ScenarioRunResult r, string name) => ((StringMetric)r.EvaluationResult.Metrics[name]).Value!;

    [Fact]
    public void Map_Pass_AllLayersTrue()
    {
        var r = One(Case("pass"));
        Bool(r, TrendMapper.Passed).Should().BeTrue();
        Bool(r, TrendMapper.ToolsChosen).Should().BeTrue();
        Bool(r, TrendMapper.Evidence).Should().BeTrue();
        Bool(r, TrendMapper.AnswerFacts).Should().BeTrue();
        Str(r, TrendMapper.Outcome).Should().Be("pass");
    }

    [Fact]
    public void Map_WrongAnswer_ToolsAndEvidenceTrueAnswerFalse()
    {
        var r = One(Case("wrong-answer"));
        Bool(r, TrendMapper.ToolsChosen).Should().BeTrue();
        Bool(r, TrendMapper.Evidence).Should().BeTrue();
        Bool(r, TrendMapper.AnswerFacts).Should().BeFalse();
    }

    [Theory]
    [InlineData("wrong-tool-data")]
    [InlineData("wrong-tool-data:not-found")]
    public void Map_WrongToolData_EvidenceAndAnswerFalse(string label)
    {
        var r = One(Case(label));
        Bool(r, TrendMapper.ToolsChosen).Should().BeTrue();
        Bool(r, TrendMapper.Evidence).Should().BeFalse();
        Bool(r, TrendMapper.AnswerFacts).Should().BeFalse();
    }

    [Theory]
    [InlineData("wrong-tool:not-chosen")]
    [InlineData("bind-error")]
    public void Map_WrongToolOrBindError_AllLayersFalse(string label)
    {
        var r = One(Case(label));
        Bool(r, TrendMapper.ToolsChosen).Should().BeFalse();
        Bool(r, TrendMapper.Evidence).Should().BeFalse();
        Bool(r, TrendMapper.AnswerFacts).Should().BeFalse();
    }

    [Fact]
    public void Map_OtherWrongToolReason_AllLayersFalse()
    {
        var r = One(Case("wrong-tool:not-offered"));
        Bool(r, TrendMapper.ToolsChosen).Should().BeFalse();
        Bool(r, TrendMapper.Evidence).Should().BeFalse();
        Bool(r, TrendMapper.AnswerFacts).Should().BeFalse();
    }

    [Fact]
    public void Map_UnknownLabel_OmitsLayerMetrics()
    {
        var r = One(Case("weird-new-label"));
        r.EvaluationResult.Metrics.Keys.Should().BeEquivalentTo(TrendMapper.Passed, TrendMapper.Outcome);
        Bool(r, TrendMapper.Passed).Should().BeFalse();
    }

    [Fact]
    public void Map_OutcomesShorterThanRuns_MissingIterationIsInfra()
    {
        var c = new CaseReport("c1", "cat", "tag", 1, 2, false, ["pass"]);
        var second = TrendMapper.Map(EvalReportTests.Report("m", Ts, c), "e", NoPrompts)[1];

        second.IterationName.Should().Be("2");
        second.EvaluationResult.Metrics.Keys.Should().BeEquivalentTo(TrendMapper.Passed, TrendMapper.Outcome);
        Bool(second, TrendMapper.Passed).Should().BeFalse();
        Str(second, TrendMapper.Outcome).Should().Be("infra-error");
    }

    [Fact]
    public void Map_InfraError_OmitsLayerMetrics()
    {
        var r = One(Case("infra-error"));
        r.EvaluationResult.Metrics.Keys.Should().BeEquivalentTo(TrendMapper.Passed, TrendMapper.Outcome);
        Bool(r, TrendMapper.Passed).Should().BeFalse();

        var withDetail = One(Case("infra-error", new RunDetail(["search_entities"], "boom")));
        withDetail.EvaluationResult.Metrics.Keys.Should()
            .BeEquivalentTo(TrendMapper.Passed, TrendMapper.Outcome, TrendMapper.ToolsCalled);
    }

    [Fact]
    public void Map_PassedFalse_InterpretationFailed()
    {
        One(Case("wrong-answer")).EvaluationResult.Metrics[TrendMapper.Passed].Interpretation!.Failed.Should().BeTrue();
        One(Case("pass")).EvaluationResult.Metrics[TrendMapper.Passed].Interpretation!.Failed.Should().BeFalse();
    }

    [Fact]
    public void Map_NamesAndTime()
    {
        var c = new CaseReport("case-9", "cat", "tag", 1, 2, false, ["pass", "wrong-answer"]);
        var results = TrendMapper.Map(EvalReportTests.Report("m", Ts, c), "20261101-100000-m-full", NoPrompts);

        results.Should().HaveCount(2);
        results.Select(r => r.IterationName).Should().Equal("1", "2");
        results.Should().OnlyContain(r =>
            r.ScenarioName == "case-9" && r.ExecutionName == "20261101-100000-m-full" && r.CreationTime == Ts);
    }

    [Fact]
    public void Map_NoRunDetails_MapsOutcomeOnly()
    {
        var r = One(Case("pass"));
        r.ModelResponse.Text.Should().BeEmpty();
        r.EvaluationResult.Metrics.Should().NotContainKey(TrendMapper.ToolsCalled);
    }

    [Fact]
    public void Map_FewerDetailsThanOutcomes_SecondIterationHasNoText()
    {
        var c = new CaseReport("c1", "cat", "tag", 1, 2, false, ["pass", "pass"], [new RunDetail(["a"], "answer one")]);
        var results = TrendMapper.Map(EvalReportTests.Report("m", Ts, c), "e", NoPrompts);

        results[0].ModelResponse.Text.Should().Be("answer one");
        results[1].ModelResponse.Text.Should().BeEmpty();
        results[1].EvaluationResult.Metrics.Should().NotContainKey(TrendMapper.ToolsCalled);
    }

    [Fact]
    public void Map_UnknownCaseId_NoPromptStillRecorded()
    {
        var r = One(Case("pass"), new Dictionary<string, string> { ["other"] = "hi" });
        r.Messages.Should().BeEmpty();
    }

    [Fact]
    public void Map_KnownCaseId_UserMessageIsPrompt()
    {
        var r = One(Case("pass"), new Dictionary<string, string> { ["c1"] = "What is a fireball?" });
        r.Messages.Should().ContainSingle().Which.Text.Should().Be("What is a fireball?");
    }

    [Fact]
    public void Map_WithDetail_ResponseIsAnswerTextAndToolsCalledJoined()
    {
        var r = One(Case("pass", new RunDetail(["search_entities", "get_entity"], "Fireball deals 8d6.")));
        r.ModelResponse.Text.Should().Be("Fireball deals 8d6.");
        Str(r, TrendMapper.ToolsCalled).Should().Be("search_entities, get_entity");
    }
}