using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Campaign;

public sealed class HeroSummaryTests
{
    [Fact]
    public void ClassLine_NullSheet_SaysNoClassYet() =>
        HeroSummary.ClassLine(null).Should().Be("No class yet");

    [Fact]
    public void ClassLine_EmptyClasses_SaysNoClassYet() =>
        HeroSummary.ClassLine(new CharacterSheet()).Should().Be("No class yet");

    [Fact]
    public void ClassLine_SingleClass_ShowsNameAndLevel()
    {
        var sheet = new CharacterSheet();
        sheet.SetSingleClass("Rogue", "", 3);

        HeroSummary.ClassLine(sheet).Should().Be("Rogue 3");
    }

    [Fact]
    public void ClassLine_Multiclass_ShowsSubclassInBrackets()
    {
        var sheet = new CharacterSheet
        {
            Classes =
            [
                new ClassLevel { Class = "Rogue", Level = 3 },
                new ClassLevel { Class = "Fighter", Level = 1, Subclass = "Champion" },
            ],
        };

        HeroSummary.ClassLine(sheet).Should().Be("Rogue 3 / Fighter 1 (Champion)");
    }
}