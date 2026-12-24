using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Ingestion.Tracking;

public interface IIngestionTracker
{
    Task<IngestionRecord?> GetByHashAsync(string hash, CancellationToken ct = default);
    Task<IngestionRecord> CreateAsync(IngestionRecord record, CancellationToken ct = default);
    Task MarkHashAsync(int id, string fileHash, CancellationToken ct = default);
    Task MarkFailedAsync(int id, string error, CancellationToken ct = default);
    Task MarkJsonIngestedAsync(int id, int chunkCount, CancellationToken ct = default);
    Task MarkEntitiesIngestedAsync(int id, int entityCount, CancellationToken ct = default);
    Task<IList<IngestionRecord>> GetPendingAndFailedAsync(CancellationToken ct = default);
    Task<List<IngestionRecord>> GetAllAsync(int limit = 100, int offset = 0, CancellationToken ct = default);
    Task<BookRecordPage> GetPageAsync(BookListQuery query, CancellationToken ct = default);
    Task<IngestionRecord?> GetByIdAsync(int id, CancellationToken ct = default);
    Task MarkDuplicateAsync(int id, CancellationToken ct = default);
    /// <summary>Fails every record still Processing: the run that set it is gone. Returns how many.</summary>
    Task<int> FailInterruptedAsync(CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task RecordLastActionAsync(int id, BookAction action, bool ok, string message, CancellationToken ct = default);
    /// <summary>Writes the work waiting for a book, or null when none waits.</summary>
    Task SetWaitingActionAsync(int id, BookAction? action, CancellationToken ct = default);
    /// <summary>For startup: records every book's waiting work as failed, its queue being gone. Returns how many.</summary>
    Task<int> FailWaitingAsync(CancellationToken ct = default);
}