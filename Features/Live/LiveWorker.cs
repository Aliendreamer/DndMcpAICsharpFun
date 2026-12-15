using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.AspNetCore.SignalR;

namespace DndMcpAICsharpFun.Features.Live;

/// <summary>
/// Delivers the queued announcements in order, takes connections out of a campaign that their user can no longer see,
/// and closes connections of disabled or deleted users (the same once-a-minute check an open page gets).
/// </summary>
public sealed partial class LiveWorker(
    LiveAnnouncer announcer,
    LiveConnections connections,
    IHubContext<LiveHub> hub,
    CampaignAccess access,
    DbSessionContext session,
    UserStatusCache status,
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
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception ex)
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
                catch (Exception ex) when (ex is not OperationCanceledException)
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
                // Send first: a removed member still gets the message that tells their page about the removal.
                await hub.Clients.Group(LiveConnections.CampaignGroup(changed.CampaignId))
                    .SendAsync("campaignChanged", changed.CampaignId, changed.Part.ToString(), changed.ItemId, ct);
                if (changed.Part is CampaignPart.Members or CampaignPart.Settings or CampaignPart.Deleted)
                    await DropLostAccessAsync(changed.CampaignId, ct);
                break;
        }
    }

    private async Task DropLostAccessAsync(long campaignId, CancellationToken ct)
    {
        foreach (var connection in connections.In(campaignId))
        {
            try
            {
                bool canSee;
                using (session.RunAsUser(connection.UserId, connection.IsAdmin))
                    canSee = (await access.ForAsync(campaignId, connection.UserId, ct))?.CanSee == true;
                if (canSee) continue;

                connection.RemoveCampaign(campaignId);
                await hub.Groups.RemoveFromGroupAsync(connection.ConnectionId, LiveConnections.CampaignGroup(campaignId), ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LogAccessCheckFailed(log, campaignId, ex);
            }
        }
    }

    /// <summary>Closes the connections of users who are no longer active.</summary>
    internal async Task SweepAsync(CancellationToken ct)
    {
        foreach (var connection in connections.All())
        {
            if (await status.IsActiveAsync(connection.UserId, ct)) continue;
            LogClosedInactive(log, connection.UserId);
            connection.Abort();
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "A live update could not be delivered")]
    private static partial void LogDeliveryFailed(ILogger logger, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The live connection status sweep failed")]
    private static partial void LogSweepFailed(ILogger logger, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Checking live access to campaign {CampaignId} failed")]
    private static partial void LogAccessCheckFailed(ILogger logger, long campaignId, Exception ex);

    [LoggerMessage(Level = LogLevel.Information, Message = "Closed the live connection of inactive user {UserId}")]
    private static partial void LogClosedInactive(ILogger logger, long userId);
}
