using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Bastions;

internal static class BastionServiceCollectionExtensions
{
    internal const string CacheName = "bastions";

    internal static IServiceCollection AddBastions(this IServiceCollection services)
    {
        services.AddSingleton<BastionRepository>();
        services.AddFusionCache(CacheName)
            .WithDefaultEntryOptions(o => o.Duration = BastionDataSource.CacheDuration);
        // Scoped: it reads the scoped retrieval service; the cache itself is a shared singleton.
        services.AddScoped<IBastionDataSource>(sp => new BastionDataSource(
            sp.GetRequiredService<IEntityRetrievalService>(),
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>(),
            sp.GetRequiredService<IFusionCacheProvider>().GetCache(CacheName),
            log: sp.GetRequiredService<ILogger<BastionDataSource>>()));
        services.AddScoped<BastionService>();
        services.AddHostedService(sp => new BastionDataWarmup(
            sp.GetRequiredService<IServiceScopeFactory>(), sp.GetRequiredService<ILogger<BastionDataWarmup>>()));
        return services;
    }
}
