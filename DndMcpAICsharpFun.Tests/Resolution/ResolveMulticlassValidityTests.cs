using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Resolution;

public sealed class ResolveMulticlassValidityTests
{
    private static readonly Func<string, MulticlassRules.MulticlassInfo?> Rules14 = MulticlassFixtures.Rules(DndVersion.Edition2014);

    [Fact]
    public void Blocked_multiclass_reports_the_failed_prerequisite()
    {
        var sheet = new CharacterSheet { Classes = [new() { Class = "Wizard", Level = 5 }], Dexterity = 12 };
        var fact = CharacterResolutionService.ResolveMulticlassValidity(sheet, "Rogue", Rules14);

        fact.Value.Should().StartWith("not allowed");
        fact.Components.Should().Contain(c => c.Label == "prerequisite" && c.Value.Contains("Dexterity 13"));
    }

    [Fact]
    public void Allowed_multiclass_lists_the_reduced_proficiency_subset()
    {
        var sheet = new CharacterSheet { Classes = [new() { Class = "Wizard", Level = 5 }], Dexterity = 14, Intelligence = 13 };
        var fact = CharacterResolutionService.ResolveMulticlassValidity(sheet, "Fighter", Rules14);

        fact.Value.Should().Be("allowed");
        var profs = fact.Components.Single(c => c.Label == "proficiencies").Value;
        profs.Should().Contain("martial weapons");
        profs.Should().NotContain("heavy armor");
    }

    [Fact]
    public void Allowed_multiclass_lists_the_skill_and_instrument_picks()
    {
        var sheet = new CharacterSheet { Classes = [new() { Class = "Wizard", Level = 5 }], Intelligence = 13, Charisma = 13 };
        var fact = CharacterResolutionService.ResolveMulticlassValidity(sheet, "Bard", Rules14);

        fact.Value.Should().Be("allowed");
        var profs = fact.Components.Single(c => c.Label == "proficiencies").Value;
        profs.Should().Contain("one skill of your choice").And.Contain("one musical instrument of your choice");
    }

    [Theory]
    [InlineData("Monk", "requires Dexterity 13 and Wisdom 13")]
    [InlineData("Fighter", "requires Strength 13 or Dexterity 13")]
    public void Without_a_hero_the_general_prerequisite_is_given(string targetClass, string expected)
    {
        // "Which ability scores do I need to multiclass into monk?" asked with no saved hero (heroSnapshotId 0).
        var fact = CharacterResolutionService.ResolveMulticlassRequirement(targetClass, MulticlassFixtures.Info(targetClass, DndVersion.Edition2014));

        fact.Value.Should().Be(expected);
        fact.Components.Single(c => c.Label == "proficiencies").Value.Should().NotBeEmpty();
    }

    [Fact]
    public void Without_a_hero_a_class_the_books_lack_says_so()
    {
        CharacterResolutionService.ResolveMulticlassRequirement("Necromancer", null).Value
            .Should().Be("Multiclass rules for Necromancer aren't in the books on file.");
    }
}
