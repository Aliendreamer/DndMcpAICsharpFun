using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.CharacterAdvice;

using Xunit;

namespace DndMcpAICsharpFun.Tests.CharacterAdvice;

public class LevelUpPlannerTests
{
    private static ClassFields FighterFields() => new(
        Hd: new HitDice(Number: 1, Faces: 10),
        Proficiency: ["con", "str"],
        StartingProficiencies: null,
        ClassFeatures: JsonSerializer.Deserialize<List<JsonElement>>("""
            [ "Fighting Style|Fighter|PHB|1", "Second Wind|Fighter|PHB|1",
              "Action Surge|Fighter|PHB|2",
              "Martial Archetype|Fighter|PHB|3",
              "Ability Score Improvement|Fighter|PHB|4",
              "Extra Attack|Fighter|PHB|5" ]
            """),
        Multiclassing: null,
        Entries: null,
        SubclassTitle: "Martial Archetype");

    private static CharacterSheet FighterAt(int level)
    {
        var s = new CharacterSheet { Constitution = 14 };            // +2 CON
        s.SetSingleClass("Fighter", "", level);
        return s;
    }

    [Fact]
    public void Advancing_fighter_4to5_gainsHpPbAndExtraAttack()
    {
        var delta = new LevelUpPlanner().Plan(FighterAt(4), "Fighter", FighterFields(), null, DndVersion.Edition2014);

        delta.NewClassLevel.Should().Be(5);
        delta.NewTotalLevel.Should().Be(5);
        delta.HpAverageGain.Should().Be(6 + 2);                       // d10 avg 6 (⌈11/2⌉) + CON 2
        delta.ProficiencyBonusBefore.Should().Be(2);
        delta.ProficiencyBonusAfter.Should().Be(3);                   // level 5 → +3
        delta.FeaturesGained.Select(f => f.Name).Should().Contain("Extra Attack");
    }

    [Fact]
    public void Level4_opensAbilityScoreOrFeatChoice()
    {
        var delta = new LevelUpPlanner().Plan(FighterAt(3), "Fighter", FighterFields(), null, DndVersion.Edition2014);
        delta.OpenChoices.Select(c => c.Kind).Should().Contain(OpenChoiceKind.AbilityScoreOrFeat);
    }

    [Fact]
    public void Level3_opensSubclassSelection()
    {
        var delta = new LevelUpPlanner().Plan(FighterAt(2), "Fighter", FighterFields(), null, DndVersion.Edition2014);
        delta.IsSubclassSelectionLevel.Should().BeTrue();
        delta.OpenChoices.Select(c => c.Kind).Should().Contain(OpenChoiceKind.Subclass);
    }

    [Theory]
    [InlineData("", true)]
    [InlineData("Eldritch Knight", false)]
    public void ArchetypeFeatureLevel_asksForASubclassOnlyWhenNoneIsChosen(string subclass, bool asks)
    {
        var fields = FighterFields() with
        {
            ClassFeatures = JsonSerializer.Deserialize<List<JsonElement>>("""[ "Martial Archetype feature|Fighter|PHB|7" ]"""),
        };
        var sheet = new CharacterSheet { Constitution = 14 };
        sheet.SetSingleClass("Fighter", subclass, 6);

        var delta = new LevelUpPlanner().Plan(sheet, "Fighter", fields, null, DndVersion.Edition2014);

        delta.IsSubclassSelectionLevel.Should().Be(asks);
        delta.OpenChoices.Any(c => c.Kind == OpenChoiceKind.Subclass).Should().Be(asks);
    }

    private static CharacterSheet Multi(params (string Class, int Level)[] classes)
    {
        var s = new CharacterSheet { Constitution = 14 };
        s.Classes = classes.Select(c => new ClassLevel { Class = c.Class, Subclass = "", Level = c.Level }).ToList();
        return s;
    }

    private static IEnumerable<string> SpellChoices(LevelUpDelta delta) =>
        delta.OpenChoices.Where(c => c.Kind == OpenChoiceKind.Spells).Select(c => c.Label);

    [Fact]
    public void Warlock_2to3_opensLevel2Spells()
    {
        var sheet = new CharacterSheet { Constitution = 14 };
        sheet.SetSingleClass("Warlock", "", 2);
        var delta = new LevelUpPlanner().Plan(sheet, "Warlock", FighterFields(), null, DndVersion.Edition2014);
        SpellChoices(delta).Should().Equal("New level-2 spells");
    }

    [Fact]
    public void OpenChoice_without_key_serializes_no_key_property()
    {
        var json = JsonSerializer.Serialize(new OpenChoice(OpenChoiceKind.Spells, "New level-2 spells", []));
        json.Should().NotContainEquivalentOf("\"key\"");
    }

    [Fact]
    public void Planner_warlock_14_to_15_has_arcanum_choice()
    {
        var sheet = new CharacterSheet { Constitution = 14 };
        sheet.SetSingleClass("Warlock", "", 14);
        var delta = new LevelUpPlanner().Plan(sheet, "Warlock", FighterFields(), null, DndVersion.Edition2014);
        delta.OpenChoices.Where(c => c.Kind == OpenChoiceKind.Spells).Select(c => c.Label)
            .Should().Contain("Mystic Arcanum: one level-8 spell");
    }

    [Fact]
    public void Planner_warlock_13_to_14_has_no_arcanum_choice()
    {
        var sheet = new CharacterSheet { Constitution = 14 };
        sheet.SetSingleClass("Warlock", "", 13);
        var delta = new LevelUpPlanner().Plan(sheet, "Warlock", FighterFields(), null, DndVersion.Edition2014);
        delta.OpenChoices.Should().NotContain(c => c.Label.StartsWith("Mystic Arcanum"));
    }

    [Fact]
    public void ClericWizardDip_advancingWizardTo2_opensNoSpellsChoice()
    {
        var delta = new LevelUpPlanner().Plan(Multi(("Cleric", 3), ("Wizard", 1)), "Wizard", FighterFields(), null, DndVersion.Edition2014);
        SpellChoices(delta).Should().BeEmpty();
    }

    [Fact]
    public void ClericWizard_advancingWizardTo3_opensLevel2Spells()
    {
        var delta = new LevelUpPlanner().Plan(Multi(("Cleric", 4), ("Wizard", 2)), "Wizard", FighterFields(), null, DndVersion.Edition2014);
        SpellChoices(delta).Should().Equal("New level-2 spells");
    }

    [Fact]
    public void NonCaster_hasNoSlotChange()
    {
        var delta = new LevelUpPlanner().Plan(FighterAt(4), "Fighter", FighterFields(), null, DndVersion.Edition2014);
        delta.SpellSlotsBefore.Should().OnlyContain(x => x == 0);
        delta.SpellSlotsAfter.Should().OnlyContain(x => x == 0);
    }

    [Fact]
    public void VeryLowConstitution_floorsHpGainAtOne()
    {
        var fields = new ClassFields(
            Hd: new HitDice(Number: 1, Faces: 6),
            Proficiency: ["int", "wis"],
            StartingProficiencies: null,
            ClassFeatures: null,
            Multiclassing: null,
            Entries: null,
            SubclassTitle: null);
        var sheet = new CharacterSheet { Constitution = 3 };          // -4 CON mod
        sheet.SetSingleClass("Wizard", "", 1);

        var delta = new LevelUpPlanner().Plan(sheet, "Wizard", fields, null, DndVersion.Edition2014);

        // Raw (faces/2)+1+conMod = 3+1-4 = 0 → D&D floors HP gain at 1 per level.
        delta.HpAverageGain.Should().Be(1);
    }
}