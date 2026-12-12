using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>Extra hit points per level from the books' hand-added hpPerLevel field (Tough, Dwarven Toughness, Hill Dwarf,
/// Draconic Bloodline).</summary>
public sealed class HpPerLevelTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static LevelStep Step(int level, string cls, params (string Key, string Value)[] choices)
    {
        var step = new LevelStep { Level = level, Class = cls };
        foreach (var (k, v) in choices) step.Choices[k] = v;
        return step;
    }

    private static CharacterSheet Practice(string species, params LevelStep[] history)
    {
        var s = new CharacterSheet
        {
            BaseScores = new AbilityScores(15, 10, 14, 10, 10, 13),
            Origin = new HeroOrigin { Species = species, Background = "Soldier" },
        };
        s.LevelHistory.AddRange(history);
        return s;
    }

    private static async Task<int> HpAsync(
        CharacterSheet sheet, params ((EntityType Type, string Name) Key, HpPerLevel Bonus)[] bonuses)
    {
        var data = new MulticlassEngineTests.FakeClassData();
        foreach (var (key, bonus) in bonuses) data.HpBonuses[key] = bonus;
        var result = await new LevelUpEngine(data, new LevelUpPlanner()).ReplayAsync(sheet, DndVersion.Edition2014, Ct);
        result.Dropped.Should().BeEmpty();
        result.Pending.Should().BeEmpty();
        return result.Sheet.MaxHitPoints;
    }

    private static CharacterSheet Fighter(int levels, string species = "Human", string feat = "Alert")
    {
        var steps = new List<LevelStep>
        {
            Step(1, "Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")),
            Step(2, "Fighter"),
            Step(3, "Fighter", ("subclass", "Champion")),
            Step(4, "Fighter", ("asi", $"feat:{feat}")),
            Step(5, "Fighter"),
            Step(6, "Fighter", ("asi", "STR+2")),
            Step(7, "Fighter"),
            Step(8, "Fighter", ("asi", "STR+2")),
        };
        return Practice(species, [.. steps.Take(levels)]);
    }

    [Fact]
    public async Task ToughTakenAtLevel4_OnALevel8Hero_AddsTwoForEveryLevel()
    {
        var plain = await HpAsync(Fighter(8, feat: "Tough"));
        var tough = await HpAsync(Fighter(8, feat: "Tough"),
            ((EntityType.Feat, "Tough"), new HpPerLevel(2, "character")));

        (tough - plain).Should().Be(16); // 2 x 8 levels, the four before the feat included
    }

    [Fact]
    public async Task AFeatWithoutTheField_AddsNothing()
    {
        var withOther = await HpAsync(Fighter(8, feat: "Alert"), ((EntityType.Feat, "Tough"), new HpPerLevel(2, "character")));
        var plain = await HpAsync(Fighter(8, feat: "Alert"));

        withOther.Should().Be(plain);
    }

    [Fact]
    public async Task HillDwarfSubrace_Level5_AddsOnePerLevel()
    {
        var species = "Dwarf (Hill Dwarf)";
        var plain = await HpAsync(Fighter(5, species));
        var dwarf = await HpAsync(Fighter(5, species), ((EntityType.Subrace, "Hill Dwarf"), new HpPerLevel(1, "character")));

        (dwarf - plain).Should().Be(5);
    }

    [Fact]
    public async Task DwarfSpecies2024Style_UsesTheRaceEntry()
    {
        var plain = await HpAsync(Fighter(3, "Dwarf"));
        var dwarf = await HpAsync(Fighter(3, "Dwarf"), ((EntityType.Race, "Dwarf"), new HpPerLevel(1, "character")));

        (dwarf - plain).Should().Be(3);
    }

    [Fact]
    public async Task DraconicSorcerer6_Fighter2_AddsOnePerSorcererLevelOnly()
    {
        var sheet = Practice("Human",
            Step(1, "Sorcerer", ("skills", "Arcana,Persuasion"), ("subclass", "Draconic Bloodline"),
                ("cantrips", "Cantrip 1,Cantrip 2,Cantrip 3,Cantrip 4"), ("spells", "Spell 1.1,Spell 1.2")),
            Step(2, "Sorcerer", ("spells", "Spell 1.3")),
            Step(3, "Sorcerer", ("metamagic", "Careful Spell,Quickened Spell")),
            Step(4, "Sorcerer", ("asi", "CHA+2")),
            Step(5, "Sorcerer"),
            Step(6, "Sorcerer"),
            Step(7, "Fighter", ("fightingStyle", "Defense")),
            Step(8, "Fighter"));
        var plain = await HpAsync(sheet);
        var draconic = await HpAsync(sheet, ((EntityType.Subclass, "Draconic Bloodline"), new HpPerLevel(1, "class")));

        (draconic - plain).Should().Be(6);
    }

    [Fact]
    public async Task ImportedDraconicSorcerer5_Level6_AddsOnlyTheNewLevel()
    {
        var baseline = new CharacterSheet { Strength = 10, Dexterity = 10, Constitution = 14, Intelligence = 10, Wisdom = 10, Charisma = 16 };
        baseline.SetSingleClass("Sorcerer", "Draconic Bloodline", 5);
        baseline.MaxHitPoints = 33;
        var hero = new CharacterSheet
        {
            Baseline = baseline, Strength = 10, Dexterity = 10, Constitution = 14, Intelligence = 10, Wisdom = 10, Charisma = 16,
        };
        hero.Classes = [.. baseline.Classes];

        async Task<int> LevelSixAsync(bool withBonus)
        {
            var data = new MulticlassEngineTests.FakeClassData();
            if (withBonus) data.HpBonuses[(EntityType.Subclass, "Draconic Bloodline")] = new HpPerLevel(1, "class");
            var step = Step(6, "Sorcerer");
            return (await new LevelUpEngine(data, new LevelUpPlanner())
                .ApplyStepAsync(hero, step, DndVersion.Edition2014, Ct)).Sheet.MaxHitPoints;
        }

        (await LevelSixAsync(true) - await LevelSixAsync(false)).Should().Be(1);
    }

    [Fact]
    public async Task OriginFeatPickedAtCreation_Tough_CountsForEveryLevel()
    {
        var sheet = Practice("Human", Step(1, "Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")),
            Step(2, "Fighter"), Step(3, "Fighter", ("subclass", "Champion")));
        sheet.Origin!.Features.Add(new CharacterFeature { Name = "Tough", Description = "Origin feat" });

        var plain = await HpAsync(sheet);
        var tough = await HpAsync(sheet, ((EntityType.Feat, "Tough"), new HpPerLevel(2, "character")));

        (tough - plain).Should().Be(6);
    }

    [Fact]
    public async Task ReplayingASavedSheet_DoesNotStackTheBonus()
    {
        var data = new MulticlassEngineTests.FakeClassData();
        data.HpBonuses[(EntityType.Feat, "Tough")] = new HpPerLevel(2, "character");
        var engine = new LevelUpEngine(data, new LevelUpPlanner());

        var first = (await engine.ReplayAsync(Fighter(8, feat: "Tough"), DndVersion.Edition2014, Ct)).Sheet;
        var again = (await engine.ReplayAsync(first, DndVersion.Edition2014, Ct)).Sheet;

        again.MaxHitPoints.Should().Be(first.MaxHitPoints);
        first.Derived!.MaxHitPoints.Should().Be(first.MaxHitPoints);
    }

    [Fact]
    public void HpPerLevel_IsReadFromTheFieldShape()
    {
        using var doc = JsonDocument.Parse("""{"hpPerLevel":{"amount":1,"per":"class"},"entries":[]}""");

        HpPerLevel.From(doc.RootElement).Should().Be(new HpPerLevel(1, "class"));
        HpPerLevel.From(JsonDocument.Parse("""{"entries":[]}""").RootElement).Should().BeNull();
    }
}
