using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Crafting;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Crafting;

public sealed class CraftingMathTests
{
    [Fact]
    public void CraftNonmagical_PlateArmor_1500gp()
    {
        var r = CraftingMath.CraftNonmagical(1500);
        r.MaterialsGp.Should().Be(750);
        r.TotalWorkweeks.Should().Be(30.0);
        r.PerCrafterWorkweeks.Should().Be(30.0);
        r.Days.Should().Be(150);
    }

    [Fact]
    public void CraftNonmagical_MultipleCrafters_DivideTime()
    {
        var r = CraftingMath.CraftNonmagical(1500, crafters: 3);
        r.MaterialsGp.Should().Be(750);
        r.TotalWorkweeks.Should().Be(30.0);
        r.PerCrafterWorkweeks.Should().Be(10.0);
        r.Days.Should().Be(50);
    }

    [Fact]
    public void CraftNonmagical_FractionalWorkweeks_Preserved()
    {
        var r = CraftingMath.CraftNonmagical(175);
        r.TotalWorkweeks.Should().Be(3.5);
        r.Days.Should().Be(18); // ceil(17.5)
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void CraftNonmagical_NonPositiveValue_Throws(int value)
    {
        var act = () => CraftingMath.CraftNonmagical(value);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void CraftNonmagical_ZeroCrafters_ClampedToOne()
    {
        var r = CraftingMath.CraftNonmagical(1500, crafters: 0);
        r.PerCrafterWorkweeks.Should().Be(30.0);
        r.Days.Should().Be(150);
    }

    [Fact]
    public void CraftMagicItem_RarityTable()
    {
        (Rarity Rarity, int Workweeks, int Gold)[] rows =
        [
            (Rarity.Common, 1, 50), (Rarity.Uncommon, 2, 200), (Rarity.Rare, 10, 2000),
            (Rarity.VeryRare, 25, 20000), (Rarity.Legendary, 50, 100000),
        ];

        using var _ = new AssertionScope();
        foreach (var (rarity, workweeks, gold) in rows)
        {
            var r = CraftingMath.CraftMagicItem(rarity);
            r.Rarity.Should().Be(rarity);
            r.Workweeks.Should().Be(workweeks, $"{rarity} workweeks");
            r.GoldCostGp.Should().Be(gold, $"{rarity} gold");
        }
    }

    // 2024 values: 5etools XPHB "Crafting Equipment" (PHB 2024 p.232) and XDMG "Crafting Magic Items"
    // (DMG 2024 p.221, Magic Item Crafting Time and Cost table); canonical phb24.rule.raw-materials / phb24.rule.time.

    [Fact]
    public void CraftNonmagical2024_SoloCrafter()
    {
        (int Cost, int Materials, int Days)[] rows =
        [
            (50, 25, 5),       // Heavy Crossbow example: 5 days
            (55, 27, 6),       // 5.5 days rounds up; materials round down
            (1500, 750, 150),  // Plate Armor example: 750 GP materials
            (1, 0, 1),
            (int.MaxValue, 1073741823, 214748365),
        ];

        using var _ = new AssertionScope();
        foreach (var (cost, materials, days) in rows)
        {
            var r = CraftingMath.CraftNonmagical2024(cost);
            r.MaterialsGp.Should().Be(materials, $"cost {cost}");
            r.Days.Should().Be(days, $"cost {cost}");
            r.Crafters.Should().Be(1);
        }
    }

    [Fact]
    public void CraftNonmagical2024_TwoCrafters_HalveDaysRoundingUp()
    {
        CraftingMath.CraftNonmagical2024(50, 2).Days.Should().Be(3);   // ceil(5/2)
        CraftingMath.CraftNonmagical2024(1500, 2).Days.Should().Be(75);
    }

    [Fact]
    public void CraftNonmagical2024_HelperLimit_OneAssistantNormally()
    {
        var r = CraftingMath.CraftNonmagical2024(1500, 5);
        r.Crafters.Should().Be(2);
        r.Days.Should().Be(75);
    }

    [Fact]
    public void CraftNonmagical2024_ZeroCrafters_ClampedToOne()
    {
        var r = CraftingMath.CraftNonmagical2024(50, 0);
        r.Crafters.Should().Be(1);
        r.Days.Should().Be(5);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void CraftNonmagical2024_NonPositiveCost_Throws(int cost)
    {
        var act = () => CraftingMath.CraftNonmagical2024(cost);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void CraftMagicItem2024_RarityTable()
    {
        (Rarity Rarity, int Days, int Gold)[] rows =
        [
            (Rarity.Common, 5, 50), (Rarity.Uncommon, 10, 200), (Rarity.Rare, 50, 2000),
            (Rarity.VeryRare, 125, 20000), (Rarity.Legendary, 250, 100000),
        ];

        using var _ = new AssertionScope();
        foreach (var (rarity, days, gold) in rows)
        {
            var r = CraftingMath.CraftMagicItem2024(rarity);
            r.Rarity.Should().Be(rarity);
            r.Days.Should().Be(days, $"{rarity} days");
            r.GoldCostGp.Should().Be(gold, $"{rarity} gold");
        }
    }
}