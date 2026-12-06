using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Ingestion.Tracking;

public sealed class IngestionTracker(IDbContextFactory<AppDbContext> dbf, TimeProvider time) : IIngestionTracker
{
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

    public async Task ResetForReingestionAsync(int id, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        await db.IngestionRecords
            .Where(r => r.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.Status, IngestionStatus.Pending)
                .SetProperty(r => r.Error, (string?)null)
                .SetProperty(r => r.ChunkCount, (int?)null)
                .SetProperty(r => r.IngestedAt, (DateTime?)null), ct);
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

    public async Task MarkEntitiesExtractingAsync(int bookId, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        await db.IngestionRecords
            .Where(r => r.Id == bookId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.Status, IngestionStatus.EntitiesExtracting)
                .SetProperty(r => r.Error, (string?)null), ct);
    }

    public async Task MarkEntitiesExtractedAsync(int bookId, int entityCount, CancellationToken ct = default)
    {
        // Extraction-phase completion: canonical JSON has been written to disk.
        // Downstream ingestion (vector upsert into dnd_entities) is a separate
        // phase and uses MarkEntitiesIngestedAsync to advance to EntitiesIngested.
        // Do NOT overwrite ChunkCount.
        var now = time.GetUtcNow().UtcDateTime;
        await using var db = await dbf.CreateDbContextAsync(ct);
        await db.IngestionRecords
            .Where(r => r.Id == bookId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.Status, IngestionStatus.EntitiesExtracted)
                .SetProperty(r => r.EntityCount, entityCount)
                .SetProperty(r => r.IngestedAt, now)
                .SetProperty(r => r.Error, (string?)null), ct);
    }

    public async Task MarkEntitiesFailedAsync(int bookId, string error, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        await db.IngestionRecords
            .Where(r => r.Id == bookId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.Status, IngestionStatus.EntitiesFailed)
                .SetProperty(r => r.Error, error), ct);
    }
}