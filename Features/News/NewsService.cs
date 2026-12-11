using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.News;

public interface INewsService
{
    Task<NewsResult> GetAsync(CancellationToken ct);
}

/// <summary>
/// The feed behind a FusionCache entry (one read for any number of simultaneous callers). A failed read never throws:
/// it returns the last good list (or nothing) marked stale, and that answer is kept only 15 minutes so the next
/// open retries soon. The last good list is remembered here, not read back from the cache, so staleness is explicit.
/// </summary>
public sealed class NewsService(IHttpClientFactory http, IFusionCache cache, string feedUrl, ILogger<NewsService> log) : INewsService
{
    public const string ClientName = "dnd-news";
    public const string CacheKey = "news:feed";
    public static readonly TimeSpan RetryAfter = TimeSpan.FromMinutes(15);

    private IReadOnlyList<NewsItem> _lastGood = [];

    public async Task<NewsResult> GetAsync(CancellationToken ct) =>
        await cache.GetOrSetAsync<NewsResult>(CacheKey, async (ctx, token) =>
        {
            try
            {
                using var client = http.CreateClient(ClientName);
                var xml = await client.GetStringAsync(feedUrl, token);
                var items = NewsFeedParser.Parse(xml);
                if (items.Count == 0)
                {
                    throw new InvalidOperationException("The feed held no usable items.");
                }

                _lastGood = items;
                return new NewsResult(items, false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException || !token.IsCancellationRequested)
            {
                log.LogWarning(ex, "Could not read the news feed");
                ctx.Options.Duration = RetryAfter;
                return new NewsResult(_lastGood, true);
            }
        }, token: ct);
}