using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Combat.Live;

using Microsoft.AspNetCore.SignalR;

namespace DndMcpAICsharpFun.Features.Live;

/// <summary>
/// Delivers the queued announcements in order, takes connections out of a campaign that their user can no longer see
/// (failing closed when the check itself fails), and closes connections of disabled or deleted users.
/// A failure in one message or one connection never stops the loops.
/// </summary>
public sealed partial class LiveWorker(
    LiveAnnouncer announcer,
    LiveConnections connections,
    IHubContext<LiveHub> hub,
    ILiveAccessCheck access,
    UserStatusCache status,
    ITableNotifier tables,
    TimeProvider time,
    ILogger<LiveWorker> log) : BackgroundService
{
    public static readonly TimeSpan SweepInterval = TimeSpan.FromMinutes(1);

    protected override Task ExecuteAsync(CancellationToken stoppingToken) =>
        Task.WhenAll(DeliverLoopAsync(stoppingToken), SweepLoopAsync(stoppingToken));

    private async Task DeliverLoopAsync(CancellationToken ct)
    {
        try
        {
            await foreach (var message in announcer.Reader.ReadAllAsync(ct))
            {
                try
                {
                    await DeliverAsync(message, ct);
                }
                catch (Exception ex) when (!ct.IsCancellationRequested)
                {
                    LogDeliveryFailed(log, ex);
                }
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
        }
    }

    private async Task SweepLoopAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(SweepInterval, time);
        try
        {
            while (await timer.WaitForNextTickAsync(ct))
            {
                try
                {
                    await SweepAsync(ct);
                }
                catch (Exception ex) when (!ct.IsCancellationRequested)
                {
                    LogSweepFailed(log, ex);
                }
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
        }
    }

    internal async Task DeliverAsync(LiveMessage message, CancellationToken ct)
    {
        switch (message)
        {
            case InvitesChangedMessage invites:
                await hub.Clients.Group(LiveConnections.UserGroup(invites.UserId)).SendAsync("invitesChanged", ct);
                break;
            case CampaignChangedMessage changed:
                // The fight actor learns first, then the pages; it never stops the delivery.
                if (changed.Part is CampaignPart.Party or CampaignPart.Members or CampaignPart.Deleted)
                    NotifyTables(changed.CampaignId, ct);

                // Send first: a removed member still gets the message that tells their page about the removal.
                // The access check runs even when the send failed, so a failed send never leaves a removed member in.
                try
                {
                    await hub.Clients.Group(LiveConnections.CampaignGroup(changed.CampaignId))
                        .SendAsync("campaignChanged", changed.CampaignId, changed.Part.ToString(), changed.ItemId, ct);
                }
                catch (Exception ex) when (!ct.IsCancellationRequested)
                {
                    LogDeliveryFailed(log, ex);
                }

                if (changed.Part is CampaignPart.Members or CampaignPart.Settings or CampaignPart.Deleted)
                    foreach (var connection in connections.In(changed.CampaignId))
                        await RecheckAsync(connection, changed.CampaignId, ct);
                break;
        }
    }

    private void NotifyTables(long campaignId, CancellationToken ct)
    {
        try
        {
            tables.CampaignRowsChanged(campaignId);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            LogTablesNotFailed(log, campaignId, ex);
        }
    }

    /// <summary>
    /// Takes the connection out of the campaign when its user can no longer see it. When the check itself fails, the
    /// connection is taken out too (fail closed) and told once, so its page asks for itself and can join again.
    /// </summary>
    private async Task RecheckAsync(LiveConnection connection, long campaignId, CancellationToken ct)
    {
        var failedClosed = false;
        try
        {
            if (await access.CanSeeAsync(connection.UserId, connection.IsAdmin, campaignId, ct)) return;
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            failedClosed = true;
            LogAccessCheckFailed(log, campaignId, ex);
        }

        try
        {
            // Group first, registry after: a failed group removal must not leave an unregistered member.
            await hub.Groups.RemoveFromGroupAsync(connection.ConnectionId, LiveConnections.CampaignGroup(campaignId), ct);
            connection.RemoveCampaign(campaignId);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            LogGroupRemovalFailed(log, campaignId, ex);
            connection.Abort();
            return;
        }

        if (!failedClosed) return;
        try
        {
            await hub.Clients.Client(connection.ConnectionId)
                .SendAsync("campaignChanged", campaignId, CampaignPart.Members.ToString(), (long?)null, ct);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            LogDeliveryFailed(log, ex);
        }
    }

    /// <summary>Closes the connections of users who are no longer active, and checks every joined campaign again.</summary>
    internal async Task SweepAsync(CancellationToken ct)
    {
        foreach (var connection in connections.All())
        {
            try
            {
                if (!await IsStillActiveAsync(connection, ct))
                {
                    LogClosedInactive(log, connection.StatusUserId);
                    connection.Abort();
                    continue;
                }

                foreach (var campaignId in connection.Campaigns())
                    await RecheckAsync(connection, campaignId, ct);
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                LogSweepConnectionFailed(log, connection.UserId, ex);
            }
        }
    }

    private async Task<bool> IsStillActiveAsync(LiveConnection connection, CancellationToken ct)
    {
        try
        {
            return await status.IsActiveAsync(connection.StatusUserId, ct);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            // Cannot tell: leave the connection open and look again at the next sweep.
            LogStatusUnreadable(log, connection.StatusUserId, ex);
            return true;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "A live update could not be delivered")]
    private static partial void LogDeliveryFailed(ILogger logger, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The fight actors of campaign {CampaignId} could not be told its rows changed; the pages are told anyway")]
    private static partial void LogTablesNotFailed(ILogger logger, long campaignId, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The live connection status sweep failed")]
    private static partial void LogSweepFailed(ILogger logger, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The live sweep failed for a connection of user {UserId}")]
    private static partial void LogSweepConnectionFailed(ILogger logger, long userId, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Checking live access to campaign {CampaignId} failed; the connection was removed from it")]
    private static partial void LogAccessCheckFailed(ILogger logger, long campaignId, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Removing a live connection from campaign {CampaignId} failed; the connection was closed")]
    private static partial void LogGroupRemovalFailed(ILogger logger, long campaignId, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The status of user {UserId} could not be read; their live connection stays open until the next sweep")]
    private static partial void LogStatusUnreadable(ILogger logger, long userId, Exception ex);

    [LoggerMessage(Level = LogLevel.Information, Message = "Closed the live connection of inactive user {UserId}")]
    private static partial void LogClosedInactive(ILogger logger, long userId);
}
