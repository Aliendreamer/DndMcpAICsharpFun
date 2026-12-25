using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>Numbers the books print that the engine works out: level 20 capstones, Tough on an imported hero and the
/// attunement limit.</summary>
public sealed class LevelUpNumberRulesTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static CharacterSheet Imported(string cls, string subclass, int level, int score = 18)
    {
        var baseline = new CharacterSheet
        {
            Strength = score, Dexterity = score, Constitution = score, Intelligence = 10, Wisdom = score, Charisma = 10,
            MaxHitPoints = 40,
        };
        baseline.SetSingleClass(cls, subclass, level);
        var sheet = new CharacterSheet
        {
            Strength = score, Dexterity = score, Constitution = score, Intelligence = 10, Wisdom = score, Charisma = 10,
            MaxHitPoints = 40,
        };
        sheet.SetSingleClass(cls, subclass, level);
        sheet.Baseline = baseline;
        return sheet;
    }

    private static async Task<CharacterSheet> NextLevelAsync(
        CharacterSheet sheet, string cls, DndVersion edition, MulticlassEngineTests.FakeClassData? data = null,
        params (string Key, string Value)[] choices)
    {
        var step = new LevelStep { Class = cls };
        foreach (var (k, v) in choices) step.Choices[k] = v;
        return (await new LevelUpEngine(data ?? new MulticlassEngineTests.FakeClassData(), new LevelUpPlanner())
            .ApplyStepAsync(sheet, step, edition, Ct)).Sheet;
    }

    // phb14 Primal Champion: "+4, maximum 24"; phb24: "+4, to a maximum of 25".
    [Theory]
    [InlineData(DndVersion.Edition2014, 18, 22)]
    [InlineData(DndVersion.Edition2014, 22, 24)]
    [InlineData(DndVersion.Edition2024, 22, 25)]
    public async Task PrimalChampion_RaisesStrengthAndConstitution(DndVersion edition, int before, int after)
    {
        var sheet = await NextLevelAsync(Imported("Barbarian", "Path of the Berserker", 19, before), "Barbarian", edition);

        sheet.Strength.Should().Be(after);
        sheet.Constitution.Should().Be(after);
        sheet.Dexterity.Should().Be(before);
    }

    // phb24 Body and Mind: "Dexterity and Wisdom scores increase by 4, to a maximum of 25". 2014 has no such feature.
    [Theory]
    [InlineData(DndVersion.Edition2024, 22)]
    [InlineData(DndVersion.Edition2014, 18)]
    public async Task BodyAndMind_IsThe2024MonksOnly(DndVersion edition, int after)
    {
        var sheet = await NextLevelAsync(Imported("Monk", "Way of the Open Hand", 19), "Monk", edition);

        sheet.Dexterity.Should().Be(after);
        sheet.Wisdom.Should().Be(after);
        sheet.Strength.Should().Be(18);
    }

    // phb14/phb24 Tough: "twice your level when you gain this feat", then 2 per level.
    [Fact]
    public async Task ToughFirstTakenByAnImportedHero_CountsEveryLevel()
    {
        static async Task<int> LevelSixHpAsync(bool withBonus)
        {
            var data = new MulticlassEngineTests.FakeClassData();
            if (withBonus) data.HpBonuses[(EntityType.Feat, "Tough")] = new HpPerLevel(2, "character");
            var five = await NextLevelAsync(Imported("Fighter", "Champion", 4), "Fighter", DndVersion.Edition2014, data);
            return (await NextLevelAsync(five, "Fighter", DndVersion.Edition2014, data, ("asi", "feat:Tough"))).MaxHitPoints;
        }

        (await LevelSixHpAsync(true) - await LevelSixHpAsync(false)).Should().Be(12);
    }

    // tce Artificer: four at level 10, five at 14, six at 18. phb24 Thief (Use Magic Device, level 13): four.
    [Fact]
    public async Task AttunementLimit_FollowsTheClass()
    {
        (string Class, string Subclass, int Level, DndVersion Edition, int Limit)[] rows =
        [
            ("Artificer", "", 9, DndVersion.Edition2014, 3), ("Artificer", "", 10, DndVersion.Edition2014, 4),
            ("Artificer", "", 14, DndVersion.Edition2014, 5), ("Artificer", "", 18, DndVersion.Edition2014, 6),
            ("Rogue", "Thief", 13, DndVersion.Edition2024, 4), ("Rogue", "Thief", 12, DndVersion.Edition2024, 3),
            ("Rogue", "Thief", 13, DndVersion.Edition2014, 3),
        ];

        using var _ = new AssertionScope();
        foreach (var (cls, subclass, level, edition, limit) in rows)
        {
            var data = new MulticlassEngineTests.FakeClassData();
            var sheet = new CharacterSheet();
            sheet.SetSingleClass(cls, subclass, level);
            for (var i = 1; i <= 7; i++)
            {
                var name = $"Ring {i}";
                data.MagicItems[(edition, name)] = MagicItemBonuses.From(name,
                    System.Text.Json.JsonDocument.Parse("""{"reqAttune":true}""").RootElement)!;
                sheet.Equipment.Add(name);
            }
            var engine = new LevelUpEngine(data, new LevelUpPlanner());

            var attuned = 0;
            foreach (var item in sheet.EquipmentNames)
            {
                if (await engine.AttuneErrorAsync(sheet, item, edition, Ct) is not null) break;
                sheet.AttunedItems.Add(item);
                attuned++;
            }

            attuned.Should().Be(limit, $"{cls} {subclass} {level} in {edition}");
        }
    }
}
