using DndMcpAICsharpFun.Features.Admin.Books;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.CharacterAdvice;

/// <summary>
/// Drops the level-up option listings when a book is registered or deleted, and whenever a book job ends
/// (its outcome may have changed the entities).
/// </summary>
public sealed class LevelUpOptionsInvalidator : IBookListInvalidator
{
    private readonly IFusionCache _cache;

    public LevelUpOptionsInvalidator(IFusionCacheProvider provider, BookJobTracker jobs)
    {
        _cache = provider.GetCache(EntityOptionProvider.CacheName);
        jobs.Ended += Invalidate;
    }

    public void Invalidate() => _cache.RemoveByTag(EntityOptionProvider.CacheTag);
}

/// <summary>Takes the invalidator in its constructor so it exists from startup and its job-end subscription is made.</summary>
public sealed class LevelUpOptionsInvalidatorStarter(LevelUpOptionsInvalidator invalidator) : IHostedService
{
    private readonly LevelUpOptionsInvalidator _invalidator = invalidator;

    public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
