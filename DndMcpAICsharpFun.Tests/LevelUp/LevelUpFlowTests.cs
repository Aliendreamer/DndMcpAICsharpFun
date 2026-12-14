using AwesomeAssertions;

using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;

using Xunit;

namespace DndMcpAICsharpFun.Tests.LevelUp;

public sealed class LevelUpFlowTests
{
    private static StepChoice Asi() =>
        new("asi", OpenChoiceKind.AbilityScoreOrFeat, "Ability Score Improvement", 1, [], false);

    private static StepPlan Plan(int level, int hp = 8, bool choice = false, bool feature = false) =>
        new(level, "Fighter", level, hp, feature ? [new FeatureGain("Second Wind", "PHB")] : [],
            choice ? [Asi()] : [], []);

    [Fact]
    public void NoPlan_IsFinished() => LevelUpFlow.Decide(null, 20).Should().Be(FlowAction.Finished);

    [Fact]
    public void PlanPastTheTarget_StopsAtTarget() => LevelUpFlow.Decide(Plan(8), 7).Should().Be(FlowAction.TargetReached);

    [Fact]
    public void LevelWithoutChoices_IsTakenAutomatically() => LevelUpFlow.Decide(Plan(7), 9).Should().Be(FlowAction.AutoTake);

    [Fact]
    public void LevelWithAChoice_NeedsInput_EvenAtTheTarget() => LevelUpFlow.Decide(Plan(8, choice: true), 8).Should().Be(FlowAction.NeedsInput);

    [Fact]
    public void ClassNotInTheBooks_IsNeverTaken() =>
        LevelUpFlow.Decide(Plan(3, hp: 0), 5).Should().Be(FlowAction.ClassMissing);

    [Fact]
    public void WalkToLevel10_StopsOnlyOnLevelsThatAsk()
    {
        // Fighter 5 to 10: level 6 asks (ASI), 7 does not, 8 asks, 9 and 10 do not.
        var asking = new HashSet<int> { 6, 8 };
        var stops = new List<int>();
        for (var level = 6; level <= 12; level++)
        {
            var action = LevelUpFlow.Decide(Plan(level, choice: asking.Contains(level)), 10);
            if (action == FlowAction.NeedsInput) stops.Add(level);
            if (action == FlowAction.TargetReached) break;
        }
        stops.Should().Equal(6, 8);
    }

    [Theory]
    [InlineData(5, 6, true)]
    [InlineData(5, 20, true)]
    [InlineData(5, 5, false)]
    [InlineData(5, 4, false)]
    [InlineData(5, 21, false)]
    public void TargetMustLieAfterTheCurrentLevelAndNotPast20(int current, int target, bool valid) =>
        LevelUpFlow.TargetValid(current, target).Should().Be(valid);

    [Fact]
    public void WarningsForLevel_KeepsOnlyThatLevel()
    {
        string[] all = ["Level 4: STR is capped at 20.", "Level 6: STR is capped at 20.", "Something else"];

        LevelUpFlow.WarningsForLevel(all, 6).Should().Equal("Level 6: STR is capped at 20.");
    }


    [Theory]
    [InlineData(3, 3, 4)]   // target reached: move on to the next level
    [InlineData(4, 3, 5)]   // target behind the hero: move on
    [InlineData(4, 6, 6)]   // a higher target the player set is kept
    [InlineData(19, 19, 20)]
    [InlineData(20, 20, 20)] // capped at the maximum level
    public void NextTarget_MovesAReachedTargetToTheNextLevel(int level, int target, int expected) =>
        LevelUpFlow.NextTarget(level, target).Should().Be(expected);
}
