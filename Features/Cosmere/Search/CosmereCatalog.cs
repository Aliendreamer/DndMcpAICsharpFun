using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Cosmere.Search;

public interface ICosmereCatalog
{
    /// <summary>The entries of every registered Cosmere book, with the admins' corrections.</summary>
    Task<IReadOnlyList<CosmereEntry>> AllAsync(CancellationToken ct);
}

/// <summary>
/// The entries in memory. A book is kept until its records or its corrections are written again, and the book list is
/// asked each time, so a deleted book is gone at once.
/// </summary>
public sealed partial class CosmereCatalog(
    IServiceScopeFactory scopes, IOptions<EntityIngestionOptions> options, ILogger<CosmereCatalog> logger) : ICosmereCatalog
{
    private sealed record Kept(DateTime Records, DateTime Overrides, string Title, IReadOnlyList<CosmereEntry> Entries);

    private readonly ConcurrentDictionary<string, Kept> _kept = new(StringComparer.Ordinal);

    public async Task<IReadOnlyList<CosmereEntry>> AllAsync(CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var tracker = scope.ServiceProvider.GetRequiredService<IIngestionTracker>();
        var store = scope.ServiceProvider.GetRequiredService<ICosmereRecordStore>();

        var all = new List<CosmereEntry>();
        foreach (var book in (await CosmereBooks.ListAsync(tracker, ct)).OrderBy(b => b.Slug, StringComparer.Ordinal))
            all.AddRange(await BookAsync(store, book, ct));
        return all;
    }

    private async Task<IReadOnlyList<CosmereEntry>> BookAsync(ICosmereRecordStore store, CosmereBook book, CancellationToken ct)
    {
        var directory = options.Value.CanonicalDirectory;
        // Read before the load: a write that comes meanwhile loads the book once more.
        var records = File.GetLastWriteTimeUtc(CosmereReading.RecordsPath(directory, book.Slug));
        var overrides = File.GetLastWriteTimeUtc(CosmereReading.OverridesPath(directory, book.Slug));
        if (_kept.TryGetValue(book.Slug, out var kept)
            && kept.Records == records && kept.Overrides == overrides && kept.Title == book.Title)
            return kept.Entries;

        try
        {
            var loaded = await store.LoadAsync(book.Slug, ct);
            IReadOnlyList<CosmereEntry> entries = loaded is null
                ? []
                : [.. loaded.Records.Select(r => Entry(book, r.Record, loaded.Read.PageOffset ?? 0))];
            _kept[book.Slug] = new Kept(records, overrides, book.Title, entries);
            return entries;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // The type only: the message of a parse error quotes the file.
            LogUnreadable(logger, book.Slug, ex.GetType().Name);
            // Not read again until a file is written: each question would read it anew otherwise.
            _kept[book.Slug] = new Kept(records, overrides, book.Title, []);
            return [];
        }
    }

    private static CosmereEntry Entry(CosmereBook book, CosmereRecord record, int pageOffset)
    {
        var text = CosmereText.Of(record);
        var world = book.Slug.StartsWith("stormlight", StringComparison.Ordinal) ? "Stormlight"
            : book.Slug.StartsWith("mistborn", StringComparison.Ordinal) ? "Mistborn"
            : null;
        int? era = record.Fields.TryGetProperty("era", out var value)
                   && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number)
            ? number
            : null;
        return new(book.Slug, book.Title, world, era, record, text,
            Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text))), record.Page - pageOffset);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The Cosmere book {Slug} can't be read ({Error})")]
    private static partial void LogUnreadable(ILogger logger, string slug, string error);
}