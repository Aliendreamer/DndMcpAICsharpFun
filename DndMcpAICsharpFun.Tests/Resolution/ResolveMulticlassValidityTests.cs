using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Resolution;

public sealed class ResolveMulticlassValidityTests
{
    private static readonly Func<string, MulticlassRules.MulticlassInfo?> Rules14 = MulticlassFixtures.Rules(DndVersion.Edition2014);

    [Fact]
    public void Multiclass_into_a_class_is_allowed_or_blocked_with_the_reason_and_proficiencies()
    {
        var blocked = CharacterResolutionService.ResolveMulticlassValidity(
            new CharacterSheet { Classes = [new() { Class = "Wizard", Level = 5 }], Dexterity = 12 }, "Rogue", Rules14);
        blocked.Value.Should().StartWith("not allowed");
        blocked.Components.Should().Contain(c => c.Label == "prerequisite" && c.Value.Contains("Dexterity 13"));

        var fighter = CharacterResolutionService.ResolveMulticlassValidity(
            new CharacterSheet { Classes = [new() { Class = "Wizard", Level = 5 }], Dexterity = 14, Intelligence = 13 }, "Fighter", Rules14);
        fighter.Value.Should().Be("allowed");
        var profs = fighter.Components.Single(c => c.Label == "proficiencies").Value;
        profs.Should().Contain("martial weapons");
        profs.Should().NotContain("heavy armor");

        var bard = CharacterResolutionService.ResolveMulticlassValidity(
            new CharacterSheet { Classes = [new() { Class = "Wizard", Level = 5 }], Intelligence = 13, Charisma = 13 }, "Bard", Rules14);
        bard.Value.Should().Be("allowed");
        bard.Components.Single(c => c.Label == "proficiencies").Value.Should()
            .Contain("one skill of your choice").And.Contain("one musical instrument of your choice");
    }

    [Fact]
    public void Without_a_hero_the_general_prerequisite_is_given_or_the_books_lack_it()
    {
        // "Which ability scores do I need to multiclass into monk?" asked with no saved hero (heroSnapshotId 0).
        foreach (var (targetClass, expected) in new[]
        {
            ("Monk", "requires Dexterity 13 and Wisdom 13"), ("Fighter", "requires Strength 13 or Dexterity 13"),
        })
        {
            var fact = CharacterResolutionService.ResolveMulticlassRequirement(targetClass, MulticlassFixtures.Info(targetClass, DndVersion.Edition2014));

            fact.Value.Should().Be(expected);
            fact.Components.Single(c => c.Label == "proficiencies").Value.Should().NotBeEmpty();
        }

        CharacterResolutionService.ResolveMulticlassRequirement("Necromancer", null).Value
            .Should().Be("Multiclass rules for Necromancer aren't in the books on file.");
    }
}
