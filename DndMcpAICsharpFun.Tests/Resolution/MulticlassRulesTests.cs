using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Resolution;

public sealed class MulticlassRulesTests
{
    private static CharacterSheet Sheet(int str = 10, int dex = 10, int con = 10,
        int intel = 10, int wis = 10, int cha = 10) =>
        new()
        {
            Strength = str,
            Dexterity = dex,
            Constitution = con,
            Intelligence = intel,
            Wisdom = wis,
            Charisma = cha
        };

    [Fact]
    public void Rogue_requires_dex_13()
    {
        MulticlassRules.CanMulticlassInto("Rogue", Sheet(dex: 12), DndVersion.Edition2014).Allowed.Should().BeFalse();
        MulticlassRules.CanMulticlassInto("Rogue", Sheet(dex: 13), DndVersion.Edition2014).Allowed.Should().BeTrue();
    }

    [Fact]
    public void Fighter_accepts_str_or_dex_13()
    {
        MulticlassRules.CanMulticlassInto("Fighter", Sheet(str: 13, dex: 8), DndVersion.Edition2014).Allowed.Should().BeTrue();
        MulticlassRules.CanMulticlassInto("Fighter", Sheet(str: 8, dex: 13), DndVersion.Edition2014).Allowed.Should().BeTrue();
        MulticlassRules.CanMulticlassInto("Fighter", Sheet(str: 8, dex: 8), DndVersion.Edition2014).Allowed.Should().BeFalse();
    }

    [Fact]
    public void Paladin_requires_str_and_cha_13()
    {
        MulticlassRules.CanMulticlassInto("Paladin", Sheet(str: 13, cha: 12), DndVersion.Edition2014).Allowed.Should().BeFalse();
        MulticlassRules.CanMulticlassInto("Paladin", Sheet(str: 13, cha: 13), DndVersion.Edition2014).Allowed.Should().BeTrue();
    }

    [Fact]
    public void Failed_prerequisite_reports_the_reason()
    {
        var r = MulticlassRules.CanMulticlassInto("Rogue", Sheet(dex: 12), DndVersion.Edition2014);
        r.Reason.Should().Contain("Dexterity 13");
    }

    [Fact]
    public void Fighter_multiclass_proficiency_subset_excludes_heavy_armor_and_saves()
    {
        var profs = MulticlassRules.MulticlassProficiencies("Fighter", DndVersion.Edition2014);
        profs.Should().Contain("light armor");
        profs.Should().Contain("medium armor");
        profs.Should().Contain("shields");
        profs.Should().Contain("martial weapons");
        profs.Should().NotContain("heavy armor");
        profs.Should().NotContain(p => p.Contains("saving throw"));
    }

    [Fact]
    public void KnownClasses_has_the_13_classes_and_every_entry_is_a_valid_rules_key()
    {
        MulticlassRules.KnownClassesFor(DndVersion.Edition2014).Should().HaveCount(13);
        MulticlassRules.KnownClassesFor(DndVersion.Edition2014).Should().BeEquivalentTo(new[]
        {
            "Barbarian", "Bard", "Cleric", "Druid", "Fighter", "Monk", "Paladin",
            "Ranger", "Rogue", "Sorcerer", "Warlock", "Wizard", "Artificer",
        });

        var sheet = new CharacterSheet(); // all abilities default 0 — prereqs fail, but the class is KNOWN
        foreach (var c in MulticlassRules.KnownClassesFor(DndVersion.Edition2014))
        {
            // A known class never yields the "Unknown class" reason, and always has a proficiency entry.
            MulticlassRules.CanMulticlassInto(c, sheet, DndVersion.Edition2014).Reason.Should().NotContain("Unknown class");
            MulticlassRules.MulticlassProficiencies(c, DndVersion.Edition2014).Should().NotBeNull();
        }
    }

    // 2024 data: 5etools/class/class-*.json XPHB entries (primaryAbility, multiclassing.proficienciesGained),
    // confirmed against books/canonical/phb24.json (Multiclassing p.43 and each class's "As a Multiclass Character").
    private const DndVersion E24 = DndVersion.Edition2024;

