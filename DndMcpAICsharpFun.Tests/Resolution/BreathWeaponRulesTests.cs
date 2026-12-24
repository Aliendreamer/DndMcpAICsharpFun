using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Resolution;

public sealed class BreathWeaponRulesTests
{
    [Fact]
    public void DiceForLevel_maps_tier()
    {
        (int Level, string Dice)[] rows =
            [(1, "1d10"), (5, "1d10"), (6, "2d6"), (10, "2d6"), (11, "3d6"), (15, "3d6"), (16, "4d6"), (20, "4d6")];

        using var _ = new AssertionScope();
        foreach (var (level, dice) in rows)
            BreathWeaponRules.DiceForLevel(level).Should().Be(dice, $"level {level}");
    }

    [Fact]
    public void ProficiencyBonus_by_level()
    {
        (int Level, int Bonus)[] rows = [(1, 2), (4, 2), (5, 3), (9, 4), (13, 5), (17, 6), (20, 6)];

        using var _ = new AssertionScope();
        foreach (var (level, prof) in rows)
            BreathWeaponRules.ProficiencyBonus(level).Should().Be(prof, $"level {level}");
    }

    [Theory]
    [InlineData(11, 3, 15)]  // 8 + 4 + 3
    [InlineData(3, 2, 12)]   // 8 + 2 + 2
    [InlineData(17, 5, 19)]  // 8 + 6 + 5
    public void SaveDc_is_8_plus_prof_plus_conmod(int level, int conMod, int dc) =>
        BreathWeaponRules.SaveDc(level, conMod).Should().Be(dc);
}