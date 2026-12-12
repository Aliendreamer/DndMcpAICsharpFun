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
public sealed class HeroCreationServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>Fighter from the real canonical books; the options lists are hand-written.</summary>
    private sealed class FakeClassData : IClassDataSource
    {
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

        public Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct) =>
            Task.FromResult(className == "Fighter" ? _fighters[edition] : null);

        public Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<SubclassFields?>(null);

        public Task<IReadOnlyList<CitedOption>> OptionsAsync(
            ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<CitedOption>>(kind == ChoiceListKind.FightingStyle
                ? [new("fs.defense", "Defense", "PHB")]
                : []);
    }

    private sealed class FakeOrigins : IOriginData
    {
        public Task<SpeciesInfo?> GetSpeciesAsync(string name, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<SpeciesInfo?>(new SpeciesInfo(name, new Dictionary<string, int>(), 0, [], ["Common"], [], ["Darkvision"]));

        public Task<IReadOnlyList<string>> SubraceNamesAsync(string species, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<string>>([]);

        public Task<SpeciesInfo?> GetSubraceAsync(string name, string species, CancellationToken ct) =>
            Task.FromResult<SpeciesInfo?>(null);

        public Task<BackgroundInfo?> GetBackgroundAsync(string name, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<BackgroundInfo?>(new BackgroundInfo(name, ["Athletics", "Intimidation"], ["Gaming Set"], [], "Military Rank"));
    }

    private HeroCreationService Service()
    {
        var data = new FakeClassData();
        return new HeroCreationService(new LevelUpEngine(data, new LevelUpPlanner()), data, new FakeOrigins(), _heroes);
    }

    private static NewHeroInput Input(
        DndVersion edition = DndVersion.Edition2014, string name = "Brienne", string background = "Soldier",
        string method = "array", AbilityScores? scores = null, Dictionary<string, int>? increases = null)
        => new(name, edition, "Human", background, "Fighter", method,
            scores ?? new AbilityScores(15, 13, 14, 8, 12, 10), increases ?? [], false,
            new Dictionary<string, string> { ["skills"] = "Acrobatics,Perception", ["fightingStyle"] = "Defense" });

    [Fact]
    public async Task Create_PointBuyOverBudget_ReturnsErrorAndSavesNothing()
    {
        var result = await Service().CreateAsync(1, Input(method: "pointbuy", scores: new AbilityScores(15, 15, 15, 15, 8, 8)), Ct);

        result.HeroId.Should().BeNull();
        result.Error.Should().Contain("over");
        (await _heroes.GetAllByUserAsync(1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Create_2024Background_AppliesIncreases_KeepsBaseScores()
    {
        var scores = new AbilityScores(15, 13, 14, 8, 12, 10);
        var input = Input(DndVersion.Edition2024, background: "Soldier", scores: scores,
            increases: new() { ["str"] = 2, ["dex"] = 1 });

        var result = await Service().CreateAsync(1, input, Ct);

        result.Error.Should().BeNull();
        var hero = (await _heroes.GetForUserAsync(result.HeroId!.Value, 1))!.Value;
        hero.Edition.Should().Be(DndVersion.Edition2024);
        var sheet = hero.Hero.LatestSnapshot!.Sheet;
        sheet.BaseScores.Should().Be(scores);
        sheet.Strength.Should().Be(17);
        sheet.Dexterity.Should().Be(14);
        sheet.Origin!.Increases.Should().ContainKey("STR").WhoseValue.Should().Be(2);
        sheet.Origin.OriginFeat.Should().Be("Savage Attacker");
    }

    [Fact]
    public async Task Create_Fighter_SavesLevel1WithHp()
    {
        var result = await Service().CreateAsync(1, Input(), Ct);

        result.Error.Should().BeNull();
        var hero = (await _heroes.GetForUserAsync(result.HeroId!.Value, 1))!.Value;
        hero.Hero.CampaignId.Should().BeNull();
        var sheet = hero.Hero.LatestSnapshot!.Sheet;
        sheet.Level.Should().Be(1);
        sheet.MaxHitPoints.Should().Be(12); // d10 + CON 14 (+2)
        sheet.CurrentHitPoints.Should().Be(12);
        sheet.LevelHistory.Should().ContainSingle();
        sheet.Origin!.Skills.Should().Contain("Athletics");
        (await _heroes.GetSnapshotsAsync(result.HeroId.Value)).Should().ContainSingle()
            .Which.SessionLabel.Should().Be("Level 1 (Fighter 1)");
    }

    [Fact]
    public async Task Create_MissingName_Error()
    {
        var result = await Service().CreateAsync(1, Input(name: "  "), Ct);

        result.HeroId.Should().BeNull();
        result.Error.Should().NotBeNullOrEmpty();
        (await _heroes.GetAllByUserAsync(1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Create_ClassNotInCorpus_ErrorAndNothingSaved()
    {
        var input = Input() with { Class = "Blood Hunter" };

        var result = await Service().CreateAsync(1, input, Ct);

        result.Error.Should().Contain("not in the 2014 books on file");
        (await _heroes.GetAllByUserAsync(1)).Should().BeEmpty();
    }
}
