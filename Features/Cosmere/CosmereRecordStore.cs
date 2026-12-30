using System.Text.Json;

using DndMcpAICsharpFun.Features.Ingestion;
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

    /// <param name="shown">The <see cref="ReviewedRecord.Shown"/> of what the admin looked at.</param>
    Task CorrectAsync(
        string slug, string recordId, string shown, IReadOnlyDictionary<string, JsonElement> values, string reason,
        CancellationToken ct);

    Task RemoveCorrectionAsync(string slug, string recordId, string shown, string field, CancellationToken ct);

    Task ApproveAsync(string slug, string recordId, string shown, string reason, CancellationToken ct);

    /// <summary>Removes a decision whose record is gone: a correction, or without a field the approval.</summary>
    Task RemoveGoneAsync(string slug, string recordId, string? field, CancellationToken ct);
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
    TimeProvider time,
    IIngestionQueue queue) : ICosmereRecordStore
{
    private string Directory => options.Value.CanonicalDirectory;

    public async Task<OverlayResult?> LoadAsync(string slug, CancellationToken ct)
    {
        if (await CosmereBooks.FindAsync(tracker, slug, ct) is not { } book) return null;
        var read = await ReadAsync<CosmereRecordsFile>(CosmereReading.RecordsPath(Directory, book.Slug), ct);
        return read is null ? null : RecordOverlay.Apply(read, await OverridesAsync(book.Slug, ct));
    }

    public Task CorrectAsync(
        string slug, string recordId, string shown, IReadOnlyDictionary<string, JsonElement> values, string reason,
        CancellationToken ct)
    {
        RequireReason(reason);
        if (values.Count == 0) throw new ArgumentException("Nothing to correct.", nameof(values));
        var right = values.ToDictionary(v => v.Key, v => v.Value.Clone());
        return IntoSearchAsync(SaveRecordAsync(slug, recordId, shown, (read, record, overrides) =>
        {
            var seen = RecordOverlay.IsTwin(recordId) ? RecordOverlay.Seen(record) : null;
            var now = time.GetUtcNow();
            var corrections = right.Select(v => new RecordCorrection(
                recordId, v.Key, AsRead(read, record, v.Key, v.Value), v.Value, reason.Trim(), now, seen)).ToList();
            // What was approved is no longer what is shown, so the approval goes in the same write.
            return new(
                [.. overrides.Corrections.Where(c => c.RecordId != recordId || !right.ContainsKey(c.Field)), .. corrections],
                Without(overrides.Approvals, recordId));
        }, ct));
    }

    public Task RemoveCorrectionAsync(string slug, string recordId, string shown, string field, CancellationToken ct) =>
        IntoSearchAsync(SaveRecordAsync(slug, recordId, shown, (_, _, overrides) => overrides.Corrections.Any(c => Of(c, recordId, field))
            ? new([.. overrides.Corrections.Where(c => !Of(c, recordId, field))], Without(overrides.Approvals, recordId))
            : throw new ArgumentException($"No correction of '{field}' to remove.", nameof(field)), ct));

    // An answer has the new words at once; only the vectors wait. A refused enqueue means the book has work waiting or
    // running, and the queue fills a corrected book once more after it: that work may have read the entries already.
    private async Task IntoSearchAsync(Task<int> save) =>
        queue.TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestEntities, await save, Correction: true));

    public Task ApproveAsync(string slug, string recordId, string shown, string reason, CancellationToken ct)
    {
        RequireReason(reason);
        return SaveRecordAsync(slug, recordId, shown, (_, record, overrides) => overrides with
        {
            Approvals =
            [
                .. Without(overrides.Approvals, recordId),
                new RecordApproval(recordId, RecordOverlay.Seen(record), reason.Trim(), time.GetUtcNow()),
            ],
        }, ct);
    }

    public Task RemoveGoneAsync(string slug, string recordId, string? field, CancellationToken ct) =>
        SaveAsync(slug, (read, overrides) =>
        {
            if (read.Records.Any(r => r.Id == recordId))
                throw new ArgumentException("This record is in the book: open it to change what was decided.", nameof(recordId));
            var next = field is null
                ? overrides with { Approvals = Without(overrides.Approvals, recordId) }
                : overrides with { Corrections = [.. overrides.Corrections.Where(c => !Of(c, recordId, field))] };
            return next.Approvals.Count < overrides.Approvals.Count || next.Corrections.Count < overrides.Corrections.Count
                ? next
                : throw new ArgumentException("There is no such decision to remove.", nameof(recordId));
        }, ct);

    private static IReadOnlyList<RecordApproval> Without(IReadOnlyList<RecordApproval> approvals, string recordId) =>
        [.. approvals.Where(a => a.RecordId != recordId)];

    /// <summary>
    /// The value the reader gave, to be kept beside the new one; JSON null for a field it left out that other records of
    /// the kind have. Refuses a field the record can't have and a value of another shape.
    /// </summary>
    private static JsonElement AsRead(CosmereRecordsFile file, CosmereRecord record, string field, JsonElement value)
    {
        var read = RecordOverlay.Value(record, field);
        var shapes = read is { } own ? [own]
            : RecordOverlay.MissingFields(file.Records, record).TryGetValue(field, out var sample) ? [sample]
            : Array.Empty<JsonElement>();
        if (shapes.Length == 0) throw new ArgumentException($"The record has no field '{field}'.", nameof(field));
        if (!SameShape(field, shapes[0], value))
            throw new ArgumentException($"'{field}' needs a value of the same kind as the one read.", nameof(value));
        return read?.Clone() ?? JsonSerializer.SerializeToElement<object?>(null);
    }

    /// <summary>A save about one record: refused unless it is still what the page showed.</summary>
    private Task<int> SaveRecordAsync(
        string slug, string recordId, string shown,
        Func<CosmereRecordsFile, CosmereRecord, RecordOverrides, RecordOverrides> change, CancellationToken ct) =>
        SaveAsync(slug, (read, overrides) =>
        {
            var record = read.Records.FirstOrDefault(r => r.Id == recordId)
                         ?? throw new KeyNotFoundException($"No record '{recordId}' in this book.");
            return RecordOverlay.Shown(record, overrides.Corrections) == shown
                ? change(read, record, overrides)
                : throw new RecordChangedException();
        }, ct);

    /// <returns>The book's id.</returns>
    private async Task<int> SaveAsync(
        string slug, Func<CosmereRecordsFile, RecordOverrides, RecordOverrides> change, CancellationToken ct)
    {
        if (session.IsReadOnly) throw new LookOnlyException();
        var book = await CosmereBooks.FindAsync(tracker, slug, ct) ?? throw UnknownBook();
        using (await locks.AcquireAsync(CosmereReading.LockKey(book.Slug), ct))
        {
            // Asked again under the lock: a deletion may have been first.
            if (await CosmereBooks.FindAsync(tracker, slug, ct) is null) throw UnknownBook();
            var read = await ReadAsync<CosmereRecordsFile>(CosmereReading.RecordsPath(Directory, book.Slug), ct)
                       ?? throw new InvalidOperationException("This book has no records.");
            var next = change(read, await OverridesAsync(book.Slug, ct));
            await WriteAsync(CosmereReading.OverridesPath(Directory, book.Slug), next, ct);
        }
        return book.Id;
    }

    private static KeyNotFoundException UnknownBook() => new("No such Cosmere book.");

    private static bool Of(RecordCorrection correction, string recordId, string field) =>
        correction.RecordId == recordId && correction.Field == field;

    // An unreadable overrides file throws, so it is never replaced by a new one. The file is edited by hand too, so its
    // shape is checked here, once, and everything after may rely on it.
    private async Task<RecordOverrides> OverridesAsync(string slug, CancellationToken ct)
    {
        var path = CosmereReading.OverridesPath(Directory, slug);
        var overrides = await ReadAsync<RecordOverrides>(path, ct) ?? RecordOverrides.None;
        return Sound(overrides) ? overrides : throw new JsonException($"{Path.GetFileName(path)} has a wrong shape.");
    }

    private static bool Sound(RecordOverrides overrides) =>
        overrides.Corrections.All(c => c is not null && c.RecordId.Length > 0 && Fits(c.Field, c.Value))
        && overrides.Approvals.All(a => a is not null && a.RecordId.Length > 0)
        && overrides.Corrections.DistinctBy(c => (c.RecordId, c.Field)).Count() == overrides.Corrections.Count
        && overrides.Approvals.DistinctBy(a => a.RecordId).Count() == overrides.Approvals.Count;

    // A name and a text are strings; anything else is one of the record's fields.
    private static bool Fits(string field, JsonElement value) => field switch
    {
        RecordFields.Name => value.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(value.GetString()),
        RecordFields.Text => value.ValueKind == JsonValueKind.String,
        _ => field.Length > RecordFields.Prefix.Length
             && field.StartsWith(RecordFields.Prefix, StringComparison.Ordinal)
             && value.ValueKind != JsonValueKind.Undefined,
    };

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

    /// <summary>A record's fields hold strings, whole numbers, lists and objects; a name is never empty.</summary>
    public static bool SameShape(string field, JsonElement read, JsonElement value) =>
        read.ValueKind switch
        {
            JsonValueKind.True or JsonValueKind.False => value.ValueKind is JsonValueKind.True or JsonValueKind.False,
            JsonValueKind.Number => value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out _),
            _ => value.ValueKind == read.ValueKind,
        }
        && !(field == RecordFields.Name && string.IsNullOrWhiteSpace(value.GetString()));
}