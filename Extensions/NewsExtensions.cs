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
        var warnings = new List<string>();
        var sources = ResolveSources(config, warnings);
        services.AddSingleton<INewsService>(sp =>
        {
            var log = sp.GetRequiredService<ILogger<NewsService>>();
            foreach (var warning in warnings)
            {
                log.LogWarning("{Warning}", warning);
            }

            return new NewsService(
                sp.GetRequiredService<IHttpClientFactory>(),
                sp.GetRequiredService<IFusionCacheProvider>().GetCache(CacheName),
                sources,
                log);
        });
        return services;
    }

    /// <summary>
    /// <c>News:Sources</c> when it holds valid entries, else the defaults. Entries missing a Name, FeedUrl or Host are
    /// dropped, as are later duplicates by Name (case-insensitive); each drop adds a message to <paramref name="warnings"/>.
    /// </summary>
    public static IReadOnlyList<NewsSource> ResolveSources(IConfiguration config, ICollection<string> warnings)
    {
        var configured = config.GetSection("News:Sources").Get<NewsSource[]>() ?? [];
        var valid = new List<NewsSource>();
        foreach (var source in configured)
        {
            if (string.IsNullOrWhiteSpace(source?.Name) || string.IsNullOrWhiteSpace(source.FeedUrl) || string.IsNullOrWhiteSpace(source.Host))
            {
                warnings.Add($"Ignoring a News:Sources entry ('{source?.Name}') that lacks a Name, FeedUrl or Host.");
            }
            else if (valid.Any(v => string.Equals(v.Name, source.Name, StringComparison.OrdinalIgnoreCase)))
            {
                warnings.Add($"Ignoring a duplicate News:Sources entry '{source.Name}'.");
            }
            else
            {
                valid.Add(source);
            }
        }

        return valid.Count > 0 ? valid : NewsSource.Defaults;
    }
}