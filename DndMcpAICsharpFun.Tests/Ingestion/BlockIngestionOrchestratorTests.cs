using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Embedding;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Pdf;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.VectorStore;
using DndMcpAICsharpFun.Infrastructure.Ingestion;
using DndMcpAICsharpFun.Infrastructure.Search;

namespace DndMcpAICsharpFun.Tests.Ingestion;

public sealed class BlockIngestionOrchestratorTests
{
    /// <summary>
    /// When block extraction throws (e.g. the converter service is unreachable),
    /// the failure message persisted to the database is "Block ingestion failed: " plus the error.
    /// </summary>
    [Fact]
    public async Task IngestBlocksAsync_ExtractionThrows_StoresPlainFailureMessage()
    {
        const int bookId = 7;

        var record = new IngestionRecord
        {
            Id = bookId,
            FilePath = "/books/test.pdf",
            FileName = "test.pdf",
            FileHash = "abc123",
            DisplayName = "Test Book",
            Version = "5e",
        };

        var tracker = Substitute.For<IIngestionTracker>();
        tracker.GetByIdAsync(bookId, Arg.Any<CancellationToken>()).Returns(record);

        // Simulate the PDF conversion (book extractor) being unreachable.
        var blockExtractor = Substitute.For<IPdfBlockExtractor>();
        blockExtractor
            .ExtractBlocksAsync(Arg.Any<string>(), Arg.Any<CancellationToken>(), Arg.Any<IProgress<BookJobProgress>?>())
            .Returns(Task.FromException<PdfExtraction>(
                new HttpRequestException("Connection refused to http://book-extractor:8000")));

        // Bookmarks must be non-empty so we get past the bookmark guard.
        var bookmarkReader = Substitute.For<IPdfBookmarkReader>();
        bookmarkReader.ReadBookmarks(Arg.Any<string>()).Returns(
            new List<PdfBookmark> { new("Intro", 1) });

        var sut = new BlockIngestionOrchestrator(
            tracker: tracker,
            bookmarkReader: bookmarkReader,
            blockExtractor: blockExtractor,
            embedding: Substitute.For<IEmbeddingService>(),
            vectorStore: Substitute.For<IVectorStoreService>(),
            bm25Stats: Substitute.For<IBm25CorpusStats>(),
            logger: NullLogger<BlockIngestionOrchestrator>.Instance);

        await sut.IngestBlocksAsync(bookId, TestContext.Current.CancellationToken);

        // The failure message must mention the unreachable service so operators know where to look.
        await tracker.Received(1).MarkFailedAsync(
            bookId,
            "Block ingestion failed: Connection refused to http://book-extractor:8000",
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// A record's <c>FivetoolsSourceKey</c> (e.g. "DMG") must be carried onto every
    /// <see cref="BlockMetadata.SourceKey"/> for the blocks it produces, so retrieval can later
    /// filter blocks by a stable source key instead of the free-text display name.
    /// </summary>
    [Fact]
    public async Task IngestBlocksAsync_RecordHasFivetoolsSourceKey_BlockMetadataCarriesSourceKey()
    {
        var chunks = await RunIngestAndCaptureChunksAsync(fivetoolsSourceKey: "DMG");

        Assert.NotEmpty(chunks);
        Assert.All(chunks, c => Assert.Equal("DMG", c.Chunk.Metadata.SourceKey));
    }

    /// <summary>
    /// When a record has no <c>FivetoolsSourceKey</c> (homebrew/non-5etools books), the resulting
    /// block metadata must leave <see cref="BlockMetadata.SourceKey"/> null rather than inventing one.
    /// </summary>
    [Fact]
    public async Task IngestBlocksAsync_RecordHasNoFivetoolsSourceKey_BlockMetadataSourceKeyIsNull()
    {
        var chunks = await RunIngestAndCaptureChunksAsync(fivetoolsSourceKey: null);

        Assert.NotEmpty(chunks);
        Assert.All(chunks, c => Assert.Null(c.Chunk.Metadata.SourceKey));
    }

    /// <summary>
    /// Runs <see cref="BlockIngestionOrchestrator.IngestBlocksAsync"/> end-to-end against a single
    /// synthetic block that clears every guard (bookmarks present, block long enough, TOC match),
    /// and captures the chunks handed to <see cref="IVectorStoreService.UpsertBlocksAsync"/>.
    /// </summary>
    /// <summary>
    /// When a PDF has no embedded bookmarks, the orchestrator must not abort — it should fall
    /// back to a full-coverage TOC built from the converter's extracted headings
    /// (<see cref="FullCoverageHeadingTocMapper"/>) and still ingest the book's blocks.
    /// </summary>
    [Fact]
    public async Task IngestBlocksAsync_NoBookmarks_UsesHeadingFallbackAndIngests()
    {
        const int bookId = 42;
        var record = new IngestionRecord
        {
            Id = bookId,
            FilePath = "/books/x.pdf",
            FileName = "x.pdf",
            FileHash = "hash42",
            DisplayName = "No-Bookmark Book",
            Version = "5e",
        };

        var tracker = Substitute.For<IIngestionTracker>();
        tracker.GetByIdAsync(bookId, Arg.Any<CancellationToken>()).Returns(record);

        // Long enough to clear MinBlockChars (40); one section header + one prose block on page 1.
        var blocks = new List<PdfBlock>
        {
            new(new string('a', 60), PageNumber: 1, Order: 1),
        };
        var headings = new List<PdfStructureItem> { new("section_header", "Monsters", 1, 1) };
        var blockExtractor = Substitute.For<IPdfBlockExtractor>();
        blockExtractor.ExtractBlocksAsync(Arg.Any<string>(), Arg.Any<CancellationToken>(), Arg.Any<IProgress<BookJobProgress>?>())
            .Returns(Task.FromResult(new PdfExtraction(blocks, headings)));

        // No bookmarks — the fallback must engage instead of aborting.
        var bookmarkReader = Substitute.For<IPdfBookmarkReader>();
        bookmarkReader.ReadBookmarks(Arg.Any<string>()).Returns(new List<PdfBookmark>());

        var embedding = Substitute.For<IEmbeddingService>();
        embedding.EmbedAsync(Arg.Any<IList<string>>(), Arg.Any<CancellationToken>())
            .Returns(ci => Task.FromResult<IList<float[]>>(
                ((IList<string>)ci[0]).Select(_ => new float[] { 0.1f }).ToList()));

        // Configured so Bm25Vectorizer.ComputeDocVectors doesn't NRE on an unconfigured (null) result.
        var bm25Stats = Substitute.For<IBm25CorpusStats>();
        bm25Stats.ReadAsync(Arg.Any<CancellationToken>())
            .Returns(new Bm25GlobalStats(1, 1, new Dictionary<string, long>()));

        var sut = new BlockIngestionOrchestrator(
            tracker, bookmarkReader, blockExtractor, embedding,
            Substitute.For<IVectorStoreService>(), bm25Stats,
            NullLogger<BlockIngestionOrchestrator>.Instance);

        await sut.IngestBlocksAsync(bookId, TestContext.Current.CancellationToken);

        // Ingested via the fallback (not marked failed with the old bookmark error).
        await tracker.Received(1).MarkJsonIngestedAsync(bookId, Arg.Is<int>(n => n >= 1), Arg.Any<CancellationToken>());
        await tracker.DidNotReceive().MarkFailedAsync(bookId, Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task IngestBlocksAsync_reports_reading_then_chunks()
    {
        const int bookId = 42;
        var record = new IngestionRecord
        {
            Id = bookId,
            FilePath = "/books/x.pdf",
            FileName = "x.pdf",
            FileHash = "hash42",
            DisplayName = "No-Bookmark Book",
            Version = "5e",
        };
        var tracker = Substitute.For<IIngestionTracker>();
        tracker.GetByIdAsync(bookId, Arg.Any<CancellationToken>()).Returns(record);

        var blocks = new List<PdfBlock> { new(new string('a', 60), PageNumber: 1, Order: 1) };
        var headings = new List<PdfStructureItem> { new("section_header", "Monsters", 1, 1) };
        var blockExtractor = Substitute.For<IPdfBlockExtractor>();
        blockExtractor.ExtractBlocksAsync(Arg.Any<string>(), Arg.Any<CancellationToken>(), Arg.Any<IProgress<BookJobProgress>?>())
            .Returns(Task.FromResult(new PdfExtraction(blocks, headings)));
        var bookmarkReader = Substitute.For<IPdfBookmarkReader>();
        bookmarkReader.ReadBookmarks(Arg.Any<string>()).Returns(new List<PdfBookmark>());
        var embedding = Substitute.For<IEmbeddingService>();
        embedding.EmbedAsync(Arg.Any<IList<string>>(), Arg.Any<CancellationToken>())
            .Returns(ci => Task.FromResult<IList<float[]>>(
                ((IList<string>)ci[0]).Select(_ => new float[] { 0.1f }).ToList()));
        var bm25Stats = Substitute.For<IBm25CorpusStats>();
        bm25Stats.ReadAsync(Arg.Any<CancellationToken>())
            .Returns(new Bm25GlobalStats(1, 1, new Dictionary<string, long>()));

        var upserted = 0;
        var vectorStore = Substitute.For<IVectorStoreService>();
        vectorStore.UpsertBlocksAsync(Arg.Any<IList<(BlockChunk Chunk, float[] Vector, SparseVector Sparse, string FileHash)>>(), Arg.Any<CancellationToken>())
            .Returns(ci =>
            {
                upserted += ((IList<(BlockChunk Chunk, float[] Vector, SparseVector Sparse, string FileHash)>)ci[0]).Count;
                return Task.CompletedTask;
            });

        var sut = new BlockIngestionOrchestrator(
            tracker, bookmarkReader, blockExtractor, embedding, vectorStore, bm25Stats,
            NullLogger<BlockIngestionOrchestrator>.Instance);

        var reports = new List<BookJobProgress>();
        await sut.IngestBlocksAsync(bookId, TestContext.Current.CancellationToken, new RecordingProgress(reports));

        reports.Should().NotBeEmpty();
        reports[0].Should().Be(new BookJobProgress(0, 0, "reading PDF"));
        reports[^1].Done.Should().Be(reports[^1].Total);
        reports[^1].Total.Should().Be(upserted);
    }

    private sealed class RecordingProgress(List<BookJobProgress> sink) : IProgress<BookJobProgress>
    {
        public void Report(BookJobProgress value) => sink.Add(value);
    }

    private static async Task<IList<(BlockChunk Chunk, float[] Vector, SparseVector Sparse, string FileHash)>>
        RunIngestAndCaptureChunksAsync(string? fivetoolsSourceKey)
    {
        const int bookId = 42;

        var record = new IngestionRecord
        {
            Id = bookId,
            FilePath = "/books/test.pdf",
            FileName = "test.pdf",
            FileHash = "abc123",
            DisplayName = "Test Book",
            Version = "5e",
            FivetoolsSourceKey = fivetoolsSourceKey,
        };

        var tracker = Substitute.For<IIngestionTracker>();
        tracker.GetByIdAsync(bookId, Arg.Any<CancellationToken>()).Returns(record);

        var bookmarkReader = Substitute.For<IPdfBookmarkReader>();
        bookmarkReader.ReadBookmarks(Arg.Any<string>()).Returns(
            new List<PdfBookmark> { new("Intro", 1) });

        var blockExtractor = Substitute.For<IPdfBlockExtractor>();
        blockExtractor.ExtractBlocksAsync(Arg.Any<string>(), Arg.Any<CancellationToken>(), Arg.Any<IProgress<BookJobProgress>?>())
            .Returns(new PdfExtraction(
                new List<PdfBlock>
                {
                    new("This is a sufficiently long synthetic block of prose for the ingestion pipeline.", 1, 0),
                },
                new List<PdfStructureItem>()));

        var embedding = Substitute.For<IEmbeddingService>();
        embedding.EmbedAsync(Arg.Any<IList<string>>(), Arg.Any<CancellationToken>())
            .Returns(call => Task.FromResult<IList<float[]>>(
                ((IList<string>)call[0]).Select(_ => new float[] { 0.1f, 0.2f, 0.3f, 0.4f }).ToList()));

        var bm25Stats = Substitute.For<IBm25CorpusStats>();
        bm25Stats.ReadAsync(Arg.Any<CancellationToken>())
            .Returns(new Bm25GlobalStats(1, 1, new Dictionary<string, long>()));

        IList<(BlockChunk Chunk, float[] Vector, SparseVector Sparse, string FileHash)>? captured = null;
        var vectorStore = Substitute.For<IVectorStoreService>();
        vectorStore
            .UpsertBlocksAsync(
                Arg.Do<IList<(BlockChunk Chunk, float[] Vector, SparseVector Sparse, string FileHash)>>(
                    list => captured = list),
                Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        var sut = new BlockIngestionOrchestrator(
            tracker: tracker,
            bookmarkReader: bookmarkReader,
            blockExtractor: blockExtractor,
            embedding: embedding,
            vectorStore: vectorStore,
            bm25Stats: bm25Stats,
            logger: NullLogger<BlockIngestionOrchestrator>.Instance);

        await sut.IngestBlocksAsync(bookId);

        Assert.NotNull(captured);
        return captured!;
    }

    [Fact]
    public async Task IngestBlocksAsync_ExtractionThrows_ExistingChunksUntouched()
    {
        var record = new IngestionRecord
        {
            Id = 5,
            FilePath = "/books/test.pdf",
            FileName = "test.pdf",
            FileHash = "abc123",
            DisplayName = "Test Book",
            Version = "5e",
        };
        var tracker = Substitute.For<IIngestionTracker>();
        tracker.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns(record);
        var blockExtractor = Substitute.For<IPdfBlockExtractor>();
        blockExtractor
            .ExtractBlocksAsync(Arg.Any<string>(), Arg.Any<CancellationToken>(), Arg.Any<IProgress<BookJobProgress>?>())
            .Returns(Task.FromException<PdfExtraction>(
                new BookExtractorBusyException()));
        var vectorStore = Substitute.For<IVectorStoreService>();

        var sut = new BlockIngestionOrchestrator(
            tracker: tracker,
            bookmarkReader: Substitute.For<IPdfBookmarkReader>(),
            blockExtractor: blockExtractor,
            embedding: Substitute.For<IEmbeddingService>(),
            vectorStore: vectorStore,
            bm25Stats: Substitute.For<IBm25CorpusStats>(),
            logger: NullLogger<BlockIngestionOrchestrator>.Instance);

        await sut.IngestBlocksAsync(5, TestContext.Current.CancellationToken);

        await vectorStore.DidNotReceive().DeleteBlocksByHashAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        await tracker.Received(1).MarkFailedAsync(5, "The book extractor is busy; try again when its current job ends.", Arg.Any<CancellationToken>());
    }

    private static IngestionRecord IngestedRecord() => new()
    {
        Id = 5,
        FilePath = "/books/test.pdf",
        FileName = "test.pdf",
        FileHash = "abc123",
        DisplayName = "Test Book",
        Version = "5e",
        ChunkCount = 3,
    };

    private static BlockIngestionOrchestrator ReingestSut(
        IIngestionTracker tracker, IPdfBlockExtractor blockExtractor, IVectorStoreService vectorStore,
        IEmbeddingService embedding, IBm25CorpusStats bm25)
    {
        tracker.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns(IngestedRecord());
        var bookmarkReader = Substitute.For<IPdfBookmarkReader>();
        bookmarkReader.ReadBookmarks(Arg.Any<string>()).Returns(new List<PdfBookmark> { new("Intro", 1) });
        return new BlockIngestionOrchestrator(tracker, bookmarkReader, blockExtractor, embedding, vectorStore, bm25,
            NullLogger<BlockIngestionOrchestrator>.Instance);
    }

    private static IPdfBlockExtractor Extracting(params PdfBlock[] blocks)
    {
        var extractor = Substitute.For<IPdfBlockExtractor>();
        extractor
            .ExtractBlocksAsync(Arg.Any<string>(), Arg.Any<CancellationToken>(), Arg.Any<IProgress<BookJobProgress>?>())
            .Returns(Task.FromResult(new PdfExtraction(blocks, [])));
        return extractor;
    }

    private static PdfBlock ProseBlock() =>
        new("The wizard studies the ancient tome and learns a new spell from it.", 1, 0);

    [Fact]
    public async Task IngestBlocksAsync_EmbeddingThrows_KeepsTheOldBlocksAndStatistics()
    {
        var vectorStore = Substitute.For<IVectorStoreService>();
        var bm25 = Substitute.For<IBm25CorpusStats>();
        var embedding = Substitute.For<IEmbeddingService>();
        embedding.EmbedAsync(Arg.Any<IList<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<IList<float[]>>(new HttpRequestException("ollama is down")));
        var sut = ReingestSut(Substitute.For<IIngestionTracker>(), Extracting(ProseBlock()), vectorStore, embedding, bm25);

        await sut.IngestBlocksAsync(5, TestContext.Current.CancellationToken);

        await vectorStore.DidNotReceive().DeleteBlocksByHashAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        await bm25.DidNotReceiveWithAnyArgs().ApplyBookAsync(default!, default!, default, default, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task IngestBlocksAsync_NoChunks_KeepsTheOldBlocks()
    {
        var vectorStore = Substitute.For<IVectorStoreService>();
        var sut = ReingestSut(Substitute.For<IIngestionTracker>(), Extracting(), vectorStore,
            Substitute.For<IEmbeddingService>(), Substitute.For<IBm25CorpusStats>());

        await sut.IngestBlocksAsync(5, TestContext.Current.CancellationToken);

        await vectorStore.DidNotReceive().DeleteBlocksByHashAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task IngestBlocksAsync_TimeoutOrCancel_MarksFailedAndRethrows(bool timeout)
    {
        Exception thrown = timeout ? new Polly.Timeout.TimeoutRejectedException() : new OperationCanceledException();
        var tracker = Substitute.For<IIngestionTracker>();
        var extractor = Substitute.For<IPdfBlockExtractor>();
        extractor
            .ExtractBlocksAsync(Arg.Any<string>(), Arg.Any<CancellationToken>(), Arg.Any<IProgress<BookJobProgress>?>())
            .Returns(Task.FromException<PdfExtraction>(thrown));
        var sut = ReingestSut(tracker, extractor, Substitute.For<IVectorStoreService>(),
            Substitute.For<IEmbeddingService>(), Substitute.For<IBm25CorpusStats>());

        var act = () => sut.IngestBlocksAsync(5, TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<Exception>();
        // Not the job's token: that one is what was just cancelled.
        await tracker.Received(1).MarkFailedAsync(5, Arg.Any<string>(), Arg.Is<CancellationToken>(t => !t.CanBeCanceled));
    }
}