    [Fact]
    public void Edition2024_known_classes_are_the_12_without_artificer()
    {
        var known = MulticlassRules.KnownClassesFor(E24);
        known.Should().HaveCount(12);
        known.Should().NotContain("Artificer");
        MulticlassRules.KnownClassesFor(DndVersion.Edition2014).Should().HaveCount(13);
    }

    [Fact]
    public void Edition2024_ranger_requires_dex_and_wis_not_just_wis()
    {
        MulticlassRules.Requirement("Ranger", E24).Should().Be("Dexterity 13 and Wisdom 13");
        MulticlassRules.CanMulticlassInto("Ranger", Sheet(dex: 8, wis: 13), E24).Allowed.Should().BeFalse();
        MulticlassRules.CanMulticlassInto("Ranger", Sheet(dex: 13, wis: 13), E24).Allowed.Should().BeTrue();
    }

    [Fact]
    public void Edition2024_requires_the_primary_ability_of_current_classes_too()
    {
        var sheet = Sheet(dex: 13, str: 8);
        sheet.Classes = [new ClassLevel { Class = "Barbarian", Level = 3 }];
        var r = MulticlassRules.CanMulticlassInto("Rogue", sheet, E24);
        r.Allowed.Should().BeFalse();
        r.Reason.Should().Contain("Strength 13");
        // The 2014 rule (PHB p.163) requires the current classes' prerequisites as well.
        MulticlassRules.CanMulticlassInto("Rogue", sheet, DndVersion.Edition2014).Allowed.Should().BeFalse();
    }

    [Fact]
    public void Multiclass2014_RequiresCurrentClassPrereq()
    {
        var sheet = Sheet(dex: 13, str: 12);
        sheet.Classes = [new ClassLevel { Class = "Barbarian", Level = 3 }];
        var r = MulticlassRules.CanMulticlassInto("Rogue", sheet, DndVersion.Edition2014);
        r.Allowed.Should().BeFalse();
        r.Reason.Should().Contain("Strength 13").And.Contain("Barbarian");
        sheet.Strength = 13;
        MulticlassRules.CanMulticlassInto("Rogue", sheet, DndVersion.Edition2014).Allowed.Should().BeTrue();
    }

    [Fact]
    public void Edition2024_proficiency_subsets_follow_the_source()
    {
        MulticlassRules.MulticlassProficiencies("Druid", E24).Should().Equal("light armor", "shields");
        MulticlassRules.MulticlassProficiencies("Barbarian", E24).Should().Equal("shields", "martial weapons");
        MulticlassRules.MulticlassProficiencies("Warlock", E24).Should().Equal("light armor");
        MulticlassRules.MulticlassProficiencies("Monk", E24).Should().BeEmpty();
        // 2014 unchanged.
        MulticlassRules.MulticlassProficiencies("Druid", DndVersion.Edition2014).Should().Contain("medium armor");
    }

    [Fact]
    public void Edition2024_artificer_has_no_requirement_and_validity_says_not_in_2024_rules()
    {
        MulticlassRules.Requirement("Artificer", E24).Should().BeNull();
        MulticlassRules.Requirement("Artificer", DndVersion.Edition2014).Should().NotBeNull();
        var general = CharacterResolutionService.ResolveMulticlassRequirement("Artificer", E24);
        general.Value.Should().Contain("not in the 2024 rules");
        var withHero = CharacterResolutionService.ResolveMulticlassValidity(Sheet(intel: 15), "Artificer", E24);
        withHero.Value.Should().Contain("not in the 2024 rules");
    }

    [Fact]
    public void Edition2024_half_casters_round_up_when_combining_levels()
    {
        // phb24 Multiclassing: "Half your levels (round up) in the Paladin and Ranger classes".
        var classes = new[] { new ClassLevel { Class = "Paladin", Level = 5 }, new ClassLevel { Class = "Wizard", Level = 2 } };
        MulticlassSpellcasting.CombinedCasterLevel(classes, E24).Should().Be(5);              // 2 + ceil(5/2)=3
        MulticlassSpellcasting.CombinedCasterLevel(classes, DndVersion.Edition2014).Should().Be(4);                   // 2014: floor
    }
}