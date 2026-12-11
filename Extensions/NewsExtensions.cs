using DndMcpAICsharpFun.Features.News;
using DndMcpAICsharpFun.Infrastructure.Http;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Extensions;

public static class NewsExtensions
{
    public const string CacheName = "news";
    public const string DefaultFeedUrl = "https://www.dndbeyond.com/posts.rss";

    /// <summary>The D&amp;D Beyond news feed: a resilient client, a three-hour FusionCache named <c>news</c>, and the reader.</summary>
    public static IServiceCollection AddNews(this IServiceCollection services, IConfiguration config)
    {
        services.AddHttpClient(NewsService.ClientName).AddDndResilience(TimeSpan.FromSeconds(10));
        services.AddFusionCache(CacheName)
            .WithDefaultEntryOptions(o =>
            {
                o.Duration = TimeSpan.FromHours(3);
                o.IsFailSafeEnabled = true;
                o.FailSafeMaxDuration = TimeSpan.FromDays(7);
                o.FailSafeThrottleDuration = NewsService.RetryAfter;
            });
        var feedUrl = config.GetValue("News:FeedUrl", DefaultFeedUrl) ?? DefaultFeedUrl;
        services.AddSingleton<INewsService>(sp => new NewsService(
            sp.GetRequiredService<IHttpClientFactory>(),
            sp.GetRequiredService<IFusionCacheProvider>().GetCache(CacheName),
            feedUrl,
            sp.GetRequiredService<ILogger<NewsService>>()));
        return services;
    }
}