using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.Infrastructure.Tracking;

[Collection("postgres")]
public sealed class IngestionTrackerTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly TrackerFixture _fixture = new(pg);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task CreateAsync_AssignsId_AndReturnsRecord()
    {
        var tracker = _fixture.CreateTracker();
        var record = TrackerFixture.SampleRecord();

        var created = await tracker.CreateAsync(record, TestContext.Current.CancellationToken);

        Assert.True(created.Id > 0);
        Assert.Equal("Player's Handbook", created.DisplayName);
        Assert.Equal(IngestionStatus.Pending, created.Status);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsRecord()
    {
        var writer = _fixture.CreateTracker();
        var created = await writer.CreateAsync(TrackerFixture.SampleRecord(), TestContext.Current.CancellationToken);

        var reader = _fixture.CreateTracker();
        var found = await reader.GetByIdAsync(created.Id, TestContext.Current.CancellationToken);

        Assert.NotNull(found);
        Assert.Equal(created.Id, found.Id);
        Assert.Equal("Player's Handbook", found.DisplayName);
    }

    [Fact]
    public async Task GetByIdAsync_MissingId_ReturnsNull()
    {
        var tracker = _fixture.CreateTracker();

        var result = await tracker.GetByIdAsync(99999, TestContext.Current.CancellationToken);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllRecords()
    {
        var writer = _fixture.CreateTracker();
        await writer.CreateAsync(TrackerFixture.SampleRecord(), TestContext.Current.CancellationToken);
        var dmg = TrackerFixture.SampleRecord();
        dmg.DisplayName = "DMG";
        await writer.CreateAsync(dmg, TestContext.Current.CancellationToken);

        var reader = _fixture.CreateTracker();
        var all = await reader.GetAllAsync(ct: TestContext.Current.CancellationToken);

        Assert.Equal(2, all.Count);
    }

    [Fact]
    public async Task MarkHashAsync_SetsProcessingAndHash()
    {
        var writer = _fixture.CreateTracker();
        var created = await writer.CreateAsync(TrackerFixture.SampleRecord(), TestContext.Current.CancellationToken);

        var updater = _fixture.CreateTracker();
        await updater.MarkHashAsync(created.Id, "abc123def456", TestContext.Current.CancellationToken);

        var reader = _fixture.CreateTracker();
        var updated = await reader.GetByIdAsync(created.Id, TestContext.Current.CancellationToken);
        Assert.NotNull(updated);
        Assert.Equal("abc123def456", updated.FileHash);
        Assert.Equal(IngestionStatus.Processing, updated.Status);
    }

    [Fact]
    public async Task MarkJsonIngestedAsync_SetsStatusAndChunkCount()
    {
        var writer = _fixture.CreateTracker();
        var created = await writer.CreateAsync(TrackerFixture.SampleRecord(), TestContext.Current.CancellationToken);

        var updater = _fixture.CreateTracker();
        await updater.MarkJsonIngestedAsync(created.Id, chunkCount: 42, TestContext.Current.CancellationToken);

        var reader = _fixture.CreateTracker();
        var updated = await reader.GetByIdAsync(created.Id, TestContext.Current.CancellationToken);
        Assert.NotNull(updated);
        Assert.Equal(IngestionStatus.JsonIngested, updated.Status);
        Assert.Equal(42, updated.ChunkCount);
    }

    [Fact]
    public async Task MarkFailedAsync_SetsStatusAndError()
    {
        var writer = _fixture.CreateTracker();
        var created = await writer.CreateAsync(TrackerFixture.SampleRecord(), TestContext.Current.CancellationToken);

        var updater = _fixture.CreateTracker();
        await updater.MarkFailedAsync(created.Id, "LLM timeout", TestContext.Current.CancellationToken);

        var reader = _fixture.CreateTracker();
        var updated = await reader.GetByIdAsync(created.Id, TestContext.Current.CancellationToken);
        Assert.NotNull(updated);
        Assert.Equal(IngestionStatus.Failed, updated.Status);
        Assert.Equal("LLM timeout", updated.Error);
    }

    [Fact]
    public async Task FailInterruptedAsync_FailsOnlyTheProcessingRecords()
    {
        var ct = TestContext.Current.CancellationToken;
        var tracker = _fixture.CreateTracker();
        var stuck = await tracker.CreateAsync(TrackerFixture.SampleRecord(), ct);
        await tracker.MarkHashAsync(stuck.Id, "stuck-hash", ct);
        var waiting = await tracker.CreateAsync(TrackerFixture.SampleRecord(), ct);

        (await tracker.FailInterruptedAsync(ct)).Should().Be(1);

        var after = await _fixture.CreateTracker().GetByIdAsync(stuck.Id, ct);
        after!.Status.Should().Be(IngestionStatus.Failed);
        after.Error.Should().Contain("interrupted");
        (await _fixture.CreateTracker().GetByIdAsync(waiting.Id, ct))!.Status.Should().Be(IngestionStatus.Pending);
    }

    [Fact]
    public async Task ResetForReingestionAsync_ResetsStatusToPending()
    {
        var writer = _fixture.CreateTracker();
        var created = await writer.CreateAsync(TrackerFixture.SampleRecord(), TestContext.Current.CancellationToken);
        var failer = _fixture.CreateTracker();
        await failer.MarkFailedAsync(created.Id, "some error", TestContext.Current.CancellationToken);

        var resetter = _fixture.CreateTracker();
        await resetter.ResetForReingestionAsync(created.Id, TestContext.Current.CancellationToken);

        var reader = _fixture.CreateTracker();
        var updated = await reader.GetByIdAsync(created.Id, TestContext.Current.CancellationToken);
        Assert.NotNull(updated);
        Assert.Equal(IngestionStatus.Pending, updated.Status);
        Assert.Null(updated.Error);
        Assert.Null(updated.ChunkCount);
    }

    [Fact]
    public async Task DeleteAsync_RemovesRecord()
    {
        var writer = _fixture.CreateTracker();
        var created = await writer.CreateAsync(TrackerFixture.SampleRecord(), TestContext.Current.CancellationToken);

        var deleter = _fixture.CreateTracker();
        var deleted = await deleter.DeleteAsync(created.Id, TestContext.Current.CancellationToken);

        var reader = _fixture.CreateTracker();
        var found = await reader.GetByIdAsync(created.Id, TestContext.Current.CancellationToken);
        Assert.True(deleted);
        Assert.Null(found);
    }
}