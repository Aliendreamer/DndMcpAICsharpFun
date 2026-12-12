using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Resolution;

public sealed class ResolveMulticlassValidityTests
{
    [Fact]
    public void Blocked_multiclass_reports_the_failed_prerequisite()
    {
        var sheet = new CharacterSheet { Classes = [new() { Class = "Wizard", Level = 5 }], Dexterity = 12 };
        var fact = CharacterResolutionService.ResolveMulticlassValidity(sheet, "Rogue", DndVersion.Edition2014);

        fact.Value.Should().StartWith("not allowed");
        fact.Components.Should().Contain(c => c.Label == "prerequisite" && c.Value.Contains("Dexterity 13"));
    }

    [Fact]
    public void Allowed_multiclass_lists_the_reduced_proficiency_subset()
    {
        var sheet = new CharacterSheet { Classes = [new() { Class = "Wizard", Level = 5 }], Dexterity = 14, Intelligence = 13 };
        var fact = CharacterResolutionService.ResolveMulticlassValidity(sheet, "Fighter", DndVersion.Edition2014);

        fact.Value.Should().Be("allowed");
        var profs = fact.Components.Single(c => c.Label == "proficiencies").Value;
        profs.Should().Contain("martial weapons");
        profs.Should().NotContain("heavy armor");
    }


    [Theory]
    [InlineData("Monk", "requires Dexterity 13 and Wisdom 13")]
    [InlineData("fighter", "requires Strength 13 or Dexterity 13")]
    public void Without_a_hero_the_general_prerequisite_is_given(string targetClass, string expected)
    {
        // "Which ability scores do I need to multiclass into monk?" asked with no saved hero (heroSnapshotId 0).
        var fact = CharacterResolutionService.ResolveMulticlassRequirement(targetClass, DndVersion.Edition2014);

        fact.Value.Should().Be(expected);
        fact.Components.Single(c => c.Label == "proficiencies").Value.Should().NotBeEmpty();
    }

    [Fact]
    public void Without_a_hero_an_unknown_class_says_so()
    {
        CharacterResolutionService.ResolveMulticlassRequirement("Necromancer", DndVersion.Edition2014).Value.Should().Be("Unknown class 'Necromancer'.");
    }
}