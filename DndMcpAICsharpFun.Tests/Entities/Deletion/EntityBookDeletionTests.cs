using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.VectorStore;
using DndMcpAICsharpFun.Features.VectorStore.Entities;
using DndMcpAICsharpFun.Infrastructure.Ingestion;
using DndMcpAICsharpFun.Tests.Cosmere.Search;

namespace DndMcpAICsharpFun.Tests.Entities.Deletion;

public sealed class EntityBookDeletionTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory().FullName;
    private readonly IIngestionTracker _tracker = Substitute.For<IIngestionTracker>();
    private readonly IVectorStoreService _blocks = Substitute.For<IVectorStoreService>();
    private readonly IEntityVectorStore _entities = Substitute.For<IEntityVectorStore>();
    private readonly IIngestionQueue _ingestion = Substitute.For<IIngestionQueue>();
    private readonly IProgrammaticExtractionQueue _extraction = Substitute.For<IProgrammaticExtractionQueue>();

    private readonly CanonicalBookLocks _locks = new();
    private readonly FakeCosmereVectors _cosmere = new();

    private string Canonical => Path.Combine(_dir, "test-book.json");
    private string Pdf => Path.Combine(_dir, "test-book.pdf");

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private async Task<BookDeletionService> ServiceAsync(string fileHash)
    {
        await File.WriteAllTextAsync(Canonical, "{}", TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(Pdf, "", TestContext.Current.CancellationToken);
        _tracker.GetByIdAsync(7, Arg.Any<CancellationToken>()).Returns(new IngestionRecord
        {
            Id = 7,
            DisplayName = "test-book",
            FileHash = fileHash,
            FilePath = Pdf,
            ChunkCount = 42,
            EntityCount = 3,
            Status = IngestionStatus.EntitiesIngested,
        });
        return new BookDeletionService(
            _tracker, _blocks, _entities, Substitute.For<IBm25CorpusStats>(),
            Options.Create(new EntityIngestionOptions { CanonicalDirectory = _dir }),
            _ingestion, _extraction, _locks, _cosmere, NullLogger<BookDeletionService>.Instance);
    }

    // A review save writes the book's file and search entries again: half way through a deletion they would stay for good.
    [Fact]
    public async Task A_deletion_waits_for_a_review_save_of_the_same_book()
    {
        var svc = await ServiceAsync("deadbeef");
        var save = await _locks.AcquireAsync("test-book", TestContext.Current.CancellationToken);

        var deletion = svc.DeleteBookAsync(7, CancellationToken.None);

        deletion.IsCompleted.Should().BeFalse();
        await _entities.DidNotReceiveWithAnyArgs().DeleteByFileHashAsync(default!, TestContext.Current.CancellationToken);
        save.Dispose();
        (await deletion).Should().Be(DeleteBookResult.Deleted);
    }

    [Fact]
    public async Task Deleting_a_Cosmere_book_removes_its_reading_and_leaves_the_DnD_file_of_its_slug()
    {
        var svc = await ServiceAsync("deadbeef");
        (await _tracker.GetByIdAsync(7, TestContext.Current.CancellationToken))!.GameSystem = GameSystem.Cosmere;
        Directory.CreateDirectory(Path.Combine(_dir, "cosmere"));
        var reading = Path.Combine(_dir, "cosmere", "test-book.json");
        var report = Path.Combine(_dir, "cosmere", "test-book.report.json");
        await File.WriteAllTextAsync(reading, "{}", TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(report, "{}", TestContext.Current.CancellationToken);
        var records = Path.Combine(_dir, "cosmere", "test-book.records.json");
        var overrides = Path.Combine(_dir, "cosmere", "test-book.overrides.json");
        await File.WriteAllTextAsync(records, "{}", TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(overrides, "{}", TestContext.Current.CancellationToken);
        _cosmere.Points["test-book.rule.a"] = ("test-book", "hash");
        _cosmere.Points["other.rule.a"] = ("other", "hash");

        (await svc.DeleteBookAsync(7, CancellationToken.None)).Should().Be(DeleteBookResult.Deleted);

        _cosmere.Points.Keys.Should().Equal("other.rule.a");
        File.Exists(reading).Should().BeFalse();
        File.Exists(report).Should().BeFalse();
        File.Exists(records).Should().BeFalse();
        File.Exists(overrides).Should().BeTrue("what people decided stays, as a D&D book's overrides do");
        File.Exists(Canonical).Should().BeTrue();
        File.Exists(Pdf).Should().BeFalse();
    }

    // The points left behind name no entry the catalog knows, so a search never shows them.
    [Fact]
    public async Task A_Cosmere_book_is_deleted_even_when_the_search_is_down()
    {
        var svc = await ServiceAsync("deadbeef");
        (await _tracker.GetByIdAsync(7, TestContext.Current.CancellationToken))!.GameSystem = GameSystem.Cosmere;
        _cosmere.Down = true;

        (await svc.DeleteBookAsync(7, CancellationToken.None)).Should().Be(DeleteBookResult.Deleted);

        File.Exists(Pdf).Should().BeFalse();
    }

    [Fact]
    public async Task Delete_removes_the_blocks_the_entities_and_the_files()
    {
        var svc = await ServiceAsync("deadbeef");

        (await svc.DeleteBookAsync(7, CancellationToken.None)).Should().Be(DeleteBookResult.Deleted);

        await _blocks.Received(1).DeleteBlocksByHashAsync("deadbeef", Arg.Any<CancellationToken>());
        await _entities.Received(1).DeleteByFileHashAsync("deadbeef", Arg.Any<CancellationToken>());
        File.Exists(Canonical).Should().BeFalse();
        File.Exists(Pdf).Should().BeFalse();
    }

    // The running job would write the deleted book's entries again, with no record left to delete them by.
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task A_book_with_waiting_or_running_work_is_not_deleted(bool ingesting, bool extracting)
    {
        var svc = await ServiceAsync("deadbeef");
        _ingestion.IsBusy(7).Returns(ingesting);
        _extraction.IsBusy(7).Returns(extracting);

        (await svc.DeleteBookAsync(7, CancellationToken.None)).Should().Be(DeleteBookResult.Conflict);

        await _tracker.DidNotReceive().DeleteAsync(7, Arg.Any<CancellationToken>());
        File.Exists(Canonical).Should().BeTrue();
    }

    // "Reconcile" makes such records from the canonical files, which hold the hand corrections.
    [Fact]
    public async Task A_record_made_from_a_canonical_file_leaves_that_file()
    {
        var svc = await ServiceAsync("");

        (await svc.DeleteBookAsync(7, CancellationToken.None)).Should().Be(DeleteBookResult.Deleted);

        File.Exists(Canonical).Should().BeTrue();
    }
}