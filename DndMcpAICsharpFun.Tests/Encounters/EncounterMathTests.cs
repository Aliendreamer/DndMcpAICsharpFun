using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;              // DndVersion
using DndMcpAICsharpFun.Features.Encounters;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Encounters;

public sealed class EncounterMathTests
{
    [Fact]
    public void CrToXp_matches_standard_table()
    {
        (double Cr, int Xp)[] rows = [(0, 10), (0.25, 50), (1, 200), (5, 1800), (10, 5900), (20, 25000), (30, 155000)];

        using var _ = new AssertionScope();
        foreach (var (cr, xp) in rows)
            EncounterMath.CrToXp(cr).Should().Be(xp, $"CR {cr}");
    }

    [Fact]
    public void Party_thresholds_2014_sum_over_party()
    {
        // 4× level-5 PCs: per-char Easy/Med/Hard/Deadly = 250/500/750/1100  (DMG p.82)
        var b = EncounterMath.PartyBudget(new[] { 5, 5, 5, 5 }, DndVersion.Edition2014);
        b.Should().Equal(1000, 2000, 3000, 4400);
    }

    [Fact]
    public void Party_budget_2024_sum_over_party()
    {
        // 4× level-5 PCs: per-char Low/Mod/High = 500/750/1100 (2024 DMG)
        var b = EncounterMath.PartyBudget(new[] { 5, 5, 5, 5 }, DndVersion.Edition2024);
        b.Should().Equal(2000, 3000, 4400);
    }

    [Fact]
    public void Multiplier_2014_by_count()
    {
        (int Count, int Party, double Multiplier)[] rows = [(1, 4, 1.0), (2, 4, 1.5), (4, 4, 2.0), (8, 4, 2.5), (12, 4, 3.0), (15, 4, 4.0)];

        using var _ = new AssertionScope();
        foreach (var (count, party, mult) in rows)
            EncounterMath.Multiplier(count, party, DndVersion.Edition2014).Should().Be(mult, $"{count} monsters");
    }

    [Fact]
    public void Multiplier_shifts_up_for_small_party_and_down_for_large()
    {
        EncounterMath.Multiplier(2, 2, DndVersion.Edition2014).Should().Be(2.0);  // <3 PCs: 1.5 -> next step 2.0
        EncounterMath.Multiplier(2, 6, DndVersion.Edition2014).Should().Be(1.0);  // >=6 PCs: 1.5 -> prev step 1.0
    }

    [Fact]
    public void Multiplier_2014_has_the_ends_beyond_the_by_count_table()
    {
        // a large party against one monster, and a small party against fifteen or more
        foreach (var (count, party, mult) in new[] { (1, 6, 0.5), (15, 2, 5.0) })
            EncounterMath.Multiplier(count, party, DndVersion.Edition2014).Should().Be(mult, $"{count} monsters, party of {party}");
    }

    [Fact]
    public void Classify_2014_uses_multiplier()
    {
        // party 4×L5 (thresholds Easy1000/Med2000/Hard3000/Deadly4400).
        // Three CR-3 monsters = 2100 XP, count 3 -> ×2 = 4200 adjusted -> ≥Hard(3000), <Deadly(4400) -> Hard.
        EncounterMath.Classify(2100, new[] { 5, 5, 5, 5 }, monsterCount: 3, DndVersion.Edition2014)
            .Should().Be(Difficulty.Hard);
    }

    [Fact]
    public void A_2024_budget_is_a_maximum_at_just_under_and_just_over_each_limit()
    {
        // party 4×L3: Low 600, Moderate 900, High 1,600 (2024 DMG). Several monsters: 2024 has no multiplier.
        int[] party = [3, 3, 3, 3];
        (int Xp, int Monsters, Difficulty Band, int Over)[] rows =
        [
            (0, 0, Difficulty.Trivial, 0), (10, 1, Difficulty.Easy, 0),
            (599, 3, Difficulty.Easy, 0), (600, 3, Difficulty.Easy, 0), (601, 3, Difficulty.Medium, 0),
            (899, 3, Difficulty.Medium, 0), (900, 3, Difficulty.Medium, 0), (901, 3, Difficulty.Hard, 0),
            (1599, 3, Difficulty.Hard, 0), (1600, 3, Difficulty.Hard, 0), (1601, 3, Difficulty.Hard, 1),
            (1700, 3, Difficulty.Hard, 100),
        ];

        using var _ = new AssertionScope();
        foreach (var (xp, monsters, band, over) in rows)
        {
            EncounterMath.Classify(xp, party, monsters, DndVersion.Edition2024).Should().Be(band, $"{xp} XP");
            EncounterMath.XpOverBudget(xp, party, DndVersion.Edition2024).Should().Be(over, $"{xp} XP");
        }

        // 2014 bands have no upper end, so nothing is ever "over" there.
        EncounterMath.XpOverBudget(100_000, party, DndVersion.Edition2014).Should().Be(0);
    }
}