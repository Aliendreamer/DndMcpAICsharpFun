using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.LevelUp;

[Collection("postgres")]
public sealed class HeroSummaryServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private PopularBuildRepository _repo = null!;
    private HeroSummaryService _svc = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _repo = new PopularBuildRepository(new TestDb(pg));
        _svc = new HeroSummaryService(_repo);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CharacterSheet Sheet(int con = 14, params (string Class, string Sub, int Level)[] classes)
    {
        var s = new CharacterSheet { Constitution = con, Charisma = 16, MaxHitPoints = 50 };
        s.Classes = [.. classes.Select(c => new ClassLevel { Class = c.Class, Subclass = c.Sub, Level = c.Level })];
        return s;
    }

    private static PopularBuild Build(string slug, string name, string edition, string[] classes, string how = "h") => new()
    {
        Slug = slug, Name = name, Edition = edition, Classes = [.. classes], Summary = "s", HowItWorks = how,
        SourceTitle = "t", SourceUrl = "https://example.com/x",
        CreatedAt = DateTimeOffset.UnixEpoch, UpdatedAt = DateTimeOffset.UnixEpoch,
    };

    [Fact]
    public async Task Fighter11_ThreeAttacks()
    {
        var sheet = Sheet(14, ("Fighter", "Champion", 11));
        sheet.Features = [new() { Name = "Extra Attack" }, new() { Name = "Extra Attack (2)" }];
        sheet.ArmorProficiencies = ["Light armor", "Medium armor", "Heavy armor", "Shields"];

        var summary = await _svc.BuildAsync(sheet, DndVersion.Edition2014, TestContext.Current.CancellationToken);

        summary.Facts.Should().Contain("Attacks per turn: 3");
        summary.Strengths.Should().Contain(s => s.StartsWith("Front-line fighter"));
    }

    [Fact]
    public async Task Paladin18_Aura30Feet_PlusChaMod()
    {
        var sheet = Sheet(14, ("Paladin", "Devotion", 18));
        sheet.Features = [new() { Name = "Aura of Protection" }];

        var summary = await _svc.BuildAsync(sheet, DndVersion.Edition2014, TestContext.Current.CancellationToken);

        summary.Facts.Should().Contain("Aura of Protection: +3 to saves within 30 ft");
        summary.Strengths.Should().Contain(s => s.StartsWith("Protects allies nearby"));
    }

    [Fact]
    public async Task Rogue9_Sneak5d6()
    {
        var sheet = Sheet(14, ("Rogue", "Thief", 9));

        var summary = await _svc.BuildAsync(sheet, DndVersion.Edition2014, TestContext.Current.CancellationToken);

        summary.Facts.Should().Contain("Sneak Attack: 5d6");
        summary.Strengths.Should().Contain(s => s.StartsWith("Big single hits"));
    }

    [Fact]
    public async Task LowCon_FragileWeakSpot()
    {
        var sheet = Sheet(8, ("Wizard", "Evocation", 3));

        var summary = await _svc.BuildAsync(sheet, DndVersion.Edition2014, TestContext.Current.CancellationToken);

        summary.WeakSpots.Should().Contain(s => s.StartsWith("Fragile: low Constitution"));
        summary.WeakSpots.Should().Contain(s => s.StartsWith("Needs protection"));
    }

    [Fact]
    public async Task Paladin6Warlock1Hexblade2014_MatchesHexadin()
    {
        var ct = TestContext.Current.CancellationToken;
        await _repo.AddAsync(Build("a-pal-lock", "Aaa Paladin Warlock", "2014", ["Paladin", "Warlock"]), ct);
        await _repo.AddAsync(Build("hexadin", "Hexadin", "2014", ["warlock", "paladin"], "Hexblade's Curse pairs with smites."), ct);
        await _repo.AddAsync(Build("hexadin24", "Hexadin 2024", "2024", ["Paladin", "Warlock"], "Hexblade"), ct);
        var sheet = Sheet(14, ("Paladin", "Devotion", 6), ("Warlock", "Hexblade", 1));

        var summary = await _svc.BuildAsync(sheet, DndVersion.Edition2014, ct);

        summary.MatchingBuild.Should().NotBeNull();
        summary.MatchingBuild!.Slug.Should().Be("hexadin");
    }

    [Fact]
    public async Task NoMatch_NullBuild()
    {
        var ct = TestContext.Current.CancellationToken;
        await _repo.AddAsync(Build("sorlock", "Sorlock", "2014", ["Sorcerer", "Warlock"]), ct);
        var sheet = Sheet(14, ("Fighter", "Champion", 5));

        var summary = await _svc.BuildAsync(sheet, DndVersion.Edition2014, ct);

        summary.MatchingBuild.Should().BeNull();
    }
}
