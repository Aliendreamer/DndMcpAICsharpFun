using DndMcpAICsharpFun.Features.Admin.Books;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.LevelUp;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.CharacterAdvice;

/// <summary>
/// Drops the level-up option listings when a book is registered or deleted, and whenever a book job ends
/// (its outcome may have changed the entities).
/// </summary>
public sealed class LevelUpOptionsInvalidator : IBookListInvalidator
{
    private readonly IFusionCache _cache;
    private readonly IFusionCache _classData;

    public LevelUpOptionsInvalidator(IFusionCacheProvider provider, BookJobTracker jobs)
    {
        _cache = provider.GetCache(EntityOptionProvider.CacheName);
        _classData = provider.GetCache(LevelUpServiceCollectionExtensions.CacheName);
        jobs.Ended += Invalidate;
    }

    /// <summary>Also empties the whole "levelup" cache (class data, subclasses, option lists): it is only a read cache, and
    /// the hero level-up and creation pages must see a changed or new book too.</summary>
    public void Invalidate()
    {
        _cache.RemoveByTag(EntityOptionProvider.CacheTag);
        _classData.Clear(allowFailSafe: false);
    }
}

/// <summary>Takes the invalidator in its constructor so it exists from startup and its job-end subscription is made.</summary>
public sealed class LevelUpOptionsInvalidatorStarter(LevelUpOptionsInvalidator invalidator) : IHostedService
{
    private readonly LevelUpOptionsInvalidator _invalidator = invalidator;

    public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
