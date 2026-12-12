using DndMcpAICsharpFun.Features.News;
using DndMcpAICsharpFun.Infrastructure.Http;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Extensions;

public static class NewsExtensions
{
    public const string CacheName = "news";

    /// <summary>The news sites (<c>News:Sources</c>, or the five defaults): a resilient client, a three-hour FusionCache named <c>news</c>, and the reader.</summary>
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
        var configured = config.GetSection("News:Sources").Get<NewsSource[]>();
        IReadOnlyList<NewsSource> sources = configured is { Length: > 0 } ? configured : NewsSource.Defaults;
        services.AddSingleton<INewsService>(sp => new NewsService(
            sp.GetRequiredService<IHttpClientFactory>(),
            sp.GetRequiredService<IFusionCacheProvider>().GetCache(CacheName),
            sources,
            sp.GetRequiredService<ILogger<NewsService>>()));
        return services;
    }
}