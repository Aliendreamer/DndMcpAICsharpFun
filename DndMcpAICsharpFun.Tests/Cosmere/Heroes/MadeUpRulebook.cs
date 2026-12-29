using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Cosmere.Play;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

/// <summary>A small handbook with names and numbers of its own: nothing of it stands in a real book.</summary>
public static class MadeUpRulebook
{
    public const string Sturdy = "talent.sturdy";
    public const string Calm = "talent.calm";
    public const string Glow = "talent.glow";
    public const string Learned = "talent.learned";
    public const string Guarded = "talent.guarded";
    public const string BarkForm = "form.bark";
    public const string LeatherCoat = "armor.coat";
    public const string PlateCoat = "armor.plate";
    public const string Oar = "weapon.oar";
    public const string TravelKit = "kit.travel";

    public static CosmereRecord Record(string id, string kind, string fields = "{}") => new(
        id, kind, id, [], 1, [], JsonDocument.Parse(fields).RootElement, "", []);

    public static CosmereRecord Levels { get; } = Record("levels", LevelTable.Kind, """
        {"levels":[
          {"tier":"1","characterLevel":"1","attributePoints":"9 attribute points","healthGained":"7 + STR health","maximumSkillRank":"2","skillRanks":"3 skill ranks (+1 from starting path)","talentsGained":"1 talent from starting path"},
          {"tier":"1","characterLevel":"2","attributePoints":"—","healthGained":"+4 health","maximumSkillRank":"2","skillRanks":"+2 skill ranks","talentsGained":"+1 talent"},
          {"tier":"2","characterLevel":"3","attributePoints":"+1 attribute point","healthGained":"+3 + STR health","maximumSkillRank":"3","skillRanks":"+2 skill ranks","talentsGained":"+1 talent"},
          {"tier":"3","characterLevel":"4+","attributePoints":"—","healthGained":"+1 health","maximumSkillRank":"3","skillRanks":"Either +1 skill rank or +1 talent","talentsGained":"Either +1 skill rank or +1 talent"}]}
        """);

    public const string Walk = "talent.walk";
    public const string Sail = "talent.sail";
    public const string SturdyAtSea = "talent.sturdy-at-sea";
    public const string Steady = "talent.steady";
    public const string Oath = "talent.oath";
    public const string RiverSong = "talent.river-song";
    public const string Spark = "talent.spark";
    public const string Sparkle = "talent.sparkle";
    public const string Ember = "talent.ember";
    public const string Bell = "talent.bell";
    public const string RoundOne = "talent.round-one";
    public const string RoundTwo = "talent.round-two";
    public const string RiverFolk = "ancestry.river";
    public const string HillFolk = "ancestry.hill";

    private static CosmereRecord Talent(string id, string name, string tree, string links = "[]", string skills = "[]", string other = "[]") =>
        Record(id, HeroRecords.Talent, $$$"""{"tree":"{{{tree}}}","prerequisites":{"talents":{{{links}}},"skills":{{{skills}}},"other":{{{other}}}}}""") with { Name = name };

    private static readonly CosmereRecord[] Talents =
    [
        Talent(Walk, "First Step (Walker Key)", "Walker"),
        Talent(Sail, "Set Sail (Sailor Key)", "Sailor"),
        Talent(Sturdy, "Sturdy", "Hills", """[["First Step"]]"""),
        Talent(SturdyAtSea, "Sturdy", "Waves", """[["Set Sail"]]"""),
        Talent(Calm, "Calm", "Hills", """[["Sturdy","Learned"]]""", """[{"skill":"Climbing","rank":3}]"""),
        Talent(Learned, "Learned", "Hills", """[["First Step"]]""",
            """[{"anyOf":[{"skill":"Climbing","rank":3},{"skill":"Riddles","rank":1}]}]"""),
        Talent(Guarded, "Guarded", "Hills", """[["First Step"]]""", other: """["Level 3+","Have a dog"]"""),
        Talent(RoundOne, "Round One", "Hills", """[["Round Two","Sturdy"]]"""),
        Talent(RoundTwo, "Round Two", "Hills", """[["Round One"]]"""),
        Talent(Oath, "Oath", "Hills", """[["First Step"]]""", other: """["Say the First Words"]"""),
        Talent(RiverSong, "River Song", "River", other: """["River folk"]"""),
        Talent(Spark, "Spark (Spark Key)", "Spark", other: """["no other spark"]"""),
        Talent(Sparkle, "Sparkle", "Spark", """[["Spark"]]"""),
        Talent(Bell, "Bell (Bell Key)", "Bell", other: """["no other spark"]"""),
        Talent(Ember, "Ember", "Fire", other: """["Fire power"]"""),
        Talent(Steady, "Steady", "Waves", """[["Set Sail"]]""", """[{"skill":"Willpower","rank":3}]"""),
    ];

