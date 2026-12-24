using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Resolution;

public sealed class BreathWeaponRulesTests
{
    [Fact]
    public void Dice_proficiency_and_save_dc_by_level()
    {
        (int Level, string Dice)[] dice =
            [(1, "1d10"), (5, "1d10"), (6, "2d6"), (10, "2d6"), (11, "3d6"), (15, "3d6"), (16, "4d6"), (20, "4d6")];
        (int Level, int Bonus)[] proficiency = [(1, 2), (4, 2), (5, 3), (9, 4), (13, 5), (17, 6), (20, 6)];
        (int Level, int ConMod, int Dc)[] saves =
        [
            (11, 3, 15), // 8 + 4 + 3
            (3, 2, 12),  // 8 + 2 + 2
            (17, 5, 19), // 8 + 6 + 5
        ];

        using var _ = new AssertionScope();
        foreach (var (level, expected) in dice)
            BreathWeaponRules.DiceForLevel(level).Should().Be(expected, $"level {level}");
        foreach (var (level, prof) in proficiency)
            BreathWeaponRules.ProficiencyBonus(level).Should().Be(prof, $"level {level}");
        foreach (var (level, conMod, dc) in saves)
            BreathWeaponRules.SaveDc(level, conMod).Should().Be(dc, $"level {level}, Con {conMod}");
    }
}