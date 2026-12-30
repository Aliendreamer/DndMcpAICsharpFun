using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Cosmere.Search;

public interface ICosmereCatalog
{
    /// <summary>
    /// The entries of the registered Cosmere books that the current user may see, with the admins' corrections.
    /// Everything that answers someone takes this.
    /// </summary>
    Task<IReadOnlyList<CosmereEntry>> AllAsync(CancellationToken ct);

    /// <summary>
    /// Every entry, adventures too, whoever asks: for filling the search only, never for an answer.
    /// </summary>
    Task<IReadOnlyList<CosmereEntry>> AllForTheFillAsync(CancellationToken ct);
}

/// <summary>
/// The entries in memory. A book is kept until its records or its corrections are written again, and the book list is
/// asked each time, so a deleted book is gone at once.
/// </summary>
public sealed partial class CosmereCatalog(
    IServiceScopeFactory scopes, IOptions<EntityIngestionOptions> options, DbSessionContext session,
    ILogger<CosmereCatalog> logger) : ICosmereCatalog
{
    private sealed record Kept(
        DateTime Records, DateTime Overrides, string Title, CosmereWorld? World, bool IsAdventure,
        IReadOnlyList<CosmereEntry> Entries);

    private readonly ConcurrentDictionary<string, Kept> _kept = new(StringComparer.Ordinal);

    // The short versions of a book and the full one: what both have is given from the full one only.
    private static readonly string[] ShortVersions = ["stormlight-starter-rules", "gm-rules-overview"];
    private const string FullVersion = "stormlight-handbook";

    // The main books of each world: what an adventure prints again from them is given from them.
    private static readonly Dictionary<string, IReadOnlyList<string>> MainBooks =
        Enum.GetValues<CosmereWorld>().Where(w => w != CosmereWorld.Several)
            .ToDictionary(w => w.ToString(), w => w.CoreBooks(), StringComparer.Ordinal);

    /// <summary>
    /// The entries the search, the lists and the fill work with: those with something to find, without the short book's
    /// entries whose kind and name the full book has too, and without an adventure's opponents, gear and the like whose
    /// kind and name a main book of its world has (its rules texts and tables stay: they share only their headings).
    /// Worked out from the entries as they are now, so a full book that is added, corrected or deleted counts at once.
    /// The fill leaves the repeated entries out of the vectors: after the full book is deleted they are found by name,
    /// and by meaning after "Put into the search" for their book.
    /// </summary>
    public static IReadOnlyList<CosmereEntry> Searchable(IReadOnlyList<CosmereEntry> all)
    {
        var searchable = all.Where(e => CosmereText.IsSearchable(e.Record)).ToList();
        var full = searchable.Where(e => e.Slug == FullVersion).Select(Named).ToHashSet();
        if (full.Count > 0) searchable.RemoveAll(e => ShortVersions.Contains(e.Slug) && full.Contains(Named(e)));

        var main = searchable
            .Where(e => e.World is { } world && MainBooks.TryGetValue(world, out var slugs) && slugs.Contains(e.Slug))
            .Select(e => (e.World, Named(e)))
            .ToHashSet();
        searchable.RemoveAll(e =>
            e.IsAdventure && e.Record.Kind is not ("rule" or "table") && main.Contains((e.World, Named(e))));
        return searchable;

        static (string, string) Named(CosmereEntry e) => (e.Record.Kind, e.Record.Name.ToUpperInvariant());
    }

    // The books are kept in memory for everyone, so who sees what is decided after it, never before.
    public async Task<IReadOnlyList<CosmereEntry>> AllAsync(CancellationToken ct)
    {
        var all = await AllForTheFillAsync(ct);
        return CosmereAdventures.VisibleTo(session.Current) ? all : [.. all.Where(e => !e.IsAdventure)];
    }

    // An entry that runs onto a hidden page holds what stands there.
    private static bool IsAdventure(CosmereBook book, CosmereRecord record) =>
        book.IsAdventure
        || CosmereAdventures.HidesPage(book.Slug, record.Page)
        || record.Marks.Any(m => CosmereAdventures.HidesPage(book.Slug, m.Page));

    public async Task<IReadOnlyList<CosmereEntry>> AllForTheFillAsync(CancellationToken ct)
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
            && kept.Records == records && kept.Overrides == overrides
            && kept.Title == book.Title && kept.World == book.World && kept.IsAdventure == book.IsAdventure)
            return kept.Entries;

        try
        {
            var loaded = await store.LoadAsync(book.Slug, ct);
            IReadOnlyList<CosmereEntry> entries = loaded is null
                ? []
                : [.. loaded.Records.Select(r => Entry(book, r.Record, loaded.Read.PageOffset ?? 0))];
            _kept[book.Slug] = new Kept(records, overrides, book.Title, book.World, book.IsAdventure, entries);
            return entries;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // The type only: the message of a parse error quotes the file.
            LogUnreadable(logger, book.Slug, ex.GetType().Name);
            // A broken file is not read again until it is written: each question would read it anew otherwise.
            // Anything else, such as the database being away, may pass by the next question.
            if (ex is JsonException or InvalidDataException)
                _kept[book.Slug] = new Kept(records, overrides, book.Title, book.World, book.IsAdventure, []);
            return [];
        }
    }

    private static CosmereEntry Entry(CosmereBook book, CosmereRecord record, int pageOffset)
    {
        var text = CosmereText.Of(record);
        int? era = record.Fields.TryGetProperty("era", out var value)
                   && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number)
            ? number
            : null;
        return new(book.Slug, book.Title, book.World.OfEntries(), era, record, text,
            Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text))), record.Page - pageOffset,
            IsAdventure(book, record));
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The Cosmere book {Slug} can't be read ({Error})")]
    private static partial void LogUnreadable(ILogger logger, string slug, string error);
}