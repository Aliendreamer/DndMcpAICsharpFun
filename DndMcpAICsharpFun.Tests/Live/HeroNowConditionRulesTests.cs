using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.Tests.Live;

/// <summary>The muted lines under a hero's conditions: what attackers get and whether the hero can move.</summary>
public sealed class HeroNowConditionRulesTests
{
    [Fact]
    public void The_lines_say_what_attackers_get_and_name_what_stops_the_hero()
    {
        static IReadOnlyList<string> Lines(DndVersion edition, int hp, params Condition[] marked) =>
            HeroNowPanelRules.ConditionLines(edition, marked, hp, 20);

        using var scope = new AssertionScope();
        Lines(DndVersion.Edition2014, 20).Should().BeEmpty();
        Lines(DndVersion.Edition2014, 20, Condition.Poisoned).Should().BeEmpty();
        Lines(DndVersion.Edition2014, 20, Condition.Grappled).Should().Equal("Speed 0: Grappled");
        Lines(DndVersion.Edition2014, 20, Condition.Restrained).Should()
            .Equal("Restrained: attacks against it have advantage.", "Speed 0: Restrained");
        Lines(DndVersion.Edition2024, 20, Condition.Stunned).Should().NotContain(l => l.StartsWith("Speed"));
        Lines(DndVersion.Edition2014, 0).Should().Contain("Speed 0: Unconscious", "0 hit points is Unconscious");
    }

    [Fact]
    public void Speed_takes_exhaustion_and_conditions_and_says_why()
    {
        static (int, string?) Speed(int exhaustion, bool atZero, params Condition[] marked) =>
            HeroNowPanelRules.Speed(DndVersion.Edition2014, 30, exhaustion, marked, atZero);

        using var scope = new AssertionScope();
        Speed(0, false).Should().Be((30, null));
        Speed(2, false).Should().Be((15, "Exhaustion 2"));
        Speed(2, false, Condition.Grappled).Should().Be((0, "Grappled"), "the condition wins");
        Speed(0, true).Should().Be((0, "Unconscious"));
        Speed(0, false, Condition.Poisoned).Should().Be((30, null));
    }

    [Fact]
    public void A_card_shows_the_fights_conditions_else_the_heros_own_and_none_for_the_dead()
    {
        var hero = new Hero(1, 2, "Mira", DateTime.UnixEpoch)
        {
            State = new HeroState { Conditions = [Condition.Prone] },
        };
        var fight = new Dictionary<long, FightHp> { [1] = new(5, 10) { Conditions = [Condition.Poisoned] } };

        using var scope = new AssertionScope();
        HeroCardHp.Conditions(hero, new Dictionary<long, FightHp>()).Should().Equal(Condition.Prone);
        HeroCardHp.Conditions(hero, fight).Should().Equal(Condition.Poisoned);
        HeroCardHp.Conditions(hero with { Standing = HeroStanding.Dead }, fight).Should().BeEmpty();
    }
}