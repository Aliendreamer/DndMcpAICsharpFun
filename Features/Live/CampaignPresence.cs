namespace DndMcpAICsharpFun.Features.Live;

/// <summary>
/// Who has a page of a campaign open. All that is kept is who the pages were told about, checked against the open
/// connections at each step, so that a reload does not turn a dot grey and a second tab says nothing new. A "View as"
/// connection is never online. Nothing is saved and nothing here touches the database.
/// </summary>
public sealed partial class CampaignPresence : IDisposable
{
    /// <summary>How long someone may be without a connection before the pages are told they went: a page reload.</summary>
    public static readonly TimeSpan Grace = TimeSpan.FromSeconds(5);

    private readonly LiveConnections _connections;
    private readonly ILiveAnnouncer _live;
    private readonly TimeProvider _time;
    private readonly ILogger<CampaignPresence> _log;
    private readonly CancellationTokenRegistration _stopping;
    private readonly Lock _gate = new();

    // Who the pages were told is online; the value is the wait that runs while they have no connection.
    private readonly Dictionary<(long CampaignId, long UserId), Wait?> _shown = [];

    private bool _stopped;

    public CampaignPresence(
        LiveConnections connections, ILiveAnnouncer live, TimeProvider time, ILogger<CampaignPresence> log,
        IHostApplicationLifetime? lifetime = null)
    {
        _connections = connections;
        _live = live;
        _time = time;
        _log = log;
        if (lifetime is not null) _stopping = lifetime.ApplicationStopping.Register(Stop);
    }

    /// <summary>Whom the pages were told is online, also during the wait: a page that loads while someone reloads theirs
    /// would else show them as gone, and nothing would correct it.</summary>
    public IReadOnlySet<long> Online(long campaignId)
    {
        lock (_gate) return _shown.Keys.Where(k => k.CampaignId == campaignId).Select(k => k.UserId).ToHashSet();
    }

    private bool Listens(long campaignId, long userId) =>
        _connections.In(campaignId).Any(c => c.View is null && c.UserId == userId);

    /// <summary>A connection of the user joined the campaign.</summary>
    public void Arrived(long campaignId, long userId)
    {
        lock (_gate)
        {
            if (_stopped || !Listens(campaignId, userId)) return;
            var key = (campaignId, userId);
            if (_shown.TryGetValue(key, out var wait))
            {
                wait?.Timer?.Dispose();
                _shown[key] = null;
                return;
            }

            _shown[key] = null;
            _live.CampaignChanged(campaignId, CampaignPart.Attendance);
        }
    }

    /// <summary>A connection of the user left the campaign, or closed.</summary>
    public void Gone(long campaignId, long userId)
    {
        lock (_gate)
        {
            var key = (campaignId, userId);
            // Someone still listens: the last connection to go starts the wait.
            if (_stopped || !_shown.TryGetValue(key, out var earlier) || Listens(campaignId, userId)) return;

            earlier?.Timer?.Dispose();
            var wait = new Wait(campaignId, userId);
            _shown[key] = wait;
            wait.Timer = _time.CreateTimer(Waited, wait, Grace, Timeout.InfiniteTimeSpan);
        }
    }

    private void Waited(object? state)
    {
        var wait = (Wait)state!;
        try
        {
            lock (_gate)
            {
                var key = (wait.CampaignId, wait.UserId);
                // A later step replaced this wait, or the app is stopping.
                if (_stopped || !_shown.TryGetValue(key, out var current) || !ReferenceEquals(current, wait)) return;

                wait.Timer?.Dispose();
                if (Listens(wait.CampaignId, wait.UserId))
                {
                    _shown[key] = null;
                    return;
                }

                _shown.Remove(key);
                _live.CampaignChanged(wait.CampaignId, CampaignPart.Attendance);
            }
        }
        catch (Exception ex)
        {
            LogNotAnnounced(_log, wait.CampaignId, ex);
        }
    }

    private void Stop()
    {
        lock (_gate)
        {
            _stopped = true;
            foreach (var wait in _shown.Values) wait?.Timer?.Dispose();
            _shown.Clear();
        }
    }

    public void Dispose()
    {
        _stopping.Dispose();
        Stop();
    }

    private sealed class Wait(long campaignId, long userId)
    {
        public long CampaignId { get; } = campaignId;

        public long UserId { get; } = userId;

        public ITimer? Timer { get; set; }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The pages of campaign {CampaignId} were not told that someone went")]
    private static partial void LogNotAnnounced(ILogger logger, long campaignId, Exception ex);
}