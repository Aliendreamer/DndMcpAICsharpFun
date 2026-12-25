using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Entities.Admin;

public sealed class NeedsReviewServiceTests : IDisposable
{
    // ── Setup / teardown ──────────────────────────────────────────────────────

    private readonly string _dir;
    private readonly CanonicalJsonLoader _loader = new();
    private readonly CanonicalJsonWriter _writer = new();
    private readonly IEntityIngestionOrchestrator _orchestrator;
    private readonly IIngestionTracker _tracker;

    public NeedsReviewServiceTests()
    {
        _dir = Path.Combine(Path.GetTempPath(), $"NeedsReviewServiceTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_dir);

        // Copy the fixture that has 2 NeedsReview=true entities.
        var src = Path.Combine(AppContext.BaseDirectory, "Fixtures", "canonical", "needs-review-book.json");
        File.Copy(src, Path.Combine(_dir, "needs-review-book.json"));

        // Orchestrator and tracker are faked — we only care about the canonical file side.
        _orchestrator = Substitute.For<IEntityIngestionOrchestrator>();
        _orchestrator.ReindexEntityAsync(
            Arg.Any<int>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        var record = new IngestionRecord
        {
            Id = 1,
            DisplayName = "needs-review-book",
            FilePath = "/tmp/fake.pdf",
            FileName = "fake.pdf",
            FileHash = "cafebabe",
            Version = "Edition2014",
            Status = IngestionStatus.EntitiesIngested,
        };
        _tracker = Substitute.For<IIngestionTracker>();
        _tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(new List<IngestionRecord> { record });
    }

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private readonly CanonicalBookLocks _locks = new();

    private NeedsReviewService BuildSut() => new(
        _loader,
        _writer,
        _orchestrator,
        _tracker,
        _locks,
        Options.Create(new EntityExtractionOptions { CanonicalDirectory = _dir }));

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Patching_waits_for_the_book_lock(bool bulk)
    {
        var sut = BuildSut();
        Task patch;
        using (await _locks.AcquireAsync("needs-review-book", TestContext.Current.CancellationToken))
        {
            patch = bulk
                ? sut.BulkAcceptAsync(null, null, CancellationToken.None)
                : sut.ResolveAsync("needs-review-book.spell.fireball", "accept", null, null, CancellationToken.None);
            await Task.Delay(300, TestContext.Current.CancellationToken);
            patch.IsCompleted.Should().BeFalse();
        }
        await patch.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
    }

    // ── List and get ──────────────────────────────────────────────────────────

    [Fact]
    public async Task List_returns_flagged_entities_with_a_reason_filtered_and_paged()
    {
        await File.WriteAllTextAsync(Path.Combine(_dir, "broken-book.json"), "{ not json", TestContext.Current.CancellationToken);
        var sut = BuildSut();
        var result = await sut.ListAsync(null, null, 0, 50, CancellationToken.None);

        result.Unreadable.Should().Equal("broken-book");
        result.Items.Should().HaveCount(2);
        result.Total.Should().Be(2);
        result.Items.Select(i => i.Id).Should()
            .Contain("needs-review-book.spell.fireball")
            .And.Contain("needs-review-book.monster.b ullywug");
        // "Fireball" has no OCR artifacts → low-confidence; "B ullywug" has a split-word artifact.
        result.Items.Single(i => i.Id == "needs-review-book.spell.fireball").Reason.Should().Be("low-confidence");
        result.Items.Single(i => i.Id == "needs-review-book.monster.b ullywug").Reason.Should().Be("ocr-artifact");

        var byBook = await sut.ListAsync("needs-review-book", null, 0, 50, CancellationToken.None);
        byBook.Items.Should().HaveCount(2);
        byBook.Items.Should().OnlyContain(i => i.Book == "needs-review-book");

        var byReason = await sut.ListAsync(null, "ocr-artifact", 0, 50, CancellationToken.None);
        byReason.Items.Should().HaveCount(1);
        byReason.Items[0].Id.Should().Be("needs-review-book.monster.b ullywug");

        var page = await sut.ListAsync(null, null, 1, 1, CancellationToken.None);
        page.Total.Should().Be(2, "total includes all matches, not just the page");
        page.Items.Should().HaveCount(1, "limit=1");

        var entity = await sut.GetAsync("needs-review-book.spell.fireball", CancellationToken.None);
        entity.Should().NotBeNull();
        entity!.Id.Should().Be("needs-review-book.spell.fireball");
        entity.Name.Should().Be("Fireball");
        (await sut.GetAsync("nonexistent.entity.id", CancellationToken.None)).Should().BeNull();
    }

    // ── Resolve ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Resolve_Accept_ClearsFlagReindexesAndCanBeRepeated()
    {
        var sut = BuildSut();
        var found = await sut.ResolveAsync(
            "needs-review-book.spell.fireball", "accept", null, null, CancellationToken.None);

        found.Should().BeTrue();

        // Flag cleared in canonical file.
        var after = await _loader.LoadAsync(
            Path.Combine(_dir, "needs-review-book.json"), CancellationToken.None);
        after.Entities.Single(e => e.Id == "needs-review-book.spell.fireball")
            .NeedsReview.Should().BeFalse();

        // Reindex was called exactly once for this entity.
        await _orchestrator.Received(1).ReindexEntityAsync(
            Arg.Any<int>(), "needs-review-book.spell.fireball", Arg.Any<CancellationToken>());

        // Second resolve on the same entity (flag already false) must not throw.
        (await sut.ResolveAsync(
            "needs-review-book.spell.fireball", "accept", null, null, CancellationToken.None)).Should().BeTrue();
    }

    [Fact]
    public async Task Resolve_Edit_AppliesNameAndClearsFlag()
    {
        var sut = BuildSut();
        var found = await sut.ResolveAsync(
            "needs-review-book.spell.fireball", "edit", "Fireball (Fixed)", null, CancellationToken.None);

        found.Should().BeTrue();

        var after = await _loader.LoadAsync(
            Path.Combine(_dir, "needs-review-book.json"), CancellationToken.None);
        var entity = after.Entities.Single(e => e.Id == "needs-review-book.spell.fireball");
        entity.Name.Should().Be("Fireball (Fixed)");
        entity.NeedsReview.Should().BeFalse();
    }

    [Fact]
    public async Task Resolve_RefusesAnUnknownIdOrAction()
    {
        var sut = BuildSut();
        (await sut.ResolveAsync("nonexistent.entity.id", "accept", null, null, CancellationToken.None))
            .Should().BeFalse();

        var act = async () => await sut.ResolveAsync(
            "needs-review-book.spell.fireball", "destroy", null, null, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>().WithMessage("*action*");
    }

    // ── Bulk accept ───────────────────────────────────────────────────────────

    [Fact]
    public async Task BulkAccept_FilterByBook_OnlyClearsMatchingBook()
    {
        var sut = BuildSut();
        var cleared = (await sut.BulkAcceptAsync("needs-review-book", null, CancellationToken.None)).Cleared;

        cleared.Should().Be(2);
    }

    [Fact]
    public async Task BulkAccept_NoFilter_ClearsAndReindexesAllFlaggedEntities()
    {
        var sut = BuildSut();
        var cleared = (await sut.BulkAcceptAsync(null, null, CancellationToken.None)).Cleared;

        cleared.Should().Be(2);

        var after = await _loader.LoadAsync(
            Path.Combine(_dir, "needs-review-book.json"), CancellationToken.None);
        after.Entities.Should().OnlyContain(e => !e.NeedsReview);

        await _orchestrator.Received(1).ReindexEntityAsync(
            Arg.Any<int>(), "needs-review-book.spell.fireball", Arg.Any<CancellationToken>());
        await _orchestrator.Received(1).ReindexEntityAsync(
            Arg.Any<int>(), "needs-review-book.monster.b ullywug", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task BulkAccept_FilterByReason_OnlyClearsMatchingEntities()
    {
        var sut = BuildSut();
        var cleared = (await sut.BulkAcceptAsync(null, "low-confidence", CancellationToken.None)).Cleared;

        cleared.Should().Be(1, "only the low-confidence entity matches");

        var after = await _loader.LoadAsync(
            Path.Combine(_dir, "needs-review-book.json"), CancellationToken.None);

        // "Fireball" (low-confidence) should be cleared.
        after.Entities.Single(e => e.Id == "needs-review-book.spell.fireball")
            .NeedsReview.Should().BeFalse();

        // "B ullywug" (ocr-artifact) must remain flagged.
        after.Entities.Single(e => e.Id == "needs-review-book.monster.b ullywug")
            .NeedsReview.Should().BeTrue();
    }
}