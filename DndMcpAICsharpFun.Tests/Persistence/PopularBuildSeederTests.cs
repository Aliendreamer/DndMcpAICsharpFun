using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.PopularBuilds;

using Microsoft.Extensions.Logging.Abstractions;

namespace DndMcpAICsharpFun.Tests.Persistence;

[Collection("postgres")]
public sealed class PopularBuildSeederTests(PostgresFixture pg) : IAsyncLifetime
{
    private PopularBuildRepository _repo = null!;
    private PopularBuildSeeder _seeder = null!;
    private string _dir = "";

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _repo = new PopularBuildRepository(new TestDb(pg));
        _seeder = new PopularBuildSeeder(_repo, TimeProvider.System, NullLogger<PopularBuildSeeder>.Instance);
        _dir = Path.Combine(Path.GetTempPath(), "pb-seed-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
    }

    public ValueTask DisposeAsync()
    {
        Directory.Delete(_dir, recursive: true);
        return ValueTask.CompletedTask;
    }

    private static string Entry(string slug, string edition = "2014", string url = "https://example.com/x") => $$"""
        {"slug":"{{slug}}","name":"Name {{slug}}","edition":"{{edition}}","classes":["Sorcerer","Warlock"],"tags":["multiclass"],
         "summary":"orig","howItWorks":"h","sourceTitle":"t","sourceUrl":"{{url}}",
         "progression":[{"level":1,"class":"Sorcerer","classLevel":1,"gains":"Spellcasting"}]}
        """;

    private string Write(params string[] entries)
    {
        var path = Path.Combine(_dir, "builds.json");
        File.WriteAllText(path, "[" + string.Join(",", entries) + "]");
        return path;
    }

    [Fact]
    public async Task Seed_EmptyDb_AddsAll_ThenSecondRunAddsNone()
    {
        var path = Write(Entry("a"), Entry("b"));

        (await _seeder.SeedAsync(path, TestContext.Current.CancellationToken)).Should().Be(2);
        (await _seeder.SeedAsync(path, TestContext.Current.CancellationToken)).Should().Be(0);

        var list = await _repo.ListAsync(TestContext.Current.CancellationToken);
        list.Should().HaveCount(2);
        list[0].Progression.Should().ContainSingle().Which.Should().Be(new ProgressionStep(1, "Sorcerer", 1, "Spellcasting"));
        list[0].CreatedAt.Should().NotBe(default);
    }

    [Fact]
    public async Task Seed_EditedExistingBuild_KeepsItsEdit()
    {
        var path = Write(Entry("a"));
        await _seeder.SeedAsync(path, TestContext.Current.CancellationToken);
        var existing = (await _repo.ListAsync(TestContext.Current.CancellationToken)).Single();
        existing.Summary = "edited by admin";
        await _repo.UpdateAsync(existing, TestContext.Current.CancellationToken);

        await _seeder.SeedAsync(path, TestContext.Current.CancellationToken);

        (await _repo.ListAsync(TestContext.Current.CancellationToken)).Single().Summary.Should().Be("edited by admin");
    }

    [Fact]
    public async Task Seed_InvalidEntriesAndDuplicateSlugs_AreSkipped_OthersAdded()
    {
        var path = Write(
            Entry("good"),
            Entry("bad-edition", edition: "2020"),
            Entry("bad-url", url: "javascript:alert(1)"),
            Entry("good"),
            Entry("good-two"));

        (await _seeder.SeedAsync(path, TestContext.Current.CancellationToken)).Should().Be(2);

        (await _repo.SlugsAsync(TestContext.Current.CancellationToken)).Should().BeEquivalentTo("good", "good-two");
    }

