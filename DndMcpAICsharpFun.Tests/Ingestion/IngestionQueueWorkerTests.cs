using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Admin.Books;
using DndMcpAICsharpFun.Features.Cosmere.Search;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Tests.Cosmere.Search;

using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Ingestion;

public sealed class IngestionQueueWorkerTests
{
    // Whatever put it in the queue, a Cosmere book's text must never reach the search.
    [Fact]
    public async Task Work_for_a_Cosmere_book_is_not_run()
    {
        var orchestrator = Substitute.For<IBlockIngestionOrchestrator>();
        var tracker = Substitute.For<IIngestionTracker>();
        tracker.GetByIdAsync(42, Arg.Any<CancellationToken>())
            .Returns(new IngestionRecord { Id = 42, GameSystem = GameSystem.Cosmere });
        var services = new ServiceCollection();
        services.AddSingleton(tracker);
        services.AddSingleton(orchestrator);
        var sp = services.BuildServiceProvider();
        var jobs = new BookJobTracker(sp.GetRequiredService<IServiceScopeFactory>(), TimeProvider.System,
            NullLogger<BookJobTracker>.Instance);
        var ended = new TaskCompletionSource();
        jobs.Ended += () => ended.TrySetResult();
        var worker = new IngestionQueueWorker(
            sp.GetRequiredService<IServiceScopeFactory>(), jobs, NullLogger<IngestionQueueWorker>.Instance);

        Assert.True(worker.TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestBlocks, 42)));
        await worker.StartAsync(TestContext.Current.CancellationToken);
        await ended.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
        await worker.StopAsync(TestContext.Current.CancellationToken);

        await orchestrator.DidNotReceiveWithAnyArgs().IngestBlocksAsync(default, TestContext.Current.CancellationToken);
        await tracker.Received(1).RecordLastActionAsync(
            42, BookAction.IngestText, false, Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Putting_a_book_into_the_search_goes_to_the_search_of_its_game()
    {
        var entities = Substitute.For<IEntityIngestionOrchestrator>();
        var tracker = Substitute.For<IIngestionTracker>();
        tracker.GetByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(new IngestionRecord { Id = 1, DisplayName = "Some World", GameSystem = GameSystem.Cosmere });
        tracker.GetByIdAsync(2, Arg.Any<CancellationToken>())
            .Returns(new IngestionRecord { Id = 2, DisplayName = "Other", GameSystem = GameSystem.Dnd });
        var catalog = Substitute.For<ICosmereCatalog>();
        catalog.AllForTheFillAsync(Arg.Any<CancellationToken>()).Returns([CosmereShelf.Entry("Blob", slug: "some-world")]);
        var vectors = new FakeCosmereVectors();
        var services = new ServiceCollection();
        services.AddSingleton(tracker);
        services.AddSingleton(entities);
        services.AddSingleton(new CosmereIndex(catalog, vectors, new FakeEmbeddings()));
        var sp = services.BuildServiceProvider();
        var jobs = new BookJobTracker(sp.GetRequiredService<IServiceScopeFactory>(), TimeProvider.System,
            NullLogger<BookJobTracker>.Instance);
        var left = 2;
        var ended = new TaskCompletionSource();
        jobs.Ended += () => { if (Interlocked.Decrement(ref left) == 0) ended.TrySetResult(); };
        var worker = new IngestionQueueWorker(
            sp.GetRequiredService<IServiceScopeFactory>(), jobs, NullLogger<IngestionQueueWorker>.Instance);

        Assert.True(worker.TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestEntities, 1)));
        Assert.True(worker.TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestEntities, 2)));
        await worker.StartAsync(TestContext.Current.CancellationToken);
        await ended.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
        await worker.StopAsync(TestContext.Current.CancellationToken);

        Assert.Equal("some-world.rule.blob", Assert.Single(vectors.Points).Key);
        await entities.Received(1).IngestEntitiesAsync(2, Arg.Any<CancellationToken>());
        await entities.DidNotReceive().IngestEntitiesAsync(1, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_correction_during_a_fill_is_filled_once_more_and_leaves_the_books_last_action()
    {
        var tracker = Substitute.For<IIngestionTracker>();
        tracker.GetByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(new IngestionRecord { Id = 1, DisplayName = "Some World", GameSystem = GameSystem.Cosmere });
        var catalog = Substitute.For<ICosmereCatalog>();
        var running = new TaskCompletionSource();
        var release = new TaskCompletionSource();
        var again = new TaskCompletionSource();
        var reads = 0;
        IReadOnlyList<CosmereEntry> book = [CosmereShelf.Entry("Blob", slug: "some-world")];
        catalog.AllForTheFillAsync(Arg.Any<CancellationToken>()).Returns(async _ =>
        {
            switch (Interlocked.Increment(ref reads))
            {
                case 1:
                    running.TrySetResult();
                    await release.Task;
                    break;
                case 2:
                    again.TrySetResult();
                    break;
            }
            return book;
        });
        var services = new ServiceCollection();
        services.AddSingleton(tracker);
        services.AddSingleton(new CosmereIndex(catalog, new FakeCosmereVectors(), new FakeEmbeddings()));
        var sp = services.BuildServiceProvider();
        var jobs = new BookJobTracker(sp.GetRequiredService<IServiceScopeFactory>(), TimeProvider.System,
            NullLogger<BookJobTracker>.Instance);
        var worker = new IngestionQueueWorker(
            sp.GetRequiredService<IServiceScopeFactory>(), jobs, NullLogger<IngestionQueueWorker>.Instance);
        var ct = TestContext.Current.CancellationToken;
        var correction = new IngestionWorkItem(IngestionWorkType.IngestEntities, 1, Correction: true);

        Assert.True(worker.TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestEntities, 1)));
        await worker.StartAsync(ct);
        await running.Task.WaitAsync(TimeSpan.FromSeconds(5), ct);
        Assert.False(worker.TryEnqueue(correction));
        Assert.False(worker.TryEnqueue(correction));
        release.SetResult();
        await again.Task.WaitAsync(TimeSpan.FromSeconds(5), ct);
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (worker.IsBusy(1) && DateTime.UtcNow < deadline) await Task.Delay(10, ct);
        await worker.StopAsync(ct);

        Assert.Equal(2, reads);
        // The pressed fill has its line; the correction's fill writes none over it.
        await tracker.Received(1).RecordLastActionAsync(
            1, BookAction.ReembedEntities, Arg.Any<bool>(), Arg.Any<string>(), Arg.Any<CancellationToken>());

        // A failure is shown, whoever asked.
        catalog.AllForTheFillAsync(Arg.Any<CancellationToken>()).Returns(Array.Empty<CosmereEntry>());
        var ended = new TaskCompletionSource();
        jobs.Ended += () => ended.TrySetResult();
        var next = new IngestionQueueWorker(
            sp.GetRequiredService<IServiceScopeFactory>(), jobs, NullLogger<IngestionQueueWorker>.Instance);
        Assert.True(next.TryEnqueue(correction));
        await next.StartAsync(ct);
        await ended.Task.WaitAsync(TimeSpan.FromSeconds(5), ct);
        await next.StopAsync(ct);
        await tracker.Received(1).RecordLastActionAsync(
            1, BookAction.ReembedEntities, false, Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task TryEnqueue_DuplicateBookId_WhileInFlight_IsRejected()
    {
        var orchestrator = Substitute.For<IBlockIngestionOrchestrator>();
        var dispatched = new TaskCompletionSource();
        var completionGate = new TaskCompletionSource();
        orchestrator.IngestBlocksAsync(42, Arg.Any<CancellationToken>(), Arg.Any<IProgress<BookJobProgress>?>())
            .Returns(_ => { dispatched.TrySetResult(); return completionGate.Task; });

        var services = new ServiceCollection();
        services.AddSingleton(orchestrator);
        services.AddScoped<IBlockIngestionOrchestrator>(_ => orchestrator);
        services.AddSingleton(Substitute.For<IIngestionTracker>());
        var sp = services.BuildServiceProvider();

        var worker = new IngestionQueueWorker(
            sp.GetRequiredService<IServiceScopeFactory>(),
            new BookJobTracker(sp.GetRequiredService<IServiceScopeFactory>(), TimeProvider.System,
                NullLogger<BookJobTracker>.Instance),
            NullLogger<IngestionQueueWorker>.Instance);

        using var cts = new CancellationTokenSource();
        Assert.True(worker.TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestBlocks, 42)));
        var run = worker.StartAsync(cts.Token);

        await dispatched.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);

        // A second enqueue for the same book id, while the first is still in-flight (the fake
        // orchestrator call is gated on completionGate), must be rejected.
        Assert.False(worker.TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestBlocks, 42)));

        completionGate.TrySetResult();
        cts.Cancel();
        try { await run; } catch (OperationCanceledException) { }
        await worker.StopAsync(CancellationToken.None);
    }

    [Fact]
    public async Task TryEnqueue_SameBookId_AfterJobCompletes_IsAllowedAgain()
    {
        var orchestrator = Substitute.For<IBlockIngestionOrchestrator>();
        var dispatched = new TaskCompletionSource();
        orchestrator.IngestBlocksAsync(42, Arg.Any<CancellationToken>(), Arg.Any<IProgress<BookJobProgress>?>())
            .Returns(_ => { dispatched.TrySetResult(); return Task.CompletedTask; });

        var services = new ServiceCollection();
        services.AddSingleton(orchestrator);
        services.AddScoped<IBlockIngestionOrchestrator>(_ => orchestrator);
        services.AddSingleton(Substitute.For<IIngestionTracker>());
        var sp = services.BuildServiceProvider();

        var worker = new IngestionQueueWorker(
            sp.GetRequiredService<IServiceScopeFactory>(),
            new BookJobTracker(sp.GetRequiredService<IServiceScopeFactory>(), TimeProvider.System,
                NullLogger<BookJobTracker>.Instance),
            NullLogger<IngestionQueueWorker>.Instance);

        using var cts = new CancellationTokenSource();
        Assert.True(worker.TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestBlocks, 42)));
        var run = worker.StartAsync(cts.Token);

        await dispatched.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);

        // The job completes immediately (Task.CompletedTask); the worker's `finally` releases the
        // book id on its own continuation, so poll briefly rather than assert synchronously.
        var deadline = DateTime.UtcNow.AddSeconds(5);
        var reEnqueued = false;
        while (DateTime.UtcNow < deadline)
        {
            if (worker.TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestBlocks, 42)))
            {
                reEnqueued = true;
                break;
            }
            await Task.Delay(20, TestContext.Current.CancellationToken);
        }

        Assert.True(reEnqueued, "book id must be released once its job completes, allowing re-enqueue");

        cts.Cancel();
        try { await run; } catch (OperationCanceledException) { }
        await worker.StopAsync(CancellationToken.None);
    }
}