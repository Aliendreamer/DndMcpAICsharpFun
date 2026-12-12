using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Entities.CanonicalText;

using Xunit;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>Prerequisites as 5etools writes them (feats.json), shown as a short readable sentence.</summary>
public sealed class PrerequisiteReadableTests
{
    private static string Read(string json)
    {
        using var doc = JsonDocument.Parse(json);
        return RendererHelpers.FormatPrerequisiteReadable(doc.RootElement);
    }

    [Fact] // Great Weapon Master (XPHB)
    public void LevelAndOneAbility() =>
        Read("""[{"level":4,"ability":[{"str":13}]}]""").Should().Be("Level 4; Strength 13");

    [Fact] // one entry with two ability objects: either one
    public void AbilityObjectsInOneEntry_AreAnyOf() =>
        Read("""[{"level":4,"ability":[{"str":13},{"dex":13}]}]""").Should().Be("Level 4; Strength 13 or Dexterity 13");

    [Theory] // Sentinel, Polearm Master, Inspiring Leader (XPHB): one entry per alternative, each repeating the level
    [InlineData("""[{"level":4,"ability":[{"str":13}]},{"level":4,"ability":[{"dex":13}]}]""", "Level 4; Strength 13 or Dexterity 13")]
    [InlineData("""[{"level":4,"ability":[{"wis":13}]},{"level":4,"ability":[{"cha":13}]}]""", "Level 4; Wisdom 13 or Charisma 13")]
    public void OneEntryPerAlternative_ShareTheLevel(string json, string expected) => Read(json).Should().Be(expected);

    [Fact] // Heavily Armored (XPHB)
    public void LevelAndArmorProficiency() =>
        Read("""[{"level":4,"proficiency":[{"armor":"medium"}]}]""").Should().Be("Level 4; Proficiency with medium armor");

    [Fact]
    public void WeaponProficiency() =>
        Read("""[{"proficiency":[{"weapon":"martial"}]}]""").Should().Be("Proficiency with martial weapons");

    [Theory]
    [InlineData("""[{"spellcasting":true}]""", "The ability to cast at least one spell")] // Elemental Adept (PHB)
    [InlineData("""[{"level":4,"spellcasting2020":true}]""", "Level 4; The ability to cast at least one spell")] // War Caster
    [InlineData("""[{"spellcastingFeature":true}]""", "The Spellcasting or Pact Magic feature")]
    public void Spellcasting(string json, string expected) => Read(json).Should().Be(expected);

    [Fact]
    public void LevelOnly_ForTheAbilityScoreImprovementFeat() => Read("""[{"level":4}]""").Should().Be("Level 4");

    [Fact]
    public void FeatFeatureSpeciesBackgroundAndFreeText()
    {
        Read("""[{"level":4,"feat":["strike of the giants (fire strike)"]}]""")
            .Should().Be("Level 4; Feat: Strike of the giants (fire strike)");
        Read("""[{"feature":["Pact Magic"]}]""").Should().Be("Feature: Pact Magic");
        Read("""[{"race":[{"name":"gnome","subrace":"deep gnome"}]}]""").Should().Be("Species: Gnome (Deep gnome)");
        Read("""[{"background":[{"name":"Giant Foundling"}]}]""").Should().Be("Background: Giant Foundling");
        Read("""[{"other":"No other dragonmark"}]""").Should().Be("No other dragonmark");
    }

    [Fact]
    public void LevelWithAClass() =>
        Read("""[{"level":{"level":5,"class":{"name":"warlock"}}}]""").Should().Be("Level 5 Warlock");

    [Fact]
    public void AnExtractionDiagnostic_IsNotShownAsAPrerequisite() =>
        Read("""[{"other":"mixed and/or not understood: 4th level, Wisdom or"}]""").Should().BeEmpty();

    [Fact]
    public void TheStoredCanonicalTextFormat_IsUnchanged()
    {
        using var doc = JsonDocument.Parse("""[{"level":4,"ability":[{"str":13}]}]""");
        RendererHelpers.FormatPrerequisite(doc.RootElement).Should().Be("Level 4, Strength 13");
    }
}
