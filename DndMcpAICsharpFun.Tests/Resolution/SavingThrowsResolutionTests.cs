using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Resolution;

public sealed class SavingThrowsResolutionTests
{
    private static CharacterSheet Sheet(params (string Class, int Level)[] classes)
    {
        var s = new CharacterSheet { Strength = 10, Dexterity = 10, Constitution = 10, Intelligence = 10, Wisdom = 14, Charisma = 10 };
        s.Classes = classes.Select(c => new ClassLevel { Class = c.Class, Level = c.Level }).ToList();
        return s;
    }

    [Fact]
    public void Save_proficiency_comes_from_the_starting_class_only()
    {
        var fact = CharacterResolutionService.ResolveSavingThrows(Sheet(("Wizard", 4))); // INT/WIS saves, PB +2, WIS 14 (+2)
        fact.Confidence.Should().Be("ok");
        fact.Components.First(c => c.Label == "Wisdom").Value.Should().Be("+4 (proficient)"); // +2 mod + 2 PB
        fact.Components.First(c => c.Label == "Strength").Value.Should().Be("+0"); // 10 -> +0, not proficient

        // Classes[0] = Fighter (STR/CON). Wizard's INT/WIS must NOT be proficient.
        var multi = CharacterResolutionService.ResolveSavingThrows(Sheet(("Fighter", 1), ("Wizard", 1)));
        multi.Components.First(c => c.Label == "Constitution").Value.Should().Contain("proficient");
        multi.Components.First(c => c.Label == "Wisdom").Value.Should().NotContain("proficient");

        // tce Artificer: "Saving Throws: Constitution, Intelligence"
        var artificer = CharacterResolutionService.ResolveSavingThrows(Sheet(("Artificer", 1)));

        artificer.Confidence.Should().Be("ok");
        artificer.Components.Where(c => c.Value.Contains("proficient")).Select(c => c.Label)
            .Should().Equal("Constitution", "Intelligence");

        var unknown = CharacterResolutionService.ResolveSavingThrows(Sheet(("Homebrewer", 3)));
        unknown.Confidence.Should().Be("needsReview");
    }
}