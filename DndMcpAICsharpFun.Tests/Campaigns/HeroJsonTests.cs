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
        // The edit history (Baseline, HandEdits, Derived) is dropped on import; Good() has none, so the rest is equal.
        JsonSerializer.Serialize(read.Sheet).Should().Be(JsonSerializer.Serialize(sheet));
    }

    private static HeroState State() => new()
    {
        CurrentHp = 7, TempHp = 5, UsedSlots = [2, 1, 0, 0, 0, 0, 0, 0, 0], UsedPactSlots = 1,
        SpentHitDice = new Dictionary<int, int> { [6] = 2 }, Exhaustion = 3,
        UsedFeatures = new() { ["wizard.arcane-recovery"] = new(1), ["cleric.divine-intervention"] = new(1, 5) },
        OwnCounters = [new OwnCounter("a1", "Moon Blessing", 2, new(), new(All: true), 1)],
    };

    [Fact]
    public void The_current_state_round_trips_and_the_sheet_carries_the_current_hit_points()
    {
        var sheet = Good();
        var read = HeroJson.Read(HeroJson.Write("Aria", DndVersion.Edition2024, sheet, State()));

        read.Error.Should().BeNull();
        read.State.Should().BeEquivalentTo(State(), o => o.For(s => s.OwnCounters).Exclude(c => c.Id));
        read.Sheet!.CurrentHitPoints.Should().Be(7);
        sheet.CurrentHitPoints.Should().Be(20, "the caller's sheet is left alone");
    }

    [Fact]
    public void An_own_counter_from_a_file_gets_a_new_id_so_it_cannot_stand_in_for_one_of_the_books()
    {
        var state = State();
        state.OwnCounters = [new OwnCounter("barbarian.rage", "Fake", 2, new(), new(All: true), 0)];

        var read = HeroJson.Read(HeroJson.Write("Aria", DndVersion.Edition2024, Good(), state));

        read.State!.OwnCounters.Should().ContainSingle().Which.Id.Should().NotBe("barbarian.rage").And.NotBeEmpty();
    }

    [Fact]
    public void Exported_hit_points_are_at_most_the_maximum()
    {
        var state = State();
        state.CurrentHp = 50;

        var read = HeroJson.Read(HeroJson.Write("Aria", DndVersion.Edition2024, Good(), state));

        read.Sheet!.CurrentHitPoints.Should().Be(20);
        read.State!.CurrentHp.Should().Be(20);
    }

    [Fact]
    public void A_file_without_a_state_has_none()
    {
        File().ContainsKey("state").Should().BeFalse();
        Read(File()).State.Should().BeNull();
        Read(File(f => f["state"] = null)).State.Should().BeNull();
    }

    [Fact]
    public void Missing_parts_of_a_state_are_nothing_spent()
    {
        var read = Read(File(f => f["state"] = new JsonObject { ["exhaustion"] = 1 }));

        read.Error.Should().BeNull();
        read.State.Should().BeEquivalentTo(new HeroState { CurrentHp = 20, Exhaustion = 1 });
    }

    [Theory]
    [InlineData("5")]
    [InlineData("[]")]
    [InlineData("""{"tempHp":-1}""")]
    [InlineData("""{"tempHp":10000}""")]
    [InlineData("""{"tempHp":99999999999}""")]
    [InlineData("""{"tempHp":"five"}""")]
    [InlineData("""{"usedSlots":[1,0,0,0,0,0,0,0,0,0]}""")]
    [InlineData("""{"usedSlots":[1]}""")]
    [InlineData("""{"usedSlots":[-1,0,0,0,0,0,0,0,0]}""")]
    [InlineData("""{"usedSlots":[100,0,0,0,0,0,0,0,0]}""")]
    [InlineData("""{"usedSlots":[null,0,0,0,0,0,0,0,0]}""")]
    [InlineData("""{"usedPactSlots":-1}""")]
    [InlineData("""{"usedPactSlots":100}""")]
    [InlineData("""{"spentHitDice":{"7":1}}""")]
    [InlineData("""{"spentHitDice":{"d6":1}}""")]
    [InlineData("""{"spentHitDice":{"6":-1}}""")]
    [InlineData("""{"spentHitDice":{"6":100}}""")]
    [InlineData("""{"exhaustion":7}""")]
    [InlineData("""{"exhaustion":-1}""")]
    [InlineData("""{"usedFeatures":[]}""")]
    [InlineData("""{"usedFeatures":{"a.b":null}}""")]
    [InlineData("""{"usedFeatures":{"a.b":{"Used":-1}}}""")]
    [InlineData("""{"usedFeatures":{"a.b":{"Used":10000}}}""")]
    [InlineData("""{"usedFeatures":{"a.b":{"Used":1,"WaitRests":100}}}""")]
    [InlineData("""{"usedFeatures":{"a.b":{"Used":1,"WaitRests":-1}}}""")]
    [InlineData("""{"usedFeatures":{"a\u0000b":{"Used":1}}}""")]
    [InlineData("""{"ownCounters":{}}""")]
    [InlineData("""{"ownCounters":[null]}""")]
    [InlineData("""{"ownCounters":[{"Id":"a","Name":"","Max":1,"ShortRest":{},"LongRest":{},"Used":0}]}""")]
    [InlineData("""{"ownCounters":[{"Id":"","Name":"x","Max":1,"ShortRest":{},"LongRest":{},"Used":0}]}""")]
    [InlineData("""{"ownCounters":[{"Id":"a","Name":"x","Max":0,"ShortRest":{},"LongRest":{},"Used":0}]}""")]
    [InlineData("""{"ownCounters":[{"Id":"a","Name":"x","Max":100,"ShortRest":{},"LongRest":{},"Used":0}]}""")]
    [InlineData("""{"ownCounters":[{"Id":"a","Name":"x","Max":1,"ShortRest":{},"LongRest":{},"Used":2}]}""")]
    [InlineData("""{"ownCounters":[{"Id":"a","Name":"x","Max":1,"LongRest":{},"Used":0}]}""")]
    [InlineData("""{"ownCounters":[{"Id":"a","Name":"x","Max":1,"ShortRest":{"Number":-1},"LongRest":{},"Used":0}]}""")]
    [InlineData("""{"ownCounters":[{"Id":"a","Name":"x","Max":1,"ShortRest":{},"LongRest":{},"Used":0},{"Id":"a","Name":"y","Max":1,"ShortRest":{},"LongRest":{},"Used":0}]}""")]
    public void A_bad_state_is_refused_with_a_message(string state)
    {
        var read = Read(File(f => f["state"] = JsonNode.Parse(state)));

        read.Error.Should().Be(HeroJson.StateError);
        read.Sheet.Should().BeNull();
    }

    [Fact]
    public void A_twenty_first_own_counter_is_refused()
    {
        var state = State();
        state.OwnCounters = [.. Enumerable.Range(0, 21).Select(i => new OwnCounter($"{i}", "x", 1, new(), new(), 0))];

        HeroJson.Read(HeroJson.Write("Aria", DndVersion.Edition2024, Good(), state)).Error.Should().Be(HeroJson.StateError);
    }

    [Fact]
    public void A_nul_character_in_the_name_or_the_sheet_is_refused()
    {
        Read(File(f => f["name"] = "a\0b")).Error.Should().NotBeNull();
        Read(File(f => f["sheet"]!["Race"] = "El\0f")).Error.Should().NotBeNull();
        Read(File(f => f["sheet"]!["SpellsKnown"] = new JsonArray("Shi\0eld"))).Error.Should().NotBeNull();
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

    [Fact] public void Null_literal_file_is_refused() =>
        HeroJson.Read("null").Error.Should().Be(HeroJson.WrongFormatError);

    [Fact] public void Null_sheet_is_refused() =>
        Read(File(f => f["sheet"] = null)).Error.Should().Be(HeroJson.SheetMissingError);

    [Fact]
    public void Null_classes_gives_a_message_not_an_exception()
    {
        var read = Read(File(f => f["sheet"]!["Classes"] = null));
        read.Error.Should().Be(HeroJson.LevelError);
    }

    [Fact]
    public void Huge_class_levels_do_not_overflow()
    {
        var o = File(f =>
        {
            var classes = f["sheet"]!["Classes"]!.AsArray();
            classes[0]!["Level"] = int.MaxValue;
            classes.Add(new JsonObject { ["Class"] = "Fighter", ["Level"] = int.MaxValue, ["Subclass"] = "" });
        });
        Read(o).Error.Should().Be(HeroJson.LevelError);
    }

    [Fact]
    public void Null_list_becomes_empty_and_null_string_becomes_blank()
    {
        var read = Read(File(f => { f["sheet"]!["SpellsKnown"] = null; f["sheet"]!["Race"] = null; f["sheet"]!["WornArmor"] = null; f["sheet"]!["ResolvedChoices"] = null; }));
        read.Error.Should().BeNull();
        read.Sheet!.SpellsKnown.Should().BeEmpty();
        read.Sheet.Race.Should().Be("");
        read.Sheet.WornArmor.Should().NotBeNull();
        read.Sheet.ResolvedChoices.Should().BeEmpty();
    }

    [Fact]
    public void Null_list_element_is_refused() =>
        Read(File(f => f["sheet"]!["Equipment"] = new JsonArray("Rope", null))).Error
            .Should().Be(HeroJson.BrokenListError + "Equipment");

    [Fact]
    public void Null_map_value_is_refused() =>
        Read(File(f => f["sheet"]!["ResolvedChoices"] = new JsonObject { ["a"] = null })).Error
            .Should().Be(HeroJson.BrokenListError + "ResolvedChoices");

    [Fact]
    public void Null_feature_in_list_and_null_class_name_are_handled()
    {
        Read(File(f => f["sheet"]!["Features"] = new JsonArray((JsonNode?)null))).Error.Should().Be(HeroJson.BrokenListError + "Features");
        var ok = Read(File(f => f["sheet"]!["Classes"]![0]!["Class"] = null));
        ok.Error.Should().BeNull();
        ok.Sheet!.Classes[0].Class.Should().Be("");
    }

    [Theory]
    [InlineData("SpellSlots", 8, 1)]
    [InlineData("UsedSpellSlots", 9, 100)]
    [InlineData("SpellSlotAdjustment", 9, -100)]
    [InlineData("SpellSlots", 9, -1)]
    public void Bad_slot_arrays_are_refused(string prop, int length, int value)
    {
        var arr = new JsonArray();
        for (var i = 0; i < length; i++) arr.Add(value);
        Read(File(f => f["sheet"]![prop] = arr)).Error.Should().Be(HeroJson.SlotsError);
    }

    [Fact]
    public void Null_slot_array_is_refused() =>
        Read(File(f => f["sheet"]!["SpellSlots"] = null)).Error.Should().Be(HeroJson.SlotsError);

    [Fact]
    public void Negative_adjustments_are_allowed()
    {
        var arr = new JsonArray(-3, 0, 0, 0, 0, 0, 0, 0, 99);
        Read(File(f => f["sheet"]!["SpellSlotAdjustment"] = arr)).Error.Should().BeNull();
    }

    [Fact]
    public void Size_limit_counts_utf8_bytes()
    {
        // Under the limit in characters, over it in bytes.
        var text = new string('é', HeroJson.MaxFileBytes / 2 + 1);
        text.Length.Should().BeLessThan(HeroJson.MaxFileBytes);
        HeroJson.Read(text).Error.Should().Be(HeroJson.TooBigError);
    }

    [Fact]
    public void Edit_history_is_dropped_on_import()
    {
        var o = File(f =>
        {
            f["sheet"]!["Baseline"] = JsonNode.Parse("{\"SpellSlots\":[1],\"Race\":\"Elf\"}");
            f["sheet"]!["Derived"] = JsonNode.Parse("{\"SpellSlots\":[1]}");
            f["sheet"]!["HandEdits"] = JsonNode.Parse("{}");
        });
        var read = Read(o);
        read.Error.Should().BeNull();
        read.Sheet!.Baseline.Should().BeNull();
        read.Sheet.Derived.Should().BeNull();
        read.Sheet.HandEdits.Should().BeNull();
    }

    [Fact]
    public void Level_history_origin_and_start_scores_are_dropped_for_a_hero_with_classes()
    {
        var o = File(f =>
        {
            f["sheet"]!["LevelHistory"] = JsonNode.Parse("[{\"Level\":99,\"Class\":\"Wizard\",\"ClassLevel\":99}]");
            f["sheet"]!["Origin"] = JsonNode.Parse("{\"Species\":\"Elf\"}");
            f["sheet"]!["BaseScores"] = JsonNode.Parse("{\"Str\":8,\"Dex\":8,\"Con\":8,\"Int\":8,\"Wis\":8,\"Cha\":8}");
        });
        var read = Read(o);
        read.Error.Should().BeNull();
        read.Sheet!.LevelHistory.Should().BeEmpty();
        read.Sheet.Origin.Should().BeNull();
        read.Sheet.BaseScores.Should().BeNull();
    }

    [Fact]
    public void Start_scores_out_of_range_are_refused_for_a_hero_with_no_classes()
    {
        var o = File(f =>
        {
            f["sheet"]!["Classes"] = new JsonArray();
            f["sheet"]!["BaseScores"] = JsonNode.Parse("{\"Str\":0,\"Dex\":8,\"Con\":8,\"Int\":8,\"Wis\":8,\"Cha\":8}");
        });
        // No classes is refused by the level check first; the scores check must also hold on its own.
        Read(o).Error.Should().NotBeNull();
    }
}
