using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Admin.Books;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.Library;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.VectorStore;
using DndMcpAICsharpFun.Features.VectorStore.Entities;
using DndMcpAICsharpFun.Infrastructure.Ingestion;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

using NSubstitute;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Library;

public sealed class LibraryListInvalidatorTests : IDisposable
{
    private readonly ServiceProvider _sp;
    private readonly IFusionCache _cache;
    private readonly IIngestionTracker _tracker = Substitute.For<IIngestionTracker>();
    private readonly BookJobTracker _jobs;
    private readonly LibraryListInvalidator _invalidator;
    private readonly string _dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

    public LibraryListInvalidatorTests()
    {
        var services = new ServiceCollection();
        services.AddSingleton(_tracker);
        services.AddFusionCache(LibraryExtensions.CacheName);
        _sp = services.BuildServiceProvider();
        _cache = _sp.GetRequiredService<IFusionCacheProvider>().GetCache(LibraryExtensions.CacheName);
        _jobs = new BookJobTracker(_sp.GetRequiredService<IServiceScopeFactory>(), TimeProvider.System,
            NullLogger<BookJobTracker>.Instance);
        _invalidator = new LibraryListInvalidator(_sp.GetRequiredService<IFusionCacheProvider>(), _jobs);
    }

    public void Dispose()
    {
        _sp.Dispose();
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    private async Task PutListAsync() =>
        await _cache.SetAsync(BookLibrary.ListKey, "cached", token: TestContext.Current.CancellationToken);

    private async Task<bool> HasListAsync() =>
        (await _cache.TryGetAsync<string>(BookLibrary.ListKey, token: TestContext.Current.CancellationToken)).HasValue;

    [Fact]
    public async Task Ended_clears_the_library_list()
    {
        await PutListAsync();

        await _jobs.CompleteAsync(1, BookAction.IngestText, "done", TestContext.Current.CancellationToken);

        Assert.False(await HasListAsync());
    }

    [Fact]
    public void Invalidate_without_entry_does_not_throw() => _invalidator.Invalidate();

    [Fact]
    public async Task Every_registered_book_list_invalidator_includes_the_library_one()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton(Substitute.For<IServiceScopeFactory>());
        services.AddBookLibrary();
        services.AddBookAdministration();
        await using var sp = services.BuildServiceProvider();
        var cache = sp.GetRequiredService<IFusionCacheProvider>().GetCache(LibraryExtensions.CacheName);
        await cache.SetAsync(BookLibrary.ListKey, "cached", token: TestContext.Current.CancellationToken);

        foreach (var invalidator in sp.GetServices<IBookListInvalidator>())
            invalidator.Invalidate();

        Assert.False((await cache.TryGetAsync<string>(BookLibrary.ListKey, token: TestContext.Current.CancellationToken)).HasValue);
    }
}
