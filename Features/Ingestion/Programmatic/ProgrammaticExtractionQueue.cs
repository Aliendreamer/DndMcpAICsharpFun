using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading.Channels;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Admin.Books;

namespace DndMcpAICsharpFun.Features.Ingestion.Programmatic;

public interface IProgrammaticExtractionQueue
{
    /// <summary>Enqueues a programmatic extraction; false when that book is already queued or running.</summary>
    bool TryEnqueue(int bookId);

    /// <summary>Whether the book is queued or being extracted.</summary>
    bool IsBusy(int bookId);
}

/// <summary>Own channel and in-flight guard, deliberately separate from <see cref="IngestionQueueWorker"/> (runs take hours).</summary>
public sealed partial class ProgrammaticExtractionQueue(
    IServiceScopeFactory scopeFactory,
    BookJobTracker jobs,
    ILogger<ProgrammaticExtractionQueue> logger) : BackgroundService, IProgrammaticExtractionQueue
{
    private readonly Channel<int> _channel =
        Channel.CreateUnbounded<int>(new UnboundedChannelOptions { SingleReader = true });
    private readonly ConcurrentDictionary<int, byte> _inFlight = new();

    public bool IsBusy(int bookId) => _inFlight.ContainsKey(bookId);

    public bool TryEnqueue(int bookId)
    {
        if (!_inFlight.TryAdd(bookId, 0)) return false;
        jobs.Queued(bookId, BookAction.ExtractEntities);
        if (_channel.Writer.TryWrite(bookId)) return true;
        _ = jobs.StartedAsync(bookId, BookAction.ExtractEntities);
        _inFlight.TryRemove(bookId, out _);
        return false;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var bookId in _channel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await jobs.StartedAsync(bookId, BookAction.ExtractEntities);
                await using var scope = scopeFactory.CreateAsyncScope();
                LogStarted(logger, bookId);
                var sw = Stopwatch.StartNew();
                var runner = scope.ServiceProvider.GetRequiredService<IProgrammaticExtractionRunner>();
                var result = await runner.RunAsync(bookId, stoppingToken, new BookJobProgressReporter(jobs, bookId));
                LogCompleted(logger, bookId, sw.ElapsedMilliseconds);
                await jobs.CompleteAsync(bookId, BookAction.ExtractEntities,
                    result?.Summary ?? $"Finished in {sw.Elapsed.TotalSeconds:F1} s", CancellationToken.None);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                await jobs.FailAsync(bookId, BookAction.ExtractEntities, "Cancelled by shutdown", CancellationToken.None);
                throw;
            }
            catch (PostSwapException ex)
            {
                LogIngestPending(logger, ex, bookId, ex.Message);
                await jobs.FailAsync(bookId, BookAction.ExtractEntities, ex.Message, CancellationToken.None);
            }
            catch (Exception ex)
            {
                LogUnhandledError(logger, ex, bookId);
                await jobs.FailAsync(bookId, BookAction.ExtractEntities, ex.Message, CancellationToken.None);
            }
            finally
            {
                _inFlight.TryRemove(bookId, out _);
            }
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Starting programmatic extraction for book {BookId}")]
    private static partial void LogStarted(ILogger logger, int bookId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Completed programmatic extraction for book {BookId} in {ElapsedMs}ms")]
    private static partial void LogCompleted(ILogger logger, int bookId, long elapsedMs);

    [LoggerMessage(Level = LogLevel.Error, Message = "Programmatic extraction failed for book {BookId} before replacing any files; existing canonical files and points are untouched")]
    private static partial void LogUnhandledError(ILogger logger, Exception ex, int bookId);

    [LoggerMessage(Level = LogLevel.Error, Message = "Programmatic extraction for book {BookId} failed AFTER replacing files: {Detail}")]
    private static partial void LogIngestPending(ILogger logger, Exception ex, int bookId, string detail);
}