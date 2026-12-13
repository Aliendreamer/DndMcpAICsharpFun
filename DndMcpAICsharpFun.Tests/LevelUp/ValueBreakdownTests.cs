using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.LevelUp;

using Xunit;

namespace DndMcpAICsharpFun.Tests.LevelUp;

public sealed class ValueBreakdownTests
{
    private static CharacterSheet Wizard()
    {
        var s = new CharacterSheet
        {
            Intelligence = 12, Constitution = 18, MaxHitPoints = 112, SpellcastingAbility = "Intelligence",
            SpellSaveDC = 13, SpellAttackBonus = 5, Strength = 16, Dexterity = 10,
            BaseScores = new AbilityScores(15, 10, 14, 12, 10, 10),
        };
        s.Classes.Add(new ClassLevel { Class = "Wizard", Level = 13 });
        return s;
    }

    [Fact]
    public void EngineManaged_needs_a_level_history()
    {
        HandEditSync.IsEngineManaged(null).Should().BeFalse();
        HandEditSync.IsEngineManaged(new CharacterSheet()).Should().BeFalse();
        var s = new CharacterSheet();
        s.LevelHistory.Add(new LevelStep());
        HandEditSync.IsEngineManaged(s).Should().BeTrue();
    }

    [Fact]
    public void SaveDc_and_attack_show_the_parts()
    {
        var s = Wizard();
        ValueBreakdown.SaveDc(s).Should().Be("Save DC 13 = 8 + proficiency 5 + Intelligence +1");
        ValueBreakdown.SpellAttack(s).Should().Be("Attack bonus +5 = proficiency 5 + Intelligence +1");
    }

    [Fact]
    public void SaveDc_without_a_casting_ability_is_the_generic_line()
    {
        var s = Wizard();
        s.SpellcastingAbility = "";
        ValueBreakdown.SaveDc(s).Should().Be(ValueBreakdown.Generic);
    }

    [Fact]
    public void MaxHp_splits_the_constitution_part()
    {
        ValueBreakdown.MaxHp(Wizard()).Should().Be("Max HP 112 = hit dice and features 60, + Constitution +4 x 13 levels");
    }

    [Fact]
    public void AbilityScore_names_the_base_and_the_added_points()
    {
        var s = Wizard();
        ValueBreakdown.AbilityScore(s, "STR").Should().Be("Strength 16 = base 15 +1 from background, species and level-up choices");
        ValueBreakdown.AbilityScore(s, "DEX").Should().Contain("= base score");
    }

    [Fact]
    public void AbilityText_lists_each_source_and_refuses_a_sum_that_does_not_match()
    {
        ValueBreakdown.AbilityText("STR", 18, 15, 1, [(4, "ASI", 2)])
            .Should().Be("Strength 18 = base 15 + background and species +1 + level 4 ASI +2");
        ValueBreakdown.AbilityText("STR", 19, 15, 1, [(4, "ASI", 2), (8, "ASI", 2)]).Should().BeNull();
    }

    [Fact]
    public void MaxHpText_splits_classes_constitution_and_extras()
    {
        // Fighter d10: 10 + 6 x 8 = 58, Con +4 x 9 = 36, Tough 2 x 9 = 18 -> 112
        var levels = new List<(string, int, bool, int)> { ("Fighter", 10, true, 10) };
        for (var i = 0; i < 8; i++) levels.Add(("Fighter", 10, false, 6));
        ValueBreakdown.MaxHpText(112, 4, levels, 0, 0, [("Tough", 2, 9)])
            .Should().Be("Max HP 112 = Fighter d10: 10 (level 1) + 6, 6, 6, 6, 6, 6, 6, 6 + Constitution +4 × 9 levels + Tough +2 × 9");
        levels[2] = ("Fighter", 10, false, 9);
        ValueBreakdown.MaxHpText(115, 4, levels, 0, 0, [("Tough", 2, 9)])
            .Should().Contain("6, 9, 6");
        ValueBreakdown.MaxHpText(113, 4, levels, 0, 0, [("Tough", 2, 9)]).Should().BeNull();
    }

    [Fact]
    public void ArmorClassText_names_the_armour_dex_cap_and_shield()
    {
        var s = new CharacterSheet { Dexterity = 14 };
        s.WornArmor = new WornArmor { ArmorName = "Breastplate", Shield = true };
        ValueBreakdown.ArmorClassFor(s).Should().Be(18);
        ValueBreakdown.ArmorClassText(s).Should().Be("AC 18 = Breastplate 14 + DEX +2 (max 2) + Shield 2");
        s.WornArmor = new WornArmor { ArmorName = "Plate" };
        ValueBreakdown.ArmorClassText(s).Should().Be("AC 18 = Plate 18");
        s.WornArmor = new WornArmor();
        ValueBreakdown.ArmorClassText(s).Should().Be("AC 12 = 10 + DEX +2");
        s.WornArmor = new WornArmor { ArmorName = "Mithral Plate" };
        ValueBreakdown.ArmorClassFor(s).Should().BeNull();
    }

    [Fact]
    public void ArmorOptions_come_from_the_equipment_and_the_worn_armour()
    {
        ValueBreakdown.ArmorOptions(["Plate Armor", "Shield", "Rope"], "Leather").Should().Equal("Leather", "Plate");
        ValueBreakdown.HasShield(["Plate Armor"]).Should().BeFalse();
        ValueBreakdown.HasShield(["Shield"]).Should().BeTrue();
    }

    [Fact]
    public void Speed_and_initiative_texts()
    {
        var s = new CharacterSheet { Dexterity = 14, Origin = new HeroOrigin { Species = "Elf", Speed = 35 } };
        ValueBreakdown.SpeedFor(s).Should().Be(35);
        ValueBreakdown.SpeedText(s).Should().Be("Speed 35 ft = the walking speed of Elf");
        ValueBreakdown.InitiativeText(s).Should().Be("Initiative +2 = Dexterity +2");
    }

    [Fact]
    public void AbilityScore_without_base_scores_is_generic()
    {
        var s = Wizard();
        s.BaseScores = null;
        ValueBreakdown.AbilityScore(s, "STR").Should().Be(ValueBreakdown.Generic);
    }
}
