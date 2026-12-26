using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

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
            sp.GetRequiredService<IEntityRetrievalService>(),
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>(),
            sp.GetRequiredService<IFusionCacheProvider>().GetCache(CacheName)));
        services.AddSingleton<DndMcpAICsharpFun.Features.Resolution.IFeatureUseSource>(sp => new DndMcpAICsharpFun.Features.Resolution.FeatureUseSource(
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>(),
            sp.GetRequiredService<IFusionCacheProvider>().GetCache(CacheName)));
        services.AddSingleton<DndMcpAICsharpFun.Features.Resolution.IItemWeightSource>(sp => new DndMcpAICsharpFun.Features.Resolution.ItemWeightSource(
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>(),
            sp.GetRequiredService<IFusionCacheProvider>().GetCache(CacheName)));
        services.AddSingleton<DndMcpAICsharpFun.Features.Resolution.IItemChargeSource>(sp => new DndMcpAICsharpFun.Features.Resolution.ItemChargeSource(
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>(),
            sp.GetRequiredService<IFusionCacheProvider>().GetCache(CacheName)));
        services.AddSingleton<DndMcpAICsharpFun.Features.Resolution.IBastionBonusSource>(sp => new DndMcpAICsharpFun.Features.Resolution.BastionBonusSource(
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>(),
            sp.GetRequiredService<IFusionCacheProvider>().GetCache(CacheName)));
        services.AddSingleton<DndMcpAICsharpFun.Features.StartingGear.IStartingGearSource>(sp => new DndMcpAICsharpFun.Features.StartingGear.StartingGearSource(
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>(),
            sp.GetRequiredService<IFusionCacheProvider>().GetCache(CacheName)));
        services.AddSingleton<DndMcpAICsharpFun.Features.Encounters.Treasure.ITreasureSource>(sp => new DndMcpAICsharpFun.Features.Encounters.Treasure.TreasureSource(
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>(),
            sp.GetRequiredService<IFusionCacheProvider>().GetCache(CacheName)));
        services.AddScoped<DndMcpAICsharpFun.Features.Equipment.IEquipmentCatalog>(sp => new DndMcpAICsharpFun.Features.Equipment.EquipmentCatalog(
            sp.GetRequiredService<IEntityRetrievalService>(),
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>(),
            sp.GetRequiredService<IFusionCacheProvider>().GetCache(CacheName)));
        services.AddScoped<ISpellInfoService>(sp => new SpellInfoService(
            sp.GetRequiredService<IEntityRetrievalService>(),
            sp.GetRequiredService<IFusionCacheProvider>().GetCache(CacheName)));
        services.AddScoped<LevelUpEngine>();
        services.AddScoped<IOriginData, RetrievalOriginData>();
        services.AddSingleton<ILanguageCatalog, LanguageCatalog>();
        services.AddScoped<HeroCreationService>();
        services.AddScoped<HeroLevelUpService>();
        services.AddScoped<HeroSummaryService>();
        // One instance: the hosted start-up run, and the re-warm a book change asks for.
        services.AddSingleton(sp => new ClassDataWarmup(
            sp.GetRequiredService<IServiceScopeFactory>(), sp.GetRequiredService<ILogger<ClassDataWarmup>>(),
            cache: sp.GetRequiredService<IFusionCacheProvider>().GetCache(CacheName)));
        services.AddHostedService(sp => sp.GetRequiredService<ClassDataWarmup>());
        return services;
    }
}