    [Fact]
    public async Task Seed_NullElementsAndNullLists_AreSkipped_ValidOneAdded()
    {
        var path = Write(
            "null",
            """{"slug":"no-classes","name":"n","edition":"2014","classes":null,"tags":[],"sourceUrl":"https://example.com/x","progression":[]}""",
            """{"slug":"no-prog","name":"n","edition":"2014","classes":["Fighter"],"tags":[],"sourceUrl":"https://example.com/x","progression":null}""",
            """{"slug":"no-tags","name":"n","edition":"2014","classes":["Fighter"],"tags":null,"sourceUrl":"https://example.com/x","progression":[]}""",
            Entry("valid"));

        (await _seeder.SeedAsync(path, TestContext.Current.CancellationToken)).Should().Be(1);

        (await _repo.SlugsAsync(TestContext.Current.CancellationToken)).Should().BeEquivalentTo("valid");
    }

    [Fact]
    public async Task Seed_DeletedSeededBuild_IsNotReAdded()
    {
        var path = Write(Entry("a"), Entry("b"));
        await _seeder.SeedAsync(path, TestContext.Current.CancellationToken);
        var a = (await _repo.ListAsync(TestContext.Current.CancellationToken)).Single(x => x.Slug == "a");
        await _repo.DeleteAsync(a.Id, TestContext.Current.CancellationToken);

        (await _seeder.SeedAsync(path, TestContext.Current.CancellationToken)).Should().Be(0);

        (await _repo.SlugsAsync(TestContext.Current.CancellationToken)).Should().BeEquivalentTo("b");
    }

    [Fact]
    public async Task Seed_RenamedSeededBuild_IsNotReAdded()
    {
        var path = Write(Entry("a"));
        await _seeder.SeedAsync(path, TestContext.Current.CancellationToken);
        var a = (await _repo.ListAsync(TestContext.Current.CancellationToken)).Single();
        a.Slug = "renamed";
        await _repo.UpdateAsync(a, TestContext.Current.CancellationToken);

        (await _seeder.SeedAsync(path, TestContext.Current.CancellationToken)).Should().Be(0);

        (await _repo.SlugsAsync(TestContext.Current.CancellationToken)).Should().BeEquivalentTo("renamed");
    }

    [Fact]
    public async Task Seed_NewSlugInFile_IsAddedOnReseed()
    {
        await _seeder.SeedAsync(Write(Entry("a")), TestContext.Current.CancellationToken);

        (await _seeder.SeedAsync(Write(Entry("a"), Entry("c")), TestContext.Current.CancellationToken)).Should().Be(1);

        (await _repo.SlugsAsync(TestContext.Current.CancellationToken)).Should().BeEquivalentTo("a", "c");
    }

    [Fact]
    public async Task Seed_FileSlugAlreadyAHandMadeBuild_IsRecordedNotAdded()
    {
        var hand = new PopularBuild
        {
            Slug = "a", Name = "Hand", Edition = "2014", Classes = ["Fighter"], Tags = [],
            SourceUrl = "https://example.com/x", Progression = [],
        };
        await _repo.AddAsync(hand, TestContext.Current.CancellationToken);
        var path = Write(Entry("a"));

        (await _seeder.SeedAsync(path, TestContext.Current.CancellationToken)).Should().Be(0);
        (await _repo.SeededSlugsAsync(TestContext.Current.CancellationToken)).Should().Contain("a");
        await _repo.DeleteAsync(hand.Id, TestContext.Current.CancellationToken);

        (await _seeder.SeedAsync(path, TestContext.Current.CancellationToken)).Should().Be(0);
    }

    [Fact]
    public async Task Seed_MissingFile_ReturnsZero_NoThrow()
    {
        (await _seeder.SeedAsync(Path.Combine(_dir, "nope.json"), TestContext.Current.CancellationToken)).Should().Be(0);
    }

    [Fact]
    public async Task Seed_MalformedJson_ReturnsZero_NoThrow()
    {
        var path = Path.Combine(_dir, "bad.json");
        File.WriteAllText(path, "[ {not json");

        (await _seeder.SeedAsync(path, TestContext.Current.CancellationToken)).Should().Be(0);
    }
}