    public const string Weary = "condition.weary";
    public const string Dizzy = "condition.dizzy";

    /// <summary>A plot die of four faces (two Complications with 1 and 3, a blank, an Opportunity) and an injury table of its own.</summary>
    public static PlayRules Play { get; } = new(
        [new(PlotKind.Complication, 1), new(PlotKind.Complication, 3), new(PlotKind.Blank), new(PlotKind.Opportunity)], 19, 2,
        [new("breathe", "Breathe", new("", "You get 2 focus."), 2), new("cheer", "Cheer", new("", "Someone smiles."))],
        [new("stumble", "Stumble", new("", "You lose 1 focus."), -1), new("rain", "Rain", new("", "It rains."))],
        Weary, "Riddles",
        new(4, 4,
        [
            new("gone", null, "Gone", InjuryEnd.Death, new("", "")),
            new("lasting", -3, "Lasting", InjuryEnd.Never, new("", "")),
            new("deep", 2, "Deep", InjuryEnd.Days, new("", ""), 2, 4),
            new("scratch", 9, "Scratch", InjuryEnd.LongRest, new("", "")),
        ],
        [
            new(1, 2, "Weary [−2]", new("", ""), Weary, 2), new(3, 3, "Dizzy", new("", ""), Dizzy),
            new(4, 4, "A sore thumb", new("", "")),
        ]), []);

    /// <summary>A table of three rows; a party of four has the marks 4 (Calm), 8 (Rough) and 12 (Wild).</summary>
    public static DndMcpAICsharpFun.Features.Cosmere.Fights.FightRules Fight { get; } = new(
        [new(1, 2, 4, 10, new("", "")), new(0, 1, 2, 5, new("", "")), new(-1, 0.5m, 1, 2.5m, new("", ""))],
        [new("Calm", 1, new("", "")), new("Rough", 2, new("", "")), new("Wild", 3, new("", ""))],
        new(2, 3, 1),
        new([new("soak", true, new("", "")), new("chill", false, new("", ""))], 1, "cheer", "Climbing",
            [new(0, 1, 1, "soak", new("", "")), new(3, 1, 4, "soak", new("", ""))]),
        []);

    public static DndMcpAICsharpFun.Features.Cosmere.Scenes.SceneNumbers Scenes { get; } = new(
        [new("Fair", 1, new("", "")), new("Strong", 3, new("", ""))],
        [new("Short", 2, 1, new("", "")), new("Open", null, 3, new("", ""))]);

