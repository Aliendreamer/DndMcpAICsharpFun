using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Cosmere.Fights;

/// <param name="Id">The fight that was saved; null when it wasn't.</param>
/// <param name="Problem">Why not, for the page.</param>
public sealed record EncounterSaved(long? Id, string? Problem);

/// <summary>The prepared fights of Cosmere campaigns. The database shows them to the Owner and the Co-DMs only, and lets
/// them write while the campaign is live.</summary>
public sealed class CosmereEncounterRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
{
    public const int LongestName = 80;
    public const int MostInCampaign = 100;
    public const int MostLines = 30;
    public const int MostOfOne = 100;

    public const string NoName = "Give the fight a name.";
    public const string NameTooLong = "The name is at most 80 characters.";
    public const string NoFoes = "Pick at least one adversary.";
    public const string BadFoes = "A fight has at most 30 different adversaries, and 1 to 100 of each.";
    public const string TooMany = "A campaign keeps at most 100 prepared fights.";
    public const string NotAllowed = "Only the Owner and the Co-DMs change the fights of a campaign, and not in an archived one.";
    public const string Changed = "Someone else changed or deleted this fight meanwhile. Open it again.";

    private readonly CampaignWriter _write = new(dbf, live);

    /// <summary>By name; empty for whoever may not see them.</summary>
    public async Task<IReadOnlyList<CosmereEncounter>> InCampaignAsync(long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.CosmereEncounters.AsNoTracking().Where(e => e.CampaignId == campaignId)
            .OrderBy(e => e.Name).ThenBy(e => e.Id).ToListAsync(ct);
    }

    public async Task<EncounterSaved> AddAsync(long campaignId, string name, IReadOnlyList<EncounterFoe> foes, CancellationToken ct)
    {
        if (Problem(name, foes) is { } problem) return new(null, problem);
        var full = false;
        var saved = await _write.RunAsync(
            async db =>
            {
                full = await db.CosmereEncounters.CountAsync(e => e.CampaignId == campaignId, ct) >= MostInCampaign;
                if (full) return Change.Nothing<long>();
                var row = new CosmereEncounter { CampaignId = campaignId, Name = name.Trim(), Foes = [.. foes], UpdatedAt = Now };
                db.CosmereEncounters.Add(row);
                await db.SaveChangesAsync(ct);
                return Change.Done(row.Id);
            },
            _ => Told(campaignId), ct);
        return saved is Saved<long> { Value: var id } ? new(id, null) : new(null, full ? TooMany : NotAllowed);
    }

    /// <param name="shown">The fight as the page showed it: after someone else's change nothing is saved.</param>
    public async Task<EncounterSaved> ChangeAsync(
        CosmereEncounter shown, string name, IReadOnlyList<EncounterFoe> foes, CancellationToken ct)
    {
        if (Problem(name, foes) is { } problem) return new(null, problem);
        var (trimmed, lines, now) = (name.Trim(), foes.ToList(), Now);
        var saved = await _write.RunAsync(
            async db => Change.Rows(
                await db.CosmereEncounters.Where(e => e.Id == shown.Id && e.UpdatedAt == shown.UpdatedAt)
                    .ExecuteUpdateAsync(s => s.SetProperty(e => e.Name, trimmed).SetProperty(e => e.Foes, lines)
                        .SetProperty(e => e.UpdatedAt, now), ct),
                shown.Id),
            _ => Told(shown.CampaignId), ct);
        return saved is Saved<long> ? new(shown.Id, null) : new(null, Changed);
    }

    /// <summary>False when it is gone or not the caller's to delete.</summary>
    public async Task<bool> DeleteAsync(long campaignId, long id, CancellationToken ct) =>
        await _write.RunAsync(
            async db => Change.Rows(
                await db.CosmereEncounters.Where(e => e.Id == id && e.CampaignId == campaignId).ExecuteDeleteAsync(ct), id),
            _ => Told(campaignId), ct) is Saved<long>;

    private static string? Problem(string name, IReadOnlyList<EncounterFoe> foes) =>
        string.IsNullOrWhiteSpace(name) ? NoName
        : name.Trim().Length > LongestName ? NameTooLong
        : foes.Count == 0 ? NoFoes
        : foes.Count > MostLines || foes.Any(f => f.Count is < 1 or > MostOfOne) || foes.DistinctBy(f => f.Record).Count() != foes.Count ? BadFoes
        : null;

    private static IReadOnlyList<LiveSignal> Told(long campaign) => [LiveSignal.Campaign(campaign, CampaignPart.Encounters)];

    // Postgres keeps microseconds: what is compared later has to be what is stored.
    private DateTime Now
    {
        get
        {
            var now = time.GetUtcNow().UtcDateTime;
            return now.AddTicks(-(now.Ticks % TimeSpan.TicksPerMicrosecond));
        }
    }
}