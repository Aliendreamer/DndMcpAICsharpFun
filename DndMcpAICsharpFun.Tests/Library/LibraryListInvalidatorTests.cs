using DndMcpAICsharpFun.Domain;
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

/// <summary>Builds a real invalidator over a throwaway cache, for tests that only need the dependency satisfied.</summary>
internal static class TestLibraryInvalidator
{
    public static LibraryListInvalidator Create(BookJobTracker? jobs = null)
    {
        var services = new ServiceCollection();
        services.AddFusionCache(LibraryExtensions.CacheName);
        var provider = services.BuildServiceProvider().GetRequiredService<IFusionCacheProvider>();
        jobs ??= new BookJobTracker(Substitute.For<IServiceScopeFactory>(), TimeProvider.System,
            NullLogger<BookJobTracker>.Instance);
        return new LibraryListInvalidator(provider, jobs);
    }
}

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
    public async Task Registration_clears_the_library_list()
    {
        _tracker.CreateAsync(Arg.Any<IngestionRecord>(), Arg.Any<CancellationToken>())
            .Returns(ci => ci.Arg<IngestionRecord>());
        var registration = new BookRegistrationService(_tracker,
            new BookSourceRegistry(Path.Combine(_dir, "none.json")),
            Options.Create(new IngestionOptions { BooksPath = _dir }), _invalidator,
            NullLogger<BookRegistrationService>.Instance);
        await PutListAsync();

        using var pdf = new MemoryStream([1, 2, 3]);
        var result = await registration.RegisterFileAsync(pdf, "a.pdf", "A book", "Edition2024", null, null,
            TestContext.Current.CancellationToken);

        Assert.IsType<BookRegistrationResult.Success>(result);
        Assert.False(await HasListAsync());
    }

    [Fact]
    public async Task Deletion_clears_the_library_list()
    {
        var record = new IngestionRecord
        {
            Id = 7, FilePath = Path.Combine(_dir, "none.pdf"), FileName = "x.pdf", FileHash = string.Empty,
            DisplayName = "X", Status = IngestionStatus.JsonIngested,
        };
        _tracker.GetByIdAsync(7, Arg.Any<CancellationToken>()).Returns(record);
        _tracker.DeleteAsync(7, Arg.Any<CancellationToken>()).Returns(true);
        var deletion = new BookDeletionService(_tracker, Substitute.For<IVectorStoreService>(),
            Substitute.For<IEntityVectorStore>(), Substitute.For<IBm25CorpusStats>(),
            Options.Create(new EntityIngestionOptions { CanonicalDirectory = _dir }), _invalidator,
            NullLogger<BookDeletionService>.Instance);
        await PutListAsync();

        var result = await deletion.DeleteBookAsync(7, TestContext.Current.CancellationToken);

        Assert.Equal(DeleteBookResult.Deleted, result);
        Assert.False(await HasListAsync());
    }
}
