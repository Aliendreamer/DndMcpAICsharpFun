using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.LevelUp;

using Xunit;

namespace DndMcpAICsharpFun.Tests.LevelUp;

public sealed class OriginDataParsingTests
{
    private static JsonElement Json(string text) => JsonDocument.Parse(text).RootElement.Clone();

    [Fact]
    public void Background_GrantsNamedAndOpenPicks_AreSeparated()
    {
        var bg = RetrievalOriginData.ParseBackground("Acolyte", Json("""
            {"skillProficiencies":[{"insight":true,"religion":true}],
             "languageProficiencies":[{"anyStandard":2}],
             "toolProficiencies":[{"choose":{"from":["thieves' tools","gaming set"],"count":1}}],
             "entries":[{"type":"entries","name":"Feature: Shelter of the Faithful","entries":["x"]}]}
            """));

        bg.Skills.Should().BeEquivalentTo(["Insight", "Religion"]);
        bg.Languages.Should().BeEmpty();
        bg.Tools.Should().BeEmpty();
        bg.FeatureName.Should().Be("Shelter of the Faithful");
        bg.OpenGrants.Should().BeEquivalentTo([
            new OpenGrant("Tool", 1, "from: Thieves' Tools, Gaming Set"),
            new OpenGrant("Language", 2, ""),
        ]);
    }

    [Fact]
    public void HalfElf_AbilityChoose_ReadAsTwoPlusOnes_AndFixedCha()
    {
        var info = RetrievalOriginData.ParseSpecies("Half-Elf", Json("""
            {"ability":[{"cha":2,"choose":{"from":["str","dex","con","int","wis"],"count":2}}],
             "languageProficiencies":[{"common":true,"anyStandard":1}],
             "entries":[{"type":"entries","name":"Age","entries":["x"]},{"type":"entries","name":"Darkvision","entries":["x"]},
                        {"type":"entries","name":"Languages","entries":["x"]}]}
            """));

        info.FixedIncreases.Should().BeEquivalentTo(new Dictionary<string, int> { ["CHA"] = 2 });
        info.ChooseAmounts.Should().Equal(1, 1);
        info.ChooseFrom.Should().Equal("STR", "DEX", "CON", "INT", "WIS");
        info.Languages.Should().Equal("Common");
        info.OpenGrants.Should().ContainSingle().Which.Should().Be(new OpenGrant("Language", 1, ""));
        info.Traits.Should().Equal("Darkvision");
    }

    [Fact]
    public void Species_WeightedChoose_BecomesPerPickAmounts()
    {
        var info = RetrievalOriginData.ParseSpecies("Custom", Json("""
            {"ability":[{"choose":{"weighted":{"from":["str","dex","con"],"weights":[2,1]}}}]}
            """));

        info.ChooseAmounts.Should().Equal(2, 1);
        info.ChooseFrom.Should().Equal("STR", "DEX", "CON");
    }

    [Fact]
    public void Species_ChooseWithoutCount_DefaultsToOnePick()
    {
        var info = RetrievalOriginData.ParseSpecies("Odd", Json("""{"ability":[{"choose":{"from":["str","dex"]}}]}"""));

        info.ChooseAmounts.Should().Equal(1);
    }
}
