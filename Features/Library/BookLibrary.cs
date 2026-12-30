using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.BookPages;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Infrastructure.Ingestion;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.Extensions.Options;

using Polly.Timeout;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Library;

public enum LibraryGroup { Rules2024, Rules2014, Worlds, Cosmere }

/// <param name="IsAdventure">A book only admins see; no other reader ever gets one.</param>
public sealed record LibraryBook(
    string Key, string Title, LibraryGroup Group, int? PageOffset = null, bool IsAdventure = false);

/// <param name="PdfPage">The chapter's PDF page (5etools' printed page plus the book's offset).</param>
public sealed record BookChapter(string Name, int PdfPage);

public sealed record BookEntry(string Name, string Label, int PdfPage);

public interface IBookLibrary
{
    Task<IReadOnlyList<LibraryBook>> ListAsync(CancellationToken ct);
    Task<LibraryBook?> FindAsync(string key, CancellationToken ct);

    /// <summary>The PDF's page count; null when the book is not stored or the extractor cannot say.</summary>
    Task<int?> PageCountAsync(string key, CancellationToken ct);

    Task<IReadOnlyList<BookChapter>> ChaptersAsync(string key, CancellationToken ct);

    /// <summary>The book's accepted entities by name, each with its stored PDF page.</summary>
    Task<IReadOnlyList<BookEntry>> EntriesAsync(string key, CancellationToken ct);
}

