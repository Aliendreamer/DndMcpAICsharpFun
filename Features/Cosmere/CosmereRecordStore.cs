using System.Text.Json;

using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Cosmere;

public interface ICosmereRecordStore
{
    /// <summary>The book's records with corrections and approvals; null when the book has no records file.</summary>
    Task<OverlayResult?> LoadAsync(string slug, CancellationToken ct);

    Task CorrectAsync(string slug, string recordId, string field, JsonElement value, string reason, CancellationToken ct);

    Task RemoveCorrectionAsync(string slug, string recordId, string field, CancellationToken ct);

    Task ApproveAsync(string slug, string recordId, string reason, CancellationToken ct);
}

/// <summary>
/// Reads a Cosmere book's records and writes what an admin decides about them, under the lock a reading takes. The
/// records are files, so the database's look-only guard does not reach them: every save asks the session here.
/// </summary>
public sealed class CosmereRecordStore(
    IOptions<EntityIngestionOptions> options,
    IIngestionTracker tracker,
    CanonicalBookLocks locks,
    DbSessionContext session,
    TimeProvider time) : ICosmereRecordStore
{
    private string Directory => options.Value.CanonicalDirectory;

    public async Task<OverlayResult?> LoadAsync(string slug, CancellationToken ct)
    {
        if (await CosmereBooks.FindAsync(tracker, slug, ct) is not { } book) return null;
        var read = await ReadAsync<CosmereRecordsFile>(CosmereReading.RecordsPath(Directory, book.Slug), ct);
        return read is null ? null : RecordOverlay.Apply(read, await OverridesAsync(book.Slug, ct));
    }

    public Task CorrectAsync(
        string slug, string recordId, string field, JsonElement value, string reason, CancellationToken ct)
    {
        RequireReason(reason);
        var right = value.Clone();
        return SaveAsync(slug, recordId, (record, overrides) =>
        {
            var read = RecordOverlay.Value(record, field)
                       ?? throw new ArgumentException($"The record has no field '{field}'.", nameof(field));
            RequireSameShape(field, read, right);
            var correction = new RecordCorrection(recordId, field, read.Clone(), right, reason.Trim(), time.GetUtcNow());
            return overrides with
            {
                Corrections = [.. overrides.Corrections.Where(c => !Of(c, recordId, field)), correction],
            };
        }, ct);
    }

    public Task RemoveCorrectionAsync(string slug, string recordId, string field, CancellationToken ct) =>
        SaveAsync(slug, recordId, (_, overrides) => overrides.Corrections.Any(c => Of(c, recordId, field))
            ? overrides with { Corrections = [.. overrides.Corrections.Where(c => !Of(c, recordId, field))] }
            : throw new ArgumentException($"No correction of '{field}' to remove.", nameof(field)), ct);

    public Task ApproveAsync(string slug, string recordId, string reason, CancellationToken ct)
    {
        RequireReason(reason);
        return SaveAsync(slug, recordId, (record, overrides) => overrides with
        {
            Approvals =
            [
                .. overrides.Approvals.Where(a => a.RecordId != recordId),
                new RecordApproval(recordId, RecordOverlay.Seen(record), reason.Trim(), time.GetUtcNow()),
            ],
        }, ct);
    }

    private async Task SaveAsync(
        string slug, string recordId, Func<CosmereRecord, RecordOverrides, RecordOverrides> change, CancellationToken ct)
    {
        if (session.IsReadOnly) throw new LookOnlyException();
        var book = await CosmereBooks.FindAsync(tracker, slug, ct) ?? throw UnknownBook();
        using (await locks.AcquireAsync(CosmereReading.LockKey(book.Slug), ct))
        {
            // Asked again under the lock: a deletion may have been first.
            if (await CosmereBooks.FindAsync(tracker, slug, ct) is null) throw UnknownBook();
            var read = await ReadAsync<CosmereRecordsFile>(CosmereReading.RecordsPath(Directory, book.Slug), ct)
                       ?? throw new InvalidOperationException("This book has no records.");
            var record = read.Records.FirstOrDefault(r => r.Id == recordId)
                         ?? throw new KeyNotFoundException($"No record '{recordId}' in this book.");
            var next = change(record, await OverridesAsync(book.Slug, ct));
            await WriteAsync(CosmereReading.OverridesPath(Directory, book.Slug), next, ct);
        }
    }

    private static KeyNotFoundException UnknownBook() => new("No such Cosmere book.");

    private static bool Of(RecordCorrection correction, string recordId, string field) =>
        correction.RecordId == recordId && correction.Field == field;

    // An unreadable overrides file throws, so it is never replaced by a new one.
    private async Task<RecordOverrides> OverridesAsync(string slug, CancellationToken ct) =>
        await ReadAsync<RecordOverrides>(CosmereReading.OverridesPath(Directory, slug), ct) ?? RecordOverrides.None;

    private static async Task<T?> ReadAsync<T>(string path, CancellationToken ct) where T : class
    {
        if (!File.Exists(path)) return null;
        await using var stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<T>(stream, CosmereJson.Options, ct)
               ?? throw new JsonException($"{Path.GetFileName(path)} is empty.");
    }

    private static async Task WriteAsync(string path, RecordOverrides overrides, CancellationToken ct)
    {
        var temp = path + ".tmp";
        try
        {
            await using (var stream = File.Create(temp))
                await JsonSerializer.SerializeAsync(stream, overrides, CosmereJson.Options, ct);
            File.Move(temp, path, overwrite: true);
        }
        finally
        {
            File.Delete(temp);
        }
    }

    private static void RequireReason(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("A reason is required.", nameof(reason));
    }

    // A record's fields hold strings, whole numbers, lists and objects; a name is never empty.
    private static void RequireSameShape(string field, JsonElement read, JsonElement value)
    {
        var same = read.ValueKind switch
        {
            JsonValueKind.True or JsonValueKind.False => value.ValueKind is JsonValueKind.True or JsonValueKind.False,
            JsonValueKind.Number => value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out _),
            _ => value.ValueKind == read.ValueKind,
        };
        if (!same || field == RecordFields.Name && string.IsNullOrWhiteSpace(value.GetString()))
            throw new ArgumentException($"'{field}' needs a value of the same kind as the one read.", nameof(value));
    }
}