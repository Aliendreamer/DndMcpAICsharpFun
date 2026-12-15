using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;

using Xunit;

namespace DndMcpAICsharpFun.Tests.LevelUp;

public sealed class WeaponMasteryOptionsTests
{
    private static CatalogItem W(string name, bool melee, string category, params string[] props) =>
        new(name, melee ? "Melee Weapon" : "Ranged Weapon", "Mundane", "XPHB", category, HasMastery: true, Properties: props);

    private static readonly CatalogItem[] Items =
    [
        W("Club", true, "simple", "L"),
        W("Dagger", true, "simple", "F", "L", "T"),
        W("Light Crossbow", false, "simple", "A", "LD", "2H"),
        W("Greataxe", true, "martial", "H", "2H"),
        W("Longsword", true, "martial", "V"),
        W("Rapier", true, "martial", "F"),
        W("Shortsword", true, "martial", "F", "L"),
        W("Scimitar", true, "martial", "F", "L"),
        W("Hand Crossbow", false, "martial", "A", "L", "LD"),
        W("Longbow", false, "martial", "A", "H", "2H"),
        new("Net", "Ranged Weapon", "Mundane", "XPHB", "martial", Properties: ["S", "T"]),
        new("Longsword +1", "Melee Weapon", "Uncommon", "XDMG", "martial", Magic: true, HasMastery: true, Properties: ["V"]),
    ];

    private static JsonElement Starting(string weaponsJson) =>
        JsonDocument.Parse($$"""{"weapons":{{weaponsJson}}}""").RootElement.Clone();

    // Real shapes: the canonical books keep plain prose; the 5etools source has the filter tags.
    private const string BarbarianText = "Your training with weapons allows you to use the mastery properties of two kinds of Simple or Martial Melee weapons of your choice, such as Greataxes and Handaxes.";
    private const string BarbarianTagged = "of two kinds of {@filter Simple|items|type=simple weapon;melee weapon=sand} or {@filter Martial Melee weapons|items|type=martial weapon;melee weapon=sand} of your choice";
    private const string RogueProse = """["simple","martial weapons that have the finesse or light property"]""";
    private const string RogueTagged = """["simple","Martial weapons that have the {@filter Finesse or Light|items|type=martial weapon|property=finesse;light} property"]""";

    [Fact]
    public void Fighter_TakesEveryMasteryWeaponOfBothCategories() =>
        WeaponMasteryOptions.For(Items, Starting("""["simple","martial"]"""), "two kinds of Simple or Martial weapons", [])
            .Should().Equal("Club", "Dagger", "Greataxe", "Hand Crossbow", "Light Crossbow", "Longbow", "Longsword", "Rapier", "Scimitar", "Shortsword");

    [Theory]
    [InlineData(BarbarianText)]
    [InlineData(BarbarianTagged)]
    public void Barbarian_IsLimitedToMelee(string featureText)
    {
        var options = WeaponMasteryOptions.For(Items, Starting("""["simple","martial"]"""), featureText, []);

        options.Should().Contain("Greataxe").And.Contain("Club").And.Contain("Longsword");
        options.Should().NotContain(["Longbow", "Light Crossbow", "Hand Crossbow"]);
    }

    [Theory]
    [InlineData(RogueProse)]
    [InlineData(RogueTagged)]
    public void Rogue_GetsSimpleAndFinesseOrLightMartialWeapons(string weapons)
    {
        var options = WeaponMasteryOptions.For(Items, Starting(weapons),
            "two kinds of weapons of your choice with which you have proficiency", []);

        options.Should().Contain(["Rapier", "Shortsword", "Scimitar", "Hand Crossbow", "Club", "Dagger", "Light Crossbow"]);
        options.Should().NotContain(["Longsword", "Longbow", "Greataxe"]);
    }

    [Fact]
    public void SimpleOnly_LeavesMartialOut() =>
        WeaponMasteryOptions.For(Items, Starting("""["simple"]"""), null, []).Should().Equal("Club", "Dagger", "Light Crossbow");

    [Fact]
    public void KnownMasteries_AreLeftOut() =>
        WeaponMasteryOptions.For(Items, Starting("""["simple","martial"]"""), null, ["longsword"]).Should().NotContain("Longsword");

    [Fact]
    public void NoProficiencyData_GivesNothing() =>
        WeaponMasteryOptions.For(Items, null, null, []).Should().BeEmpty();

    [Theory]
    [InlineData("Your training with weapons allows you to use the mastery properties of two kinds of weapons of your choice", 2)]
    [InlineData("to use the mastery properties of three kinds of Simple or Martial weapons", 3)]
    [InlineData("to use the mastery properties of some weapons", null)]
    [InlineData(null, null)]
    public void KindsIn_ReadsTheNumberFromTheFeatureText(string? text, int? kinds) =>
        WeaponMasteryOptions.KindsIn(text).Should().Be(kinds);

    [Fact]
    public void FeatureText_FindsTheNamedFeatureInTheClassEntries()
    {
        const string json = "[{\"type\":\"entries\",\"name\":\"Rage\",\"entries\":[\"x\"]},"
            + "{\"type\":\"entries\",\"name\":\"Weapon Mastery\",\"entries\":[\"Simple or Martial Melee weapons\"]}]";
        var entries = JsonDocument.Parse(json).RootElement.EnumerateArray().Select(e => e.Clone()).ToList();

        WeaponMasteryOptions.FeatureText(entries, "Weapon Mastery").Should().Contain("Melee");
        WeaponMasteryOptions.FeatureText(entries, "Nope").Should().BeNull();
    }
}
