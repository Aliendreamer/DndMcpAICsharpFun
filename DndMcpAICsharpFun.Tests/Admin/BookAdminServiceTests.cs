using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Admin.Books;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Features.VectorStore.Entities;
using DndMcpAICsharpFun.Infrastructure.Ingestion;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Admin;

public sealed class BookAdminServiceTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("book-admin-").FullName;
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 14, 9, 0, 0, TimeSpan.Zero));
    private readonly IIngestionTracker _tracker = Substitute.For<IIngestionTracker>();
    private readonly IIngestionQueue _queue = Substitute.For<IIngestionQueue>();
    private readonly IProgrammaticExtractionQueue _extractQueue = Substitute.For<IProgrammaticExtractionQueue>();
    private readonly IOverridesApplier _applier = Substitute.For<IOverridesApplier>();
    private readonly IBookExtractorClient _extractor = Substitute.For<IBookExtractorClient>();
    private readonly IBookDeletionService _deletion = Substitute.For<IBookDeletionService>();
    private readonly FakeUserStatus _status = new();
    private readonly CanonicalBookLocks _locks = new();
    private readonly ServiceProvider _sp;
    private readonly BookJobTracker _jobs;

    public BookAdminServiceTests()
    {
        _tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(new List<IngestionRecord>());
        var services = new ServiceCollection();
        services.AddSingleton(_tracker);
        _sp = services.BuildServiceProvider();
        _jobs = new BookJobTracker(_sp.GetRequiredService<IServiceScopeFactory>(), _clock,
            NullLogger<BookJobTracker>.Instance);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public void Dispose()
    {
        _sp.Dispose();
        Directory.Delete(_dir, recursive: true);
    }

    private BookAdminService Build()
    {
        var loader = new CanonicalJsonLoader();
        var canonical = Path.Combine(_dir, "canonical");
        var coverage = new FivetoolsCoverageService(new Dictionary<DndMcpAICsharpFun.Domain.Entities.EntityType, EntityBackfillService>(), _dir);
        var fill = new EntityFieldFillService(loader, new CanonicalJsonWriter(), canonical, _dir);
        var registration = new BookRegistrationService(_tracker, new BookSourceRegistry(Path.Combine(_dir, "none.json")),
            Options.Create(new IngestionOptions { BooksPath = _dir }), NullLogger<BookRegistrationService>.Instance);
        return new BookAdminService(
            _tracker, _jobs, _queue, _extractQueue, _applier, fill, loader,
            Substitute.For<IEntityVectorStore>(), new StructuredFactProjector(Substitute.For<IDbContextFactory<AppDbContext>>()),
            _locks, _extractor, _deletion, coverage, registration,
            Options.Create(new IngestionOptions { BooksPath = _dir }),
            Options.Create(new EntityIngestionOptions { CanonicalDirectory = canonical }),
            Options.Create(new EntityExtractionOptions { CanonicalDirectory = canonical }),
            new FusionCache(new FusionCacheOptions()), new BookListCache(new FusionCache(new FusionCacheOptions()), _jobs), _clock, _status, NullLogger<BookAdminService>.Instance);
    }

    private IngestionRecord Book(int id = 1, string? sourceKey = "PHB", IngestionStatus status = IngestionStatus.EntitiesIngested,
        bool withFile = true)
    {
        var path = Path.Combine(_dir, $"b{id}.pdf");
        if (withFile) File.WriteAllText(path, "%PDF");
        var record = new IngestionRecord
        {
            Id = id,
            DisplayName = $"Book {id}",
            FileName = $"b{id}.pdf",
            FilePath = path,
            Version = "2014",
            FivetoolsSourceKey = sourceKey,
            Status = status,
        };
        _tracker.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(record);
        return record;
    }

    private void SetPage(params IngestionRecord[] records) =>
        _tracker.GetPageAsync(Arg.Any<BookListQuery>(), Arg.Any<CancellationToken>())
            .Returns(new BookRecordPage(records, records.Length));

    private static RenderPagesStatus Render(bool running, int rendered = 0, int skipped = 0, int failed = 0) =>
        new(running, 0, 1, "b1.pdf", rendered, skipped, failed, new Dictionary<string, string>(), 1, null);

    /// <summary>Runs each part on a fresh instance: its own folder, doubles and job tracker.</summary>
    private static async Task EachOnItsOwnAsync(params Func<BookAdminServiceTests, Task>[] parts)
    {
        foreach (var part in parts)
        {
            using var fresh = new BookAdminServiceTests();
            await part(fresh);
        }
    }

    [Fact]
    public Task An_action_is_refused_for_an_inactive_admin_an_unknown_busy_or_unfit_book() => EachOnItsOwnAsync(
        t => t.Inactive_acting_admin_is_refused_for_every_mutation(),
        t => t.Unknown_book_is_refused_without_starting_a_job(),
        t => t.Books_being_processed_are_refused_for_queue_actions(),
        t => t.ExtractEntities_is_refused_for_a_non_programmatic_slug(),
        t => t.A_Cosmere_book_is_read_and_refuses_every_DnD_action(),
        t => t.A_second_action_on_a_running_book_is_refused(),
        t => t.RenderPages_without_a_pdf_is_refused(),
        t => t.Register_rejects_a_non_pdf_and_creates_nothing());

    [Fact]
    public Task A_queued_action_holds_the_job_and_a_refused_enqueue_ends_it_as_failed() => EachOnItsOwnAsync(
        t => t.IngestText_enqueues_and_leaves_the_job_held_for_the_worker(),
        t => t.ReembedEntities_enqueues_IngestEntities(),
        t => t.ExtractEntities_enqueues_even_when_a_canonical_file_exists(),
        t => t.A_refused_enqueue_ends_the_held_job_as_failed(),
        t => t.An_enqueue_that_throws_ends_the_held_job_as_failed());

    [Fact]
    public Task An_action_run_here_records_its_outcome_and_releases_the_job() => EachOnItsOwnAsync(
        t => t.ApplyOverrides_completes_with_a_summary(),
        t => t.ApplyOverrides_without_a_programmatic_file_fails_the_job(),
        t => t.FillFields_without_a_canonical_file_fails_the_job(),
        t => t.FillFields_waits_for_the_book_lock(),
        t => t.Delete_removes_the_book_and_ends_the_job(),
        t => t.Delete_of_a_book_being_ingested_is_a_conflict_failure(),
        t => t.A_cancelled_delete_ends_the_job_as_failed(),
        t => t.Maintenance_operations_report_the_path_when_there_is_no_canonical_file(),
        t => t.Register_creates_the_record_and_quietly_starts_the_render());

    [Fact]
    public Task One_books_pages_render_until_done_and_failures_are_recorded() => EachOnItsOwnAsync(
        t => t.RenderPages_polls_until_the_extractor_finishes_and_completes(),
        t => t.RenderPages_with_failed_pages_fails_the_job(),
        t => t.RenderPages_with_an_unreachable_extractor_fails_the_job());

    [Fact]
    public Task Rendering_all_books_runs_once_at_a_time_and_is_watched_to_its_end() => EachOnItsOwnAsync(
        t => t.RenderAll_starts_one_job_for_every_book_with_a_pdf(),
        t => t.RenderAll_holds_the_slot_and_ends_when_the_extractor_finishes(),
        t => t.RenderAll_is_refused_while_a_single_book_render_is_held(),
        t => t.RenderPages_is_refused_while_render_all_is_held(),
        t => t.RenderAll_reports_an_extractor_restart_as_failed(),
        t => t.A_second_RenderAll_is_refused(),
        t => t.RenderAll_start_failure_releases_the_slot(),
        t => t.RenderAll_ends_after_three_failed_status_reads(),
        t => t.Adopt_holds_and_watches_a_running_render(),
        t => t.Adopt_skips_while_a_single_book_render_is_held(),
        t => t.Adopt_does_nothing_when_idle_or_unreachable());

    [Fact]
    public Task The_book_list_shows_live_job_state_and_is_refreshed_by_what_changes_it() => EachOnItsOwnAsync(
        t => t.List_merges_live_state_and_the_slug_flags(),
        t => t.The_page_of_records_is_cached_but_the_live_job_state_is_not(),
        t => t.A_finished_job_invalidates_the_cached_pages(),
        t => t.Delete_invalidates_the_cached_pages(),
        t => t.Register_invalidates_the_cached_pages(),
        t => t.A_page_past_the_end_falls_back_to_the_last_page(),
        t => t.A_failed_page_count_lookup_is_remembered_briefly());

    private async Task Inactive_acting_admin_is_refused_for_every_mutation()
    {
        Book();
        _status.Inactive.Add(5);
        var svc = Build();

        (await svc.RunAsync(1, BookAction.IngestText, 5, Ct)).Ok.Should().BeFalse();
        (await svc.RunAsync(1, BookAction.Delete, 5, Ct)).Ok.Should().BeFalse();
        (await svc.DeleteAsync(1, 5, Ct)).Ok.Should().BeFalse();
        (await svc.RenderAllAsync(5, Ct)).Ok.Should().BeFalse();
        (await svc.RegisterAsync(new MemoryStream([1]), "a.pdf", "A", GameSystem.Dnd, "Edition2014", null, null, null, null, 5, Ct))
            .Should().BeOfType<BookRegistrationResult.BadRequest>();

        _queue.DidNotReceiveWithAnyArgs().TryEnqueue(default!);
        await _deletion.DidNotReceiveWithAnyArgs().DeleteBookAsync(0, Ct);
        _jobs.Snapshot().Should().BeEmpty();
    }

    private async Task A_Cosmere_book_is_read_and_refuses_every_DnD_action()
    {
        var book = Book(sourceKey: null);
        book.GameSystem = GameSystem.Cosmere;
        _extractQueue.TryEnqueue(1).Returns(true);
        var svc = Build();

        foreach (var action in new[]
        {
            BookAction.IngestText, BookAction.ApplyOverrides, BookAction.FillFields,
            BookAction.SyncRelatedLore, BookAction.RebuildRuleTables,
        })
            (await svc.RunAsync(1, action, 1, Ct)).Ok.Should().BeFalse(action.ToString());
        (await svc.CoverageAsync(1, Ct)).Should().BeNull();
        _queue.DidNotReceiveWithAnyArgs().TryEnqueue(default!);
        _jobs.Snapshot().Should().BeEmpty();

        // Its slug is not on the D&D list of books the extractor reads.
        (await svc.RunAsync(1, BookAction.ExtractEntities, 1, Ct)).Ok.Should().BeTrue();
        _extractQueue.Received(1).TryEnqueue(1);
    }

    private async Task Unknown_book_is_refused_without_starting_a_job()
    {
        var result = await Build().RunAsync(9, BookAction.IngestText, 1, Ct);
        result.Ok.Should().BeFalse();
        _jobs.Snapshot().Should().BeEmpty();
    }

    private async Task IngestText_enqueues_and_leaves_the_job_held_for_the_worker()
    {
        Book();
        _queue.TryEnqueue(Arg.Any<IngestionWorkItem>()).Returns(true);

        var result = await Build().RunAsync(1, BookAction.IngestText, 1, Ct);

        result.Ok.Should().BeTrue();
        _queue.Received(1).TryEnqueue(Arg.Is<IngestionWorkItem>(i => i.Type == IngestionWorkType.IngestBlocks && i.BookId == 1));
        _jobs.Snapshot().Should().ContainKey(1);
    }

    private async Task ReembedEntities_enqueues_IngestEntities()
    {
        Book();
        _queue.TryEnqueue(Arg.Any<IngestionWorkItem>()).Returns(true);

        await Build().RunAsync(1, BookAction.ReembedEntities, 1, Ct);

        _queue.Received(1).TryEnqueue(Arg.Is<IngestionWorkItem>(i => i.Type == IngestionWorkType.IngestEntities));
    }

    private async Task A_refused_enqueue_ends_the_held_job_as_failed()
    {
        Book();
        _queue.TryEnqueue(Arg.Any<IngestionWorkItem>()).Returns(false);

        var result = await Build().RunAsync(1, BookAction.IngestText, 1, Ct);

        result.Ok.Should().BeFalse();
        _jobs.Snapshot().Should().BeEmpty();
        await _tracker.Received(1).RecordLastActionAsync(1, BookAction.IngestText, false, Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    private async Task An_enqueue_that_throws_ends_the_held_job_as_failed()
    {
        Book();
        _extractQueue.TryEnqueue(1).Returns(_ => throw new InvalidOperationException("queue closed"));

        var result = await Build().RunAsync(1, BookAction.ExtractEntities, 1, Ct);

        result.Ok.Should().BeFalse();
        _jobs.Snapshot().Should().BeEmpty();
        await _tracker.Received(1).RecordLastActionAsync(1, BookAction.ExtractEntities, false, "queue closed", Arg.Any<CancellationToken>());
    }

    private async Task Books_being_processed_are_refused_for_queue_actions()
    {
        Book(status: IngestionStatus.Processing);
        var result = await Build().RunAsync(1, BookAction.IngestText, 1, Ct);
        result.Ok.Should().BeFalse();
        _queue.DidNotReceiveWithAnyArgs().TryEnqueue(default!);
        _jobs.Snapshot().Should().BeEmpty();
    }

    private async Task ExtractEntities_is_refused_for_a_non_programmatic_slug()
    {
        Book(sourceKey: "NOPE");
        var result = await Build().RunAsync(1, BookAction.ExtractEntities, 1, Ct);
        result.Ok.Should().BeFalse();
        _extractQueue.DidNotReceiveWithAnyArgs().TryEnqueue(default);
    }

    private async Task ExtractEntities_enqueues_even_when_a_canonical_file_exists()
    {
        Book(); // slug of source key PHB resolves via EntityIdSlug.BookSlug
        _extractQueue.TryEnqueue(1).Returns(true);
        Directory.CreateDirectory(Path.Combine(_dir, "canonical"));

        var result = await Build().RunAsync(1, BookAction.ExtractEntities, 1, Ct);

        result.Ok.Should().BeTrue(because: result.Message);
        _extractQueue.Received(1).TryEnqueue(1);
    }

    private async Task A_second_action_on_a_running_book_is_refused()
    {
        Book();
        _queue.TryEnqueue(Arg.Any<IngestionWorkItem>()).Returns(true);
        var service = Build();
        await service.RunAsync(1, BookAction.IngestText, 1, Ct);

        var second = await service.RunAsync(1, BookAction.ApplyOverrides, 1, Ct);

        second.Ok.Should().BeFalse();
        await _applier.DidNotReceiveWithAnyArgs().ApplyAsync(default, Ct, default);
    }

    private async Task ApplyOverrides_completes_with_a_summary()
    {
        Book();
        _applier.ApplyAsync(1, Arg.Any<CancellationToken>(), true).Returns(new ApplyOverridesResult(3, 2, 1));

        var result = await Build().RunAsync(1, BookAction.ApplyOverrides, 1, Ct);

        result.Ok.Should().BeTrue();
        _jobs.Snapshot().Should().BeEmpty();
        await _tracker.Received(1).RecordLastActionAsync(1, BookAction.ApplyOverrides, true, Arg.Is<string>(m => m.Contains('3')), Arg.Any<CancellationToken>());
    }

    private async Task ApplyOverrides_without_a_programmatic_file_fails_the_job()
    {
        Book();
        _applier.ApplyAsync(1, Arg.Any<CancellationToken>(), true).Returns<ApplyOverridesResult?>(_ => throw new NoProgrammaticFileException("no file"));

        var result = await Build().RunAsync(1, BookAction.ApplyOverrides, 1, Ct);

        result.Ok.Should().BeFalse();
        result.Message.Should().Be("no file");
        _jobs.Snapshot().Should().BeEmpty();
        await _tracker.Received(1).RecordLastActionAsync(1, BookAction.ApplyOverrides, false, "no file", Arg.Any<CancellationToken>());
    }

    private async Task FillFields_without_a_canonical_file_fails_the_job()
    {
        Book();
        var result = await Build().RunAsync(1, BookAction.FillFields, 1, Ct);
        result.Ok.Should().BeFalse();
        _jobs.Snapshot().Should().BeEmpty();
    }

    private async Task FillFields_waits_for_the_book_lock()
    {
        Book();
        var svc = Build();
        Task run;
        using (await _locks.AcquireAsync("phb14", Ct))
        {
            run = svc.RunAsync(1, BookAction.FillFields, 1, Ct);
            await Task.Delay(300, Ct);
            run.IsCompleted.Should().BeFalse();
        }
        await run.WaitAsync(TimeSpan.FromSeconds(10), Ct);
    }

    private async Task RenderPages_polls_until_the_extractor_finishes_and_completes()
    {
        Book();
        _extractor.StartRenderPagesAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>()).Returns(Render(true));
        _extractor.GetRenderPagesStatusAsync(Arg.Any<CancellationToken>())
            .Returns(Render(true, rendered: 2), Render(false, rendered: 5, skipped: 1));

        var task = Build().RunAsync(1, BookAction.RenderPages, 1, Ct);
        while (!task.IsCompleted)
        {
            _clock.Advance(TimeSpan.FromSeconds(2));
            await Task.Delay(10, Ct);
        }
        var result = await task;

        result.Ok.Should().BeTrue();
        _jobs.Snapshot().Should().BeEmpty();
        await _tracker.Received(1).RecordLastActionAsync(1, BookAction.RenderPages, true, Arg.Is<string>(m => m.Contains('5')), Arg.Any<CancellationToken>());
    }

    private async Task RenderPages_with_failed_pages_fails_the_job()
    {
        Book();
        _extractor.StartRenderPagesAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>()).Returns(Render(false, failed: 2));
        _extractor.GetRenderPagesStatusAsync(Arg.Any<CancellationToken>()).Returns(Render(false, failed: 2));

        var result = await Build().RunAsync(1, BookAction.RenderPages, 1, Ct);

        result.Ok.Should().BeFalse();
        await _tracker.Received(1).RecordLastActionAsync(1, BookAction.RenderPages, false, Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    private async Task RenderPages_with_an_unreachable_extractor_fails_the_job()
    {
        Book();
        _extractor.StartRenderPagesAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns<RenderPagesStatus>(_ => throw new HttpRequestException("down"));

        var result = await Build().RunAsync(1, BookAction.RenderPages, 1, Ct);

        result.Ok.Should().BeFalse();
        _jobs.Snapshot().Should().BeEmpty();
    }

    private async Task RenderPages_without_a_pdf_is_refused()
    {
        Book(withFile: false);
        var result = await Build().RunAsync(1, BookAction.RenderPages, 1, Ct);
        result.Ok.Should().BeFalse();
        await _extractor.DidNotReceiveWithAnyArgs().StartRenderPagesAsync(default!, Ct);
    }

    private async Task RenderAll_starts_one_job_for_every_book_with_a_pdf()
    {
        var a = Book(1);
        var b = Book(2);
        _tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns([a, b]);
        _extractor.StartRenderPagesAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>()).Returns(Render(true));

        var result = await Build().RenderAllAsync(1, Ct);

        result.Ok.Should().BeTrue();
        await _extractor.Received(1).StartRenderPagesAsync(Arg.Is<IReadOnlyList<string>>(p => p.Count == 2), Arg.Any<CancellationToken>());
    }

    private static RenderPagesStatus RenderProgress(bool running, int done, int total, int rendered = 0) =>
        new(running, done, total, "b1.pdf", rendered, 0, 0, new Dictionary<string, string>(), 1, null);

    private async Task AdvanceUntilAsync(Func<bool> condition)
    {
        for (var i = 0; i < 50 && !condition(); i++)
        {
            _clock.Advance(TimeSpan.FromSeconds(30));
            await Task.Delay(10, Ct);
        }
        condition().Should().BeTrue();
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        for (var i = 0; i < 200 && !condition(); i++) await Task.Delay(10, Ct);
        condition().Should().BeTrue();
    }

    private int StatusReads() =>
        _extractor.ReceivedCalls().Count(c => c.GetMethodInfo().Name == nameof(IBookExtractorClient.GetRenderPagesStatusAsync));

    private void TwoBooks()
    {
        var a = Book(1);
        var b = Book(2);
        _tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns([a, b]);
    }

    private async Task RenderAll_holds_the_slot_and_ends_when_the_extractor_finishes()
    {
        TwoBooks();
        _extractor.StartRenderPagesAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>()).Returns(Render(true));
        _extractor.GetRenderPagesStatusAsync(Arg.Any<CancellationToken>())
            .Returns(RenderProgress(true, 1, 2), Render(false, rendered: 7));
        var svc = Build();

        (await svc.RenderAllAsync(1, Ct)).Ok.Should().BeTrue();
        _jobs.RenderAll.Should().NotBeNull();

        _clock.Advance(TimeSpan.FromSeconds(30));
        await WaitUntilAsync(() => _jobs.RenderAll is { BooksDone: 1 });

        await AdvanceUntilAsync(() => _jobs.RenderAll is null);
        _jobs.LastRenderAll!.Ok.Should().BeTrue();
        _jobs.LastRenderAll.Message.Should().Contain("7");
    }

    private async Task RenderAll_is_refused_while_a_single_book_render_is_held()
    {
        TwoBooks();
        _jobs.TryStart(1, BookAction.RenderPages).Should().BeTrue();

        var result = await Build().RenderAllAsync(1, Ct);

        result.Should().Be(new BookActionResult(false, "A book's page render is running; try again when it ends."));
        _jobs.RenderAll.Should().BeNull();
        await _extractor.DidNotReceive().StartRenderPagesAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>());
    }

    private async Task RenderPages_is_refused_while_render_all_is_held()
    {
        Book();
        _jobs.TryStartRenderAll().Should().BeTrue();

        var result = await Build().RunAsync(1, BookAction.RenderPages, 1, Ct);

        result.Should().Be(new BookActionResult(false, "Rendering all pages is running; try again when it ends."));
        _jobs.Snapshot().Should().BeEmpty();
        await _extractor.DidNotReceive().StartRenderPagesAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>());
    }

    private async Task RenderAll_reports_an_extractor_restart_as_failed()
    {
        TwoBooks();
        _extractor.StartRenderPagesAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>()).Returns(Render(true));
        _extractor.GetRenderPagesStatusAsync(Arg.Any<CancellationToken>()).Returns(Render(false) with { StartedAt = null });

        await Build().RenderAllAsync(1, Ct);
        await AdvanceUntilAsync(() => _jobs.RenderAll is null);

        _jobs.LastRenderAll!.Ok.Should().BeFalse();
        _jobs.LastRenderAll.Message.Should().Be("The book extractor restarted; rendering stopped.");
    }

    private async Task A_second_RenderAll_is_refused()
    {
        TwoBooks();
        _extractor.StartRenderPagesAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>()).Returns(Render(true));
        var svc = Build();

        (await svc.RenderAllAsync(1, Ct)).Ok.Should().BeTrue();
        var second = await svc.RenderAllAsync(1, Ct);

        second.Should().Be(new BookActionResult(false, "Rendering is already running."));
        await _extractor.Received(1).StartRenderPagesAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>());
    }

    private async Task RenderAll_start_failure_releases_the_slot()
    {
        TwoBooks();
        _extractor.StartRenderPagesAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns<RenderPagesStatus>(_ => throw new HttpRequestException("down"));

        var result = await Build().RenderAllAsync(1, Ct);

        result.Ok.Should().BeFalse();
        _jobs.RenderAll.Should().BeNull();
        _jobs.LastRenderAll!.Ok.Should().BeFalse();
    }

    private async Task RenderAll_ends_after_three_failed_status_reads()
    {
        TwoBooks();
        _extractor.StartRenderPagesAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>()).Returns(Render(true));
        _extractor.GetRenderPagesStatusAsync(Arg.Any<CancellationToken>())
            .Returns<RenderPagesStatus>(_ => throw new HttpRequestException("down"));

        await Build().RenderAllAsync(1, Ct);

        for (var i = 1; i <= 2; i++)
        {
            _clock.Advance(TimeSpan.FromSeconds(30));
            await WaitUntilAsync(() => StatusReads() >= i);
        }
        _jobs.RenderAll.Should().NotBeNull();

        await AdvanceUntilAsync(() => _jobs.RenderAll is null);
        _jobs.LastRenderAll!.Ok.Should().BeFalse();
        await _extractor.Received(3).GetRenderPagesStatusAsync(Arg.Any<CancellationToken>());
    }

    private async Task Adopt_holds_and_watches_a_running_render()
    {
        _extractor.GetRenderPagesStatusAsync(Arg.Any<CancellationToken>()).Returns(RenderProgress(true, 1, 3));
        var svc = Build();

        await svc.AdoptRunningRenderAllAsync(Ct);
        await svc.AdoptRunningRenderAllAsync(Ct);

        _jobs.RenderAll.Should().NotBeNull();
        _jobs.RenderAll!.BooksTotal.Should().Be(3);
        await _extractor.Received(1).GetRenderPagesStatusAsync(Arg.Any<CancellationToken>());
        _extractor.ClearReceivedCalls();

        _clock.Advance(TimeSpan.FromSeconds(30));
        await WaitUntilAsync(() => StatusReads() >= 1);
        StatusReads().Should().Be(1);
    }

    private async Task Adopt_skips_while_a_single_book_render_is_held()
    {
        _jobs.TryStart(1, BookAction.RenderPages).Should().BeTrue();
        _extractor.GetRenderPagesStatusAsync(Arg.Any<CancellationToken>()).Returns(RenderProgress(true, 0, 1));

        await Build().AdoptRunningRenderAllAsync(Ct);

        _jobs.RenderAll.Should().BeNull();
    }

    private async Task Adopt_does_nothing_when_idle_or_unreachable()
    {
        var svc = Build();
        _extractor.GetRenderPagesStatusAsync(Arg.Any<CancellationToken>()).Returns(Render(false));
        await svc.AdoptRunningRenderAllAsync(Ct);
        _jobs.RenderAll.Should().BeNull();

        _extractor.GetRenderPagesStatusAsync(Arg.Any<CancellationToken>())
            .Returns<RenderPagesStatus>(_ => throw new HttpRequestException("down"));
        await svc.AdoptRunningRenderAllAsync(Ct);
        _jobs.RenderAll.Should().BeNull();
    }

    private async Task Delete_removes_the_book_and_ends_the_job()
    {
        Book();
        _deletion.DeleteBookAsync(1, Arg.Any<CancellationToken>()).Returns(DeleteBookResult.Deleted);

        var result = await Build().DeleteAsync(1, 1, Ct);

        result.Ok.Should().BeTrue();
        _jobs.Snapshot().Should().BeEmpty();
    }

    private async Task Delete_of_a_book_being_ingested_is_a_conflict_failure()
    {
        Book();
        _deletion.DeleteBookAsync(1, Arg.Any<CancellationToken>()).Returns(DeleteBookResult.Conflict);

        var result = await Build().DeleteAsync(1, 1, Ct);

        result.Ok.Should().BeFalse();
        _jobs.Snapshot().Should().BeEmpty();
    }

    private async Task List_merges_live_state_and_the_slug_flags()
    {
        var phb = Book(1);
        phb.LastAction = BookAction.RenderPages;
        phb.LastActionOk = true;
        var other = Book(2, sourceKey: "ZZZ");
        SetPage(phb, other);
        _extractor.GetPageCountAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(320);
        _jobs.TryStart(2, BookAction.IngestText).Should().BeTrue();

        var rows = (await Build().ListPageAsync(null, null, 1, Ct)).Items;

        rows.Should().HaveCount(2);
        rows[0].CanExtract.Should().BeTrue();
        rows[0].Pages.Should().Be(320);
        rows[0].LastAction.Should().Be(BookAction.RenderPages);
        rows[1].CanExtract.Should().BeFalse();
        rows[1].Running!.Action.Should().Be(BookAction.IngestText);
    }

    private async Task The_page_of_records_is_cached_but_the_live_job_state_is_not()
    {
        var phb = Book(1);
        SetPage(phb);
        var service = Build();

        var first = await service.ListPageAsync("ph", DndVersion.Edition2014, 1, Ct);
        _jobs.TryStart(1, BookAction.IngestText).Should().BeTrue();
        var second = await service.ListPageAsync("ph", DndVersion.Edition2014, 1, Ct);

        first.Items[0].Running.Should().BeNull();
        second.Items[0].Running.Should().NotBeNull();
        second.Total.Should().Be(1);
        await _tracker.Received(1).GetPageAsync(
            Arg.Is<BookListQuery>(q => q.Search == "ph" && q.Edition == DndVersion.Edition2014 && q.Page == 1 && q.PageSize == BookAdminService.PageSize),
            Arg.Any<CancellationToken>());
    }

    private async Task A_finished_job_invalidates_the_cached_pages()
    {
        var phb = Book(1);
        SetPage(phb);
        var service = Build();
        await service.ListPageAsync(null, null, 1, Ct);
        _jobs.TryStart(1, BookAction.FillFields).Should().BeTrue();

        await _jobs.CompleteAsync(1, "done", Ct);
        await service.ListPageAsync(null, null, 1, Ct);

        await _tracker.Received(2).GetPageAsync(Arg.Any<BookListQuery>(), Arg.Any<CancellationToken>());
    }

    private async Task Delete_invalidates_the_cached_pages()
    {
        var phb = Book(1);
        SetPage(phb);
        _deletion.DeleteBookAsync(1, Arg.Any<CancellationToken>()).Returns(DeleteBookResult.Deleted);
        var service = Build();
        await service.ListPageAsync(null, null, 1, Ct);

        await service.DeleteAsync(1, 1, Ct);
        await service.ListPageAsync(null, null, 1, Ct);

        await _tracker.Received(2).GetPageAsync(Arg.Any<BookListQuery>(), Arg.Any<CancellationToken>());
    }

    private async Task Register_invalidates_the_cached_pages()
    {
        var phb = Book(1);
        SetPage(phb);
        _tracker.CreateAsync(Arg.Any<IngestionRecord>(), Arg.Any<CancellationToken>()).Returns(ci => ci.Arg<IngestionRecord>());
        var service = Build();
        await service.ListPageAsync(null, null, 1, Ct);

        var result = await service.RegisterAsync(new MemoryStream([0x25, 0x50, 0x44, 0x46]), "n.pdf", "New", GameSystem.Dnd, "Edition2014", null, null, null, null, 1, Ct);
        result.Should().BeOfType<BookRegistrationResult.Success>();
        await service.ListPageAsync(null, null, 1, Ct);

        await _tracker.Received(2).GetPageAsync(Arg.Any<BookListQuery>(), Arg.Any<CancellationToken>());
    }

    private async Task A_page_past_the_end_falls_back_to_the_last_page()
    {
        var phb = Book(1);
        _tracker.GetPageAsync(Arg.Any<BookListQuery>(), Arg.Any<CancellationToken>()).Returns(ci =>
            ci.Arg<BookListQuery>().Page > 1 ? new BookRecordPage([], 51) : new BookRecordPage([phb], 51));
        // 51 books at 50 a page = 2 pages; page 9 maps to page 2 (empty here), page 2 stays 2.
        var page = await Build().ListPageAsync(null, null, 9, Ct);

        page.Page.Should().Be(2);
        page.Total.Should().Be(51);
    }

    private async Task A_cancelled_delete_ends_the_job_as_failed()
    {
        Book();
        _deletion.DeleteBookAsync(1, Arg.Any<CancellationToken>()).Returns<DeleteBookResult>(_ => throw new TaskCanceledException("timeout"));

        var result = await Build().DeleteAsync(1, 1, Ct);

        result.Ok.Should().BeFalse();
        result.Message.Should().Be("Cancelled.");
        _jobs.Snapshot().Should().BeEmpty();
        await _tracker.Received(1).RecordLastActionAsync(1, BookAction.Delete, false, "Cancelled.", Arg.Any<CancellationToken>());
    }

    private async Task A_failed_page_count_lookup_is_remembered_briefly()
    {
        var phb = Book(1);
        SetPage(phb);
        _extractor.GetPageCountAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns<int>(_ => throw new HttpRequestException("down"));
        var service = Build();

        await service.ListPageAsync(null, null, 1, Ct);
        var again = (await service.ListPageAsync(null, null, 1, Ct)).Items;

        again[0].Pages.Should().BeNull();
        await _extractor.Received(1).GetPageCountAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    private async Task Maintenance_operations_report_the_path_when_there_is_no_canonical_file()
    {
        var record = Book();
        var sync = await BookMaintenanceOperations.SyncRelatedLoreAsync(
            record, _dir, new CanonicalJsonLoader(), Substitute.For<IEntityVectorStore>(), new CanonicalBookLocks(), Ct);
        sync.Value.Should().BeNull();
        sync.Path.Should().StartWith(_dir).And.EndWith(".json");

        var projected = await BookMaintenanceOperations.ProjectStructuredAsync(
            record, _dir, new CanonicalJsonLoader(),
            new StructuredFactProjector(Substitute.For<IDbContextFactory<AppDbContext>>()), Ct);
        projected.Value.Should().BeNull();
    }

    private async Task Register_rejects_a_non_pdf_and_creates_nothing()
    {
        var result = await Build().RegisterAsync(new MemoryStream([1]), "notes.txt", "Notes", GameSystem.Dnd, "Edition2014", null, null, null, null, 1, Ct);
        result.Should().BeOfType<BookRegistrationResult.BadRequest>();
        await _tracker.DidNotReceiveWithAnyArgs().CreateAsync(default!, Ct);
    }

    private async Task Register_creates_the_record_and_quietly_starts_the_render()
    {
        _tracker.CreateAsync(Arg.Any<IngestionRecord>(), Arg.Any<CancellationToken>()).Returns(ci => { var r = ci.Arg<IngestionRecord>(); r.Id = 7; return r; });
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _extractor.StartRenderPagesAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(_ => { started.TrySetResult(); return Render(true); });

        var result = await Build().RegisterAsync(new MemoryStream([1, 2]), "my book.pdf", "My Book", GameSystem.Dnd, "Edition2014", null, null, null, null, 1, Ct);

        result.Should().BeOfType<BookRegistrationResult.Success>();
        await started.Task.WaitAsync(TimeSpan.FromSeconds(10), Ct);
        await _extractor.Received(1).StartRenderPagesAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>());
    }
}