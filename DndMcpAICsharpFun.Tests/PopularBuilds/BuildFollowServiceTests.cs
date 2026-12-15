using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Tests.Persistence;

using Xunit;

namespace DndMcpAICsharpFun.Tests.PopularBuilds;

[Collection("postgres")]
public sealed class BuildFollowServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly PopularBuildRepository _builds = new(new TestDb(pg));
    private const long Owner = 1;
    private const long Stranger = 2;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private BuildFollowService Service() => new(_heroes, _builds);

    private static PopularBuild Build(string slug, string edition = "2014", params ProgressionStep[] rows) => new()
    {
        Slug = slug,
        Name = slug,
        Edition = edition,
        Classes = ["Fighter", "Rogue"],
        Summary = "s",
        HowItWorks = "h",
        SourceTitle = "t",
        SourceUrl = "https://example.com/x",
        Progression = rows.Length > 0 ? [.. rows]
            : [new(1, "Fighter", 1, "g"), new(2, "Fighter", 2, "g"), new(3, "Fighter", 3, "g")],
    };

    private static CharacterSheet Sheet(params (int level, string cls)[] levels) => new()
    {
        LevelHistory = [.. levels.Select(l => new LevelStep { Level = l.level, Class = l.cls, ClassLevel = l.level })],
    };

    private async Task<int> AddBuildAsync(PopularBuild b) => await _builds.AddAsync(b, Ct);

    private Task<long> HeroAsync(CharacterSheet sheet, DndVersion edition = DndVersion.Edition2014, long user = Owner) =>
        _heroes.CreatePracticeAsync(user, "H", edition, sheet);

    [Fact]
    public async Task Link_SameEdition_StoresLink_AndStatusIsOnBuild()
    {
        using var _ = pg.Session.RunAsUser(1);
        var b = await AddBuildAsync(Build("a"));
        var h = await HeroAsync(Sheet((1, "Fighter"), (2, "Fighter")));

        (await Service().LinkAsync(h, Owner, b, Ct)).Should().BeNull();

        var status = await Service().StatusAsync(h, Owner, Ct);
        status!.State.Should().Be(BuildState.OnBuild);
        status.OffSince.Should().BeNull();
        (await _heroes.GetForUserAsync(h, Owner))!.Value.Hero.BuildId.Should().Be(b);
    }

    [Fact]
    public async Task Link_ThenUnlink_Owner_ClearsLink()
    {
        using var _ = pg.Session.RunAsUser(1);
        var b = await AddBuildAsync(Build("a"));
        var h = await HeroAsync(Sheet((1, "Fighter")));
        await Service().LinkAsync(h, Owner, b, Ct);

        await Service().UnlinkAsync(h, Owner, Ct);

        (await _heroes.GetForUserAsync(h, Owner))!.Value.Hero.BuildId.Should().BeNull();
        (await Service().StatusAsync(h, Owner, Ct)).Should().BeNull();
    }

    [Fact]
    public async Task Link_OtherEdition_Refused_NothingStored()
    {
        using var _ = pg.Session.RunAsUser(1);
        var b = await AddBuildAsync(Build("a", "2024"));
        var h = await HeroAsync(Sheet((1, "Fighter")));

        var error = await Service().LinkAsync(h, Owner, b, Ct);

        error.Should().Contain("2024");
        (await _heroes.GetForUserAsync(h, Owner))!.Value.Hero.BuildId.Should().BeNull();
    }

    [Fact]
    public async Task Link_UnknownBuild_ReturnsErrorNotThrow()
    {
        using var _ = pg.Session.RunAsUser(1);
        var h = await HeroAsync(Sheet((1, "Fighter")));

        var error = await Service().LinkAsync(h, Owner, 99999, Ct);

        error.Should().NotBeNullOrWhiteSpace();
        (await _heroes.GetForUserAsync(h, Owner))!.Value.Hero.BuildId.Should().BeNull();
    }

    [Fact]
    public async Task Link_OtherUsersHero_Refused()
    {
        using var _ = pg.Session.RunAsUser(1);
        var b = await AddBuildAsync(Build("a"));
        var h = await HeroAsync(Sheet((1, "Fighter")), user: Owner);

        var error = await Service().LinkAsync(h, Stranger, b, Ct);

        error.Should().NotBeNullOrWhiteSpace();
        (await _heroes.GetForUserAsync(h, Owner))!.Value.Hero.BuildId.Should().BeNull();
    }

    [Fact]
    public async Task Unlink_OtherUsersHero_ChangesNothing()
    {
        using var _ = pg.Session.RunAsUser(1);
        var b = await AddBuildAsync(Build("a"));
        var h = await HeroAsync(Sheet((1, "Fighter")));
        await Service().LinkAsync(h, Owner, b, Ct);

        await Service().UnlinkAsync(h, Stranger, Ct);

        (await _heroes.GetForUserAsync(h, Owner))!.Value.Hero.BuildId.Should().Be(b);
    }

    [Fact]
    public async Task Link_NeverChangesHeroLevels()
    {
        using var _ = pg.Session.RunAsUser(1);
        var b = await AddBuildAsync(Build("a"));
        var h = await HeroAsync(Sheet((1, "Fighter"), (2, "Rogue")));
        var before = (await _heroes.GetForUserAsync(h, Owner))!.Value.Hero.LatestSnapshot!;

        await Service().LinkAsync(h, Owner, b, Ct);
        await Service().UnlinkAsync(h, Owner, Ct);

        var after = (await _heroes.GetForUserAsync(h, Owner))!.Value.Hero.LatestSnapshot!;
        after.Id.Should().Be(before.Id);
        after.Sheet.LevelHistory.Select(l => (l.Level, l.Class))
            .Should().Equal(before.Sheet.LevelHistory.Select(l => (l.Level, l.Class)));
    }

    [Fact]
    public async Task Compare_LevelFourHeroLeftBuildAtThree_ReportsOffSince3_AndLinksNothing()
    {
        using var _ = pg.Session.RunAsUser(1);
        var b = await AddBuildAsync(Build("a", "2014",
            new(1, "Fighter", 1, "g"), new(2, "Fighter", 2, "g"), new(3, "Fighter", 3, "g"), new(4, "Fighter", 4, "g")));
        var h = await HeroAsync(Sheet((1, "Fighter"), (2, "Fighter"), (3, "Rogue"), (4, "Rogue")));

        var result = await Service().CompareAsync(h, Owner, b, Ct);

        result!.EditionMatches.Should().BeTrue();
        result.OffSince.Should().Be(3);
        (await _heroes.GetForUserAsync(h, Owner))!.Value.Hero.BuildId.Should().BeNull();
    }

    [Fact]
    public async Task Compare_MatchingHero_OffSinceNull()
    {
        using var _ = pg.Session.RunAsUser(1);
        var b = await AddBuildAsync(Build("a"));
        var h = await HeroAsync(Sheet((1, "Fighter"), (2, "Fighter")));

        var result = await Service().CompareAsync(h, Owner, b, Ct);

        result!.OffSince.Should().BeNull();
    }

    [Fact]
    public async Task Status_BuildEditedAfterLevelSaved_ReportsOffSinceFive_LevelsUnchanged()
    {
        using var _ = pg.Session.RunAsUser(1);
        var rows = Enumerable.Range(1, 5).Select(l => new ProgressionStep(l, "Fighter", l, "g")).ToArray();
        var build = Build("a", "2014", rows);
        var b = await AddBuildAsync(build);
        var h = await HeroAsync(Sheet((1, "Fighter"), (2, "Fighter"), (3, "Fighter"), (4, "Fighter"), (5, "Fighter")));
        await Service().LinkAsync(h, Owner, b, Ct);
        (await Service().StatusAsync(h, Owner, Ct))!.State.Should().Be(BuildState.OnBuild);

        build.Progression[4] = new ProgressionStep(5, "Rogue", 1, "g");
        await _builds.UpdateAsync(build, Ct);

        var status = await Service().StatusAsync(h, Owner, Ct);
        status!.State.Should().Be(BuildState.OffBuild);
        status.OffSince.Should().Be(5);
        (await _heroes.GetForUserAsync(h, Owner))!.Value.Hero.LatestSnapshot!.Sheet.LevelHistory
            .Should().HaveCount(5).And.OnlyContain(l => l.Class == "Fighter");
    }

    [Fact]
    public async Task Status_HeroMovedToOtherEditionCampaign_IsOtherEdition_AndGuidanceIsNull()
    {
        using var _ = pg.Session.RunAsUser(1);
        var b = await AddBuildAsync(Build("a", "2014"));
        var h = await HeroAsync(Sheet((1, "Fighter")), DndVersion.Edition2014);
        await Service().LinkAsync(h, Owner, b, Ct);
        // The build's edition changes underneath the link (effective edition of the hero no longer matches).
        var build = (await _builds.GetAsync(b, Ct))!;
        build.Edition = "2024";
        await _builds.UpdateAsync(build, Ct);

        var status = await Service().StatusAsync(h, Owner, Ct);

        status!.State.Should().Be(BuildState.OtherEdition);
        (await Service().GuidanceAsync(h, Owner, 1, Ct)).Should().BeNull();
    }

    [Fact]
    public async Task Guidance_LevelWithoutRow_ReturnsBuildWithNullRow()
    {
        using var _ = pg.Session.RunAsUser(1);
        var b = await AddBuildAsync(Build("a"));
        var h = await HeroAsync(Sheet((1, "Fighter")));
        await Service().LinkAsync(h, Owner, b, Ct);

        var g = await Service().GuidanceAsync(h, Owner, 9, Ct);

        g!.Build.Id.Should().Be(b);
        g.Row.Should().BeNull();
        (await Service().GuidanceAsync(h, Owner, 2, Ct))!.Row!.Level.Should().Be(2);
    }

    [Fact]
    public async Task Guidance_NotLinked_ReturnsNull()
    {
        using var _ = pg.Session.RunAsUser(1);
        var h = await HeroAsync(Sheet((1, "Fighter")));
        (await Service().GuidanceAsync(h, Owner, 1, Ct)).Should().BeNull();
    }

    [Fact]
    public async Task Guidance_BuildDeleted_ReturnsNull()
    {
        using var _ = pg.Session.RunAsUser(1);
        var b = await AddBuildAsync(Build("a"));
        var h = await HeroAsync(Sheet((1, "Fighter")));
        await Service().LinkAsync(h, Owner, b, Ct);
        await _builds.DeleteAsync(b, Ct);

        (await Service().GuidanceAsync(h, Owner, 1, Ct)).Should().BeNull();
        (await Service().StatusAsync(h, Owner, Ct)).Should().BeNull();
    }
}