    public static HeroRulebook Book { get; } = new(
        new HeroRules(
            [
                new("Level 3+", Level: 3), new("Have a dog", ByGm: true), new("Say the First Words", Ideals: 1),
                new("River folk", Ancestries: [RiverFolk]), new("no other spark", OnlyPathOf: PathKind.Metalborn),
                new("Fire power", Power: "Fire"),
            ],
            [new("", "Say the First Words")],
            new HeroCreation(9, 3, 4, 1, CosmereAttribute.Intellect, []),
            [
                new(HillFolk, [], [new([1, 3], FromOwnTree: false, FromHeroicPaths: true)], []),
                new(RiverFolk, [RiverSong], [new([3], FromOwnTree: true, FromHeroicPaths: true)], [], Tree: "River"),
            ],
            [
                new("Walker", PathKind.Heroic, Walk, ["Walker", "Hills"], CanStart: true, [], "Climbing"),
                new("Sailor", PathKind.Heroic, Sail, ["Sailor", "Waves"], CanStart: true, [], "Riddles"),
                new("Spark", PathKind.Metalborn, Spark, ["Spark"], CanStart: true, []),
                new("Bell", PathKind.Metalborn, Bell, ["Bell"], CanStart: false, []),
            ],
            [
                new(CosmereNumber.PhysicalDefense, 8, [CosmereAttribute.Strength, CosmereAttribute.Speed], new("", "")),
                new(CosmereNumber.Focus, 3, [CosmereAttribute.Willpower], new("", "")),
                new(CosmereNumber.Investiture, 1, [CosmereAttribute.Awareness, CosmereAttribute.Presence], new("", ""),
                    HigherOf: true, Unlocked: true),
            ],
            [
                new(CosmereNumber.Movement, CosmereAttribute.Speed, "", [new(0, "10 paces", "", 10), new(2, "15 paces", "", 15)]),
                new(CosmereNumber.Senses, CosmereAttribute.Awareness, "", [new(0, "near", "", 3), new(3, "Sees everything", "")]),
                new(CosmereNumber.RecoveryDie, CosmereAttribute.Willpower, "", [new(0, "1d4", ""), new(2, "1d6", "")]),
            ],
            [
                new([Sturdy], "", Numbers: [new(CosmereNumber.Health, 2, Per.Level), new(CosmereNumber.Movement, 5)]),
                new([Calm], "", Numbers: [new(CosmereNumber.Focus, 1, Per.Tier)]),
                new([Glow], "", Unlocks: CosmereNumber.Investiture),
                new([Glow], "", Skills: [new("Glowing", CosmereAttribute.Presence)], AfterIdeal: 1),
                new([Learned], "", Study: new(1, 1, [CosmereAttribute.Intellect])),
                new([Learned], "", Expertises: [new([ExpertiseKind.Utility], "Kites")]),
                new([Guarded], "Behind a wall you are safer.", Conditional: true, Numbers: [new(CosmereNumber.PhysicalDefense, 9)]),
                new([Spark], "", Powers: [new(["Fire", "Frost"], Choose: 1)]),
                new([BarkForm], "", Attributes: [new(CosmereAttribute.Strength, 1)],
                    Numbers: [new(CosmereNumber.Deflect, 2, InsteadOfArmor: true)]),
            ],
            Play, Fight, Scenes),
        LevelTable.Of(Levels),
        [new("Climbing", CosmereAttribute.Strength), new("Riddles", CosmereAttribute.Intellect)],
        Talents.Concat(
        [
            Record(LeatherCoat, HeroRecords.Armor, """{"deflectValue":"1"}""") with { Name = "Coat" },
            Record(Weary, HeroRecords.Condition) with { Name = "Weary", Text = "Your tests get worse." },
            Record(Dizzy, HeroRecords.Condition) with { Name = "Dizzy", Text = "The world turns." },
            Record(PlateCoat, HeroRecords.Armor, """{"deflectValue":"3"}""") with { Name = "Plate Coat" },
            Record(HillFolk, HeroRecords.Ancestry), Record(RiverFolk, HeroRecords.Ancestry),
            Record(Oar, HeroRecords.Weapon, """{"damage":"1d6 soak","skill":"Riddles or Climbing"}""") with { Name = "Oar" },
            Record(TravelKit, HeroRecords.Kit, """
                {"weapons":"One oar","armor":"A plate coat and a coat","equipment":"A bag with rope (10 feet, wet), 5 candles, and a kite",
                 "money":"A pouch containing 3d6 shells Era 1 or 10 × 3d6 shells Era 2",
                 "additionalExpertise":"You gain the Knots utility expertise. If you already have it, choose another."}
                """),
        ]).ToDictionary(r => r.Id));

    /// <summary>The book as its entries, as the reader writes them.</summary>
    public static IReadOnlyList<CosmereRecord> Entries { get; } =
    [
        .. Book.Records.Values, Levels,
        .. Book.Skills.Select(s => Record("skill." + s.Name, HeroRecords.Skill, $$"""{"attribute":"{{s.Attribute}}"}""") with { Name = s.Name }),
    ];

    /// <summary>A new hero with everything chosen: nine points, three ranks and the path's own, one cultural expertise and
    /// one for the point of Intellect.</summary>
    public static CosmereSheet Whole() => Hero() with
    {
        Ancestry = HillFolk,
        StartingPath = "Walker",
        SkillRanks = new Dictionary<string, int> { ["Climbing"] = 2, ["Riddles"] = 2 },
        Talents = [new(Walk, 1), new(Sail, 1)],
        Expertises = [new(ExpertiseKind.Cultural, "Islands"), new(ExpertiseKind.Weapon, "Oars")],
    };

    public static CosmereSheet Hero(int level = 1, params string[] talents) => new()
    {
        Level = level,
        Attributes = new Dictionary<CosmereAttribute, int>
        {
            [CosmereAttribute.Strength] = 2,
            [CosmereAttribute.Speed] = 1,
            [CosmereAttribute.Intellect] = 1,
            [CosmereAttribute.Willpower] = 2,
            [CosmereAttribute.Awareness] = 3,
        },
        SkillRanks = new Dictionary<string, int> { ["Climbing"] = 2 },
        Talents = [.. talents.Select(t => new TakenTalent(t, 1))],
    };
}