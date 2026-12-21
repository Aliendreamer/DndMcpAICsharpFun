using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Encounters;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Encounters;

public sealed class PartyBudgetGuideTests
{
    [Fact]
    public void Four_level_one_heroes_2014_show_each_band_and_the_cr_that_fits()
    {
        var bands = PartyBudgetGuide.For([1, 1, 1, 1], DndVersion.Edition2014);

        bands.Select(b => (b.Band, b.Xp)).Should().Equal(
            (Difficulty.Easy, 100), (Difficulty.Medium, 200), (Difficulty.Hard, 300), (Difficulty.Deadly, 400));
        // Medium 200: one CR 1 (200), two CR 1/4 (50 × 2 × 1.5 = 150; CR 1/2 would be 300), four CR 1/8 (25 × 4 × 2 = 200).
        bands[1].Examples.Select(e => e.Text).Should().Equal("1 × CR 1", "2 × CR 1/4", "4 × CR 1/8");
    }

    [Fact]
    public void A_band_too_small_for_four_monsters_leaves_that_example_out()
    {
        // Easy 100 for four monsters is 12.5 XP each: CR 0 (10 XP) still fits.
        PartyBudgetGuide.For([1, 1, 1, 1], DndVersion.Edition2014)[0].Examples.Select(e => e.Text)
            .Should().Equal("1 × CR 1/2", "2 × CR 1/8", "4 × CR 0");
        // One level-1 hero: Easy 25; two monsters × 2 (small party shift) → 6 XP each, below CR 0's 10.
        PartyBudgetGuide.For([1], DndVersion.Edition2014)[0].Examples.Select(e => e.Count).Should().NotContain(4);
    }

    [Fact]
    public void Rules_2024_have_three_bands_and_no_multiplier()
    {
        var bands = PartyBudgetGuide.For([5, 5, 5, 5], DndVersion.Edition2024);
        bands.Should().HaveCount(3);
        var low = bands[0];
        low.Examples[0].Cr.Should().Be(EncounterMath.HighestCrAtOrBelowXp(low.Xp));
        EncounterMath.CrToXp(low.Examples[1].Cr).Should().BeLessThanOrEqualTo(low.Xp / 2);
    }

    [Fact]
    public void No_party_no_budget() => PartyBudgetGuide.For([], DndVersion.Edition2014).Should().BeEmpty();
}
