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
        bg.OpenGrants.Select(g => (g.Kind, g.Count, g.Hint)).Should().BeEquivalentTo([
            ("Tool", 1, "from: Thieves' Tools, Gaming Set"),
            ("Language", 2, ""),
        ]);
        bg.OpenGrants.First(g => g.Kind == "Tool").From.Should().Equal("Thieves' Tools", "Gaming Set");
        bg.OpenGrants.First(g => g.Kind == "Language").From.Should().BeNull();
    }

    [Fact]
    public void Human2024_AnySkillAndOriginFeat_AreOpenGrants()
    {
        var info = RetrievalOriginData.ParseSpecies("Human", Json("""
            {"speed":30,"skillProficiencies":[{"any":1}],"feats":[{"anyFromCategory":{"category":["O"],"count":1}}],
             "entries":[{"type":"entries","name":"Skillful","entries":["x"]},{"type":"entries","name":"Versatile","entries":["x"]}]}
            """));

        info.Speed.Should().Be(30);
        var skill = info.OpenGrants.Single(g => g.Kind == "Skill");
        skill.Count.Should().Be(1);
        skill.From.Should().BeEquivalentTo(RetrievalOriginData.AllSkills).And.HaveCount(18);
        info.OpenGrants.Single(g => g.Kind == "Feat").Should().Match<OpenGrant>(g => g.Count == 1 && g.Category == "O");
    }

    [Fact]
    public void VariantHuman2014_AnyFeatAndSkill_AreOpenGrants()
    {
        var info = RetrievalOriginData.ParseSpecies("Variant Human", Json("""
            {"ability":[{"choose":{"from":["str","dex","con","int","wis","cha"],"count":2}}],
             "skillProficiencies":[{"any":1}],"feats":[{"any":1}]}
            """));

        info.ChooseAmounts.Should().Equal(1, 1);
        info.OpenGrants.Should().Contain(g => g.Kind == "Feat" && g.Count == 1 && g.Category == null);
        info.OpenGrants.Should().Contain(g => g.Kind == "Skill" && g.Count == 1);
    }

    // The real 5etools records: what the field-fill copies into the canonical books is what the parser reads.
    [Fact]
    public void Real5etools_Human2024_ParsesToSkillAndOriginFeatGrants()
    {
        using var doc = JsonDocument.Parse(File.ReadAllBytes(TestPaths.RepoFile("5etools/races.json")));
        var human = doc.RootElement.GetProperty("race").EnumerateArray()
            .First(r => r.GetProperty("name").GetString() == "Human" && r.GetProperty("source").GetString() == "XPHB");

        var info = RetrievalOriginData.ParseSpecies("Human", human);

        info.Speed.Should().Be(30);
        info.OpenGrants.Should().Contain(g => g.Kind == "Skill" && g.Count == 1 && g.From!.Count == 18);
        info.OpenGrants.Should().Contain(g => g.Kind == "Feat" && g.Category == "O" && g.Count == 1);
    }

    [Fact]
    public void Real5etools_2024OriginFeats_CarryCategoryO_ThatTheFilterReads()
    {
        using var doc = JsonDocument.Parse(File.ReadAllBytes(TestPaths.RepoFile("5etools/feats.json")));
        var alert = doc.RootElement.GetProperty("feat").EnumerateArray()
            .First(f => f.GetProperty("name").GetString() == "Alert" && f.GetProperty("source").GetString() == "XPHB");

        alert.GetProperty("category").GetString().Should().Be("O");
    }

    [Fact]
    public void Real5etools_Acolyte2014_AnyStandardLanguages_AreOpen()
    {
        using var doc = JsonDocument.Parse(File.ReadAllBytes(TestPaths.RepoFile("5etools/backgrounds.json")));
        var acolyte = doc.RootElement.GetProperty("background").EnumerateArray()
            .First(b => b.GetProperty("name").GetString() == "Acolyte" && b.GetProperty("source").GetString() == "PHB");

        var bg = RetrievalOriginData.ParseBackground("Acolyte", acolyte);

        bg.Skills.Should().BeEquivalentTo(["Insight", "Religion"]);
        bg.OpenGrants.Should().Contain(g => g.Kind == "Language" && g.Count == 2);
    }

    [Fact]
    public void Speed_AcceptsNumberOrWalkObject_AndIsNullWhenAbsent()
    {
        RetrievalOriginData.WalkSpeed(Json("""{"speed":35}""")).Should().Be(35);
        RetrievalOriginData.WalkSpeed(Json("""{"speed":{"walk":25,"fly":50}}""")).Should().Be(25);
        RetrievalOriginData.WalkSpeed(Json("""{}""")).Should().BeNull();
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
        info.OpenGrants.Should().ContainSingle().Which.Should().Be(new OpenGrant("Language", 1, "", null, null, OpenGrantPool.StandardLanguage));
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
