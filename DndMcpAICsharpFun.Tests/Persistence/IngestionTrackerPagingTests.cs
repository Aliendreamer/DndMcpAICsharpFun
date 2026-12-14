using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

using Xunit;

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
    public async Task Edition_filter_keeps_only_that_edition()
    {
        await Add("Old", DndVersion.Edition2014);
        await Add("New", DndVersion.Edition2024);

        var only2024 = await _tracker.GetPageAsync(new BookListQuery(null, DndVersion.Edition2024, 1, 50), Ct);

        Names(only2024).Should().Equal("New");
        only2024.Total.Should().Be(1);
    }
}