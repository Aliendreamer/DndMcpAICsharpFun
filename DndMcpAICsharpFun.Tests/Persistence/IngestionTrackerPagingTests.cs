using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Persistence;

[Collection("postgres")]
public sealed class IngestionTrackerPagingTests(PostgresFixture pg) : IAsyncLifetime
{
    private IngestionTracker _tracker = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _tracker = new IngestionTracker(new TestDb(pg), TimeProvider.System);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private Task Add(string name, DndVersion version, string? key = null) =>
        _tracker.CreateAsync(new IngestionRecord
        {
            DisplayName = name,
            FileName = name + ".pdf",
            FilePath = "/tmp/" + name + ".pdf",
            FileHash = name,
            Version = version.ToString(),
            FivetoolsSourceKey = key,
        }, Ct);

    private static string[] Names(BookRecordPage page) => page.Items.Select(r => r.DisplayName).ToArray();

    [Fact]
    public async Task Pages_are_ordered_by_name_and_the_total_is_the_filtered_count()
    {
        foreach (var n in new[] { "d", "b", "e", "a", "c" }) await Add(n, DndVersion.Edition2014);

        var second = await _tracker.GetPageAsync(new BookListQuery(null, null, 2, 2), Ct);

        Names(second).Should().Equal("c", "d");
        second.Total.Should().Be(5);
        Names(await _tracker.GetPageAsync(new BookListQuery(null, null, 3, 2), Ct)).Should().Equal("e");
        Names(await _tracker.GetPageAsync(new BookListQuery(null, null, 1, 2, Offset: 3), Ct)).Should().Equal("d", "e");
    }

    [Fact]
    public async Task Search_matches_name_or_source_key_case_insensitively_and_percent_is_literal()
    {
        await Add("Player's Handbook", DndVersion.Edition2014, "PHB");
        await Add("Monster Manual", DndVersion.Edition2014, "MM");
        await Add("100% Fun", DndVersion.Edition2014);

        Names(await _tracker.GetPageAsync(new BookListQuery("HAND", null, 1, 50), Ct)).Should().Equal("Player's Handbook");
        Names(await _tracker.GetPageAsync(new BookListQuery("mm", null, 1, 50), Ct)).Should().Equal("Monster Manual");
        Names(await _tracker.GetPageAsync(new BookListQuery("%", null, 1, 50), Ct)).Should().Equal("100% Fun");
        (await _tracker.GetPageAsync(new BookListQuery("  ", null, 1, 50), Ct)).Total.Should().Be(3);
    }

    [Fact]
    public async Task Creating_or_deleting_through_the_tracker_drops_the_cached_list()
    {
        var jobs = new DndMcpAICsharpFun.Features.Admin.Books.BookJobTracker(
            new ServiceCollection().BuildServiceProvider().GetRequiredService<IServiceScopeFactory>(),
            TimeProvider.System, NullLogger<DndMcpAICsharpFun.Features.Admin.Books.BookJobTracker>.Instance);
        var listCache = new DndMcpAICsharpFun.Features.Admin.Books.BookListCache(
            new FusionCache(new FusionCacheOptions()), jobs);
        var tracker = new IngestionTracker(new TestDb(pg), TimeProvider.System, [listCache]);
        var query = new BookListQuery(null, null, 1, 50);
        Task<BookRecordPage> List() => listCache.GetOrAddAsync(query, token => tracker.GetPageAsync(query, token), Ct);

        (await List()).Total.Should().Be(0);
        var created = await tracker.CreateAsync(new IngestionRecord
        {
            DisplayName = "x",
            FileName = "x.pdf",
            FilePath = "/tmp/x.pdf",
            FileHash = "x",
            Version = nameof(DndVersion.Edition2014),
        }, Ct);
        (await List()).Total.Should().Be(1);

        (await tracker.DeleteAsync(created.Id, Ct)).Should().BeTrue();
        (await List()).Total.Should().Be(0);
    }

    [Fact]
    public async Task A_row_from_before_is_DnD_and_the_list_filters_by_game()
    {
        await using (var db = new TestDb(pg).CreateDbContext())
        {
            // As a row written before books had a game: the column is left to the database.
            await db.Database.ExecuteSqlRawAsync(
                """
                INSERT INTO "IngestionRecords" ("FilePath", "FileName", "FileHash", "Version", "DisplayName", "Status", "CreatedAt", "BookType")
                VALUES ('/tmp/o.pdf', 'o.pdf', 'o', 'Edition2014', 'Old', 'Pending', now(), 'Unknown')
                """, Ct);
        }

        await _tracker.CreateAsync(new IngestionRecord
        {
            DisplayName = "Worlds",
            FileName = "w.pdf",
            FilePath = "/tmp/w.pdf",
            FileHash = "w",
            GameSystem = GameSystem.Cosmere,
        }, Ct);

        (await _tracker.GetAllAsync(ct: Ct))[0].GameSystem.Should().Be(GameSystem.Dnd);
        Names(await _tracker.GetPageAsync(new BookListQuery(null, null, 1, 50, Game: GameSystem.Dnd), Ct)).Should().Equal("Old");
        Names(await _tracker.GetPageAsync(new BookListQuery(null, null, 1, 50, Game: GameSystem.Cosmere), Ct)).Should().Equal("Worlds");
        (await _tracker.GetPageAsync(new BookListQuery(null, null, 1, 50), Ct)).Total.Should().Be(2);
    }

    [Fact]
    public async Task Edition_filter_keeps_only_that_edition()
    {
        await Add("Old", DndVersion.Edition2014);
        await Add("New", DndVersion.Edition2024);

        var only2024 = await _tracker.GetPageAsync(new BookListQuery(null, DndVersion.Edition2024, 1, 50), Ct);

        Names(only2024).Should().Equal("New");
        only2024.Total.Should().Be(1);
    }
}