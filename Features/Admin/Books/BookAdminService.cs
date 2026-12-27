using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Auth;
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

using Microsoft.Extensions.Options;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Admin.Books;

/// <summary>One line of the Books tab: the book, its counts, its live job and its last outcome.</summary>
public sealed record BookRow(
    int Id,
    string DisplayName,
    string Slug,
    string? SourceKey,
    int? Pages,
    int? Entities,
    IngestionStatus Status,
    bool HasFile,
    bool CanExtract,
    BookAction? LastAction,
    DateTime? LastActionAt,
    bool? LastActionOk,
    string? LastActionMessage,
    BookJobState? Running,
    GameSystem Game = GameSystem.Dnd,
    CosmereWorld? World = null,
    bool IsAdventure = false);

/// <summary>One page of the Books tab: its rows, the total matching the filters, and the 1-based page shown.</summary>
public sealed record BookRowPage(IReadOnlyList<BookRow> Items, int Total, int Page);

/// <summary>The outcome of an admin action as the UI shows it: a flag and a one-line message.</summary>
public sealed record BookActionResult(bool Ok, string Message);

/// <summary>
/// The Books tab's actions, calling the same services as the <c>/admin/books</c> routes. Every action holds a job in
/// <see cref="BookJobTracker"/>: inline actions end it themselves, queued ones are ended by their queue worker (and by
/// this service when the enqueue is refused or throws).
/// </summary>
public sealed class BookAdminService(
    IIngestionTracker tracker,
    BookJobTracker jobs,
    IIngestionQueue queue,
    IProgrammaticExtractionQueue extractQueue,
    IOverridesApplier overridesApplier,
    EntityFieldFillService fieldFill,
    CanonicalJsonLoader loader,
    IEntityVectorStore entityStore,
    StructuredFactProjector projector,
    CanonicalBookLocks locks,
    IBookExtractorClient extractor,
    IBookDeletionService deletion,
    FivetoolsCoverageService coverage,
    BookRegistrationService registration,
    IOptions<IngestionOptions> ingestionOptions,
    IOptions<EntityIngestionOptions> entityIngestionOptions,
    IOptions<EntityExtractionOptions> extractionOptions,
    IFusionCache cache,
    BookListCache listCache,
    TimeProvider time,
    UserStatusCache status,
    ILogger<BookAdminService> logger)
{
    private static readonly BookActionResult InactiveActor =
        new(false, "Your account is no longer active; nothing was run.");

    // Defence in depth: the page's circuit may outlive the admin's access.
    private async Task<bool> ActorActiveAsync(long actingUserId, CancellationToken ct) =>
        await status.IsActiveAsync(actingUserId, ct);

    private static readonly TimeSpan RenderPollInterval = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan RenderAllPollInterval = TimeSpan.FromSeconds(30);
    private const int MaxRenderAllPollFailures = 3;
    public const string CacheName = "book-admin";
    private static readonly TimeSpan FailedLookupMemory = TimeSpan.FromSeconds(30);
    private const int UnknownPageCount = -1;
    private const string PageCountKeyPrefix = "bookadmin:pages:";

    /// <summary>Rows per page of the Books tab.</summary>
    public const int PageSize = 50;

    /// <summary>
    /// One page of books (<see cref="PageSize"/> rows, by name). The records come from a one-minute cache that is
    /// dropped when a job ends or a book is registered; the live job state is always read fresh. A page past the
    /// end falls back to the last page; the returned <see cref="BookRowPage.Page"/> is the one actually shown.
    /// </summary>
    public async Task<BookRowPage> ListPageAsync(
        string? search, DndVersion? edition, int page, CancellationToken ct = default, GameSystem? game = null)
    {
        var query = new BookListQuery(search, edition, Math.Max(1, page), PageSize, Game: game);
        var result = await listCache.GetOrAddAsync(query, token => tracker.GetPageAsync(query, token), ct);
        var lastPage = Math.Max(1, (result.Total + PageSize - 1) / PageSize);
        if (query.Page > lastPage)
        {
            query = query with { Page = lastPage };
            result = await listCache.GetOrAddAsync(query, token => tracker.GetPageAsync(query, token), ct);
        }
        return new BookRowPage(await BuildRowsAsync(result.Items, ct), result.Total, query.Page);
    }

    private async Task<IReadOnlyList<BookRow>> BuildRowsAsync(IReadOnlyList<IngestionRecord> records, CancellationToken ct)
    {
        var running = jobs.Snapshot();
        var pages = await Task.WhenAll(records.Select(r => PageCountAsync(r, ct)));
        return records.Select((r, i) =>
        {
            var slug = EntityIdSlug.BookSlug(r);
            var hasFile = BooksAdminEndpoints.ExtractorPdfPath(r, ingestionOptions.Value.BooksPath) is not null;
            return new BookRow(
                r.Id, r.DisplayName, slug, r.FivetoolsSourceKey, pages[i], r.EntityCount, r.Status, hasFile,
                BooksAdminEndpoints.CanExtract(r, hasFile),
                r.LastAction, r.LastActionAt, r.LastActionOk, r.LastActionMessage,
                running.GetValueOrDefault(r.Id), r.GameSystem, r.World, r.IsAdventure);
        }).ToList();
    }

    private async Task<int?> PageCountAsync(IngestionRecord record, CancellationToken ct)
    {
        var path = BooksAdminEndpoints.ExtractorPdfPath(record, ingestionOptions.Value.BooksPath);
        if (path is null) return null;
        var key = PageCountKeyPrefix + path;
        try
        {
            if (await cache.TryGetAsync<int>(key, token: ct) is { HasValue: true } hit)
                return hit.Value == UnknownPageCount ? null : hit.Value;
            var count = await extractor.GetPageCountAsync(path, ct);
            if (count < 1) return null;
            await cache.SetAsync(key, count, token: ct);
            return count;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException
                                       && !ct.IsCancellationRequested)
        {
            // An unreachable extractor must not slow every reload: remember the failure briefly.
            await cache.SetAsync(key, UnknownPageCount, new FusionCacheEntryOptions(FailedLookupMemory), token: ct);
            return null;
        }
    }

    public async Task<BookActionResult> RunAsync(int bookId, BookAction action, long actingUserId, CancellationToken ct = default)
    {
        if (!await ActorActiveAsync(actingUserId, ct)) return InactiveActor;
        if (action == BookAction.Delete) return await DeleteAsync(bookId, actingUserId, ct);

        var record = await tracker.GetByIdAsync(bookId, ct);
        if (record is null) return new BookActionResult(false, "Book not found.");

        if (!BookActions.For(record.GameSystem).Contains(action))
            return new BookActionResult(false, BookActions.Refusal(record.GameSystem));

        var queued = action is BookAction.IngestText or BookAction.ReembedEntities or BookAction.ExtractEntities;
        if (queued && record.Status is IngestionStatus.Processing or IngestionStatus.EntitiesIngesting)
            return new BookActionResult(false, "Book is currently processing.");
        var hasFile = BooksAdminEndpoints.ExtractorPdfPath(record, ingestionOptions.Value.BooksPath) is not null;
        if (action == BookAction.ExtractEntities && record.GameSystem == GameSystem.Dnd
            && !BooksAdminEndpoints.CanExtract(record, hasFile))
            return new BookActionResult(false, "Programmatic extraction is not enabled for this book.");
        if (action == BookAction.ExtractEntities && record.GameSystem == GameSystem.Cosmere && !hasFile)
            return new BookActionResult(false, "The book has no PDF file on disk.");
        if (action == BookAction.RenderPages && BooksAdminEndpoints.ExtractorPdfPath(record, ingestionOptions.Value.BooksPath) is null)
            return new BookActionResult(false, "The book has no PDF file on disk.");

        if (action == BookAction.RenderPages && jobs.RenderAll is not null)
            return new BookActionResult(false, "Rendering all pages is running; try again when it ends.");

        if (!jobs.TryStart(bookId, action))
            return new BookActionResult(false, "Another action is already running for this book.");

        if (queued) return await EnqueueAsync(bookId, action);

        BookActionResult result;
        try
        {
            result = action switch
            {
                BookAction.ApplyOverrides => await ApplyOverridesAsync(bookId, ct),
                BookAction.FillFields => await FillFieldsAsync(record, ct),
                BookAction.SyncRelatedLore => await SyncRelatedLoreAsync(record, ct),
                BookAction.RebuildRuleTables => await RebuildRuleTablesAsync(record, ct),
                BookAction.RenderPages => await RenderPagesAsync(record, ct),
                _ => new BookActionResult(false, $"{action} is not a runnable action."),
            };
        }
        catch (OperationCanceledException)
        {
            result = new BookActionResult(false, "Cancelled.");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Book action {Action} failed for book {BookId}", action, bookId);
            result = new BookActionResult(false, ex.Message);
        }

        await EndAsync(bookId, action, result);
        return result;
    }

    // Queue actions: the worker ends the held job when the item ends; only a refused/thrown enqueue ends it here.
    private async Task<BookActionResult> EnqueueAsync(int bookId, BookAction action)
    {
        try
        {
            var accepted = action switch
            {
                BookAction.IngestText => queue.TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestBlocks, bookId)),
                BookAction.ReembedEntities => queue.TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestEntities, bookId)),
                // From the UI a re-extract always replaces the canonical file (the admin confirmed it).
                _ => extractQueue.TryEnqueue(bookId),
            };
            if (accepted) return new BookActionResult(true, "Queued.");

            const string refused = "Book is already queued for processing.";
            await jobs.FailAsync(bookId, action, refused, CancellationToken.None);
            return new BookActionResult(false, refused);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not enqueue {Action} for book {BookId}", action, bookId);
            await jobs.FailAsync(bookId, action, ex.Message, CancellationToken.None);
            return new BookActionResult(false, ex.Message);
        }
    }

    private Task EndAsync(int bookId, BookAction action, BookActionResult result) =>
        result.Ok
            ? jobs.CompleteAsync(bookId, action, result.Message, CancellationToken.None)
            : jobs.FailAsync(bookId, action, result.Message, CancellationToken.None);

    private async Task<BookActionResult> ApplyOverridesAsync(int bookId, CancellationToken ct)
    {
        try
        {
            var r = await overridesApplier.ApplyAsync(bookId, ct, reingest: true);
            return r is null
                ? new BookActionResult(false, "Book not found.")
                : new BookActionResult(true, $"Applied {r.Applied}, accepted {r.Accepted}, needs review {r.NeedsReview}.");
        }
        catch (NoProgrammaticFileException ex)
        {
            return new BookActionResult(false, ex.Message);
        }
    }

    private async Task<BookActionResult> FillFieldsAsync(IngestionRecord record, CancellationToken ct)
    {
        FieldFillResult result;
        using (await locks.AcquireAsync(EntityIdSlug.BookSlug(record), ct))
            result = await fieldFill.FillAsync(record, ct);
        if (!result.HasSourceKey)
            return new BookActionResult(true, "No 5etools source key; nothing to fill.");
        if (result.CanonicalPath is not null && !File.Exists(result.CanonicalPath))
            return new BookActionResult(false, "No canonical file for this book; run extraction first.");
        return new BookActionResult(true, $"Filled fields on {result.EntitiesTouched} entities.");
    }

    private async Task<BookActionResult> SyncRelatedLoreAsync(IngestionRecord record, CancellationToken ct)
    {
        var outcome = await BookMaintenanceOperations.SyncRelatedLoreAsync(
            record, entityIngestionOptions.Value.CanonicalDirectory, loader, entityStore, locks, ct);
        return outcome.Value is { } updated
            ? new BookActionResult(true, $"Updated related lore and tags on {updated} entities.")
            : new BookActionResult(false, $"No canonical file found at {outcome.Path}.");
    }

    private async Task<BookActionResult> RebuildRuleTablesAsync(IngestionRecord record, CancellationToken ct)
    {
        var outcome = await BookMaintenanceOperations.ProjectStructuredAsync(
            record, extractionOptions.Value.CanonicalDirectory, loader, projector, ct);
        return outcome.Value is { } c
            ? new BookActionResult(true, $"Rebuilt {c.Tables} tables, {c.Rows} rows, {c.ChoiceSets} choice sets, {c.FeatureUses} feature uses, {c.ItemWeights} item weights, {c.StartingEquipment} starting packages, {c.ItemCharges} charged items, {c.BastionBonuses} Bastion bonuses.")
            : new BookActionResult(false, $"No canonical file found at {outcome.Path}.");
    }

    private async Task<BookActionResult> RenderPagesAsync(IngestionRecord record, CancellationToken ct)
    {
        var path = BooksAdminEndpoints.ExtractorPdfPath(record, ingestionOptions.Value.BooksPath)!;
        try
        {
            // The poll intentionally outlives the page: job state is global (BookJobTracker), so closing the
            // Books tab must not strand the book as "running"; the loop ends when the extractor finishes.
            var status = await extractor.StartRenderPagesAsync([path], ct);
            while (true)
            {
                jobs.Report(record.Id, status.Rendered + status.Skipped + status.Failed, 0, status.CurrentBook);
                if (!status.Running) break;
                await Task.Delay(RenderPollInterval, time, ct);
                status = await extractor.GetRenderPagesStatusAsync(ct);
            }

            var summary = $"Rendered {status.Rendered}, skipped {status.Skipped}, failed {status.Failed}.";
            return new BookActionResult(status.Failed == 0, summary);
        }
        catch (HttpRequestException ex)
        {
            return new BookActionResult(false, $"Book extractor unavailable: {ex.Message}");
        }
    }

    /// <summary>
    /// Starts the page render for every book with a PDF (the extractor runs it in the background). The job is held
    /// in <see cref="BookJobTracker"/> and watched here every 30 s, so it outlives the page; a second start is refused.
    /// </summary>
    public async Task<BookActionResult> RenderAllAsync(long actingUserId, CancellationToken ct = default)
    {
        if (!await ActorActiveAsync(actingUserId, ct)) return InactiveActor;
        // The extractor runs one render job at a time, so a single-book render and Render all cannot overlap.
        if (jobs.Snapshot().Values.Any(j => j.Action == BookAction.RenderPages))
            return new BookActionResult(false, "A book's page render is running; try again when it ends.");
        if (!jobs.TryStartRenderAll()) return new BookActionResult(false, "Rendering is already running.");
        var watching = false;
        try
        {
            var records = await tracker.GetAllAsync(int.MaxValue, 0, ct);
            var paths = records
                .Where(r => r.IsReadable && BookActions.For(r.GameSystem).Contains(BookAction.RenderPages))
                .Select(r => BooksAdminEndpoints.ExtractorPdfPath(r, ingestionOptions.Value.BooksPath))
                .OfType<string>()
                .Distinct()
                .ToList();
            if (paths.Count == 0)
            {
                const string none = "No book has a PDF on disk.";
                jobs.EndRenderAll(false, none);
                return new BookActionResult(false, none);
            }
            try
            {
                var status = await extractor.StartRenderPagesAsync(paths, ct);
                jobs.ReportRenderAll(status.BooksDone, status.BooksTotal, status.CurrentBook);
                watching = true;
                _ = WatchRenderAllAsync(status.StartedAt);
                return new BookActionResult(true, $"Rendering pages for {paths.Count} books.");
            }
            catch (HttpRequestException ex)
            {
                var message = $"Book extractor unavailable: {ex.Message}";
                jobs.EndRenderAll(false, message);
                return new BookActionResult(false, message);
            }
        }
        finally
        {
            // Anything unexpected before the watch loop owns the slot must not leave it held.
            if (!watching && jobs.RenderAll is not null) jobs.EndRenderAll(false, "Render all could not start.");
        }
    }

    /// <summary>
    /// When the page opens after a restart or in another session: if the extractor is still rendering and nothing is
    /// held here, hold the job and watch it. Silent when the extractor cannot be reached.
    /// </summary>
    public async Task AdoptRunningRenderAllAsync(CancellationToken ct = default)
    {
        if (jobs.RenderAll is not null) return;
        // The extractor's render status is shared: a single-book render also reports Running.
        if (jobs.Snapshot().Values.Any(j => j.Action == BookAction.RenderPages)) return;
        RenderPagesStatus status;
        try
        {
            status = await extractor.GetRenderPagesStatusAsync(ct);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return;
        }
        if (!status.Running || !jobs.TryStartRenderAll()) return;
        jobs.ReportRenderAll(status.BooksDone, status.BooksTotal, status.CurrentBook);
        _ = WatchRenderAllAsync(status.StartedAt);
    }

    // Runs on its own, outliving any page; ends the held slot on every path.
    // The loop outlives the scoped service, so it may only touch singletons (jobs, time, logger) and the extractor client.
    private async Task WatchRenderAllAsync(double? startedAt)
    {
        try
        {
            var failures = 0;
            while (true)
            {
                await Task.Delay(RenderAllPollInterval, time, CancellationToken.None);
                RenderPagesStatus status;
                try
                {
                    status = await extractor.GetRenderPagesStatusAsync(CancellationToken.None);
                }
                catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or Polly.Timeout.TimeoutRejectedException)
                {
                    failures++;
                    logger.LogWarning(ex, "Render all: status read {Count} of {Max} failed", failures, MaxRenderAllPollFailures);
                    if (failures < MaxRenderAllPollFailures) continue;
                    jobs.EndRenderAll(false, "Lost contact with the book extractor; rendering may still be running.");
                    return;
                }

                failures = 0;
                if (status.Running)
                {
                    jobs.ReportRenderAll(status.BooksDone, status.BooksTotal, status.CurrentBook);
                    continue;
                }
                // A restarted extractor reports a fresh, idle status; that is not a finished run.
                if (startedAt is not null && status.StartedAt != startedAt)
                {
                    jobs.EndRenderAll(false, "The book extractor restarted; rendering stopped.");
                    return;
                }
                jobs.EndRenderAll(status.Failed == 0,
                    $"Rendered {status.Rendered}, skipped {status.Skipped}, failed {status.Failed}.");
                return;
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Watching the render-all job failed");
            jobs.EndRenderAll(false, "Watching the render failed.");
        }
    }

    public async Task<BookActionResult> DeleteAsync(int bookId, long actingUserId, CancellationToken ct = default)
    {
        if (!await ActorActiveAsync(actingUserId, ct)) return InactiveActor;
        if (!jobs.TryStart(bookId, BookAction.Delete))
            return new BookActionResult(false, "Another action is already running for this book.");

        BookActionResult result;
        try
        {
            result = await deletion.DeleteBookAsync(bookId, ct) switch
            {
                DeleteBookResult.Deleted => new BookActionResult(true, "Deleted."),
                DeleteBookResult.NotFound => new BookActionResult(false, "Book not found."),
                DeleteBookResult.Conflict => new BookActionResult(false, "Book is currently being ingested. Wait for it to finish before deleting."),
                _ => new BookActionResult(false, "Delete failed."),
            };
        }
        catch (OperationCanceledException)
        {
            // Always end the held job, or the book stays "running" forever.
            result = new BookActionResult(false, "Cancelled.");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Deleting book {BookId} failed", bookId);
            result = new BookActionResult(false, ex.Message);
        }

        await EndAsync(bookId, BookAction.Delete, result);
        return result;
    }

    /// <summary>The 5etools coverage report, or null when the book is unknown or of a game 5etools does not cover.</summary>
    public async Task<BookCoverage?> CoverageAsync(int bookId, CancellationToken ct = default)
    {
        var record = await tracker.GetByIdAsync(bookId, ct);
        return record is null || !BookActions.ComparesWithFivetools(record.GameSystem)
            ? null
            : await coverage.ComputeAsync(record, ct);
    }

    /// <summary>
    /// Registers an uploaded PDF (same validation as the register route) and, like the route, quietly starts rendering
    /// its pages. <paramref name="version"/> is a <see cref="DndVersion"/> name.
    /// </summary>
    public async Task<BookRegistrationResult> RegisterAsync(
        Stream pdf, string fileName, string displayName, GameSystem game, string? version, string? bookType,
        string? sourceKey, string? world, string? adventure, long actingUserId, CancellationToken ct = default)
    {
        if (!await ActorActiveAsync(actingUserId, ct))
            return new BookRegistrationResult.BadRequest(InactiveActor.Message);
        var result = await registration.RegisterFileAsync(
            pdf, fileName, displayName.Trim(), game, version, bookType,
            string.IsNullOrWhiteSpace(sourceKey) ? null : sourceKey.Trim(), world, adventure, ct);
        if (result is BookRegistrationResult.Success registered)
        {
            listCache.Invalidate();
            _ = BooksAdminEndpoints.StartRenderQuietlyAsync(extractor, logger, registered.Record, ingestionOptions.Value.BooksPath);
        }
        return result;
    }
}