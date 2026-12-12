using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Tests.LevelUp;

public sealed class AbilityScoreRulesTests
{
    [Fact]
    public void PointBuy_27Points_Ok()
    {
        var scores = new AbilityScores(15, 15, 15, 8, 8, 8); // 27
        AbilityScoreRules.PointBuyCost(scores).Should().Be(27);
        AbilityScoreRules.Validate("pointbuy", scores).Should().BeNull();
    }

    [Fact]
    public void PointBuy_Over_ReportsPoints()
    {
        var scores = new AbilityScores(15, 15, 15, 15, 8, 8); // 36
        AbilityScoreRules.Validate("pointbuy", scores).Should().Contain("9 points over");
    }

    [Fact]
    public void PointBuy_ScoreAbove15_Refused()
        => AbilityScoreRules.Validate("pointbuy", new AbilityScores(16, 8, 8, 8, 8, 8)).Should().NotBeNull();

    [Fact]
    public void Array_MustBeAPermutation()
    {
        AbilityScoreRules.Validate("array", new AbilityScores(8, 10, 12, 13, 14, 15)).Should().BeNull();
        AbilityScoreRules.Validate("array", new AbilityScores(15, 15, 13, 12, 10, 8)).Should().NotBeNull();
    }

    [Fact]
    public void Manual_RangeChecked()
    {
        AbilityScoreRules.Validate("manual", new AbilityScores(18, 1, 20, 10, 10, 10)).Should().BeNull();
        AbilityScoreRules.Validate("manual", new AbilityScores(21, 10, 10, 10, 10, 10)).Should().NotBeNull();
    }
}
