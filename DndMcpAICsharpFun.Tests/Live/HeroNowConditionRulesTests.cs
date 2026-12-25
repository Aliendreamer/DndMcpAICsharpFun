using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;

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
}