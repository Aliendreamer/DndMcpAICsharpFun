using System.Collections.Concurrent;

namespace DndMcpAICsharpFun.Features.Library;

/// <summary>Writes reading positions one at a time, so a slow save of an older page cannot land after a newer one.
/// A save overtaken by a newer one for the same user and book, while it waits its turn, is skipped.</summary>
public sealed class ReadingPositionSaver(IReadingPositionRepository positions, TimeProvider time)
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly ConcurrentDictionary<(long UserId, string BookKey), long> _latest = new();
    private long _sequence;

    /// <summary>Stores the page, or returns when a newer save for the same book has taken over.
    /// Waiting and writing together are bounded by a timeout, so leaving a page cannot hang.</summary>
    public async Task SaveAsync(long userId, string bookKey, int pdfPage)
    {
        var key = (userId, bookKey);
        var sequence = Interlocked.Increment(ref _sequence);
        _latest[key] = sequence;

        using var timeout = new CancellationTokenSource(Timeout, time);
        await _gate.WaitAsync(timeout.Token);
        try
        {
            if (_latest.TryGetValue(key, out var newest) && newest != sequence) return;
            await positions.SaveAsync(userId, bookKey, pdfPage, timeout.Token);
        }
        finally
        {
            _gate.Release();
        }
    }
}