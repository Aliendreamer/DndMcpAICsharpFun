namespace DndMcpAICsharpFun.Features.Auth.Admin;

/// <summary>Daily job: purges every soft-deleted user whose purge date has passed. One failure never stops the rest.</summary>
public sealed class UserPurgeWorker(
    UserRepository users,
    UserPurgeService purge,
    TimeProvider clock,
    ILogger<UserPurgeWorker> log,
    TimeSpan? startDelay = null) : BackgroundService
{
    private static readonly TimeSpan DefaultStartDelay = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan Interval = TimeSpan.FromHours(24);

    private int _passes;

    /// <summary>How many passes have completed (a signal for tests).</summary>
    public int Passes => Volatile.Read(ref _passes);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(startDelay ?? DefaultStartDelay, clock, stoppingToken);
            using var timer = new PeriodicTimer(Interval, clock);
            do
            {
                await RunOnceAsync(stoppingToken);
                Interlocked.Increment(ref _passes);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // shutting down
        }
    }

    /// <summary>One pass over the users that are due now.</summary>
    public async Task RunOnceAsync(CancellationToken ct)
    {
        await PurgeDueUsersAsync(ct);
        try
        {
            await purge.CleanupArchivedCampaignsAsync(ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogError(ex, "Cleanup of archived campaigns failed");
        }
    }

    private async Task PurgeDueUsersAsync(CancellationToken ct)
    {
        IReadOnlyList<Domain.User> due;
        try
        {
            due = await users.ListPurgeDueAsync(clock.GetUtcNow(), ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogError(ex, "Listing users due for purge failed");
            return;
        }

        foreach (var user in due)
        {
            try
            {
                await purge.PurgeAsync(user.Id, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                log.LogError(ex, "Purging user {UserId} failed; continuing with the others", user.Id);
            }
        }
    }
}