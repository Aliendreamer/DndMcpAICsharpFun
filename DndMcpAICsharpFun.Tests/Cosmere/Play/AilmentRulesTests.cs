using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Play;
using DndMcpAICsharpFun.Tests.Cosmere.Heroes;

namespace DndMcpAICsharpFun.Tests.Cosmere.Play;

/// <summary>Conditions and injuries together: Weary is the made-up counted condition, Dizzy one without a number.</summary>
public sealed class AilmentRulesTests
{
    private static readonly PlayRules Rules = MadeUpRulebook.Play;

    private static HeroInjury Injury(string row, int? day, int? days, string? condition = null, int amount = 0) =>
        new(Guid.NewGuid(), row, day, days, "Something", condition, amount);

    [Fact]
    public void An_injury_heals_with_the_day_and_comes_back_when_the_day_is_set_back()
    {
        var play = HeroPlay.None with
        {
            Conditions = [new(MadeUpRulebook.Weary, 1)],
            Injuries = [Injury("deep", 10, 3, MadeUpRulebook.Weary, 2), Injury("lasting", 10, null), Injury("scratch", 10, null, MadeUpRulebook.Dizzy)],
        };

        (int? Day, int Injuries, int Exhausted)[] rows = [(10, 3, 3), (12, 3, 3), (13, 2, 1), (12, 3, 3), (null, 3, 3)];

        using var scope = new AssertionScope();
        foreach (var (day, injuries, exhausted) in rows)
            (AilmentRules.Injuries(play, day).Count, AilmentRules.Exhausted(play, Rules, day)).Should().Be((injuries, exhausted), "day {0}", day);
        // In no campaign when it happened: nobody knows when it heals.
        AilmentRules.Injuries(HeroPlay.None with { Injuries = [Injury("deep", null, 3)] }, 500).Should().ContainSingle();
        AilmentRules.Conditions(play, Rules, 10).Should().BeEquivalentTo(new ActiveCondition[]
        {
            new(MadeUpRulebook.Weary, 3, null, false), new(MadeUpRulebook.Dizzy, 0, null, true),
        });
    }

    [Fact]
    public void The_counted_condition_adds_up_and_the_others_are_there_or_not()
    {
        var play = AilmentRules.Give(HeroPlay.None, Rules, MadeUpRulebook.Weary, 2, null);
        play = AilmentRules.Give(play, Rules, MadeUpRulebook.Weary, 1, null);
        play = AilmentRules.Give(play, Rules, MadeUpRulebook.Dizzy, 5, " a lot ");
        play = AilmentRules.Give(play, Rules, MadeUpRulebook.Dizzy, 0, "less");

        using var scope = new AssertionScope();
        play.Conditions.Should().BeEquivalentTo(new HeroCondition[] { new(MadeUpRulebook.Weary, 3), new(MadeUpRulebook.Dizzy, 0, "less") });
        play = AilmentRules.Take(play, Rules, MadeUpRulebook.Weary, 2);
        AilmentRules.Exhausted(play, Rules, 1).Should().Be(1);
        play = AilmentRules.Take(AilmentRules.Take(play, Rules, MadeUpRulebook.Weary, 1), Rules, MadeUpRulebook.Dizzy, 0);
        play.Conditions.Should().BeEmpty();
        AilmentRules.Exhausted(AilmentRules.Give(play, Rules, MadeUpRulebook.Weary, 500, null), Rules, 1).Should().Be(AilmentRules.MostAmount);
    }
}