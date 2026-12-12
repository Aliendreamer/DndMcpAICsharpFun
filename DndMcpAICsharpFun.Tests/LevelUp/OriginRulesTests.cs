using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Tests.LevelUp;

public sealed class OriginRulesTests
{
    private static RaceFields Race(string abilityJson)
    {
        var elements = JsonDocument.Parse(abilityJson).RootElement.EnumerateArray().Select(e => e.Clone()).ToList();
        return new RaceFields(null, null, elements, null, null, null, null, null, null, null, null, null, null, null, null);
    }

    // Shapes copied from books/canonical/phb24.json (Acolyte, Noble).
    private static BackgroundInfo Bg(string name, string abilities, string feats) =>
        RetrievalOriginData.ParseBackground(name,
            JsonDocument.Parse($$"""{"ability":{{abilities}},"feats":{{feats}}}""").RootElement);

    private static readonly BackgroundInfo Acolyte = Bg("Acolyte",
        """[{"choose":{"weighted":{"from":["int","wis","cha"],"weights":[2,1]}}},{"choose":{"weighted":{"from":["int","wis","cha"],"weights":[1,1,1]}}}]""",
        """[{"magic initiate; cleric|xphb":true}]""");

    [Fact]
    public void Background2024_ReadsAbilitiesAndOriginFeatFromCorpusShape()
    {
        Acolyte.Abilities.Should().Equal("INT", "WIS", "CHA");
        Acolyte.OriginFeat.Should().Be("Magic Initiate (Cleric)");
        var noble = Bg("Noble", """[{"choose":{"weighted":{"from":["str","int","cha"],"weights":[2,1]}}}]""", """[{"Skilled|xphb":true}]""");
        noble.OriginFeat.Should().Be("Skilled");
    }

    [Fact]
    public void Increases2024_NotInBackgroundAbilities_Refused()
    {
        var origin = new HeroOrigin { Background = "Acolyte", Increases = new() { ["STR"] = 2, ["WIS"] = 1 } };
        OriginRules.ValidateIncreases(DndVersion.Edition2024, origin, Acolyte).Should().NotBeNull();
    }

    [Fact]
    public void Increases2024_BackgroundWithoutAbilityData_Refused()
    {
        var origin = new HeroOrigin { Background = "Homebrew", Increases = new() { ["STR"] = 2, ["WIS"] = 1 } };
        OriginRules.ValidateIncreases(DndVersion.Edition2024, origin, null).Should().Contain("books on file");
        OriginRules.ValidateIncreases(DndVersion.Edition2024, origin,
            new BackgroundInfo("Homebrew", [], [], [], null)).Should().Contain("books on file");
    }

    [Fact]
    public void Increases2024_TwoOne_And_OneOneOne_Ok()
    {
        var a = new HeroOrigin { Background = "Acolyte", Increases = new() { ["INT"] = 2, ["WIS"] = 1 } };
        var b = new HeroOrigin { Background = "Acolyte", Increases = new() { ["INT"] = 1, ["WIS"] = 1, ["CHA"] = 1 } };
        var c = new HeroOrigin { Background = "Acolyte", Increases = new() { ["INT"] = 2, ["WIS"] = 2 } };
        OriginRules.ValidateIncreases(DndVersion.Edition2024, a, Acolyte).Should().BeNull();
        OriginRules.ValidateIncreases(DndVersion.Edition2024, b, Acolyte).Should().BeNull();
        OriginRules.ValidateIncreases(DndVersion.Edition2024, c, Acolyte).Should().NotBeNull();
    }

    [Fact]
    public void Increases2014_CustomOrigin_TwoOneOnDifferentScores()
    {
        var ok = new HeroOrigin { CustomOrigin = true, Increases = new() { ["STR"] = 2, ["DEX"] = 1 } };
        var bad = new HeroOrigin { CustomOrigin = true, Increases = new() { ["STR"] = 3 } };
        OriginRules.ValidateIncreases(DndVersion.Edition2014, ok).Should().BeNull();
        OriginRules.ValidateIncreases(DndVersion.Edition2014, bad).Should().NotBeNull();
    }

    [Fact]
    public void Species2014_Dwarf_Hill()
    {
        // Shapes copied from books/canonical/phb14.json: Dwarf (race) and Hill Dwarf (subrace).
        var dwarf = OriginRules.SpeciesIncreases2014(Race("""[{"con":2}]"""));
        var hill = OriginRules.SpeciesIncreases2014(Race("""[{"wis":1}]"""));
        dwarf.Should().Equal(new Dictionary<string, int> { ["CON"] = 2 });
        hill.Should().Equal(new Dictionary<string, int> { ["WIS"] = 1 });
    }

    [Fact]
    public void Species2014_ChooseOnly_IsEmpty_And_MixedKeepsFixed()
    {
        OriginRules.SpeciesIncreases2014(Race("""[{"choose":{"from":["str","dex"],"count":2}}]""")).Should().BeEmpty();
        // Half-Elf in phb14.json: fixed CHA +2 alongside a choose block.
        OriginRules.SpeciesIncreases2014(Race("""[{"cha":2,"choose":{"from":["str","dex","con","int","wis"],"count":2}}]"""))
            .Should().Equal(new Dictionary<string, int> { ["CHA"] = 2 });
    }
}
