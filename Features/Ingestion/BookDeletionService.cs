using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Cosmere.Search;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.Library;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.VectorStore;
using DndMcpAICsharpFun.Features.VectorStore.Entities;
using DndMcpAICsharpFun.Infrastructure.Ingestion;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Ingestion;

public sealed partial class BookDeletionService(
    IIngestionTracker tracker,
    IVectorStoreService vectorStore,
    IEntityVectorStore entityStore,
    IBm25CorpusStats bm25Stats,
    IOptions<EntityIngestionOptions> entityIngestionOptions,
    IIngestionQueue ingestionQueue,
    IProgrammaticExtractionQueue extractionQueue,
    CanonicalBookLocks locks,
    ICosmereVectors cosmereVectors,
    ILogger<BookDeletionService> logger) : IBookDeletionService
{

    public async Task<DeleteBookResult> DeleteBookAsync(int id, CancellationToken cancellationToken = default)
    {
        var found = await tracker.GetByIdAsync(id, cancellationToken);
        if (found is null)
            return DeleteBookResult.NotFound;

        // A review save or its re-index that is writing this book finishes first; one that comes later finds no book.
        using var held = await locks.AcquireAsync(LockKeyOf(found), cancellationToken);
        var record = await tracker.GetByIdAsync(id, cancellationToken);
        if (record is null)
            return DeleteBookResult.NotFound;

        // Waiting or running work would write the deleted book's entries again, with no record left to delete them by.
        if (record.Status == IngestionStatus.Processing || ingestionQueue.IsBusy(id) || extractionQueue.IsBusy(id))
            return DeleteBookResult.Conflict;

        switch (record.GameSystem)
        {
            case GameSystem.Dnd:
                await DeleteDndDataAsync(record, cancellationToken);
                break;
            case GameSystem.Cosmere:
                await DeleteFromSearchAsync(record, cancellationToken);
                DeleteReading(record);
                break;
            default:
                throw new InvalidOperationException($"Cannot delete a book of the game {record.GameSystem}.");
        }

        if (File.Exists(record.FilePath))
            File.Delete(record.FilePath);

        await tracker.DeleteAsync(id, cancellationToken);
        LogBookDeleted(logger, record.DisplayName, id);
        return DeleteBookResult.Deleted;
    }

    private async Task DeleteDndDataAsync(IngestionRecord record, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(record.FileHash))
            await vectorStore.DeleteBlocksByHashAsync(record.FileHash, cancellationToken);

        if (!string.IsNullOrEmpty(record.FileHash))
            await entityStore.DeleteByFileHashAsync(record.FileHash, cancellationToken);

        if (!string.IsNullOrEmpty(record.FileHash))
            await bm25Stats.RemoveBookAsync(record.FileHash, cancellationToken);

        var canonicalSlug = CanonicalSlugOf(record);
        var canonicalPath = Path.Combine(entityIngestionOptions.Value.CanonicalDirectory, canonicalSlug + ".json");
        // Only delete the canonical file when no OTHER book resolves to the same slug — otherwise a
        // slug collision would delete a different book's canonical file (COR-18).
        var allRecords = await tracker.GetAllAsync(int.MaxValue, 0, cancellationToken);
        var slugSharedByOther = allRecords is not null
            && allRecords.Any(r => r.Id != record.Id && r.GameSystem == GameSystem.Dnd && CanonicalSlugOf(r) == canonicalSlug);
        // A record without a file hash was made from the canonical file ("Reconcile"): that file, with its hand
        // corrections, was never this record's own.
        if (!slugSharedByOther && !string.IsNullOrEmpty(record.FileHash) && File.Exists(canonicalPath))
        {
            File.Delete(canonicalPath);
            LogCanonicalDeleted(logger, record.Id, canonicalPath);
        }
    }

    // The search never shows an entry the catalog doesn't know, so points that stay behind do no harm.
    private async Task DeleteFromSearchAsync(IngestionRecord record, CancellationToken cancellationToken)
    {
        var slug = CanonicalSlugOf(record);
        try
        {
            await cosmereVectors.DeleteAsync(slug, null, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogSearchNotEmptied(logger, slug, ex.GetType().Name);
        }
    }

    // What a reading made is the book's own, since one slug is one book. The overrides
    // hold what people decided and stay, as a D&D book's do.
    private void DeleteReading(IngestionRecord record)
    {
        var directory = entityIngestionOptions.Value.CanonicalDirectory;
        var slug = CanonicalSlugOf(record);
        foreach (var path in new[]
                 {
                     CosmereReading.BookPath(directory, slug),
                     CosmereReading.RecordsPath(directory, slug),
                     CosmereReading.ReportPath(directory, slug),
                 })
        {
            if (!File.Exists(path)) continue;
            File.Delete(path);
            LogCanonicalDeleted(logger, record.Id, path);
        }
    }

    private static string CanonicalSlugOf(IngestionRecord record) =>
        EntityIdSlug.BookSlug(record);

    private static string LockKeyOf(IngestionRecord record) => record.GameSystem == GameSystem.Cosmere
        ? CosmereReading.LockKey(CanonicalSlugOf(record))
        : CanonicalSlugOf(record);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The points of {Slug} could not be removed from the search ({Error})")]
    private static partial void LogSearchNotEmptied(ILogger logger, string slug, string error);

    [LoggerMessage(Level = LogLevel.Information, Message = "Deleted book {DisplayName} (id={Id})")]
    private static partial void LogBookDeleted(ILogger logger, string displayName, int id);

    [LoggerMessage(Level = LogLevel.Information, Message = "Deleted canonical JSON for book {BookId}: {Path}")]
    private static partial void LogCanonicalDeleted(ILogger logger, int bookId, string path);
}