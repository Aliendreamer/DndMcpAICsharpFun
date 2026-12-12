using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.LevelUp;

public static class LevelUpServiceCollectionExtensions
{
    public const string CacheName = "levelup";

    /// <summary>The cached class data source (its own FusionCache, six hours by default).</summary>
    public static IServiceCollection AddLevelUp(this IServiceCollection services)
    {
        services.AddFusionCache(CacheName)
            .WithDefaultEntryOptions(o => o.Duration = ClassDataSource.CacheDuration);
        // Scoped: it reads the scoped retrieval service; the cache itself is a shared singleton.
        services.AddScoped<IClassDataSource>(sp => new ClassDataSource(
            sp.GetRequiredService<DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService>(),
            sp.GetRequiredService<Microsoft.EntityFrameworkCore.IDbContextFactory<DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext>>(),
            sp.GetRequiredService<IFusionCacheProvider>().GetCache(CacheName)));
        return services;
    }
}
