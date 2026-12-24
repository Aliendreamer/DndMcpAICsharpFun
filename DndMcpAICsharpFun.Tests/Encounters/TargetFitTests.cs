using AwesomeAssertions;
using AwesomeAssertions.Execution;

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

    [Fact]
    public void Few_strong_stops_at_two_monsters()
    {
        var p = Proposal(Difficulty.Deadly, Line(Troll, 1));

        var fitted = TargetFit.Fit(p, TenthLevel, DndVersion.Edition2014, Difficulty.Deadly, GroupSize.Few);

        fitted.Monsters.Sum(l => l.Count).Should().Be(TargetFit.FewMax);
    }

    [Fact]
    public void Many_weaker_adds_the_weakest_monster_first()
    {
        var p = Proposal(Difficulty.Medium, Line(Troll, 1), Line(Spider, 1));

        var fitted = TargetFit.Fit(p, TenthLevel, DndVersion.Edition2014, Difficulty.Medium, GroupSize.Many);

        fitted.Rating.Band.Should().Be(Difficulty.Medium);
        fitted.Monsters.Single(l => l.Name == "Giant Spider").Count.Should().BeGreaterThan(1);
        fitted.Monsters.Single(l => l.Name == "Troll").Count.Should().Be(1);
    }

    [Fact]
    public void Few_strong_candidates_are_the_big_ones_and_many_weaker_the_small_ones()
    {
        var small = Enumerable.Range(0, 12).Select(i => new MonsterRef($"s{i}", $"Small {i}", 1, 200)).ToList();
        var big = Enumerable.Range(0, 12).Select(i => new MonsterRef($"b{i}", $"Big {i}", 7, 2900)).ToList();
        static AdvisorContext Ctx(GroupSize size) => new(TenthLevel, DndVersion.Edition2014, null, null, Difficulty.Medium, [],
            LiveRating.Compute(TenthLevel, [], DndVersion.Edition2014, Difficulty.Medium), Size: size);

        EncounterAdvisor.Candidates([.. small, .. big], Ctx(GroupSize.Few)).Should().Contain("Big 0").And.NotContain("Small 0");
        EncounterAdvisor.Candidates([.. small, .. big], Ctx(GroupSize.Many)).Should().Contain("Small 0").And.NotContain("Big 0");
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

    [Fact]
    public void A_2024_fit_stays_within_the_target_budget()
    {
        // 4×L3: Moderate 900, High 1,600.
        int[] party = [3, 3, 3, 3];
        (int Xp, int Count, int Fitted)[] rows =
        [
            (450, 4, 3),  // 1,800 is over High: one less
            (450, 2, 3),  // 900 is Medium: raised to 1,350
            (900, 1, 1),  // a second would be 1,800: left as it is
        ];

        using var _ = new AssertionScope();
        foreach (var (xp, count, fitted) in rows)
        {
            var line = new EncounterMonster("beast", "Beast", count, 2, xp);
            var p = new EncounterProposal("Option", "", [], [line],
                LiveRating.Compute(party, EncounterMonster.Flatten([line]), DndVersion.Edition2024, Difficulty.Hard), 0);

            var result = TargetFit.Fit(p, party, DndVersion.Edition2024, Difficulty.Hard);

            result.Monsters.Single().Count.Should().Be(fitted, $"{count} × {xp} XP");
            result.Rating.XpOverTarget.Should().Be(0, $"{count} × {xp} XP");
        }
    }

    [Fact]
    public void The_advisor_is_told_the_2024_range_up_to_the_budget()
    {
        int[] party = [3, 3, 3, 3];
        var ctx = new AdvisorContext(party, DndVersion.Edition2024, null, null, Difficulty.Hard, [],
            LiveRating.Compute(party, [], DndVersion.Edition2024, Difficulty.Hard));

        EncounterAdvisor.Aim(ctx).Should().Contain("901 to 1600");
    }
}
