using DndMcpAICsharpFun.Features.Ingestion.Tracking;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Admin.Books;

/// <summary>
/// The Books tab's pages of records, cached for a minute per search/edition/page. Everything cached here is
/// dropped when a book job ends (its outcome changed a record) or <see cref="Invalidate"/> is called (a book was
/// registered). Live job state is not cached here.
/// </summary>
public sealed class BookListCache : IBookListInvalidator
{
    private const string ListTag = "bookadmin:list";
    private static readonly FusionCacheEntryOptions PageOptions = new(TimeSpan.FromMinutes(1));

    private readonly IFusionCache _cache;

    public BookListCache(IFusionCache cache, BookJobTracker jobs)
    {
        _cache = cache;
        jobs.Ended += Invalidate;
    }

    public async Task<BookRecordPage> GetOrAddAsync(
        BookListQuery query, Func<CancellationToken, Task<BookRecordPage>> load, CancellationToken ct)
    {
        var key = $"bookadmin:list:{query.Edition}:{query.Game}:{query.Page}:{query.PageSize}:{query.Search?.Trim()}";
        return await _cache.GetOrSetAsync<BookRecordPage>(key,
            async (_, token) => await load(token), PageOptions, tags: [ListTag], token: ct);
    }

    public void Invalidate() => _cache.RemoveByTag(ListTag);
}