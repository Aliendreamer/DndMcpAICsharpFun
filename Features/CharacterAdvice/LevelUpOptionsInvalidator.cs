using DndMcpAICsharpFun.Features.Admin.Books;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.LevelUp;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.CharacterAdvice;

/// <summary>
/// Drops the caches read from entities when a book is registered or deleted, when a book job ends and when entities
/// are written (review saves, imports, duplicate compaction).
/// </summary>
public sealed class LevelUpOptionsInvalidator : IBookListInvalidator
{
    private readonly IFusionCache _cache;
    private readonly IFusionCache _classData;
    private readonly IFusionCache _bastions;
    private readonly IFusionCache _weapons;
    private readonly IFusionCache _monsters;
    private readonly ClassDataWarmup? _warmup;

    public LevelUpOptionsInvalidator(IFusionCacheProvider provider, BookJobTracker jobs, ClassDataWarmup? warmup = null)
    {
        _cache = provider.GetCache(EntityOptionProvider.CacheName);
        _classData = provider.GetCache(LevelUpServiceCollectionExtensions.CacheName);
        _bastions = provider.GetCache(BastionServiceCollectionExtensions.CacheName);
        _weapons = provider.GetCache(WeaponLookup.CacheName);
        _monsters = provider.GetCache(MonsterCatalog.CacheName);
        _warmup = warmup;
        jobs.Ended += Invalidate;
    }

    /// <summary>Also empties the whole "levelup" cache (class data, subclasses, option lists): it is only a read cache, and
    /// the hero level-up and creation pages must see a changed or new book too. The Bastion and weapon (dice) caches read
    /// entities as well, so they go too. The class data is then loaded again in the background, so the next hero is not
    /// built from a cold cache.</summary>
    public void Invalidate()
    {
        _cache.RemoveByTag(EntityOptionProvider.CacheTag);
        _classData.Clear(allowFailSafe: false);
        _bastions.Clear(allowFailSafe: false);
        _weapons.Clear(allowFailSafe: false);
        _monsters.Clear(allowFailSafe: false);
        _warmup?.Rewarm();
    }
}

/// <summary>Takes the invalidator in its constructor so it exists from startup and its job-end subscription is made.</summary>
public sealed class LevelUpOptionsInvalidatorStarter(LevelUpOptionsInvalidator invalidator) : IHostedService
{
    private readonly LevelUpOptionsInvalidator _invalidator = invalidator;

    public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}