public sealed class BookLibrary(
    IBookFileLocator locator,
    IBookExtractorClient extractor,
    IIngestionTracker tracker,
    IOptions<IngestionOptions> ingestion,
    IOptions<EntityIngestionOptions> entityIngestion,
    ICosmereRecordStore cosmereRecords,
    IFusionCache cache,
    DbSessionContext session) : IBookLibrary
{
    private bool SeesAdventures => CosmereAdventures.VisibleTo(session.Current);

    /// <summary>The cache key of the library's book list.</summary>
    public const string ListKey = "list";

    private static string? Text(JsonElement obj, string property) =>
        obj.TryGetProperty(property, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    // The list is kept in memory for everyone, so who sees what is decided after it, never before.
    public async Task<IReadOnlyList<LibraryBook>> ListAsync(CancellationToken ct)
    {
        var all = await AllBooksAsync(ct);
        return SeesAdventures ? all : [.. all.Where(b => !b.IsAdventure)];
    }

    private async Task<IReadOnlyList<LibraryBook>> AllBooksAsync(CancellationToken ct) =>
        await CachedAsync(ListKey, async () =>
        {
            var books = new List<LibraryBook>();
            foreach (var info in BookCatalog.All)
            {
                if (await locator.FindPdfAsync(info.Key, ct) is null) continue;
                var group = info.IsWorld ? LibraryGroup.Worlds
                    : info.Version == DndVersion.Edition2024 ? LibraryGroup.Rules2024
                    : LibraryGroup.Rules2014;
                books.Add(new LibraryBook(info.Key, BookCatalog.Title(info.Key) ?? info.Key, group, info.PageOffset));
            }

            foreach (var book in await CosmereBooks.ListAsync(tracker, ct))
            {
                // A slug that also names a D&D book would open that one.
                if (BookCatalog.ResolveKey(book.Slug) is not null
                    || await locator.FindCosmerePdfAsync(book.Slug, ct) is null) continue;
                // Without a printed page number known, the reader counts the PDF's own pages.
                var offset = (await CosmereAsync(book.Slug, ct))?.Read.PageOffset ?? 0;
                books.Add(new LibraryBook(book.Slug, book.Title, LibraryGroup.Cosmere, offset, book.IsAdventure));
            }

            return books.Count == 0 ? null : (IReadOnlyList<LibraryBook>)books;
        }, ct) ?? [];

    public async Task<LibraryBook?> FindAsync(string key, CancellationToken ct) =>
        (await ListAsync(ct)).FirstOrDefault(b => string.Equals(b.Key, key, StringComparison.OrdinalIgnoreCase));

    public async Task<int?> PageCountAsync(string key, CancellationToken ct)
    {
        var info = Info(key);
        var bookKey = info?.Key ?? (await ShownCosmereBookAsync(key, ct))?.Slug;
        if (bookKey is null) return null;
        var cacheKey = "pages:" + bookKey;
        if (await cache.TryGetAsync<int>(cacheKey, token: ct) is { HasValue: true } hit) return hit.Value;

        var path = info is null
            ? await locator.FindCosmerePdfAsync(bookKey, ct)
            : await locator.FindPdfAsync(bookKey, ct);
        if (path is null) return null;
        try
        {
            var count = await extractor.GetPageCountAsync(Path.GetRelativePath(ingestion.Value.BooksPath, path), ct);
            if (count < 1) return null;
            await cache.SetAsync(cacheKey, count, token: ct);
            return count;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or TimeoutRejectedException
                                       or InvalidOperationException or JsonException
                                   && !ct.IsCancellationRequested)
        {
            return null;
        }
    }

    // A Cosmere book's contents and names are read each time: a new reading or a correction shows at once.
    public async Task<IReadOnlyList<BookChapter>> ChaptersAsync(string key, CancellationToken ct)
    {
        if (Info(key) is { } info)
            return await CachedAsync("chapters:" + info.Key, () => ReadChaptersAsync(info, ct), ct) ?? [];
        if (await ShownCosmereBookAsync(key, ct) is not { } book) return [];
        return (await CosmereAsync(book.Slug, ct))?.Read.Contents
            .Where(c => Shows(book.Slug, c.Page))
            .Select(c => new BookChapter(c.Title, c.Page))
            .ToList() ?? [];
    }

    public async Task<IReadOnlyList<BookEntry>> EntriesAsync(string key, CancellationToken ct)
    {
        if (Info(key) is { } info)
            return await CachedAsync("entries:" + info.Key, () => ReadEntriesAsync(info, ct), ct) ?? [];
        if (await ShownCosmereBookAsync(key, ct) is not { } book) return [];
        return (await CosmereAsync(book.Slug, ct))?.Records
            .Where(r => Shows(book.Slug, r.Record.Page))
            .Select(r => new BookEntry(r.Record.Name, r.Record.Kind, r.Record.Page))
            .OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
            .ToList() ?? [];
    }

    // Null for an adventure this reader may not see, as for an unknown book. Asked of the records, not the kept list.
    private async Task<CosmereBook?> ShownCosmereBookAsync(string key, CancellationToken ct) =>
        await CosmereBooks.FindAsync(tracker, key, ct) is { } book && (!book.IsAdventure || SeesAdventures) ? book : null;

    private bool Shows(string slug, int pdfPage) => SeesAdventures || !CosmereAdventures.HidesPage(slug, pdfPage);

    // An unreadable records file leaves the book its pages, and the library its other books.
    private async Task<OverlayResult?> CosmereAsync(string slug, CancellationToken ct)
    {
        try
        {
            return await cosmereRecords.LoadAsync(slug, ct);
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
            return null;
        }
    }

    private static BookInfo? Info(string key) =>
        BookCatalog.All.FirstOrDefault(b => string.Equals(b.Key, key, StringComparison.OrdinalIgnoreCase));

    // A null loader result (a missing or unreadable source) is returned but never cached, so it is retried.
    private async Task<T?> CachedAsync<T>(string cacheKey, Func<Task<T?>> load, CancellationToken ct) where T : class
    {
        if (await cache.TryGetAsync<T>(cacheKey, token: ct) is { HasValue: true } hit) return hit.Value;
        var value = await load();
        if (value is not null) await cache.SetAsync(cacheKey, value, token: ct);
        return value;
    }

    private async Task<IReadOnlyList<BookChapter>?> ReadChaptersAsync(BookInfo info, CancellationToken ct)
    {
        if (info.FivetoolsSourceKey is not { } sourceKey) return [];
        var path = Path.Combine(entityIngestion.Value.FivetoolsDirectory, "book",
            "book-" + sourceKey.ToLowerInvariant() + ".json");
        if (!File.Exists(path)) return null;
        try
        {
            await using var stream = File.OpenRead(path);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
            if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array) return null;

            var chapters = new List<BookChapter>();
            foreach (var item in data.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object
                    || !item.TryGetProperty("name", out var name) || name.ValueKind != JsonValueKind.String
                    || !item.TryGetProperty("page", out var page) || page.ValueKind != JsonValueKind.Number
                    || !page.TryGetInt32(out var printed)
                    || BookCatalog.PdfPage(info.Key, printed) is not { } pdfPage) continue;
                chapters.Add(new BookChapter(name.GetString()!, pdfPage));
            }

            return chapters;
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
            return null;
        }
    }

    private async Task<IReadOnlyList<BookEntry>?> ReadEntriesAsync(BookInfo info, CancellationToken ct)
    {
        var records = await tracker.GetAllAsync(int.MaxValue, 0, ct);
        var path = records
            .Where(r => BookFileLocator.IsRecordOf(r, info.Key))
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => Path.Combine(entityIngestion.Value.CanonicalDirectory, EntityIdSlug.BookSlug(r) + ".json"))
            .FirstOrDefault(File.Exists);
        if (path is null) return null;
        try
        {
            await using var stream = File.OpenRead(path);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
            if (doc.RootElement.ValueKind != JsonValueKind.Object
                || !doc.RootElement.TryGetProperty("entities", out var all) || all.ValueKind != JsonValueKind.Array) return null;

            var entries = new List<BookEntry>();
            foreach (var e in all.EnumerateArray())
            {
                // One entry of the wrong shape is skipped on its own; the rest of the book still reads.
                if (e.ValueKind != JsonValueKind.Object
                    || Text(e, "name") is not { } name
                    || !e.TryGetProperty("page", out var pageEl) || pageEl.ValueKind != JsonValueKind.Number
                    || !pageEl.TryGetInt32(out var page) || page < 1
                    || !Enum.TryParse<EntityType>(Text(e, "type"), ignoreCase: true, out var type)) continue;
                // A missing disposition reads as Accepted, the enum's default in the canonical model.
                if (e.TryGetProperty("disposition", out var disp)
                    && !(disp.ValueKind == JsonValueKind.String && disp.GetString() == nameof(EntityDisposition.Accepted))) continue;
                entries.Add(new BookEntry(name, type.ToString(), page));
            }

            return entries.OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
            return null;
        }
    }
}