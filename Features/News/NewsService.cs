using System.Collections.Concurrent;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.News;

public interface INewsService
{
    /// <summary>One <see cref="SourceNews"/> per source, in source order; a failing source never throws.</summary>
    Task<IReadOnlyList<SourceNews>> GetAllAsync(CancellationToken ct);
}

/// <summary>
/// One FusionCache entry per source (one read per source for any number of simultaneous callers; sources are read in
/// parallel). A failed read never throws: it returns that source's last good list (or nothing) marked stale, kept only
/// 15 minutes so the next open retries soon. The last good list is remembered here, not read back from the cache, so
/// staleness is explicit.
/// </summary>
public sealed class NewsService(IHttpClientFactory http, IFusionCache cache, IReadOnlyList<NewsSource> sources, ILogger<NewsService> log) : INewsService
{
    public const string ClientName = "dnd-news";
    public const string CacheKeyPrefix = "news:feed:";
    public static readonly TimeSpan RetryAfter = TimeSpan.FromMinutes(15);

    private readonly ConcurrentDictionary<string, IReadOnlyList<NewsItem>> _lastGood = new();

    public async Task<IReadOnlyList<SourceNews>> GetAllAsync(CancellationToken ct) =>
        await Task.WhenAll(sources.Select(s => GetGuardedAsync(s, ct)));

    /// <summary>A cache failure outside the read itself must not take the other sources down with it.</summary>
    private async Task<SourceNews> GetGuardedAsync(NewsSource source, CancellationToken ct)
    {
        try
        {
            return await GetOneAsync(source, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            log.LogWarning(ex, "The {Source} news could not be read from the cache", source.Name);
            return new SourceNews(source, _lastGood.GetValueOrDefault(source.Name) ?? [], true);
        }
    }

    private async Task<SourceNews> GetOneAsync(NewsSource source, CancellationToken ct) =>
        await cache.GetOrSetAsync<SourceNews>(CacheKeyPrefix + source.Name, async (ctx, token) =>
        {
            try
            {
                using var client = http.CreateClient(ClientName);
                var xml = await client.GetStringAsync(source.FeedUrl, token);
                var items = NewsFeedParser.Parse(xml, source);
                if (items.Count == 0)
                {
                    throw new InvalidOperationException("The feed held no usable items.");
                }

                _lastGood[source.Name] = items;
                return new SourceNews(source, items, false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException || !token.IsCancellationRequested)
            {
                log.LogWarning(ex, "Could not read the {Source} news feed", source.Name);
                ctx.Options.Duration = RetryAfter;
                return new SourceNews(source, _lastGood.GetValueOrDefault(source.Name) ?? [], true);
            }
        }, token: ct);
}