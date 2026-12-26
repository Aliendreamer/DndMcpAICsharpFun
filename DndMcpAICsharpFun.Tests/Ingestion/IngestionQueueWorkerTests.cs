using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Admin.Books;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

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