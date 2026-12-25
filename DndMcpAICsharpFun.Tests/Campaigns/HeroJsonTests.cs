using System.Text.Json;
using System.Text.Json.Nodes;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Tests.Campaigns;

public sealed class HeroJsonTests
{
    private static CharacterSheet Good()
    {
        var s = new CharacterSheet
        {
            Race = "Elf",
            Strength = 10,
            Dexterity = 14,
            Constitution = 12,
            Intelligence = 8,
            Wisdom = 13,
            Charisma = 15,
            MaxHitPoints = 20,
            CurrentHitPoints = 20,
            ArmorClass = 15,
            SpellsKnown = ["Shield"],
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
        CurrentHp = 7,
        TempHp = 5,
        UsedSlots = [2, 1, 0, 0, 0, 0, 0, 0, 0],
        UsedPactSlots = 1,
        SpentHitDice = new Dictionary<int, int> { [6] = 2 },
        Exhaustion = 3,
        Coins = new Coins(1, 2, 3, 4, 5),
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
    public void A_missing_state_is_none_and_missing_parts_of_one_are_nothing_spent()
    {
        File().ContainsKey("state").Should().BeFalse();
        Read(File()).State.Should().BeNull();
        Read(File(f => f["state"] = null)).State.Should().BeNull();

        var read = Read(File(f => f["state"] = new JsonObject { ["exhaustion"] = 1 }));

        read.Error.Should().BeNull();
        read.State.Should().BeEquivalentTo(new HeroState { CurrentHp = 20, Exhaustion = 1 });
    }

    [Fact]
    public void A_bad_state_is_refused_with_a_message()
    {
        string[] states =
        [
            "5",
            "[]",
            """{"tempHp":-1}""",
            """{"tempHp":10000}""",
            """{"tempHp":99999999999}""",
            """{"tempHp":"five"}""",
            """{"usedSlots":[1,0,0,0,0,0,0,0,0,0]}""",
            """{"usedSlots":[1]}""",
            """{"usedSlots":[-1,0,0,0,0,0,0,0,0]}""",
            """{"usedSlots":[100,0,0,0,0,0,0,0,0]}""",
            """{"usedSlots":[null,0,0,0,0,0,0,0,0]}""",
            """{"usedPactSlots":-1}""",
            """{"usedPactSlots":100}""",
            """{"spentHitDice":{"7":1}}""",
            """{"spentHitDice":{"d6":1}}""",
            """{"spentHitDice":{"6":-1}}""",
            """{"spentHitDice":{"6":100}}""",
            """{"exhaustion":7}""",
            """{"exhaustion":-1}""",
            """{"coins":5}""",
            """{"coins":{"gold":-1}}""",
            """{"coins":{"copper":1000001}}""",
            """{"coins":{"silver":"many"}}""",
            """{"usedFeatures":[]}""",
            """{"usedFeatures":{"a.b":null}}""",
            """{"usedFeatures":{"a.b":{"Used":-1}}}""",
            """{"usedFeatures":{"a.b":{"Used":10000}}}""",
            """{"usedFeatures":{"a.b":{"Used":1,"WaitRests":100}}}""",
            """{"usedFeatures":{"a.b":{"Used":1,"WaitRests":-1}}}""",
            """{"usedFeatures":{"a\u0000b":{"Used":1}}}""",
            """{"ownCounters":{}}""",
            """{"ownCounters":[null]}""",
            """{"ownCounters":[{"Id":"a","Name":"","Max":1,"ShortRest":{},"LongRest":{},"Used":0}]}""",
            """{"ownCounters":[{"Id":"","Name":"x","Max":1,"ShortRest":{},"LongRest":{},"Used":0}]}""",
            """{"ownCounters":[{"Id":"a","Name":"x","Max":0,"ShortRest":{},"LongRest":{},"Used":0}]}""",
            """{"ownCounters":[{"Id":"a","Name":"x","Max":100,"ShortRest":{},"LongRest":{},"Used":0}]}""",
            """{"ownCounters":[{"Id":"a","Name":"x","Max":1,"ShortRest":{},"LongRest":{},"Used":2}]}""",
            """{"ownCounters":[{"Id":"a","Name":"x","Max":1,"LongRest":{},"Used":0}]}""",
            """{"ownCounters":[{"Id":"a","Name":"x","Max":1,"ShortRest":{"Number":-1},"LongRest":{},"Used":0}]}""",
            """{"ownCounters":[{"Id":"a","Name":"x","Max":1,"ShortRest":{},"LongRest":{},"Used":0},{"Id":"a","Name":"y","Max":1,"ShortRest":{},"LongRest":{},"Used":0}]}""",
        ];

        using var _ = new AssertionScope();
        foreach (var state in states)
        {
            var read = Read(File(f => f["state"] = JsonNode.Parse(state)));

            read.Error.Should().Be(HeroJson.StateError, $"state {state}");
            read.Sheet.Should().BeNull($"state {state}");
        }
    }

    [Fact]
    public void A_twenty_first_own_counter_is_refused()
    {
        var state = State();
        state.OwnCounters = [.. Enumerable.Range(0, 21).Select(i => new OwnCounter($"{i}", "x", 1, new(), new(), 0))];

        HeroJson.Read(HeroJson.Write("Aria", DndVersion.Edition2024, Good(), state)).Error.Should().Be(HeroJson.StateError);
    }

    [Fact]
    public void Text_that_is_no_hero_file_is_refused_with_a_message()
    {
        // Under the limit in characters, over it in bytes.
        var wide = new string('é', HeroJson.MaxFileBytes / 2 + 1);
        wide.Length.Should().BeLessThan(HeroJson.MaxFileBytes);
        (string Row, string Text, string Error)[] rows =
        [
            ("not json", "not json at all", HeroJson.NotJsonError),
            ("an array", "[1,2]", HeroJson.WrongFormatError),
            ("null literal", "null", HeroJson.WrongFormatError),
            ("too many characters", new string(' ', HeroJson.MaxFileBytes + 1), HeroJson.TooBigError),
            ("too many bytes", wide, HeroJson.TooBigError),
            ("too deep", new string('[', 200) + new string(']', 200), HeroJson.NotJsonError),
        ];

        using var _ = new AssertionScope();
        foreach (var (row, text, error) in rows)
            HeroJson.Read(text).Error.Should().Be(error, row);
    }

    private static JsonArray Slots(int length, int value)
    {
        var arr = new JsonArray();
        for (var i = 0; i < length; i++) arr.Add(value);
        return arr;
    }

    private static void Levels(JsonObject f, int wizard, int fighter)
    {
        var classes = f["sheet"]!["Classes"]!.AsArray();
        classes[0]!["Level"] = wizard;
        classes.Add(new JsonObject { ["Class"] = "Fighter", ["Level"] = fighter, ["Subclass"] = "" });
    }

    [Fact]
    public void A_bad_field_is_refused_with_its_message()
    {
        (string Row, Action<JsonObject> Edit, string Error)[] rows =
        [
            ("format", f => f["format"] = "other", HeroJson.WrongFormatError),
            ("version", f => f["version"] = 2, HeroJson.WrongVersionError),
            ("edition 2016", f => f["edition"] = "2016", HeroJson.EditionError),
            ("edition empty", f => f["edition"] = "", HeroJson.EditionError),
            ("edition Edition2014", f => f["edition"] = "Edition2014", HeroJson.EditionError),
            ("edition number", f => f["edition"] = 2014, HeroJson.EditionError),
            ("name empty", f => f["name"] = "", HeroJson.NameError),
            ("name blank", f => f["name"] = "   ", HeroJson.NameError),
            ("name of 101", f => f["name"] = new string('a', 101), HeroJson.NameError),
            ("no sheet", f => f.Remove("sheet"), HeroJson.SheetMissingError),
            ("unreadable sheet", f => f["sheet"]!["Strength"] = "lots", HeroJson.SheetBadError),
            ("level 0", f => f["sheet"]!["Classes"]![0]!["Level"] = 0, HeroJson.ClassLevelError),
            ("level 21", f => f["sheet"]!["Classes"]![0]!["Level"] = 21, HeroJson.LevelError),
            ("no classes", f => f["sheet"]!["Classes"] = new JsonArray(), HeroJson.LevelError),
            ("null classes", f => f["sheet"]!["Classes"] = null, HeroJson.LevelError),
            ("a class of level 0 beside one of 5", f => Levels(f, 5, 0), HeroJson.ClassLevelError),
            ("huge class levels", f => Levels(f, int.MaxValue, int.MaxValue), HeroJson.LevelError),
            ("Strength 0", f => f["sheet"]!["Strength"] = 0, HeroJson.AbilityError),
            ("Charisma 31", f => f["sheet"]!["Charisma"] = 31, HeroJson.AbilityError),
            ("Dexterity 0", f => f["sheet"]!["Dexterity"] = 0, HeroJson.AbilityError),
            ("Wisdom 31", f => f["sheet"]!["Wisdom"] = 31, HeroJson.AbilityError),
            ("max hp 0", f => f["sheet"]!["MaxHitPoints"] = 0, HeroJson.HitPointsError),
            ("armor class 0", f => f["sheet"]!["ArmorClass"] = 0, HeroJson.ArmorClassError),
            ("armor class 41", f => f["sheet"]!["ArmorClass"] = 41, HeroJson.ArmorClassError),
            ("null in a list", f => f["sheet"]!["Equipment"] = new JsonArray("Rope", null), HeroJson.BrokenListError + "Equipment"),
            ("null in a map", f => f["sheet"]!["ResolvedChoices"] = new JsonObject { ["a"] = null }, HeroJson.BrokenListError + "ResolvedChoices"),
            ("null feature", f => f["sheet"]!["Features"] = new JsonArray((JsonNode?)null), HeroJson.BrokenListError + "Features"),
            ("8 spell slots", f => f["sheet"]!["SpellSlots"] = Slots(8, 1), HeroJson.SlotsError),
            ("used slot 100", f => f["sheet"]!["UsedSpellSlots"] = Slots(9, 100), HeroJson.SlotsError),
            ("adjustment -100", f => f["sheet"]!["SpellSlotAdjustment"] = Slots(9, -100), HeroJson.SlotsError),
            ("spell slot -1", f => f["sheet"]!["SpellSlots"] = Slots(9, -1), HeroJson.SlotsError),
            ("null slots", f => f["sheet"]!["SpellSlots"] = null, HeroJson.SlotsError),
        ];

        using var _ = new AssertionScope();
        foreach (var (row, edit, error) in rows)
            Read(File(edit)).Error.Should().Be(error, row);
    }

    [Fact]
    public void Equipment_is_imported_from_plain_names_and_lines_and_round_trips_with_quantities()
    {
        var plain = Read(File(f => f["sheet"]!["Equipment"] = new JsonArray("Dagger", "Rope", "Dagger")));
        plain.Error.Should().BeNull();
        plain.Sheet!.Equipment.Should().Equal(new EquipmentLine("Dagger", 2), "Rope");

        var sheet = Good();
        sheet.Equipment = [new EquipmentLine("Arrow", 20, false, 0.05m), "Rope"];
        var read = HeroJson.Read(HeroJson.Write("Aria", DndVersion.Edition2024, sheet));
        read.Error.Should().BeNull();
        read.Sheet!.Equipment.Should().Equal(sheet.Equipment);
    }

    [Fact]
    public void A_quantity_or_weight_out_of_range_refuses_the_file()
    {
        (string Row, string Line)[] rows =
        [
            ("quantity 0", """{"Name":"A","Quantity":0}"""),
            ("quantity 10000", """{"Name":"A","Quantity":10000}"""),
            ("quantity 1.5", """{"Name":"A","Quantity":1.5}"""),
            ("quantity text", """{"Name":"A","quantity":"2"}"""),
            ("weight -1", """{"Name":"A","Weight":-1}"""),
            ("weight 100001", """{"Name":"A","Weight":100001}"""),
            ("weight text", """{"Name":"A","weight":"1"}"""),
            ("a number", "5"),
            ("a list", "[]"),
            ("no name", """{"Quantity":2}"""),
            ("empty name", """{"Name":" "}"""),
            ("name not text", """{"Name":7}"""),
        ];

        using var _ = new AssertionScope();
        foreach (var (row, line) in rows)
            Read(File(f => f["sheet"]!["Equipment"] = new JsonArray(JsonNode.Parse(line)))).Error
                .Should().Be(HeroJson.EquipmentError, row);
    }

    [Fact]
    public void A_nul_character_in_the_name_or_the_sheet_is_refused()
    {
        Read(File(f => f["name"] = "a\0b")).Error.Should().NotBeNull();
        Read(File(f => f["sheet"]!["Race"] = "El\0f")).Error.Should().NotBeNull();
        Read(File(f => f["sheet"]!["SpellsKnown"] = new JsonArray("Shi\0eld"))).Error.Should().NotBeNull();
    }

    [Fact]
    public void What_is_harmless_is_accepted_and_tidied()
    {
        using var _ = new AssertionScope();

        var extra = Read(File(f => { f["userId"] = 99; f["campaignId"] = 5; f["sheet"]!["userId"] = 7; }));
        extra.Error.Should().BeNull("extra properties are ignored");
        extra.Name.Should().Be("Aria");

        Read(File(f => f["name"] = "  Aria  ")).Name.Should().Be("Aria", "the name is trimmed");

        var nulls = Read(File(f => { f["sheet"]!["SpellsKnown"] = null; f["sheet"]!["Race"] = null; f["sheet"]!["WornArmor"] = null; f["sheet"]!["ResolvedChoices"] = null; }));
        nulls.Error.Should().BeNull();
        nulls.Sheet!.SpellsKnown.Should().BeEmpty();
        nulls.Sheet.Race.Should().Be("");
        nulls.Sheet.WornArmor.Should().NotBeNull();
        nulls.Sheet.ResolvedChoices.Should().BeEmpty();

        var noClassName = Read(File(f => f["sheet"]!["Classes"]![0]!["Class"] = null));
        noClassName.Error.Should().BeNull();
        noClassName.Sheet!.Classes[0].Class.Should().Be("");

        var adjusted = new JsonArray(-3, 0, 0, 0, 0, 0, 0, 0, 99);
        Read(File(f => f["sheet"]!["SpellSlotAdjustment"] = adjusted)).Error.Should().BeNull("negative adjustments are allowed");

        var history = Read(File(f =>
        {
            f["sheet"]!["Baseline"] = JsonNode.Parse("{\"SpellSlots\":[1],\"Race\":\"Elf\"}");
            f["sheet"]!["Derived"] = JsonNode.Parse("{\"SpellSlots\":[1]}");
            f["sheet"]!["HandEdits"] = JsonNode.Parse("{}");
            f["sheet"]!["LevelHistory"] = JsonNode.Parse("[{\"Level\":99,\"Class\":\"Wizard\",\"ClassLevel\":99}]");
            f["sheet"]!["Origin"] = JsonNode.Parse("{\"Species\":\"Elf\"}");
            f["sheet"]!["BaseScores"] = JsonNode.Parse("{\"Str\":8,\"Dex\":8,\"Con\":8,\"Int\":8,\"Wis\":8,\"Cha\":8}");
        }));
        history.Error.Should().BeNull("edit history is dropped on import");
        history.Sheet!.Baseline.Should().BeNull();
        history.Sheet.Derived.Should().BeNull();
        history.Sheet.HandEdits.Should().BeNull();
        history.Sheet.LevelHistory.Should().BeEmpty();
        history.Sheet.Origin.Should().BeNull();
        history.Sheet.BaseScores.Should().BeNull();
    }
}