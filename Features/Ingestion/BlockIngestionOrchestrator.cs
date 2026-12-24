using System.Security.Cryptography;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Embedding;
using DndMcpAICsharpFun.Features.Ingestion.Extraction;
using DndMcpAICsharpFun.Features.Ingestion.Pdf;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.VectorStore;
using DndMcpAICsharpFun.Infrastructure.Ingestion;
using DndMcpAICsharpFun.Infrastructure.Search;

using Polly.Timeout;

namespace DndMcpAICsharpFun.Features.Ingestion;

public sealed partial class BlockIngestionOrchestrator(
    IIngestionTracker tracker,
    IPdfBookmarkReader bookmarkReader,
    IPdfBlockExtractor blockExtractor,
    IEmbeddingService embedding,
    IVectorStoreService vectorStore,
    IBm25CorpusStats bm25Stats,
    ILogger<BlockIngestionOrchestrator> logger) : IBlockIngestionOrchestrator
{
    private const int EmbedBatchSize = 32;
    private const int MinBlockChars = 40;
    private const int MaxBlockChars = 800;
    private const int SplitOverlapChars = 100;

    public async Task IngestBlocksAsync(int recordId, CancellationToken cancellationToken = default, IProgress<BookJobProgress>? progress = null)
    {
        var record = await tracker.GetByIdAsync(recordId, cancellationToken);
        if (record is null)
        {
            LogRecordNotFound(logger, recordId);
            return;
        }

        LogStarting(logger, record.DisplayName, recordId);

        try
        {
            var hash = string.IsNullOrEmpty(record.FileHash)
                ? await ComputeHashAsync(record.FilePath, cancellationToken)
                : record.FileHash;
            await tracker.MarkHashAsync(recordId, hash, cancellationToken);

            progress?.Report(new BookJobProgress(0, 0, "reading PDF"));
            var extraction = await blockExtractor.ExtractBlocksAsync(record.FilePath, cancellationToken, progress);

            var bookmarks = bookmarkReader.ReadBookmarks(record.FilePath);
            TocCategoryMap tocMap;
            if (bookmarks.Count > 0)
            {
                tocMap = new TocCategoryMap(BookmarkTocMapper.Map(bookmarks));
            }
            else
            {
                LogHeadingFallback(logger, record.DisplayName, recordId, extraction.Headings.Count);
                tocMap = new TocCategoryMap(
                    FullCoverageHeadingTocMapper.Map(extraction.Headings, record.DisplayName));
            }

            var version = Enum.TryParse<DndVersion>(record.Version, ignoreCase: true, out var v)
                ? v : DndVersion.Edition2014;

            var chunks = BuildChunks(extraction.Blocks, tocMap, record, version);

            // The bookmark TOC (from PdfPig) and the blocks (from the book extractor) are independent page sources;
            // when they don't align, blocks miss their section. VRGR (2026-12-21) kept 6 chunks of ~1,400 this way,
            // so it is not enough to rebuild only when nothing matched: rebuild from the same-source heading TOC
            // and use it whenever the bookmarks place under half as many chunks. Guarded on bookmarks.Count > 0
            // so the bookmarkless path (tocMap is already heading-derived) never rebuilds redundantly.
            if (extraction.Headings.Count > 0 && bookmarks.Count > 0)
            {
                var headingChunks = BuildChunks(extraction.Blocks,
                    new TocCategoryMap(FullCoverageHeadingTocMapper.Map(extraction.Headings, record.DisplayName)),
                    record, version);
                if (PreferHeadingToc(chunks.Count, headingChunks.Count))
                {
                    LogBookmarkTocFallback(logger, record.DisplayName, recordId, extraction.Headings.Count);
                    chunks = headingChunks;
                }
            }

            if (chunks.Count == 0)
            {
                LogNoBlocksMatched(logger, record.DisplayName, recordId);
                await tracker.MarkFailedAsync(recordId,
                    "No ingestable content found: the PDF produced no prose blocks in any section.",
                    CancellationToken.None);
                return;
            }

            // Contribute this book's corpus statistics to the global BM25 store so doc-side IDF
            // is computed once from the whole corpus (not per-batch). df = number of this book's
            // chunks containing the term; totalTokens = sum of every chunk's token count.
            var termDf = new Dictionary<string, int>();
            long totalTokens = 0;
            foreach (var chunk in chunks)
            {
                var tokens = Bm25Vectorizer.Tokenize(chunk.Text);
                totalTokens += tokens.Count;
                foreach (var term in new HashSet<string>(tokens))
                    termDf[term] = termDf.TryGetValue(term, out var c) ? c + 1 : 1;
            }

            // Everything is embedded before the old blocks go, so a failure here leaves the book as it was.
            var batches = new List<(List<BlockChunk> Chunks, List<string> Texts, IList<float[]> Vectors)>();
            var embedded = 0;
            foreach (var batch in chunks.Chunk(EmbedBatchSize))
            {
                cancellationToken.ThrowIfCancellationRequested();
                var batchTexts = batch.Select(static c => c.Text).ToList();
                batches.Add((batch.ToList(), batchTexts, await embedding.EmbedAsync(batchTexts, cancellationToken)));
                embedded += batch.Length;
                progress?.Report(new BookJobProgress(embedded, chunks.Count, null));
            }

            await bm25Stats.ApplyBookAsync(hash, termDf, chunks.Count, totalTokens, cancellationToken);
            var stats = await bm25Stats.ReadAsync(cancellationToken);

            if (record.ChunkCount.HasValue)
                await vectorStore.DeleteBlocksByHashAsync(hash, cancellationToken);

            var done = 0;
            foreach (var (batch, batchTexts, vectors) in batches)
            {
                var sparseVectors = Bm25Vectorizer.ComputeDocVectors(batchTexts, stats);
                var points = batch
                    .Zip(vectors, static (chunk, vec) => (chunk, vec))
                    .Zip(sparseVectors, (t, sparse) => (t.chunk, t.vec, sparse, hash))
                    .ToList();
                await vectorStore.UpsertBlocksAsync(points, cancellationToken);
                done += batch.Count;
                LogBatch(logger, done, chunks.Count, recordId);
            }

            await tracker.MarkJsonIngestedAsync(recordId, chunks.Count, cancellationToken);
            LogDone(logger, record.DisplayName, recordId, chunks.Count);
        }
        catch (Exception ex) when (ex is OperationCanceledException or TimeoutRejectedException)
        {
            // The caller still sees the exception; without this the book stays Processing.
            await tracker.MarkFailedAsync(recordId, IngestionTracker.InterruptedError, CancellationToken.None);
            throw;
        }
        catch (BookExtractorBusyException ex)
        {
            LogFailed(logger, ex, record.DisplayName, recordId);
            await tracker.MarkFailedAsync(recordId, ex.Message, CancellationToken.None);
        }
        catch (Exception ex)
        {
            LogFailed(logger, ex, record.DisplayName, recordId);
            var failureMessage = $"Block ingestion failed: {ex.Message}";
            await tracker.MarkFailedAsync(recordId, failureMessage, CancellationToken.None);
        }
    }

    /// <summary>
    /// Splits a block's text into overlapping windows so each window fits comfortably
    /// in the embedding model's context. Blocks shorter than <see cref="MaxBlockChars"/>
    /// pass through unchanged.
    /// </summary>
    public static IEnumerable<string> SplitLongBlock(string text)
    {
        if (string.IsNullOrEmpty(text) || text.Length <= MaxBlockChars)
        {
            yield return text;
            yield break;
        }

        var pos = 0;
        while (pos < text.Length)
        {
            var end = Math.Min(pos + MaxBlockChars, text.Length);

            // Prefer breaking at a word boundary near the end of the window.
            if (end < text.Length)
            {
                var searchFrom = Math.Max(pos + MaxBlockChars - 200, pos + 1);
                var lastSpace = text.LastIndexOf(' ', end - 1, end - searchFrom);
                if (lastSpace > pos + 100) end = lastSpace;
            }

            yield return text[pos..end];

            if (end >= text.Length) yield break;
            pos = Math.Max(pos + 1, end - SplitOverlapChars);
        }
    }

    /// <summary>True when the book's own headings place more than twice as many chunks as its bookmarks:
    /// the bookmarks' pages don't line up with the extractor's (the old rule fired only at zero).</summary>
    internal static bool PreferHeadingToc(int bookmarkChunks, int headingChunks) =>
        headingChunks > 0 && bookmarkChunks * 2 < headingChunks;

    internal static List<BlockChunk> BuildChunks(
        IReadOnlyList<PdfBlock> blocks,
        TocCategoryMap tocMap,
        IngestionRecord record,
        DndVersion version)
    {
        // A book registered without a 5etools key still has its catalog key; without one no search by book finds it.
        var sourceKey = record.FivetoolsSourceKey ?? BookCatalog.DisplayNameToKey.GetValueOrDefault(record.DisplayName);
        var chunks = new List<BlockChunk>();
        var globalIndex = 0;
        foreach (var block in blocks)
        {
            if (block.Text.Length < MinBlockChars) continue;
            if (IsMostlyNumeric(block.Text)) continue;

            var entry = tocMap.GetEntry(block.PageNumber);
            if (entry is null) continue;

            foreach (var splitText in SplitLongBlock(block.Text))
            {
                var meta = new BlockMetadata(
                    SourceBook: record.DisplayName,
                    Version: version,
                    Category: entry.Category ?? ContentCategory.Rule,
                    SectionTitle: entry.Title,
                    SectionStart: entry.StartPage,
                    SectionEnd: entry.EndPage ?? int.MaxValue,
                    PageNumber: block.PageNumber,
                    BlockOrder: block.Order,
                    GlobalIndex: globalIndex++,
                    BookType: record.BookType,
                    SourceKey: sourceKey);
                chunks.Add(new BlockChunk(splitText, meta));
            }
        }
        return chunks;
    }

    private static bool IsMostlyNumeric(string text)
    {
        var letters = 0;
        var digitsOrPunct = 0;
        foreach (var c in text)
        {
            if (char.IsLetter(c)) letters++;
            else if (char.IsDigit(c) || char.IsPunctuation(c) || char.IsSymbol(c) || char.IsWhiteSpace(c)) digitsOrPunct++;
        }
        var total = letters + digitsOrPunct;
        return total > 0 && letters * 100 / total < 40;
    }

    private static async Task<string> ComputeHashAsync(string filePath, CancellationToken ct)
    {
        await using var stream = File.OpenRead(filePath);
        var hash = await SHA256.HashDataAsync(stream, ct);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Block ingestion record {Id} not found")]
    private static partial void LogRecordNotFound(ILogger logger, int id);

    [LoggerMessage(Level = LogLevel.Information, Message = "Starting block ingestion for {DisplayName} (id={Id})")]
    private static partial void LogStarting(ILogger logger, string displayName, int id);

    [LoggerMessage(Level = LogLevel.Information,
        Message = "No bookmarks for {DisplayName} (id={Id}) — using heading-derived full-coverage TOC from {HeadingCount} headings")]
    private static partial void LogHeadingFallback(ILogger logger, string displayName, int id, int headingCount);

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "Bookmark TOC placed under half the blocks for {DisplayName} (id={Id}) — using the heading-derived TOC from {HeadingCount} headings")]
    private static partial void LogBookmarkTocFallback(ILogger logger, string displayName, int id, int headingCount);

    [LoggerMessage(Level = LogLevel.Warning, Message = "No blocks matched any section for {DisplayName} (id={Id})")]
    private static partial void LogNoBlocksMatched(ILogger logger, string displayName, int id);

    [LoggerMessage(Level = LogLevel.Information, Message = "Block batch {Done}/{Total} upserted for book {BookId}")]
    private static partial void LogBatch(ILogger logger, int done, int total, int bookId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Block ingestion completed for {DisplayName} (id={Id}): {Count} blocks")]
    private static partial void LogDone(ILogger logger, string displayName, int id, int count);

    [LoggerMessage(Level = LogLevel.Error, Message = "Block ingestion failed for {DisplayName} (id={Id})")]
    private static partial void LogFailed(ILogger logger, Exception ex, string displayName, int id);
}