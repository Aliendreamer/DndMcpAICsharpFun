using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.PopularBuilds;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Persistence;

[Collection("postgres")]
public sealed class PopularBuildRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private PopularBuildRepository _repo = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _repo = new PopularBuildRepository(new TestDb(pg));
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static PopularBuild Build(string slug = "sorlock", string name = "Sorlock") => new()
    {
        Slug = slug,
        Name = name,
        Edition = "2024",
        Classes = ["Sorcerer", "Warlock"],
        Tags = ["bg3", "caster"],
        Summary = "s",
        HowItWorks = "h",
        SourceTitle = "t",
        SourceUrl = "https://example.com/x",
        Progression =
        [
            new(1, "Sorcerer", 1, "Spellcasting"),
            new(2, "Warlock", 1, "Pact Magic"),
            new(3, "Warlock", 2, "Invocations"),
        ],
        CreatedAt = DateTimeOffset.Parse("2026-01-02T03:04:05Z"),
        UpdatedAt = DateTimeOffset.Parse("2026-01-02T03:04:05Z"),
    };

    [Fact]
    public async Task AddAsync_RoundTrips_ClassesTagsAndProgression()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.AddAsync(Build(), TestContext.Current.CancellationToken);

        var got = await _repo.GetAsync(id, TestContext.Current.CancellationToken);

        got.Should().NotBeNull();
        got!.Classes.Should().Equal("Sorcerer", "Warlock");
        got.Tags.Should().Equal("bg3", "caster");
        got.Progression.Should().HaveCount(3);
        got.Progression[1].Should().Be(new ProgressionStep(2, "Warlock", 1, "Pact Magic"));
        got.CreatedAt.Should().Be(DateTimeOffset.Parse("2026-01-02T03:04:05Z"));
    }

    [Fact]
    public async Task AddAsync_DuplicateSlug_Throws()
    {
        using var _ = pg.Session.RunAsUser(1);
        await _repo.AddAsync(Build(), TestContext.Current.CancellationToken);

        var act = () => _repo.AddAsync(Build(name: "Other"), TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<DbUpdateException>();
    }

    [Fact]
    public async Task GetBySlugAsync_FindsTheBuild_AndReturnsNullForUnknown()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.AddAsync(Build(), TestContext.Current.CancellationToken);

        var found = await _repo.GetBySlugAsync("sorlock", TestContext.Current.CancellationToken);

        found.Should().NotBeNull();
        found!.Id.Should().Be(id);
        (await _repo.GetBySlugAsync("nope", TestContext.Current.CancellationToken)).Should().BeNull();
    }

    [Fact]
    public async Task ListAsync_OrdersByName_AndSlugsAndExistsWork()
    {
        using var _ = pg.Session.RunAsUser(1);
        var b = await _repo.AddAsync(Build("b-build", "Bravo"), TestContext.Current.CancellationToken);
        await _repo.AddAsync(Build("a-build", "Alpha"), TestContext.Current.CancellationToken);

        (await _repo.ListAsync(TestContext.Current.CancellationToken)).Select(x => x.Name).Should().Equal("Alpha", "Bravo");
        (await _repo.SlugsAsync(TestContext.Current.CancellationToken)).Should().BeEquivalentTo("a-build", "b-build");
        (await _repo.SlugExistsAsync("b-build", null, TestContext.Current.CancellationToken)).Should().BeTrue();
        (await _repo.SlugExistsAsync("b-build", b, TestContext.Current.CancellationToken)).Should().BeFalse();
        (await _repo.SlugExistsAsync("zzz", null, TestContext.Current.CancellationToken)).Should().BeFalse();
    }

    [Fact]
    public async Task UpdateAsync_PersistsChanges_AndDeleteAsync_Removes()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.AddAsync(Build(), TestContext.Current.CancellationToken);
        var got = (await _repo.GetAsync(id, TestContext.Current.CancellationToken))!;
        got.Name = "Renamed";
        got.Progression.Add(new(4, "Warlock", 3, "More"));

        await _repo.UpdateAsync(got, TestContext.Current.CancellationToken);

        var again = (await _repo.GetAsync(id, TestContext.Current.CancellationToken))!;
        again.Name.Should().Be("Renamed");
        again.Progression.Should().HaveCount(4);
        (await _repo.DeleteAsync(id, TestContext.Current.CancellationToken)).Should().BeTrue();
        (await _repo.DeleteAsync(id, TestContext.Current.CancellationToken)).Should().BeFalse();
    }

    [Fact]
    public async Task MalformedProgressionJson_ReadsAsEmptyList()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.AddAsync(Build(), TestContext.Current.CancellationToken);
        await using (var db = pg.NewContext())
        {
            await db.Database.ExecuteSqlRawAsync(
                "UPDATE \"PopularBuilds\" SET \"Progression\" = 'not json' WHERE \"Id\" = {0}", [id], TestContext.Current.CancellationToken);
        }

        (await _repo.GetAsync(id, TestContext.Current.CancellationToken))!.Progression.Should().BeEmpty();
    }

    [Fact]
    public async Task Progression_PicksLists_RoundTripThroughJson()
    {
        using var _ = pg.Session.RunAsUser(1);
        var build = Build();
        build.Progression =
        [
            new(1, "Sorcerer", 1, "Spellcasting", ["Draconic Bloodline"], ["feat:War Caster", "CHA+2"]),
            new(2, "Warlock", 1, "Pact Magic"),
        ];
        var id = await _repo.AddAsync(build, TestContext.Current.CancellationToken);

        var got = await _repo.GetAsync(id, TestContext.Current.CancellationToken);

        got!.Progression[0].Subclasses.Should().Equal("Draconic Bloodline");
        got.Progression[0].Feats.Should().Equal("feat:War Caster", "CHA+2");
        got.Progression[1].Subclasses.Should().BeNull();
        got.Progression[1].Feats.Should().BeNull();
    }

    [Fact]
    public async Task CountFollowers_CountsOnlyHeroesFollowingThatBuild()
    {
        var ct = TestContext.Current.CancellationToken;
        var buildId = await _repo.AddAsync(Build(), ct);
        var heroes = new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        using (pg.Session.RunAsUser(1))
        {
            await heroes.CreatePracticeAsync(1, "A", DndVersion.Edition2024, new CharacterSheet(), buildId: buildId);
            await heroes.CreatePracticeAsync(1, "B", DndVersion.Edition2024, new CharacterSheet(), buildId: buildId);
        }

        using (pg.Session.RunAsUser(2))
            await heroes.CreatePracticeAsync(2, "C", DndVersion.Edition2024, new CharacterSheet());
        using var _ = pg.Session.RunAsUser(3, isAdmin: true);

        (await _repo.CountFollowersAsync(buildId, ct)).Should().Be(2);
        (await _repo.CountFollowersAsync(buildId + 99, ct)).Should().Be(0);
    }

    [Fact]
    public async Task DeleteBuild_UnlinksFollowingHeroes_KeepsSnapshots()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ct = TestContext.Current.CancellationToken;
        var buildId = await _repo.AddAsync(Build(), ct);
        var heroes = new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        var heroId = await heroes.CreatePracticeAsync(1, "Follower", DndVersion.Edition2024, new CharacterSheet(), buildId: buildId);
        (await heroes.GetByIdAsync(heroId))!.BuildId.Should().Be(buildId);

        (await _repo.DeleteAsync(buildId, ct)).Should().BeTrue();

        var hero = await heroes.GetByIdAsync(heroId);
        hero.Should().NotBeNull();
        hero!.BuildId.Should().BeNull();
        hero.LatestSnapshot.Should().NotBeNull();
    }
}