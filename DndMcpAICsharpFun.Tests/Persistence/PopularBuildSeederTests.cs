using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Tests.PopularBuilds;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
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
        _data = Lists();
        var services = new ServiceCollection();
        services.AddScoped<IClassDataSource>(_ => _data);
        services.AddScoped<BuildPickValidator>();
        _seeder = new PopularBuildSeeder(
            _repo, services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>(),
            TimeProvider.System, NullLogger<PopularBuildSeeder>.Instance);
        _dir = Path.Combine(Path.GetTempPath(), "pb-seed-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
    }

    private IClassDataSource _data = null!;

    private static PickListData Lists() =>
        new(new() { ["Sorcerer"] = ["Draconic Bloodline", "Wild Magic"] }, ["War Caster", "Alert"]);

    private const string Picks = """,{"level":6,"class":"Sorcerer","classLevel":2,"gains":"x","subclasses":["Wild Magic"],"feats":["feat:War Caster"]}""";

    private async Task<PopularBuild> OneAsync() => (await _repo.ListAsync(TestContext.Current.CancellationToken)).Single();

    private static ProgressionStep Row6(PopularBuild b) => b.Progression.Single(s => s.Level == 6);

    public ValueTask DisposeAsync()
    {
        Directory.Delete(_dir, recursive: true);
        return ValueTask.CompletedTask;
    }

    private static string Entry(string slug, string edition = "2014", string url = "https://example.com/x", string extraRows = "",
        string order = "") => $$"""
        {"slug":"{{slug}}","name":"Name {{slug}}","edition":"{{edition}}","classes":["Sorcerer","Warlock"],"tags":["multiclass"],
         {{(order.Length > 0 ? $"\"abilityOrder\":[{order}]," : "")}}
         "summary":"orig","howItWorks":"h","sourceTitle":"t","sourceUrl":"{{url}}",
         "progression":[{"level":1,"class":"Sorcerer","classLevel":1,"gains":"Spellcasting"}{{extraRows}}]}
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
    public async Task Seed_NewBuildWithPicks_StoresPicks_AndSetsPicksSeededAt()
    {
        await _seeder.SeedAsync(Write(Entry("a", extraRows: Picks)), TestContext.Current.CancellationToken);

        var row = Row6(await OneAsync());
        row.Subclasses.Should().Equal("Wild Magic");
        row.Feats.Should().Equal("feat:War Caster");
        (await _repo.GetPicksSeededAtAsync("a", TestContext.Current.CancellationToken)).Should().NotBeNull();
    }

    private async Task SeedWithoutPicksThenEditAsync()
    {
        // The build exists from an earlier release: seeded, no picks, PicksSeededAt null.
        await _seeder.SeedAsync(Write(Entry("a", extraRows: ",{\"level\":6,\"class\":\"Sorcerer\",\"classLevel\":2,\"gains\":\"x\"}")),
            TestContext.Current.CancellationToken);
        await using var db = new TestDb(pg).CreateDbContext();
        (await db.SeededBuildSlugs.SingleAsync(TestContext.Current.CancellationToken)).PicksSeededAt = null;
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Seed_ExistingSeededBuildWithoutPicks_BackfillsOnce_OnlyEmptyRows_OtherFieldsUntouched()
    {
        await SeedWithoutPicksThenEditAsync();
        var existing = await OneAsync();
        existing.Summary = "edited by admin";
        await _repo.UpdateAsync(existing, TestContext.Current.CancellationToken);
        var updatedAt = (await OneAsync()).UpdatedAt;

        await _seeder.SeedAsync(Write(Entry("a", extraRows: Picks)), TestContext.Current.CancellationToken);

        var after = await OneAsync();
        Row6(after).Subclasses.Should().Equal("Wild Magic");
        Row6(after).Feats.Should().Equal("feat:War Caster");
        after.Progression.Single(s => s.Level == 1).Subclasses.Should().BeNull("row 1 had nothing offered");
        after.Summary.Should().Be("edited by admin");
        after.UpdatedAt.Should().Be(updatedAt);
        (await _repo.GetPicksSeededAtAsync("a", TestContext.Current.CancellationToken)).Should().NotBeNull();
    }

    [Fact]
    public async Task Seed_AdminClearedFilledList_NotRefilledOnNextRun()
    {
        var path = Write(Entry("a", extraRows: Picks));
        await _seeder.SeedAsync(path, TestContext.Current.CancellationToken);
        var build = await OneAsync();
        build.Progression = [.. build.Progression.Select(s => s with { Subclasses = [], Feats = null })];
        await _repo.UpdateAsync(build, TestContext.Current.CancellationToken);

        await _seeder.SeedAsync(path, TestContext.Current.CancellationToken);

        Row6(await OneAsync()).Subclasses.Should().BeEmpty();
        Row6(await OneAsync()).Feats.Should().BeNull();
    }

    [Fact]
    public async Task Seed_RowWithAdminPicks_NotOverwritten()
    {
        await SeedWithoutPicksThenEditAsync();
        var build = await OneAsync();
        build.Progression = [.. build.Progression.Select(s => s.Level == 6 ? s with { Subclasses = ["Draconic Bloodline"] } : s)];
        await _repo.UpdateAsync(build, TestContext.Current.CancellationToken);

        await _seeder.SeedAsync(Write(Entry("a", extraRows: Picks)), TestContext.Current.CancellationToken);

        var row = Row6(await OneAsync());
        row.Subclasses.Should().Equal("Draconic Bloodline");
        row.Feats.Should().Equal(["feat:War Caster"], "the empty list is still filled");
    }

    [Fact]
    public async Task Seed_OptionListsUnavailable_AddsBuildWithoutPicks_LeavesPicksSeededAtNull_ThenFillsNextRun()
    {
        var path = Write(Entry("a", extraRows: Picks));
        var good = _data;
        _data = new PickListData();

        (await _seeder.SeedAsync(path, TestContext.Current.CancellationToken)).Should().Be(1);

        var first = await OneAsync();
        Row6(first).Subclasses.Should().BeNull();
        Row6(first).Feats.Should().BeNull();
        (await _repo.GetPicksSeededAtAsync("a", TestContext.Current.CancellationToken)).Should().BeNull();

        _data = good;
        await _seeder.SeedAsync(path, TestContext.Current.CancellationToken);

        Row6(await OneAsync()).Subclasses.Should().Equal("Wild Magic");
        (await _repo.GetPicksSeededAtAsync("a", TestContext.Current.CancellationToken)).Should().NotBeNull();
    }

    [Fact]
    public async Task Seed_FileSlugAlreadyAHandMadeBuild_WithPicksInFile_IsNeverFilled()
    {
        var hand = new PopularBuild
        {
            Slug = "a", Name = "Hand", Edition = "2014", Classes = ["Sorcerer"], Tags = [],
            SourceUrl = "https://example.com/x",
            Progression = [new ProgressionStep(1, "Sorcerer", 1, "x"), new ProgressionStep(6, "Sorcerer", 2, "x")],
        };
        await _repo.AddAsync(hand, TestContext.Current.CancellationToken);
        var path = Write(Entry("a", extraRows: Picks));

        await _seeder.SeedAsync(path, TestContext.Current.CancellationToken);
        await _seeder.SeedAsync(path, TestContext.Current.CancellationToken);

        var row = Row6(await OneAsync());
        row.Subclasses.Should().BeNull();
        row.Feats.Should().BeNull();
    }

    [Fact]
    public async Task Seed_AdminChangedClassAtLevel_PicksNotWrittenIntoThatRow()
    {
        await SeedWithoutPicksThenEditAsync();
        var build = await OneAsync();
        build.Progression = [.. build.Progression.Select(s => s.Level == 6 ? s with { Class = "Warlock" } : s)];
        await _repo.UpdateAsync(build, TestContext.Current.CancellationToken);

        await _seeder.SeedAsync(Write(Entry("a", extraRows: Picks)), TestContext.Current.CancellationToken);

        var row = Row6(await OneAsync());
        row.Subclasses.Should().BeNull();
        row.Feats.Should().BeNull();
    }

    private async Task SeedThenClearOrderStampAsync()
    {
        // The build exists from an earlier release: seeded, no ability order, AbilityOrderSeededAt null.
        await _seeder.SeedAsync(Write(Entry("a")), TestContext.Current.CancellationToken);
        await using var db = new TestDb(pg).CreateDbContext();
        (await db.SeededBuildSlugs.SingleAsync(TestContext.Current.CancellationToken)).AbilityOrderSeededAt = null;
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Seed_NewBuildWithAbilityOrder_StoresIt_AndStamps()
    {
        await _seeder.SeedAsync(Write(Entry("a", order: "\"cha\",\"CON\"")), TestContext.Current.CancellationToken);

        (await OneAsync()).AbilityOrder.Should().Equal("CHA", "CON");
        (await _repo.GetAbilityOrderSeededAtAsync("a", TestContext.Current.CancellationToken)).Should().NotBeNull();
    }

    [Fact]
    public async Task Seed_ExistingBuildWithoutOrder_FillsOnce_OtherFieldsUntouched()
    {
        await SeedThenClearOrderStampAsync();
        var existing = await OneAsync();
        existing.Summary = "edited by admin";
        await _repo.UpdateAsync(existing, TestContext.Current.CancellationToken);
        var updatedAt = (await OneAsync()).UpdatedAt;

        await _seeder.SeedAsync(Write(Entry("a", order: "\"CHA\",\"CON\",\"DEX\"")), TestContext.Current.CancellationToken);

        var after = await OneAsync();
        after.AbilityOrder.Should().Equal("CHA", "CON", "DEX");
        after.Summary.Should().Be("edited by admin");
        after.UpdatedAt.Should().Be(updatedAt);
        (await _repo.GetAbilityOrderSeededAtAsync("a", TestContext.Current.CancellationToken)).Should().NotBeNull();
    }

    [Fact]
    public async Task Seed_AbilityOrderCleared_ByAdmin_NotRefilled()
    {
        var path = Write(Entry("a", order: "\"CHA\""));
        await _seeder.SeedAsync(path, TestContext.Current.CancellationToken);
        var build = await OneAsync();
        build.AbilityOrder = null;
        await _repo.UpdateAsync(build, TestContext.Current.CancellationToken);

        await _seeder.SeedAsync(path, TestContext.Current.CancellationToken);

        (await OneAsync()).AbilityOrder.Should().BeNullOrEmpty();
    }

    [Fact]
    public async Task Seed_AbilityOrderAlreadySet_NeverOverwritten()
    {
        await SeedThenClearOrderStampAsync();
        var build = await OneAsync();
        build.AbilityOrder = ["WIS", "STR"];
        await _repo.UpdateAsync(build, TestContext.Current.CancellationToken);

        await _seeder.SeedAsync(Write(Entry("a", order: "\"CHA\",\"CON\"")), TestContext.Current.CancellationToken);

        (await OneAsync()).AbilityOrder.Should().Equal("WIS", "STR");
        (await _repo.GetAbilityOrderSeededAtAsync("a", TestContext.Current.CancellationToken)).Should().NotBeNull();
    }

    [Fact]
    public async Task Seed_HandMadeBuild_NeverGetsAnAbilityOrder()
    {
        var hand = new PopularBuild
        {
            Slug = "a", Name = "Hand", Edition = "2014", Classes = ["Sorcerer"], Tags = [],
            SourceUrl = "https://example.com/x",
            Progression = [new ProgressionStep(1, "Sorcerer", 1, "x")],
        };
        await _repo.AddAsync(hand, TestContext.Current.CancellationToken);
        var path = Write(Entry("a", order: "\"CHA\""));

        await _seeder.SeedAsync(path, TestContext.Current.CancellationToken);
        await _seeder.SeedAsync(path, TestContext.Current.CancellationToken);

        (await OneAsync()).AbilityOrder.Should().BeNullOrEmpty();
    }

    [Fact]
    public async Task Seed_BadAbilityOrderInFile_BuildStillSeeded_WithoutOrder()
    {
        (await _seeder.SeedAsync(Write(Entry("a", order: "\"CHR\"")), TestContext.Current.CancellationToken)).Should().Be(1);

        (await OneAsync()).AbilityOrder.Should().BeNullOrEmpty();
        (await _repo.GetAbilityOrderSeededAtAsync("a", TestContext.Current.CancellationToken)).Should().BeNull();
    }

    [Fact]
    public async Task Seed_AdminDeletedBuild_NotReAdded()
    {
        var path = Write(Entry("a", extraRows: Picks));
        await _seeder.SeedAsync(path, TestContext.Current.CancellationToken);
        await _repo.DeleteAsync((await OneAsync()).Id, TestContext.Current.CancellationToken);

        (await _seeder.SeedAsync(path, TestContext.Current.CancellationToken)).Should().Be(0);

        (await _repo.SlugsAsync(TestContext.Current.CancellationToken)).Should().BeEmpty();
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