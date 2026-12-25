using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Admin.Books;
using DndMcpAICsharpFun.Features.Admin.Review;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Admin;

[Collection("postgres")]
public sealed class BookJobTrackerTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 14, 9, 0, 0, TimeSpan.Zero));
    private ServiceProvider _sp = null!;
    private BookJobTracker _jobs = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        var services = new ServiceCollection();
        services.AddSingleton<IDbContextFactory<DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext>>(new TestDb(pg));
        services.AddSingleton<TimeProvider>(_clock);
        services.AddScoped<IIngestionTracker, IngestionTracker>();
        _sp = services.BuildServiceProvider();
        _jobs = new BookJobTracker(_sp.GetRequiredService<IServiceScopeFactory>(), _clock,
            NullLogger<BookJobTracker>.Instance);
    }

    public async ValueTask DisposeAsync() => await _sp.DisposeAsync();

    private async Task<int> NewBookAsync()
    {
        await using var db = pg.NewContext();
        var record = new IngestionRecord
        {
            FilePath = "/books/x.pdf",
            FileName = "x.pdf",
            Version = "2014",
            DisplayName = "X",
            CreatedAt = _clock.GetUtcNow().UtcDateTime,
        };
        db.IngestionRecords.Add(record);
        await db.SaveChangesAsync();
        return record.Id;
    }

    private async Task<IngestionRecord> LoadAsync(int id)
    {
        await using var db = pg.NewContext();
        return await db.IngestionRecords.AsNoTracking().SingleAsync(r => r.Id == id);
    }

    [Fact]
    public async Task A_books_job_is_held_once_and_its_outcome_is_saved()
    {
        await Changed_fires_on_start_report_and_end();
        await Outcome_of_another_action_does_not_release_the_held_job();
        await Complete_persists_last_action_and_clears_running();
        await Complete_without_a_held_job_still_persists_when_the_action_is_given();
        await Fail_persists_error();
        // uses the ids 1 and 2 and leaves them held, on an empty tracker
        await pg.ResetAsync();
        Second_start_for_same_book_is_refused();
    }

    [Fact]
    public async Task The_worker_records_a_thrown_swallowed_or_cancelled_job_as_failed()
    {
        await Worker_failure_reports_fail();
        await Worker_swallowed_failure_recorded_by_orchestrator_reports_fail();
        await Worker_shutdown_cancellation_records_cancelled_outcome();
    }

    [Fact]
    public async Task Work_still_waiting_at_a_restart_is_shown_as_lost()
    {
        var ct = TestContext.Current.CancellationToken;
        var waiting = await NewBookAsync();
        var both = await NewBookAsync();
        var started = await NewBookAsync();
        var scopes = _sp.GetRequiredService<IServiceScopeFactory>();
        // Never started, as with work behind a long job.
        var text = new IngestionQueueWorker(scopes, _jobs, NullLogger<IngestionQueueWorker>.Instance);
        var extraction = new ProgrammaticExtractionQueue(scopes, _jobs, NullLogger<ProgrammaticExtractionQueue>.Instance);
        text.TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestBlocks, waiting));
        text.TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestBlocks, both));
        extraction.TryEnqueue(both);
        extraction.TryEnqueue(started);
        // Taking one of two waiting works leaves the other on the book.
        await _jobs.StartedAsync(both, BookAction.IngestText);
        await _jobs.StartedAsync(started, BookAction.ExtractEntities);
        await _jobs.WaitingSaved.WaitAsync(ct);

        await using var scope = scopes.CreateAsyncScope();
        var failed = await scope.ServiceProvider.GetRequiredService<IIngestionTracker>().FailWaitingAsync(ct);

        using var all = new AssertionScope();
        failed.Should().Be(2);
        var first = await LoadAsync(waiting);
        first.LastAction.Should().Be(BookAction.IngestText);
        first.LastActionOk.Should().BeFalse();
        first.LastActionMessage.Should().Be(IngestionTracker.LostWhileWaiting);
        first.WaitingAction.Should().BeNull();
        (await LoadAsync(both)).LastAction.Should().Be(BookAction.ExtractEntities);
        (await LoadAsync(started)).LastAction.Should().BeNull();
    }

    [Fact]
    public async Task A_failed_search_update_is_shown_on_the_book_with_the_entrys_name()
    {
        var id = await NewBookAsync();
        var ingestion = Substitute.For<IEntityIngestionOrchestrator>();
        ingestion.ReindexEntityAsync(id, "x.monster.goblin", Arg.Any<CancellationToken>())
            .ReturnsForAnyArgs(_ => Task.FromException(new HttpRequestException("Ollama is down.")));
        var services = new ServiceCollection();
        services.AddSingleton<IDbContextFactory<DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext>>(new TestDb(pg));
        services.AddSingleton<TimeProvider>(_clock);
        services.AddScoped<IIngestionTracker, IngestionTracker>();
        services.AddScoped(_ => ingestion);
        await using var sp = services.BuildServiceProvider();
        var jobs = NewTracker(sp);
        var ended = new TaskCompletionSource();
        jobs.Ended += () => ended.TrySetResult();
        var queue = new ReviewReindexQueue();
        using var worker = new ReviewReindexWorker(queue, sp.GetRequiredService<IServiceScopeFactory>(),
            new CanonicalBookLocks(), jobs, NullLogger<ReviewReindexWorker>.Instance);

        var deleted = id + 1000; // deleted after its review: skipped, with no failure on a book that is gone
        queue.Enqueue(new ReviewReindexJob("gone", deleted, "gone.monster.orc", "Orc"));
        queue.Enqueue(new ReviewReindexJob("x", id, "x.monster.goblin", "Goblin"));
        await worker.StartAsync(TestContext.Current.CancellationToken);
        await ended.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        await worker.StopAsync(CancellationToken.None);

        var row = await LoadAsync(id);
        row.LastAction.Should().Be(BookAction.UpdateSearch);
        row.LastActionOk.Should().BeFalse();
        row.LastActionMessage.Should().Contain("Goblin").And.Contain("Ollama is down.");
        await ingestion.DidNotReceive().ReindexEntityAsync(deleted, Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    private async Task Outcome_of_another_action_does_not_release_the_held_job()
    {
        var id = await NewBookAsync();
        _jobs.TryStart(id, BookAction.IngestText).Should().BeTrue();

        await _jobs.CompleteAsync(id, BookAction.FillFields, "done", TestContext.Current.CancellationToken);

        _jobs.Snapshot().Should().ContainKey(id);
        _jobs.Snapshot()[id].Action.Should().Be(BookAction.IngestText);
        (await LoadAsync(id)).LastAction.Should().Be(BookAction.FillFields);

        await _jobs.CompleteAsync(id, BookAction.IngestText, "done", TestContext.Current.CancellationToken);
        _jobs.Snapshot().Should().NotContainKey(id);
    }

    private void Second_start_for_same_book_is_refused()
    {
        _jobs.TryStart(1, BookAction.IngestText).Should().BeTrue();
        _jobs.TryStart(1, BookAction.ExtractEntities).Should().BeFalse();
        _jobs.TryStart(2, BookAction.ExtractEntities).Should().BeTrue();
        _jobs.Snapshot()[1].Action.Should().Be(BookAction.IngestText);
    }

    private async Task Complete_persists_last_action_and_clears_running()
    {
        var id = await NewBookAsync();
        _jobs.TryStart(id, BookAction.FillFields);
        _jobs.Report(id, 3, 10, "page 3");
        _jobs.Snapshot()[id].Should().Be(new BookJobState(BookAction.FillFields, _clock.GetUtcNow(), 3, 10, "page 3"));

        _clock.Advance(TimeSpan.FromMinutes(2));
        await _jobs.CompleteAsync(id, "Filled 12 fields", TestContext.Current.CancellationToken);

        _jobs.Snapshot().Should().NotContainKey(id);
        var row = await LoadAsync(id);
        row.LastAction.Should().Be(BookAction.FillFields);
        row.LastActionOk.Should().BeTrue();
        row.LastActionMessage.Should().Be("Filled 12 fields");
        row.LastActionAt.Should().Be(_clock.GetUtcNow().UtcDateTime);
    }

    private async Task Complete_without_a_held_job_still_persists_when_the_action_is_given()
    {
        var id = await NewBookAsync();
        await _jobs.CompleteAsync(id, BookAction.IngestText, "done", TestContext.Current.CancellationToken);

        (await LoadAsync(id)).LastAction.Should().Be(BookAction.IngestText);
    }

    private async Task Fail_persists_error()
    {
        var id = await NewBookAsync();
        _jobs.TryStart(id, BookAction.ApplyOverrides);

        await _jobs.FailAsync(id, "bad overrides", TestContext.Current.CancellationToken);

        _jobs.Snapshot().Should().NotContainKey(id);
        var row = await LoadAsync(id);
        row.LastAction.Should().Be(BookAction.ApplyOverrides);
        row.LastActionOk.Should().BeFalse();
        row.LastActionMessage.Should().Be("bad overrides");
    }

    private async Task Worker_failure_reports_fail()
    {
        var id = await NewBookAsync();
        var orchestrator = Substitute.For<IBlockIngestionOrchestrator>();
        orchestrator.IngestBlocksAsync(id, Arg.Any<CancellationToken>(), Arg.Any<IProgress<BookJobProgress>?>())
            .Returns(_ => Task.FromException(new InvalidOperationException("parse exploded")));
        var services = new ServiceCollection();
        services.AddSingleton<IDbContextFactory<DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext>>(new TestDb(pg));
        services.AddSingleton<TimeProvider>(_clock);
        services.AddScoped<IIngestionTracker, IngestionTracker>();
        services.AddScoped<IBlockIngestionOrchestrator>(_ => orchestrator);
        await using var sp = services.BuildServiceProvider();
        var jobs = new BookJobTracker(sp.GetRequiredService<IServiceScopeFactory>(), _clock,
            NullLogger<BookJobTracker>.Instance);
        var ended = new TaskCompletionSource();
        jobs.Changed += () => ended.TrySetResult();
        var worker = new IngestionQueueWorker(sp.GetRequiredService<IServiceScopeFactory>(), jobs,
            NullLogger<IngestionQueueWorker>.Instance);

        using var cts = new CancellationTokenSource();
        worker.TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestBlocks, id));
        var run = worker.StartAsync(cts.Token);
        await ended.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        cts.Cancel();
        try { await run; } catch (OperationCanceledException) { }
        await worker.StopAsync(CancellationToken.None);

        var row = await LoadAsync(id);
        row.LastAction.Should().Be(BookAction.IngestText);
        row.LastActionOk.Should().BeFalse();
        row.LastActionMessage.Should().Be("parse exploded");
    }

    private async Task Worker_swallowed_failure_recorded_by_orchestrator_reports_fail()
    {
        var id = await NewBookAsync();
        var orchestrator = Substitute.For<IBlockIngestionOrchestrator>();
        orchestrator.IngestBlocksAsync(id, Arg.Any<CancellationToken>(), Arg.Any<IProgress<BookJobProgress>?>()).Returns(async _ =>
        {
            // What BlockIngestionOrchestrator does on failure: mark the record Failed and return normally.
            await using var db = pg.NewContext();
            await db.IngestionRecords.Where(r => r.Id == id).ExecuteUpdateAsync(s => s
                .SetProperty(r => r.Status, IngestionStatus.Failed)
                .SetProperty(r => r.Error, "No ingestable content"));
        });
        await using var sp = WorkerServices(orchestrator);
        var jobs = NewTracker(sp);
        var ended = new TaskCompletionSource();
        jobs.Changed += () => ended.TrySetResult();
        var worker = new IngestionQueueWorker(sp.GetRequiredService<IServiceScopeFactory>(), jobs,
            NullLogger<IngestionQueueWorker>.Instance);

        using var cts = new CancellationTokenSource();
        worker.TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestBlocks, id));
        var run = worker.StartAsync(cts.Token);
        await ended.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        cts.Cancel();
        try { await run; } catch (OperationCanceledException) { }
        await worker.StopAsync(CancellationToken.None);

        var row = await LoadAsync(id);
        row.LastActionOk.Should().BeFalse();
        row.LastActionMessage.Should().Be("No ingestable content");
    }

    private async Task Worker_shutdown_cancellation_records_cancelled_outcome()
    {
        var id = await NewBookAsync();
        var started = new TaskCompletionSource();
        var orchestrator = Substitute.For<IBlockIngestionOrchestrator>();
        orchestrator.IngestBlocksAsync(id, Arg.Any<CancellationToken>(), Arg.Any<IProgress<BookJobProgress>?>()).Returns(async ci =>
        {
            started.TrySetResult();
            await Task.Delay(Timeout.Infinite, ci.Arg<CancellationToken>());
        });
        await using var sp = WorkerServices(orchestrator);
        var jobs = NewTracker(sp);
        var ended = new TaskCompletionSource();
        jobs.Changed += () => ended.TrySetResult();
        var worker = new IngestionQueueWorker(sp.GetRequiredService<IServiceScopeFactory>(), jobs,
            NullLogger<IngestionQueueWorker>.Instance);

        using var cts = new CancellationTokenSource();
        worker.TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestBlocks, id));
        var run = worker.StartAsync(cts.Token);
        await started.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        cts.Cancel();
        await ended.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        try { await run; } catch (OperationCanceledException) { }
        await worker.StopAsync(CancellationToken.None);

        var row = await LoadAsync(id);
        row.LastActionOk.Should().BeFalse();
        row.LastActionMessage.Should().Be("Cancelled by shutdown");
    }

    private ServiceProvider WorkerServices(IBlockIngestionOrchestrator orchestrator)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IDbContextFactory<DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext>>(new TestDb(pg));
        services.AddSingleton<TimeProvider>(_clock);
        services.AddScoped<IIngestionTracker, IngestionTracker>();
        services.AddScoped(_ => orchestrator);
        return services.BuildServiceProvider();
    }

    private BookJobTracker NewTracker(ServiceProvider sp) =>
        new(sp.GetRequiredService<IServiceScopeFactory>(), _clock, NullLogger<BookJobTracker>.Instance);

    private async Task Changed_fires_on_start_report_and_end()
    {
        var id = await NewBookAsync();
        var fired = 0;
        _jobs.Changed += () => Interlocked.Increment(ref fired);

        _jobs.TryStart(id, BookAction.RenderPages);
        fired.Should().Be(1);
        _jobs.TryStart(id, BookAction.RenderPages); // refused: no event
        fired.Should().Be(1);
        _jobs.Report(id, 1, 2, null);
        fired.Should().Be(2);
        await _jobs.CompleteAsync(id, "ok", TestContext.Current.CancellationToken);
        fired.Should().Be(3);
    }

}