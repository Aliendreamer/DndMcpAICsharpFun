using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Encounters;

namespace DndMcpAICsharpFun.Tests.Encounters;

/// <summary>The advisor's proposals land in the target band (counts set by code) and the request can name the band.</summary>
public sealed class TargetFitTests
{
    private static readonly int[] TenthLevel = [10, 10, 10, 10];
    private static readonly MonsterRef Spider = new("giant-spider", "Giant Spider", 1, 200, 0, 26, null, 14);
    private static readonly MonsterRef Bats = new("swarm-of-bats", "Swarm of Bats", 0.25, 50, 0, 22, null, 12);
    private static readonly MonsterRef Troll = new("troll", "Troll", 5, 1800, 0, 84, null, 15);

    private static EncounterMonster Line(MonsterRef m, int count) => new(m.Id, m.Name, count, m.Cr, m.Xp, 0, m.AverageHp, null, m.Ac);

    private static EncounterProposal Proposal(Difficulty target, params EncounterMonster[] lines) =>
        new("Option", "", ["+1 Giant Spider"], lines,
            LiveRating.Compute(TenthLevel, EncounterMonster.Flatten(lines), DndVersion.Edition2014, target), 0);

    [Fact]
    public void A_trivial_proposal_is_raised_into_the_target_band()
    {
        // The screenshot: 1 Giant Spider, 2 Swarms of Bats for four 10th-level heroes is Trivial; Medium starts at 4800.
        var p = Proposal(Difficulty.Medium, Line(Spider, 1), Line(Bats, 2));
        p.Rating.Band.Should().Be(Difficulty.Trivial);

        var fitted = TargetFit.Fit(p, TenthLevel, DndVersion.Edition2014, Difficulty.Medium);

        fitted.Rating.Band.Should().Be(Difficulty.Medium);
        fitted.Monsters.Sum(l => l.Count).Should().BeLessThanOrEqualTo(TargetFit.MaxMonsters);
        fitted.ChangeTexts.Should().EndWith("counts set by the app to reach Medium");
        fitted.Monsters.Select(l => l.Name).Should().BeEquivalentTo(["Giant Spider", "Swarm of Bats"], "the app changes counts, never the monsters");
    }

    [Fact]
    public void A_proposal_above_the_target_is_lowered()
    {
        var p = Proposal(Difficulty.Medium, Line(Troll, 6));
        p.Rating.Band.Should().Be(Difficulty.Deadly);

        var fitted = TargetFit.Fit(p, TenthLevel, DndVersion.Edition2014, Difficulty.Medium);

        fitted.Rating.Band.Should().Be(Difficulty.Medium);
        fitted.Monsters.Single().Count.Should().Be(2);
    }

    [Fact]
    public void A_proposal_already_in_the_band_is_left_alone()
    {
        var p = Proposal(Difficulty.Medium, Line(Troll, 2));
        p.Rating.Band.Should().Be(Difficulty.Medium);

        TargetFit.Fit(p, TenthLevel, DndVersion.Edition2014, Difficulty.Medium).Should().BeSameAs(p);
    }

    [Fact]
    public void Weak_monsters_stop_at_the_monster_cap_and_say_so()
    {
        var p = Proposal(Difficulty.Deadly, Line(Bats, 1));

        var fitted = TargetFit.Fit(p, TenthLevel, DndVersion.Edition2014, Difficulty.Deadly);

        fitted.Monsters.Sum(l => l.Count).Should().Be(TargetFit.MaxMonsters);
        fitted.Rating.Band.Should().NotBe(Difficulty.Deadly);
        fitted.ChangeTexts[^1].Should().StartWith("counts set by the app; still");
    }

    [Theory]
    [InlineData("deadly undead ambush", DndVersion.Edition2014, Difficulty.Deadly)]
    [InlineData("make it HARD please", DndVersion.Edition2014, Difficulty.Hard)]
    [InlineData("an easy warm-up, no wait, medium", DndVersion.Edition2014, Difficulty.Medium)]
    [InlineData("deadly sky ambush", DndVersion.Edition2024, Difficulty.Hard)]
    [InlineData("a moderate fight", DndVersion.Edition2024, Difficulty.Medium)]
    public void The_request_names_the_band(string request, DndVersion ed, Difficulty expected) =>
        TargetFit.FromRequest(request, ed).Should().Be(expected);

    [Theory]
    [InlineData("draconian sky settings encounter")]
    [InlineData("hardened soldiers")]
    [InlineData("")]
    public void A_request_without_a_band_keeps_the_select(string request) =>
        TargetFit.FromRequest(request, DndVersion.Edition2014).Should().BeNull();

    [Fact]
    public void The_advisor_is_told_the_target_in_numbers()
    {
        var ctx = new AdvisorContext(TenthLevel, DndVersion.Edition2014, null, null, Difficulty.Medium, [],
            LiveRating.Compute(TenthLevel, [], DndVersion.Edition2014, Difficulty.Medium));

        EncounterAdvisor.Aim(ctx).Should().Be(
            "Aim for adjusted XP 4800 to 7599 (Medium). Sizes that fit: 1 × CR 8 · 2 × CR 4 · 4 × CR 2. Pick monsters strong enough for that; the app sets the final counts.");
    }

    [Fact]
    public void Candidates_leave_out_monsters_too_weak_for_the_target()
    {
        var weak = Enumerable.Range(0, 20).Select(i => new MonsterRef($"w{i}", $"Weak {i}", 0, 10)).ToList();
        var fit = Enumerable.Range(0, 12).Select(i => new MonsterRef($"f{i}", $"Fit {i}", 4, 1100)).ToList();
        var ctx = new AdvisorContext(TenthLevel, DndVersion.Edition2014, null, null, Difficulty.Medium, [],
            LiveRating.Compute(TenthLevel, [], DndVersion.Edition2014, Difficulty.Medium));

        var text = EncounterAdvisor.Candidates([.. weak, .. fit], ctx);

        text.Should().Contain("Fit 0").And.NotContain("Weak 0");
    }
}
