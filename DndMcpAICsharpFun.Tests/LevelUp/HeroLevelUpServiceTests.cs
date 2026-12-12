using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Tests.Persistence;

using Xunit;

namespace DndMcpAICsharpFun.Tests.LevelUp;

[Collection("postgres")]
public sealed class HeroLevelUpServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System);
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System);
    private readonly SwitchableData _data = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>Fighter from the real canonical books; can be told to fail like a downed Qdrant.</summary>
    private sealed class SwitchableData : IClassDataSource
    {
        public bool Down { get; set; }

        private readonly Dictionary<DndVersion, ClassData> _fighters = new()
        {
            [DndVersion.Edition2014] = Load("phb14", DndVersion.Edition2014),
            [DndVersion.Edition2024] = Load("phb24", DndVersion.Edition2024),
        };

        private static ClassData Load(string book, DndVersion edition)
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "books", "canonical"))) dir = dir.Parent;
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir!.FullName, "books", "canonical", $"{book}.json")));
            var e = doc.RootElement.GetProperty("entities").EnumerateArray()
                .First(x => x.GetProperty("type").GetString() == "Class" && x.GetProperty("name").GetString() == "Fighter");
            return new ClassData("Fighter", edition, e.GetProperty("fields").Deserialize<ClassFields>()!, []);
        }

        public Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct)
        {
            if (Down) throw new InvalidOperationException("Qdrant is down");
            return Task.FromResult(className == "Fighter" ? _fighters[edition] : null);
        }

        public Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<SubclassFields?>(null);

        public Task<IReadOnlyList<CitedOption>> OptionsAsync(
            ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<CitedOption>>(kind == ChoiceListKind.Feat
                ? [new("feat.tough", "Tough", "PHB", "Level 4+")]
                : kind == ChoiceListKind.FightingStyle ? [new("fs.defense", "Defense", "PHB")] : []);
    }

    private HeroLevelUpService Service() => new(new LevelUpEngine(_data, new LevelUpPlanner()), _heroes);

    private static CharacterSheet CampaignFighter(int level)
    {
        var s = new CharacterSheet { Strength = 15, Dexterity = 10, Constitution = 14, Intelligence = 10, Wisdom = 10, Charisma = 10 };
        s.SetSingleClass("Fighter", "Champion", level);
        s.MaxHitPoints = 44;
        return s;
    }

    private async Task<long> CampaignHeroAsync(CharacterSheet sheet, long userId = 1)
    {
        var campaignId = await _campaigns.CreateAsync(userId, "C", "d", edition: DndVersion.Edition2014);
        var id = await _heroes.CreateAsync(campaignId, "Sir Test");
        await _heroes.SaveSnapshotAsync(id, 1, "Imported", sheet);
        return id;
    }

    private async Task<long> PracticeHeroAsync(long userId = 1)
    {
        var sheet = new CharacterSheet
        {
            BaseScores = new AbilityScores(15, 13, 14, 8, 12, 10),
            Origin = new HeroOrigin { Species = "Human", Background = "Soldier" },
        };
        var step = new LevelStep
        {
            Level = 1, Class = "Fighter", ClassLevel = 1,
            Choices = new() { ["skills"] = "Acrobatics,Perception", ["fightingStyle"] = "Defense" },
        };
        var engine = new LevelUpEngine(_data, new LevelUpPlanner());
        var made = (await engine.ApplyStepAsync(sheet, step, DndVersion.Edition2014, Ct)).Sheet;
        return await _heroes.CreatePracticeAsync(userId, "Practice", DndVersion.Edition2014, made, "Level 1 (Fighter 1)");
    }

    [Fact]
    public async Task Commit_SavesOneSnapshotPerLevel()
    {
        var id = await PracticeHeroAsync();
        var service = Service();

        var plan2 = await service.NextAsync(id, 1, Ct);
        plan2!.Level.Should().Be(2);
        var two = await service.CommitStepAsync(id, 1, new LevelStep { Class = "Fighter" }, Ct);
        two.Sheet.Level.Should().Be(2);

        var plan3 = await service.NextAsync(id, 1, Ct);
        plan3!.Level.Should().Be(3);
        await service.CommitStepAsync(id, 1,
            new LevelStep { Class = "Fighter", Choices = plan3.Choices.ToDictionary(c => c.Key, _ => "Champion") }, Ct);

        var snaps = await _heroes.GetSnapshotsAsync(id);
        snaps.Select(s => s.SessionLabel).Should().BeEquivalentTo(
            "Level 1 (Fighter 1)", "Level 2 (Fighter 2)", "Level 3 (Fighter 3)");
        (await _heroes.GetForUserAsync(id, 1))!.Value.Hero.LatestSnapshot!.Sheet.LevelHistory.Should().HaveCount(3);
    }

    [Fact]
    public async Task Commit_EngineThrows_NothingSaved()
    {
        var id = await PracticeHeroAsync();
        _data.Down = true;

        var act = () => Service().CommitStepAsync(id, 1, new LevelStep { Class = "Fighter" }, Ct);

        await act.Should().ThrowAsync<InvalidOperationException>();
        (await _heroes.GetSnapshotsAsync(id)).Should().ContainSingle();
    }

    [Fact]
    public async Task Commit_RefusedPick_NothingSaved()
    {
        var id = await CampaignHeroAsync(CampaignFighter(3));

        var act = () => Service().CommitStepAsync(id, 1,
            new LevelStep { Class = "Fighter", Choices = new() { ["asi"] = "STR+3" } }, Ct);

        await act.Should().ThrowAsync<ArgumentException>();
        (await _heroes.GetSnapshotsAsync(id)).Should().HaveCount(2); // created + imported, no level
    }

    [Fact]
    public async Task Next_AtLevel20_ReturnsNull()
    {
        var id = await CampaignHeroAsync(CampaignFighter(20));

        (await Service().NextAsync(id, 1, Ct)).Should().BeNull();
    }

    [Fact]
    public async Task CampaignHero_FirstUse_CreatesBaselineFromCurrentSheet()
    {
        var id = await CampaignHeroAsync(CampaignFighter(5));
        var service = Service();

        var plan = await service.NextAsync(id, 1, Ct);
        plan!.Level.Should().Be(6);
        plan.Choices.Should().Contain(c => c.Key == "asi");
        var result = await service.CommitStepAsync(id, 1,
            new LevelStep { Class = "Fighter", Choices = new() { ["asi"] = "STR+2" } }, Ct);

        var saved = (await _heroes.GetForUserAsync(id, 1))!.Value.Hero.LatestSnapshot!.Sheet;
        saved.Level.Should().Be(6);
        saved.Strength.Should().Be(17);
        saved.MaxHitPoints.Should().Be(44 + 8);
        saved.Baseline.Should().NotBeNull();
        saved.Baseline!.Level.Should().Be(5);
        saved.Baseline.MaxHitPoints.Should().Be(44);
        saved.LevelHistory.Should().ContainSingle();
        result.Sheet.Level.Should().Be(6);
        (await _heroes.GetSnapshotsAsync(id)).Select(s => s.SessionLabel).Should().Contain("Level 6 (Fighter 6)");
    }

    [Fact]
    public async Task Commit_Asi_FeatWithAbilityBump_IsRecorded()
    {
        var id = await CampaignHeroAsync(CampaignFighter(3));

        await Service().CommitStepAsync(id, 1,
            new LevelStep { Class = "Fighter", Choices = new() { ["asi"] = "feat:Tough|CON+1" } }, Ct);

        var saved = (await _heroes.GetForUserAsync(id, 1))!.Value.Hero.LatestSnapshot!.Sheet;
        saved.Features.Select(f => f.Name).Should().Contain("Tough");
        saved.Constitution.Should().Be(15);
    }

    [Fact]
    public async Task Commit_Asi_CapsAbilityTotalAt20()
    {
        var sheet = CampaignFighter(3);
        sheet.Strength = 19;
        var id = await CampaignHeroAsync(sheet);

        await Service().CommitStepAsync(id, 1,
            new LevelStep { Class = "Fighter", Choices = new() { ["asi"] = "STR+2" } }, Ct);

        (await _heroes.GetForUserAsync(id, 1))!.Value.Hero.LatestSnapshot!.Sheet.Strength.Should().Be(20);
    }

    [Fact]
    public async Task OtherUser_Unauthorized()
    {
        var id = await PracticeHeroAsync(userId: 1);
        var service = Service();

        await ((Func<Task>)(() => service.NextAsync(id, 2, Ct))).Should().ThrowAsync<UnauthorizedAccessException>();
        await ((Func<Task>)(() => service.CommitStepAsync(id, 2, new LevelStep { Class = "Fighter" }, Ct)))
            .Should().ThrowAsync<UnauthorizedAccessException>();
        (await _heroes.GetSnapshotsAsync(id)).Should().ContainSingle();
    }
}
