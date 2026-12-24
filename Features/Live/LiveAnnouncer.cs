using System.Threading.Channels;

namespace DndMcpAICsharpFun.Features.Live;

/// <summary>One queued announcement. Ids and the kind of change only.</summary>
public abstract record LiveMessage;

/// <summary>With <paramref name="ForUserId"/> it goes to that user's pages of the campaign only, else to everyone there.</summary>
public sealed record CampaignChangedMessage(long CampaignId, CampaignPart Part, long? ItemId, long? ForUserId = null) : LiveMessage;

public sealed record InvitesChangedMessage(long UserId) : LiveMessage;

/// <summary>
/// Writes to an unbounded queue that <see cref="LiveWorker"/> reads in order. No caller identity flows into the worker,
/// so a save by one user never runs a reload as that user.
/// </summary>
public sealed partial class LiveAnnouncer(ILogger<LiveAnnouncer>? log = null) : ILiveAnnouncer
{
    private readonly Channel<LiveMessage> _queue = Channel.CreateUnbounded<LiveMessage>(
        new UnboundedChannelOptions { SingleReader = true });

    public ChannelReader<LiveMessage> Reader => _queue.Reader;

    public void CampaignChanged(long campaignId, CampaignPart part, long? itemId = null) =>
        Write(new CampaignChangedMessage(campaignId, part, itemId));

    public void CampaignChangedFor(long userId, long campaignId, CampaignPart part) =>
        Write(new CampaignChangedMessage(campaignId, part, null, userId));

    public void InvitesChanged(long userId) => Write(new InvitesChangedMessage(userId));

    public void LookupFailed(string what, Exception error)
    {
        if (log is not null) LogLookupFailed(log, what, error);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Reading {What} for a live announcement failed; the save went through and open pages are not told")]
    private static partial void LogLookupFailed(ILogger logger, string what, Exception error);

    private void Write(LiveMessage message)
    {
        // An unbounded channel only refuses once completed (shutdown); a lost announcement must never fail a save.
        _queue.Writer.TryWrite(message);
    }
}
