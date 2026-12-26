using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Ingestion.Tracking;

public sealed class IngestionTracker(
    IDbContextFactory<AppDbContext> dbf, TimeProvider time, IEnumerable<IBookListInvalidator>? listInvalidators = null) : IIngestionTracker
{
    public const string InterruptedError = "Ingestion was interrupted. Run it again.";
    public const string LostWhileWaiting = "The app restarted while it was waiting; start it again.";

    private void InvalidateLists()
    {
        if (listInvalidators is null)
            return;
        foreach (var invalidator in listInvalidators)
            invalidator.Invalidate();
    }

    public async Task<IngestionRecord?> GetByHashAsync(string hash, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.IngestionRecords.FirstOrDefaultAsync(r => r.FileHash == hash, ct);
    }

    public async Task<IngestionRecord?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.IngestionRecords.FindAsync([id], ct);
    }

    public async Task<IngestionRecord> CreateAsync(IngestionRecord record, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        record.CreatedAt = time.GetUtcNow().UtcDateTime;
        db.IngestionRecords.Add(record);
        await db.SaveChangesAsync(ct);
        InvalidateLists();
        return record;
    }

    public async Task MarkHashAsync(int id, string fileHash, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        await db.IngestionRecords
            .Where(r => r.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.Status, IngestionStatus.Processing)
                .SetProperty(r => r.FileHash, fileHash), ct);
    }

    public async Task MarkFailedAsync(int id, string error, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        await db.IngestionRecords
            .Where(r => r.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.Status, IngestionStatus.Failed)
                .SetProperty(r => r.Error, error), ct);
    }

    public async Task RecordLastActionAsync(int id, BookAction action, bool ok, string message, CancellationToken ct = default)
    {
        var now = time.GetUtcNow().UtcDateTime;
        await using var db = await dbf.CreateDbContextAsync(ct);
        await db.IngestionRecords
            .Where(r => r.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.LastAction, action)
                .SetProperty(r => r.LastActionAt, now)
                .SetProperty(r => r.LastActionOk, ok)
                .SetProperty(r => r.LastActionMessage, message), ct);
    }

    public async Task SetWaitingActionAsync(int id, BookAction? action, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        await db.IngestionRecords
            .Where(r => r.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.WaitingAction, action), ct);
    }

    public async Task<int> FailWaitingAsync(CancellationToken ct = default)
    {
        var now = time.GetUtcNow().UtcDateTime;
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.IngestionRecords
            .Where(r => r.WaitingAction != null)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.LastAction, r => r.WaitingAction)
                .SetProperty(r => r.LastActionAt, now)
                .SetProperty(r => r.LastActionOk, false)
                .SetProperty(r => r.LastActionMessage, LostWhileWaiting)
                .SetProperty(r => r.WaitingAction, (BookAction?)null), ct);
    }

    public async Task<IList<IngestionRecord>> GetPendingAndFailedAsync(CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.IngestionRecords
            .Where(r => r.Status == IngestionStatus.Pending || r.Status == IngestionStatus.Failed)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<List<IngestionRecord>> GetAllAsync(int limit = 100, int offset = 0, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.IngestionRecords
            .OrderBy(r => r.Id)
            .Skip(offset)
            .Take(limit)
            .ToListAsync(ct);
    }

    public async Task<BookRecordPage> GetPageAsync(BookListQuery query, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var books = db.IngestionRecords.AsNoTracking();
        if (query.Edition is { } edition)
        {
            // Version stores the DndVersion enum name (e.g. "Edition2014"), as written at registration and reconcile.
            var stored = edition.ToString();
            books = books.Where(r => r.Version == stored);
        }
        if (query.Game is { } game)
            books = books.Where(r => r.GameSystem == game);
        if (query.Search?.Trim() is { Length: > 0 } search)
        {
            var pattern = LikePattern.Contains(search);
            books = books.Where(r =>
                EF.Functions.ILike(r.DisplayName, pattern, LikePattern.Escape)
                || (r.FivetoolsSourceKey != null && EF.Functions.ILike(r.FivetoolsSourceKey, pattern, LikePattern.Escape)));
        }

        var total = await books.CountAsync(ct);
        var items = await books
            .OrderBy(r => r.DisplayName).ThenBy(r => r.Id)
            .Skip(query.Skip)
            .Take(Math.Max(1, query.PageSize))
            .ToListAsync(ct);
        return new BookRecordPage(items, total);
    }

    public async Task<int> FailInterruptedAsync(CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.IngestionRecords
            .Where(r => r.Status == IngestionStatus.Processing)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.Status, IngestionStatus.Failed)
                .SetProperty(r => r.Error, InterruptedError), ct);
    }

    public async Task MarkDuplicateAsync(int id, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        await db.IngestionRecords
            .Where(r => r.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.Status, IngestionStatus.Duplicate), ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var deleted = await db.IngestionRecords
            .Where(r => r.Id == id && r.Status != IngestionStatus.Processing)
            .ExecuteDeleteAsync(ct);
        if (deleted > 0) InvalidateLists();
        return deleted > 0;
    }


    public async Task MarkJsonIngestedAsync(int id, int chunkCount, CancellationToken ct = default)
    {
        var now = time.GetUtcNow().UtcDateTime;
        await using var db = await dbf.CreateDbContextAsync(ct);
        await db.IngestionRecords
            .Where(r => r.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.Status, IngestionStatus.JsonIngested)
                .SetProperty(r => r.ChunkCount, chunkCount)
                .SetProperty(r => r.IngestedAt, now)
                .SetProperty(r => r.Error, (string?)null), ct);
    }

    public async Task MarkEntitiesIngestedAsync(int id, int entityCount, CancellationToken ct = default)
    {
        var now = time.GetUtcNow().UtcDateTime;
        await using var db = await dbf.CreateDbContextAsync(ct);
        await db.IngestionRecords
            .Where(r => r.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.Status, IngestionStatus.EntitiesIngested)
                .SetProperty(r => r.EntityCount, entityCount)
                .SetProperty(r => r.IngestedAt, now)
                .SetProperty(r => r.Error, (string?)null), ct);
    }
}