using DndMcpAICsharpFun.Features.Admin.Books;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Library;

/// <summary>
/// Drops the Library page's cached book list so a registered, deleted or re-ingested book shows at once.
/// It also clears the list whenever a book job ends (a record changed).
/// </summary>
public sealed class LibraryListInvalidator : IBookListInvalidator
{
    private readonly IFusionCache _cache;

    public LibraryListInvalidator(IFusionCacheProvider provider, BookJobTracker jobs)
    {
        _cache = provider.GetCache(LibraryExtensions.CacheName);
        jobs.Ended += Invalidate;
    }

    public void Invalidate() => _cache.Remove(BookLibrary.ListKey);
}

/// <summary>Takes the invalidator in its constructor so it exists from startup and its job-end subscription is made.</summary>
public sealed class LibraryListInvalidatorStarter(LibraryListInvalidator invalidator) : IHostedService
{
    private readonly LibraryListInvalidator _invalidator = invalidator;

    public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
