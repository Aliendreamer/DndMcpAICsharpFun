using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;

using Xunit;

namespace DndMcpAICsharpFun.Tests.LevelUp;

public sealed class OpenGrantPoolTests
{
    private static JsonElement Json(string text) => JsonDocument.Parse(text).RootElement.Clone();

    [Fact]
    public void OpenGrants_ReadsThePoolFromTheAnyKey()
    {
        (string Property, string Kind, string Key, OpenGrantPool Expected)[] rows =
        [
            ("toolProficiencies", "Tool", "anyTool", OpenGrantPool.AnyTool),
            ("toolProficiencies", "Tool", "anyArtisansTool", OpenGrantPool.ArtisansTool),
            ("toolProficiencies", "Tool", "anyGamingSet", OpenGrantPool.GamingSet),
            ("toolProficiencies", "Tool", "anyMusicalInstrument", OpenGrantPool.MusicalInstrument),
            ("languageProficiencies", "Language", "anyStandard", OpenGrantPool.StandardLanguage),
            ("languageProficiencies", "Language", "anyLanguage", OpenGrantPool.AnyLanguage),
            ("languageProficiencies", "Language", "any", OpenGrantPool.AnyLanguage),
        ];

        using var _ = new AssertionScope();
        foreach (var (property, kind, key, expected) in rows)
        {
            var fields = Json($$"""{"{{property}}":[{"{{key}}":2}]}""");

            var grant = RetrievalOriginData.OpenGrants(fields, property, kind).Should().ContainSingle($"key {key}").Which;

            grant.Pool.Should().Be(expected, $"key {key}");
            grant.Count.Should().Be(2, $"key {key}");
        }
    }

    [Fact]
    public void OpenGrants_SkillsKeepTheirListAndHaveNoPool()
    {
        var grant = RetrievalOriginData.OpenGrants(Json("""{"skillProficiencies":[{"any":2}]}"""), "skillProficiencies", "Skill")
            .Should().ContainSingle().Which;

        grant.Pool.Should().BeNull();
        grant.From.Should().NotBeNull();
    }

    private static readonly CatalogItem[] Items =
    [
        new("Smith's Tools", "Artisan's Tools", "Mundane", "PHB"),
        new("Dice Set", "Gaming Set", "Mundane", "PHB"),
        new("Lute", "Instrument", "Mundane", "PHB"),
        new("Thieves' Tools", "Tool", "Mundane", "PHB"),
        new("Longsword", "Weapon", "Mundane", "PHB"),
        new("Lute of Thunder", "Instrument", "Rare", "DMG", Magic: true),
    ];

    [Theory]
    [InlineData(OpenGrantPool.ArtisansTool, "Smith's Tools")]
    [InlineData(OpenGrantPool.GamingSet, "Dice Set")]
    [InlineData(OpenGrantPool.MusicalInstrument, "Lute")]
    [InlineData(OpenGrantPool.AnyTool, "Dice Set", "Lute", "Smith's Tools", "Thieves' Tools")]
    public void Tools_PicksTheNamesOfThePool(OpenGrantPool pool, params string[] expected) =>
        OpenGrantPools.Tools(pool, Items).Should().Equal(expected);

    [Fact]
    public void Languages_StandardPoolTakesTheMarkedOnes_ElseAll()
    {
        string[] all = ["Common", "Draconic", "Elvish"];
        OpenGrantPools.Languages(OpenGrantPool.StandardLanguage, all, ["Common", "Elvish"]).Should().Equal("Common", "Elvish");
        OpenGrantPools.Languages(OpenGrantPool.StandardLanguage, all, []).Should().Equal(all);
        OpenGrantPools.Languages(OpenGrantPool.AnyLanguage, all, ["Common"]).Should().Equal(all);
    }
}
