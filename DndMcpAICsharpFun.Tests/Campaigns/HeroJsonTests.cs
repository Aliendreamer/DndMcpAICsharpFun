using System.Text.Json;
using System.Text.Json.Nodes;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Tests.Campaigns;

public sealed class HeroJsonTests
{
    private static CharacterSheet Good()
    {
        var s = new CharacterSheet
        {
            Race = "Elf", Strength = 10, Dexterity = 14, Constitution = 12, Intelligence = 8, Wisdom = 13, Charisma = 15,
            MaxHitPoints = 20, CurrentHitPoints = 20, ArmorClass = 15, SpellsKnown = ["Shield"],
        };
        s.SetSingleClass("Wizard", "", 3);
        return s;
    }

    private static JsonObject File(Action<JsonObject>? edit = null)
    {
        var o = JsonNode.Parse(HeroJson.Write("Aria", DndVersion.Edition2024, Good()))!.AsObject();
        edit?.Invoke(o);
        return o;
    }

    private static HeroImport Read(JsonObject o) => HeroJson.Read(o.ToJsonString());

    [Fact]
    public void Round_trip_gives_an_equal_sheet()
    {
        var sheet = Good();
        var read = HeroJson.Read(HeroJson.Write("Aria", DndVersion.Edition2024, sheet));
        read.Error.Should().BeNull();
        read.Name.Should().Be("Aria");
        read.Edition.Should().Be(DndVersion.Edition2024);
        JsonSerializer.Serialize(read.Sheet).Should().Be(JsonSerializer.Serialize(sheet));
    }

    [Fact]
    public void Extra_properties_are_ignored()
    {
        var o = File(f => { f["userId"] = 99; f["campaignId"] = 5; f["sheet"]!["userId"] = 7; });
        var read = Read(o);
        read.Error.Should().BeNull();
        read.Name.Should().Be("Aria");
    }

    [Theory]
    [InlineData("not json at all", HeroJson.NotJsonError)]
    [InlineData("[1,2]", HeroJson.WrongFormatError)]
    public void Malformed_text_gives_a_message(string text, string error) =>
        HeroJson.Read(text).Error.Should().Be(error);

    [Fact]
    public void Too_big_a_file_is_refused() =>
        HeroJson.Read(new string(' ', HeroJson.MaxFileBytes + 1)).Error.Should().Be(HeroJson.TooBigError);

    [Fact]
    public void Too_deep_a_file_is_refused_with_a_message()
    {
        var deep = new string('[', 200) + new string(']', 200);
        HeroJson.Read(deep).Error.Should().Be(HeroJson.NotJsonError);
    }

    [Fact] public void Wrong_format_is_refused() =>
        Read(File(f => f["format"] = "other")).Error.Should().Be(HeroJson.WrongFormatError);

    [Fact] public void Wrong_version_is_refused() =>
        Read(File(f => f["version"] = 2)).Error.Should().Be(HeroJson.WrongVersionError);

    [Theory]
    [InlineData("2016")]
    [InlineData("")]
    [InlineData("Edition2014")]
    public void Bad_edition_is_refused(string edition) =>
        Read(File(f => f["edition"] = edition)).Error.Should().Be(HeroJson.EditionError);

    [Fact] public void Numeric_edition_is_refused() =>
        Read(File(f => f["edition"] = 2014)).Error.Should().Be(HeroJson.EditionError);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Blank_name_is_refused(string name) =>
        Read(File(f => f["name"] = name)).Error.Should().Be(HeroJson.NameError);

    [Fact] public void Name_over_100_is_refused() =>
        Read(File(f => f["name"] = new string('a', 101))).Error.Should().Be(HeroJson.NameError);

    [Fact] public void Name_is_trimmed() =>
        Read(File(f => f["name"] = "  Aria  ")).Name.Should().Be("Aria");

    [Fact] public void Missing_sheet_is_refused() =>
        Read(File(f => f.Remove("sheet"))).Error.Should().Be(HeroJson.SheetMissingError);

    [Fact] public void Unreadable_sheet_is_refused() =>
        Read(File(f => f["sheet"]!["Strength"] = "lots")).Error.Should().Be(HeroJson.SheetBadError);

    [Theory]
    [InlineData(0)]
    [InlineData(21)]
    public void Total_level_out_of_range_is_refused(int level) =>
        Read(File(f => f["sheet"]!["Classes"]![0]!["Level"] = level)).Error
            .Should().Be(level < 1 ? HeroJson.ClassLevelError : HeroJson.LevelError);

    [Fact] public void No_classes_is_refused() =>
        Read(File(f => f["sheet"]!["Classes"] = new JsonArray())).Error.Should().Be(HeroJson.LevelError);

    [Fact]
    public void Class_level_below_one_is_refused()
    {
        var o = File(f =>
        {
            var classes = f["sheet"]!["Classes"]!.AsArray();
            classes[0]!["Level"] = 5;
            classes.Add(new JsonObject { ["Class"] = "Fighter", ["Level"] = 0, ["Subclass"] = "" });
        });
        Read(o).Error.Should().Be(HeroJson.ClassLevelError);
    }

    [Theory]
    [InlineData("Strength", 0)]
    [InlineData("Charisma", 31)]
    [InlineData("Dexterity", 0)]
    [InlineData("Wisdom", 31)]
    public void Ability_out_of_range_is_refused(string ability, int value) =>
        Read(File(f => f["sheet"]![ability] = value)).Error.Should().Be(HeroJson.AbilityError);

    [Fact] public void Zero_max_hp_is_refused() =>
        Read(File(f => f["sheet"]!["MaxHitPoints"] = 0)).Error.Should().Be(HeroJson.HitPointsError);

    [Theory]
    [InlineData(0)]
    [InlineData(41)]
    public void Armor_class_out_of_range_is_refused(int ac) =>
        Read(File(f => f["sheet"]!["ArmorClass"] = ac)).Error.Should().Be(HeroJson.ArmorClassError);
}
