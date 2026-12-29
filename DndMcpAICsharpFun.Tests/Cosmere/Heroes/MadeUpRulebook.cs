using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;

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

    public static CosmereRecord Record(string id, string kind, string fields = "{}") => new(
        id, kind, id, [], 1, [], JsonDocument.Parse(fields).RootElement, "", []);

    public static CosmereRecord Levels { get; } = Record("levels", LevelTable.Kind, """
        {"levels":[
          {"tier":"1","characterLevel":"1","attributePoints":"9 attribute points","healthGained":"7 + STR health","maximumSkillRank":"2","skillRanks":"3 skill ranks (+1 from starting path)","talentsGained":"1 talent from starting path"},
          {"tier":"1","characterLevel":"2","attributePoints":"—","healthGained":"+4 health","maximumSkillRank":"2","skillRanks":"+2 skill ranks","talentsGained":"+1 talent"},
          {"tier":"2","characterLevel":"3","attributePoints":"+1 attribute point","healthGained":"+3 + STR health","maximumSkillRank":"3","skillRanks":"+2 skill ranks","talentsGained":"+1 talent"},
          {"tier":"3","characterLevel":"4+","attributePoints":"—","healthGained":"+1 health","maximumSkillRank":"3","skillRanks":"Either +1 skill rank or +1 talent","talentsGained":"Either +1 skill rank or +1 talent"}]}
        """);

    public static HeroRulebook Book { get; } = new(
        new HeroRules(
            [new("", "Say the First Words")],
            new HeroCreation(9, 3, 4, 1, CosmereAttribute.Intellect, []),
            [], [],
            [
                new(CosmereNumber.PhysicalDefense, 8, [CosmereAttribute.Strength, CosmereAttribute.Speed], new("", "")),
                new(CosmereNumber.Focus, 3, [CosmereAttribute.Willpower], new("", "")),
                new(CosmereNumber.Investiture, 1, [CosmereAttribute.Awareness, CosmereAttribute.Presence], new("", ""),
                    HigherOf: true, Unlocked: true),
            ],
            [
                new(CosmereNumber.Movement, CosmereAttribute.Speed, "", [new(0, "10 paces", "", 10), new(2, "15 paces", "", 15)]),
                new(CosmereNumber.Senses, CosmereAttribute.Awareness, "", [new(0, "near", "", 3), new(3, "Sees everything", "")]),
            ],
            [
                new([Sturdy], "", Numbers: [new(CosmereNumber.Health, 2, Per.Level), new(CosmereNumber.Movement, 5)]),
                new([Calm], "", Numbers: [new(CosmereNumber.Focus, 1, Per.Tier)]),
                new([Glow], "", Unlocks: CosmereNumber.Investiture),
                new([Glow], "", Skills: [new("Glowing", CosmereAttribute.Presence)], AfterIdeal: 1),
                new([Learned], "", Study: new(1, 1, [CosmereAttribute.Intellect])),
                new([Learned], "", Expertises: [new([ExpertiseKind.Utility], "Kites")]),
                new([Guarded], "Behind a wall you are safer.", Conditional: true, Numbers: [new(CosmereNumber.PhysicalDefense, 9)]),
                new([BarkForm], "", Attributes: [new(CosmereAttribute.Strength, 1)],
                    Numbers: [new(CosmereNumber.Deflect, 2, InsteadOfArmor: true)]),
            ]),
        LevelTable.Of(Levels),
        [new("Climbing", CosmereAttribute.Strength), new("Riddles", CosmereAttribute.Intellect)],
        new[]
        {
            Record(LeatherCoat, "armor", """{"deflectValue":"1"}"""), Record(PlateCoat, "armor", """{"deflectValue":"3"}"""),
        }.ToDictionary(r => r.Id));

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