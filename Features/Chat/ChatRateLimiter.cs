using System.Collections.Concurrent;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>Counts chat messages per user, so people who share a network address don't share a limit.</summary>
public sealed class ChatRateLimiter(int messagesPerMinute, TimeProvider time)
{
    private const long NoUser = 0; // no account has this id; callers without one share a counter

    private readonly ConcurrentDictionary<long, WindowCounter> _counters = new();
    private DateTimeOffset _lastSweep = DateTimeOffset.MinValue;

    public bool TryAcquire(long? userId)
    {
        var now = time.GetUtcNow();
        EvictStale(now);
        var counter = _counters.GetOrAdd(userId ?? NoUser, _ => new WindowCounter(now));

        lock (counter)
        {
            if (now - counter.WindowStart >= TimeSpan.FromMinutes(1))
            {
                counter.Count = 0;
                counter.WindowStart = now;
            }

            if (counter.Count >= messagesPerMinute)
                return false;

            counter.Count++;
            return true;
        }
    }

    // Bound memory growth: at most once per minute, drop counters whose window has fully expired so
    // counters do not pile up as users come and go.
    private void EvictStale(DateTimeOffset now)
    {
        if (now - _lastSweep < TimeSpan.FromMinutes(1))
            return;
        _lastSweep = now;
        foreach (var kv in _counters)
        {
            if (now - kv.Value.WindowStart >= TimeSpan.FromMinutes(2))
                _counters.TryRemove(kv.Key, out _);
        }
    }

    private sealed class WindowCounter(DateTimeOffset windowStart)
    {
        public DateTimeOffset WindowStart = windowStart;
        public int Count;
    }
}