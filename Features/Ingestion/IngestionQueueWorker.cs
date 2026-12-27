using System.Diagnostics;
using System.Threading.Channels;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Admin.Books;
using DndMcpAICsharpFun.Features.Cosmere.Search;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

namespace DndMcpAICsharpFun.Features.Ingestion;

public sealed partial class IngestionQueueWorker(
    IServiceScopeFactory scopeFactory,
    BookJobTracker jobs,
    ILogger<IngestionQueueWorker> logger) : BackgroundService, IIngestionQueue
{
    private readonly Channel<IngestionWorkItem> _channel =
        Channel.CreateUnbounded<IngestionWorkItem>(new UnboundedChannelOptions { SingleReader = true });

    // Book ids currently enqueued or in-flight — guards against a double-click/retry race
    // enqueueing the same book twice before the first item is dequeued (TOCTOU: IngestionStatus
    // only flips to a "processing" value AFTER the worker dequeues, not at enqueue time).
    private readonly System.Collections.Concurrent.ConcurrentDictionary<int, byte> _inFlight = new();

    // Books a correction asked for while they were busy: each is filled once more when its work ends. The gate keeps
    // "is it busy" and "ask again" one step, or a correction at the end of a fill would be lost.
    private readonly HashSet<int> _again = [];
    private readonly Lock _gate = new();

    public bool IsBusy(int bookId) => _inFlight.ContainsKey(bookId);

    public bool TryEnqueue(IngestionWorkItem item)
    {
        lock (_gate)
        {
            if (!_inFlight.TryAdd(item.BookId, 0))
            {
                if (item.Correction) _again.Add(item.BookId);
                return false;
            }
        }

        // Recorded before the write, so the worker's "started" always comes after it.
        BookAction? waiting = item.Type switch
        {
            IngestionWorkType.IngestBlocks or IngestionWorkType.IngestEntities => BookActionMap.From(item.Type),
            _ => null,
        };
        if (waiting is { } queued) jobs.Queued(item.BookId, queued);

        if (_channel.Writer.TryWrite(item)) return true;

        if (waiting is { } refused) _ = jobs.StartedAsync(item.BookId, refused);
        _inFlight.TryRemove(item.BookId, out _);
        return false;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var item in _channel.Reader.ReadAllAsync(stoppingToken))
        {
            BookAction? action = null;
            try
            {
                action = BookActionMap.From(item.Type);
            }
            catch (ArgumentOutOfRangeException)
            {
                LogUnmappedWorkType(logger, item.Type, item.BookId);
            }

            try
            {
                if (action is { } starting) await jobs.StartedAsync(item.BookId, starting);
                await using var scope = scopeFactory.CreateAsyncScope();

                LogWorkItemStarted(logger, item.Type, item.BookId);
                var sw = Stopwatch.StartNew();
                string? blockFailure = null;

                // The last gate before a book's text reaches the search, whoever put the work in the queue.
                var book = await scope.ServiceProvider.GetRequiredService<IIngestionTracker>()
                    .GetByIdAsync(item.BookId, stoppingToken);
                if (book is not null && action is { } asked && !BookActions.For(book.GameSystem).Contains(asked))
                    throw new InvalidOperationException(BookActions.Refusal(book.GameSystem));

                switch (item.Type)
                {
                    case IngestionWorkType.IngestBlocks:
                        var blockOrchestrator = scope.ServiceProvider.GetRequiredService<IBlockIngestionOrchestrator>();
                        await blockOrchestrator.IngestBlocksAsync(item.BookId, stoppingToken, new BookJobProgressReporter(jobs, item.BookId));
                        // The block orchestrator records its own failures (MarkFailedAsync) and returns normally,
                        // so the outcome is read back from the book's status rather than inferred from an exception.
                        var ingestTracker = scope.ServiceProvider.GetRequiredService<IIngestionTracker>();
                        var record = await ingestTracker.GetByIdAsync(item.BookId, stoppingToken);
                        if (record?.Status == IngestionStatus.Failed)
                            blockFailure = record.Error ?? "Failed";
                        break;
                    case IngestionWorkType.IngestEntities:
                        await IngestEntitiesAsync(scope.ServiceProvider, item.BookId, book, stoppingToken);
                        break;
                    default:
                        throw new InvalidOperationException($"Unknown ingestion work type: {item.Type}");
                }

                LogWorkItemCompleted(logger, item.Type, item.BookId, sw.ElapsedMilliseconds);
                if (action is { } done)
                {
                    if (blockFailure is not null)
                        await jobs.FailAsync(item.BookId, done, blockFailure, CancellationToken.None);
                    // Nobody asked for a correction's fill, so it leaves the line of what was asked for.
                    else if (item.Correction)
                        jobs.Unrecorded();
                    else
                        await jobs.CompleteAsync(item.BookId, done,
                            $"Finished in {sw.Elapsed.TotalSeconds:F1} s", CancellationToken.None);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // Host is shutting down: keep the last outcome honest, then propagate.
                if (action is { } cancelled)
                    await jobs.FailAsync(item.BookId, cancelled, "Cancelled by shutdown", CancellationToken.None);
                throw;
            }
            catch (Exception ex)
            {
                LogUnhandledError(logger, ex, item.Type, item.BookId);
                if (action is { } failed)
                    await jobs.FailAsync(item.BookId, failed, ex.Message, CancellationToken.None);
            }
            finally
            {
                // Job is no longer in-flight whether it succeeded, failed, or was cancelled —
                // release the book id so a follow-up request (e.g. a retry) can be enqueued.
                bool again;
                lock (_gate)
                {
                    _inFlight.TryRemove(item.BookId, out _);
                    again = _again.Remove(item.BookId);
                }
                if (again && !stoppingToken.IsCancellationRequested)
                    TryEnqueue(new IngestionWorkItem(IngestionWorkType.IngestEntities, item.BookId, Correction: true));
            }
        }
    }

    // Each game has a search of its own: a Cosmere book never reaches the D&D entries.
    private async Task IngestEntitiesAsync(
        IServiceProvider services, int bookId, IngestionRecord? book, CancellationToken ct)
    {
        switch (book?.GameSystem)
        {
            // A book that is gone: the orchestrator says so.
            case null or GameSystem.Dnd:
                await services.GetRequiredService<Entities.IEntityIngestionOrchestrator>().IngestEntitiesAsync(bookId, ct);
                break;
            case GameSystem.Cosmere:
                await services.GetRequiredService<CosmereIndex>().FillAsync(
                    EntityIdSlug.BookSlug(book), new BookJobProgressReporter(jobs, bookId), ct);
                break;
            default:
                throw new InvalidOperationException($"No search for the game {book.GameSystem}.");
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "No book action is mapped for work type {Type} (book {BookId}); its outcome will not be recorded")]
    private static partial void LogUnmappedWorkType(ILogger logger, IngestionWorkType type, int bookId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Starting {Type} for book {BookId}")]
    private static partial void LogWorkItemStarted(ILogger logger, IngestionWorkType type, int bookId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Completed {Type} for book {BookId} in {ElapsedMs}ms")]
    private static partial void LogWorkItemCompleted(ILogger logger, IngestionWorkType type, int bookId, long elapsedMs);

    [LoggerMessage(Level = LogLevel.Error,
        Message = "Unhandled error processing {Type} for book {BookId}")]
    private static partial void LogUnhandledError(ILogger logger, Exception ex, IngestionWorkType type, int bookId);
}