using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.Days;

/// <summary>What <c>app_campaign_move_day</c> answers, by these names.</summary>
public enum DayResult { Moved, Unchanged, Stale, OutOfRange, NotAllowed }

/// <summary>What the log keeps of one move of the day; the database function writes it with these names.</summary>
public sealed record DayLogPayload(int From, int To);

/// <summary>
/// The campaign's day. Everyone who can open the campaign reads it; only the database function moves it, which checks
/// the caller, an archived campaign and the day the page showed, and writes the log entry.
/// </summary>
public sealed class CampaignDayRepository(IDbContextFactory<AppDbContext> dbf, ILiveAnnouncer? live = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    /// <summary>Null when the campaign is gone or the caller may not see it.</summary>
    public async Task<int?> DayAsync(long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.Campaigns.AsNoTracking().Where(c => c.Id == campaignId)
            .Select(c => (int?)c.Day).FirstOrDefaultAsync(ct);
    }

    /// <param name="expectedDay">The day the page showed: after another move nothing changes.</param>
    /// <param name="days">How many days forward; below zero goes back. The day never goes below 1.</param>
    public async Task<DayResult> MoveAsync(long campaignId, int expectedDay, int days, CancellationToken ct)
    {
        var result = await _write.RunAsync(
            async db => Change.Done(await MoveAsync(db, campaignId, expectedDay, days, ct)),
            answer => answer == DayResult.Moved ? Changed(campaignId) : LiveSignal.None("the day did not move"),
            ct);
        return result is Saved<DayResult> saved ? saved.Value : DayResult.NotAllowed;
    }

    /// <summary>The move inside the caller's own transaction.</summary>
    internal static async Task<DayResult> MoveAsync(
        AppDbContext db, long campaignId, int expectedDay, int days, CancellationToken ct) =>
        Enum.Parse<DayResult>(await db.Database
            .SqlQuery<string>($"""SELECT app_campaign_move_day({campaignId}, {expectedDay}, {days}) AS "Value" """)
            .SingleAsync(ct));

    internal static IReadOnlyList<LiveSignal> Changed(long campaignId) =>
        [LiveSignal.Campaign(campaignId, CampaignPart.Day)];
}