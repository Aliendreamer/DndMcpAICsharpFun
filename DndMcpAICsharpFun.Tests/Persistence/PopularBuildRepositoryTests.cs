using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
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
        await _repo.AddAsync(Build(), TestContext.Current.CancellationToken);

        var act = () => _repo.AddAsync(Build(name: "Other"), TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<DbUpdateException>();
    }

    [Fact]
    public async Task ListAsync_OrdersByName_AndSlugsAndExistsWork()
    {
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
        var id = await _repo.AddAsync(Build(), TestContext.Current.CancellationToken);
        await using (var db = pg.NewContext())
        {
            await db.Database.ExecuteSqlRawAsync(
                "UPDATE \"PopularBuilds\" SET \"Progression\" = 'not json' WHERE \"Id\" = {0}", [id], TestContext.Current.CancellationToken);
        }

        (await _repo.GetAsync(id, TestContext.Current.CancellationToken))!.Progression.Should().BeEmpty();
    }
}