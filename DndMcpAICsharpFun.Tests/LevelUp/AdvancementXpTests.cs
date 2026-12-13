using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>A hero's experience follows its level from the books' advancement table; a higher typed amount is kept.</summary>
public sealed class AdvancementXpTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static readonly IReadOnlyDictionary<int, int> Table2014 = new Dictionary<int, int> { [1] = 0, [2] = 300, [8] = 34000 };
    private static readonly IReadOnlyDictionary<int, int> Table2024 = new Dictionary<int, int> { [1] = 0, [2] = 300, [8] = 34000 };

    private static LevelStep Step(int level, params (string Key, string Value)[] choices)
    {
        var step = new LevelStep { Level = level, Class = "Fighter" };
        foreach (var (k, v) in choices) step.Choices[k] = v;
        return step;
    }

    private static CharacterSheet Fighter8(int xp = 0)
    {
        var s = new CharacterSheet
        {
            BaseScores = new AbilityScores(15, 10, 14, 10, 10, 13),
            Origin = new HeroOrigin { Species = "Human", Background = "Soldier" },
            ExperiencePoints = xp,
        };
        s.LevelHistory.AddRange([
            Step(1, ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")),
            Step(2), Step(3, ("subclass", "Champion")), Step(4, ("asi", "feat:Alert")),
            Step(5), Step(6, ("asi", "STR+2")), Step(7), Step(8, ("asi", "STR+2")),
        ]);
        return s;
    }

    private static MulticlassEngineTests.FakeClassData Data(bool withTables)
    {
        var data = new MulticlassEngineTests.FakeClassData();
        if (withTables)
        {
            data.Advancement[DndVersion.Edition2014] = Table2014;
            data.Advancement[DndVersion.Edition2024] = Table2024;
        }
        return data;
    }

    private static Task<ReplayResult> Replay(MulticlassEngineTests.FakeClassData data, CharacterSheet sheet, DndVersion edition) =>
        new LevelUpEngine(data, new LevelUpPlanner()).ReplayAsync(sheet, edition, Ct);

    [Theory]
    [InlineData(DndVersion.Edition2014)]
    [InlineData(DndVersion.Edition2024)]
    public async Task LevelEight_GetsTheTableXp(DndVersion edition)
    {
        var result = await Replay(Data(true), Fighter8(), edition);

        result.Sheet.Level.Should().Be(8);
        result.Sheet.ExperiencePoints.Should().Be(34000);
    }

    [Fact]
    public async Task ATypedHigherXp_IsKept_AndSurvivesAReplay()
    {
        var first = (await Replay(Data(true), Fighter8(40000), DndVersion.Edition2014)).Sheet;
        var again = (await Replay(Data(true), first, DndVersion.Edition2014)).Sheet;

        first.ExperiencePoints.Should().Be(40000);
        again.ExperiencePoints.Should().Be(40000);
    }

    [Fact]
    public async Task MissingAdvancementData_LeavesXpUnchanged()
    {
        var result = await Replay(Data(false), Fighter8(1234), DndVersion.Edition2014);

        result.Sheet.ExperiencePoints.Should().Be(1234);
    }

    [Fact]
    public async Task ALevelOneHero_GetsTheLevelOneXp()
    {
        var sheet = Fighter8();
        sheet.LevelHistory.RemoveRange(1, 7);

        var result = await Replay(Data(true), sheet, DndVersion.Edition2014);

        result.Sheet.Level.Should().Be(1);
        result.Sheet.ExperiencePoints.Should().Be(0);
    }

    [Fact]
    public void ParseAdvancement_ReadsLevelAndXpRows()
    {
        using var doc = JsonDocument.Parse("""{"advancement":[{"level":1,"xp":0,"proficiencyBonus":2},{"level":8,"xp":34000,"proficiencyBonus":3}]}""");

        var map = ClassDataSource.ParseAdvancement(doc.RootElement);

        map.Should().BeEquivalentTo(new Dictionary<int, int> { [1] = 0, [8] = 34000 });
        ClassDataSource.ParseAdvancement(JsonDocument.Parse("""{"entries":[]}""").RootElement).Should().BeNull();
    }
}
