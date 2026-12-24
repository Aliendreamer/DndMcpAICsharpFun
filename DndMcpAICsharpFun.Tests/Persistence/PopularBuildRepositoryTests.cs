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