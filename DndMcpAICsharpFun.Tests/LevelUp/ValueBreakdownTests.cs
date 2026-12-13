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
    public void AbilityScore_without_base_scores_is_generic()
    {
        var s = Wizard();
        s.BaseScores = null;
        ValueBreakdown.AbilityScore(s, "STR").Should().Be(ValueBreakdown.Generic);
    }
}
