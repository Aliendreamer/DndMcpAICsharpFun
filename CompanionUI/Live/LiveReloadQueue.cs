using Microsoft.Extensions.Logging.Abstractions;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>
/// Runs a page's live reloads one at a time. Messages that arrive during a reload wait: repeats of a part become one,
/// and a catch-up replaces everything waiting. The reload runs inside the caller's own call, so it keeps the page's user.
/// </summary>
public sealed partial class LiveReloadQueue(ILogger? logger = null) : IDisposable
{
    private readonly ILogger _log = logger ?? NullLogger.Instance;
    private readonly Lock _gate = new();
    private readonly List<LiveChange> _waiting = [];
    private bool _running;
    private bool _disposed;

    /// <summary>
    /// Returns when this call's reload, and any that waited behind it, are done. A call that arrives during a reload
    /// returns at once: the reload already running takes its change.
    /// </summary>
    public async Task PostAsync(LiveChange change, Func<LiveChange, Task> reload)
    {
        lock (_gate)
        {
            if (_disposed) return;
            Merge(change);
            if (_running) return;
            _running = true;
        }

        while (true)
        {
            LiveChange next;
            lock (_gate)
            {
                if (_disposed || _waiting.Count == 0)
                {
                    _waiting.Clear();
                    _running = false;
                    return;
                }
                next = _waiting[0];
                _waiting.RemoveAt(0);
            }

            try
            {
                await reload(next);
            }
            catch (Exception ex)
            {
                LogReloadFailed(_log, next.Part?.ToString() ?? "catch-up", ex);
            }
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            _disposed = true;
            _waiting.Clear();
        }
    }

    private void Merge(LiveChange change)
    {
        if (change.Part is null)
        {
            _waiting.Clear();
            _waiting.Add(change);
            return;
        }
        if (_waiting.Count > 0 && _waiting[0].Part is null) return;

        var at = _waiting.FindIndex(w => w.Part == change.Part);
        if (at < 0)
        {
            _waiting.Add(change);
        }
        else if (_waiting[at].ItemId != change.ItemId)
        {
            // two different items of one part: reload the part
            _waiting[at] = change with { ItemId = null };
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "A live reload ({Part}) failed")]
    private static partial void LogReloadFailed(ILogger logger, string part, Exception ex);
}
