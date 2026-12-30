using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Cosmere.Scenes;

/// <summary>A conversation or an endeavor a DM keeps count of. The database shows it to the Owner and the Co-DMs only.</summary>
public sealed class CosmereScene
{
    public long Id { get; set; }
    public long CampaignId { get; set; }
    public string Name { get; set; } = "";
    public SceneState State { get; set; } = SceneState.Conversation;
}

/// <summary>The scenes of Cosmere campaigns, read and written as the user. A step holds the row and is worked out from what is
/// stored, so two DMs who press at once both count. Never logs a name or a count.</summary>
public sealed class CosmereSceneRepository(IDbContextFactory<AppDbContext> dbf, ILiveAnnouncer? live = null)
{
    public const int MostInCampaign = 30;

    public const string NoName = "Give it a name of at most 80 characters.";
    public const string BadNumbers = "A number needed is between 1 and 99, or empty.";
    public const string TooMany = "A campaign keeps at most 30 of these. Delete one first.";
    public const string NotAllowed = "Only the Owner and the Co-DMs do this, and not in an archived campaign.";

    private readonly CampaignWriter _write = new(dbf, live);

    /// <summary>The oldest first; empty for whoever may not see them.</summary>
    public async Task<IReadOnlyList<CosmereScene>> InCampaignAsync(long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.CosmereScenes.AsNoTracking().Where(s => s.CampaignId == campaignId).OrderBy(s => s.Id).ToListAsync(ct);
    }

    /// <returns>Why nothing was added; null when it was.</returns>
    public async Task<string?> AddAsync(long campaignId, string name, SceneState state, CancellationToken ct)
    {
        if (name.Trim().Length is 0 or > SceneRules.LongestName) return NoName;
        if (!SceneRules.IsPossible(state)) return BadNumbers;
        var full = false;
        var saved = await _write.RunAsync(
            async db =>
            {
                full = await db.CosmereScenes.CountAsync(s => s.CampaignId == campaignId, ct) >= MostInCampaign;
                if (full) return Change.Nothing<bool>();
                db.CosmereScenes.Add(new CosmereScene { CampaignId = campaignId, Name = name.Trim(), State = state });
                await db.SaveChangesAsync(ct);
                return Change.Done(true);
            },
            _ => Told(campaignId), ct);
        return saved is Saved<bool> ? null : full ? TooMany : NotAllowed;
    }

    /// <returns>Why it wasn't taken; null when it was, also when there was nothing to change.</returns>
    public async Task<string?> StepAsync(long campaignId, long id, SceneStep step, CancellationToken ct)
    {
        var found = false;
        var saved = await _write.RunOnceInTransactionAsync(
            async db =>
            {
                // Someone who may not change it gets no row.
                var scene = (await db.CosmereScenes
                    .FromSql($"""SELECT * FROM "CosmereScenes" WHERE "Id" = {id} AND "CampaignId" = {campaignId} FOR UPDATE""")
                    .AsNoTracking().ToListAsync(ct)).SingleOrDefault();
                found = scene is not null;
                if (scene is null) return Change.Nothing<bool>();
                var next = SceneRules.Apply(scene.State, step);
                if (ReferenceEquals(next, scene.State)) return Change.Nothing<bool>();
                await db.CosmereScenes.Where(s => s.Id == id).ExecuteUpdateAsync(s => s.SetProperty(x => x.State, next), ct);
                return Change.Done(true);
            },
            _ => Told(campaignId), ct);
        return saved is Saved<bool> or NothingToChange && found ? null : NotAllowed;
    }

    /// <summary>False when it is gone or not the caller's to delete.</summary>
    public async Task<bool> DeleteAsync(long campaignId, long id, CancellationToken ct) =>
        await _write.RunAsync(
            async db => Change.Rows(await db.CosmereScenes.Where(s => s.Id == id && s.CampaignId == campaignId).ExecuteDeleteAsync(ct), id),
            _ => Told(campaignId), ct) is Saved<long>;

    // The DMs' own part: a player's page has nothing to read again.
    private static IReadOnlyList<LiveSignal> Told(long campaign) => [LiveSignal.Campaign(campaign, CampaignPart.Encounters)];
}