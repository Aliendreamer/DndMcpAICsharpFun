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

    private static CharacterSheet Multi(params (string Class, int Level)[] classes)
    {
        var s = new CharacterSheet { Constitution = 14 };
        s.Classes = classes.Select(c => new ClassLevel { Class = c.Class, Subclass = "", Level = c.Level }).ToList();
        return s;
    }

    private static IEnumerable<string> SpellChoices(LevelUpDelta delta) =>
        delta.OpenChoices.Where(c => c.Kind == OpenChoiceKind.Spells).Select(c => c.Label);

    [Fact]
    public void ClericWizardDip_advancingWizardTo2_opensNoSpellsChoice()
    {
        var delta = new LevelUpPlanner().Plan(Multi(("Cleric", 3), ("Wizard", 1)), "Wizard", FighterFields(), null, DndVersion.Edition2014);
        SpellChoices(delta).Should().BeEmpty();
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