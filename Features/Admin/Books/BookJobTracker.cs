using System.Collections.ObjectModel;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

namespace DndMcpAICsharpFun.Features.Admin.Books;

/// <summary>Immutable view of one running book job. <c>Total</c> is 0 while unknown.</summary>
public sealed record BookJobState(BookAction Action, DateTimeOffset StartedAt, int Done, int Total, string? Note);

/// <summary>Immutable view of the app-wide "render all pages" job. <c>CurrentBook</c> is null until the first book starts.</summary>
public sealed record RenderAllState(DateTimeOffset StartedAt, int BooksDone, int BooksTotal, string? CurrentBook);

/// <summary>How the last app-wide "render all pages" job ended.</summary>
public sealed record RenderAllOutcome(bool Ok, string Message, DateTimeOffset EndedAt);

/// <summary>
/// Live per-book job state (singleton, thread-safe: called from background workers and Blazor circuits) plus
/// persistence of each book's last outcome. Complete/Fail always persist, even when no job is held here
/// (a queue job started by an HTTP route); they also clear the running state if there is one.
/// </summary>
public sealed partial class BookJobTracker(
    IServiceScopeFactory scopeFactory,
    TimeProvider time,
    ILogger<BookJobTracker> logger)
{
    private readonly object _gate = new();
    private readonly Dictionary<int, BookJobState> _running = [];

    /// <summary>Raised after a job starts, reports progress or ends. Handlers run on the caller's thread.</summary>
    public event Action? Changed;

    /// <summary>Raised after a job's outcome was persisted (Complete/Fail), i.e. after a book record changed.</summary>
    public event Action? Ended;

    private RenderAllState? _renderAll;
    private RenderAllOutcome? _lastRenderAll;

    /// <summary>The running app-wide render-all job, or null.</summary>
    public RenderAllState? RenderAll { get { lock (_gate) return _renderAll; } }

    /// <summary>How the most recent render-all job ended (since the app started), or null.</summary>
    public RenderAllOutcome? LastRenderAll { get { lock (_gate) return _lastRenderAll; } }

    /// <summary>Takes the render-all slot; false when it is already held.</summary>
    public bool TryStartRenderAll()
    {
        lock (_gate)
        {
            if (_renderAll is not null) return false;
            _renderAll = new RenderAllState(time.GetUtcNow(), 0, 0, null);
        }
        RaiseChanged();
        return true;
    }

    /// <summary>Updates the render-all progress; does nothing when the slot is not held.</summary>
    public void ReportRenderAll(int booksDone, int booksTotal, string? currentBook)
    {
        lock (_gate)
        {
            if (_renderAll is null) return;
            _renderAll = _renderAll with { BooksDone = booksDone, BooksTotal = booksTotal, CurrentBook = currentBook };
        }
        RaiseChanged();
    }

    /// <summary>Frees the render-all slot and records the outcome; does nothing when the slot is not held.</summary>
    public void EndRenderAll(bool ok, string message)
    {
        lock (_gate)
        {
            if (_renderAll is null) return;
            _renderAll = null;
            _lastRenderAll = new RenderAllOutcome(ok, message, time.GetUtcNow());
        }
        RaiseChanged();
    }

    /// <summary>Starts a job; false when one is already running for that book.</summary>
    public bool TryStart(int bookId, BookAction action)
    {
        lock (_gate)
        {
            if (_running.ContainsKey(bookId)) return false;
            _running[bookId] = new BookJobState(action, time.GetUtcNow(), 0, 0, null);
        }
        RaiseChanged();
        return true;
    }

    public void Report(int bookId, int done, int total, string? note)
    {
        lock (_gate)
        {
            if (!_running.TryGetValue(bookId, out var state)) return;
            _running[bookId] = state with { Done = done, Total = total, Note = note };
        }
        RaiseChanged();
    }

    /// <summary>Ends the held job successfully. Logs a warning and does nothing when no job is held (the action is unknown).</summary>
    public Task CompleteAsync(int bookId, string summary, CancellationToken ct = default) =>
        EndHeldAsync(bookId, ok: true, summary, ct);

    /// <summary>Ends the held job as failed. Logs a warning and does nothing when no job is held (the action is unknown).</summary>
    public Task FailAsync(int bookId, string error, CancellationToken ct = default) =>
        EndHeldAsync(bookId, ok: false, error, ct);

    /// <summary>Persists the outcome of <paramref name="action"/>, whether or not a job is held for the book.</summary>
    public Task CompleteAsync(int bookId, BookAction action, string summary, CancellationToken ct = default) =>
        EndAsync(bookId, action, ok: true, summary, ct);

    /// <summary>Persists the failure of <paramref name="action"/>, whether or not a job is held for the book.</summary>
    public Task FailAsync(int bookId, BookAction action, string error, CancellationToken ct = default) =>
        EndAsync(bookId, action, ok: false, error, ct);

    public IReadOnlyDictionary<int, BookJobState> Snapshot()
    {
        lock (_gate)
        {
            return new ReadOnlyDictionary<int, BookJobState>(new Dictionary<int, BookJobState>(_running));
        }
    }

    private Task EndHeldAsync(int bookId, bool ok, string message, CancellationToken ct)
    {
        BookAction action;
        lock (_gate)
        {
            if (!_running.TryGetValue(bookId, out var state))
            {
                LogNoJobHeld(logger, bookId);
                return Task.CompletedTask;
            }
            action = state.Action;
        }
        return EndAsync(bookId, action, ok, message, ct);
    }

    private async Task EndAsync(int bookId, BookAction action, bool ok, string message, CancellationToken ct)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var tracker = scope.ServiceProvider.GetRequiredService<IIngestionTracker>();
            await tracker.RecordLastActionAsync(bookId, action, ok, message, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // A persistence problem must not kill the queue worker or leave the job shown as running.
            LogPersistFailed(logger, ex, bookId, action);
        }
        finally
        {
            // Only release the job this outcome belongs to; a different action may hold the book now.
            lock (_gate)
            {
                if (_running.TryGetValue(bookId, out var held) && held.Action == action)
                    _running.Remove(bookId);
            }
            RaiseEnded();
            RaiseChanged();
        }
    }

    private void RaiseEnded()
    {
        try { Ended?.Invoke(); }
        catch (Exception ex) { LogSubscriberFailed(logger, ex); }
    }

    private void RaiseChanged()
    {
        try { Changed?.Invoke(); }
        catch (Exception ex) { LogSubscriberFailed(logger, ex); }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Could not persist the last outcome of {Action} for book {BookId}")]
    private static partial void LogPersistFailed(ILogger logger, Exception ex, int bookId, BookAction action);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Complete/Fail for book {BookId} without a held job: the outcome was not recorded (pass the action explicitly)")]
    private static partial void LogNoJobHeld(ILogger logger, int bookId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "A book job Changed subscriber threw")]
    private static partial void LogSubscriberFailed(ILogger logger, Exception ex);
}