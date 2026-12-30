using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>Whether the caller may bring a hero into a campaign. The database answers with these names.</summary>
public enum HeroPlace { Free, Taken, NeedsYes, AfterFight, None }

/// <summary>How a change of hero or of a hero's standing ended. The database answers with these names.</summary>
public enum HeroChangeResult { Changed, Asked, NotAllowed, InFight, EditionMismatch, Gone }

/// <summary>An open request as the DMs see it.</summary>
public sealed record HeroRequestView(
    long UserId, long HeroId, string Name, DateTime CreatedAt, IReadOnlyList<ClassLevel> Classes, int Level);

/// <summary>The caller's own request, open or refused.</summary>
public sealed record OwnHeroRequest(long HeroId, string Name, HeroRequestState State, DateTime CreatedAt);

/// <summary>
/// Which hero a person plays in a campaign: bringing one, asking for a change, the DM's answer, and marking a hero dead
/// or alive. Database functions check the caller and make every change. A look-only session throws
/// <c>LookOnlyException</c>.
/// </summary>
public sealed class HeroPlaceRepository(
    IDbContextFactory<AppDbContext> dbf, ILiveAnnouncer? live = null, IFightLateHeroes? late = null)
{
    private readonly CampaignWriter _write = new(dbf, live);
    private readonly LateHeroes _late = new(dbf, late);

    public async Task<HeroPlace> PlaceAsync(long campaignId, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var place = await db.Database.SqlQuery<string>($"SELECT app_hero_place({campaignId}) AS \"Value\"")
            .SingleAsync(ct);
        return Enum.Parse<HeroPlace>(place);
    }

    /// <summary>Makes the hero the caller's active one, or asks the DM to.</summary>
    public Task<HeroChangeResult> ChangeAsync(long campaignId, long heroId, CancellationToken ct = default) =>
        PutAsync(campaignId, null, $"SELECT app_hero_change({campaignId}, {heroId}) AS \"Value\"", ct);

    /// <summary>For the Owner and Co-DMs. <paramref name="heroId"/> is the hero the DM was shown: when the request names
    /// another one by now, the answer is <see cref="HeroChangeResult.Gone"/> and nothing changes.</summary>
    public Task<HeroChangeResult> AnswerAsync(
        long campaignId, long userId, long heroId, bool allow, CancellationToken ct = default) =>
        PutAsync(campaignId, null,
            $"SELECT app_hero_request_answer({campaignId}, {userId}, {heroId}, {allow}) AS \"Value\"", ct);

    /// <summary>For the Owner and Co-DMs: marks a hero of the campaign dead or alive.</summary>
    public Task<HeroChangeResult> MarkAsync(long campaignId, long heroId, bool alive, CancellationToken ct = default) =>
        PutAsync(campaignId, heroId, $"SELECT app_hero_mark({heroId}, {alive}) AS \"Value\"", ct);

    /// <summary>For the Owner and Co-DMs: a former hero plays again while its player has no active one.</summary>
    public Task<HeroChangeResult> ActivateAsync(long campaignId, long heroId, CancellationToken ct = default) =>
        PutAsync(campaignId, heroId, $"SELECT app_hero_activate({heroId}) AS \"Value\"", ct);

    /// <summary>Drops the caller's own request, open or refused; false when there is none.</summary>
    public async Task<bool> CancelAsync(long campaignId, CancellationToken ct = default)
    {
        var written = await _write.RunAsync(
            async db => await db.Database
                    .SqlQuery<bool>($"SELECT app_hero_request_cancel({campaignId}) AS \"Value\"").SingleAsync(ct)
                ? Change.Done(true)
                : Change.Nothing<bool>(),
            _ => [LiveSignal.Campaign(campaignId, CampaignPart.Party)],
            ct);
        return written is Saved<bool>;
    }

    /// <summary>The open requests, oldest first; empty for anyone but the Owner and Co-DMs.</summary>
    public async Task<IReadOnlyList<HeroRequestView>> RequestsAsync(long campaignId, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var rows = await db.Database.SqlQuery<RequestRow>($"""
                SELECT user_id AS "UserId", hero_id AS "HeroId", name AS "Name", created_at AS "CreatedAt",
                       classes AS "Classes", level AS "Level"
                  FROM app_hero_requests({campaignId})
                """)
            .ToListAsync(ct);
        return rows.OrderBy(r => r.CreatedAt).ThenBy(r => r.UserId)
            .Select(r => new HeroRequestView(
                r.UserId, r.HeroId, r.Name, r.CreatedAt,
                r.Classes is null ? [] : JsonSerializer.Deserialize<List<ClassLevel>>(r.Classes) ?? [], r.Level))
            .ToList();
    }

    /// <summary>The request of <paramref name="userId"/>, who must be the caller; null when there is none.</summary>
    public async Task<OwnHeroRequest?> OwnRequestAsync(long campaignId, long userId, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await (from r in db.HeroRequests.AsNoTracking()
                      join h in db.HeroesOfAnyGame.AsNoTracking() on r.HeroId equals h.Id
                      where r.CampaignId == campaignId && r.UserId == userId
                      select new OwnHeroRequest(r.HeroId, h.Name, r.State, r.CreatedAt))
            .FirstOrDefaultAsync(ct);
    }

    private Task<HeroChangeResult> PutAsync(long campaignId, long? heroId, FormattableString call, CancellationToken ct) =>
        _late.TellAsync(campaignId, async () =>
        {
            var written = await _write.RunAsync(
                async db =>
                {
                    var result = Enum.Parse<HeroChangeResult>(await db.Database.SqlQuery<string>(call).SingleAsync(ct));
                    return Change.Done(result);
                },
                // Gone may have dropped a request whose hero is no longer there.
                result => result is HeroChangeResult.Changed or HeroChangeResult.Asked or HeroChangeResult.Gone
                    ? [LiveSignal.Campaign(campaignId, CampaignPart.Party, heroId)]
                    : LiveSignal.None("nothing changed"),
                ct);
            return written switch
            {
                Saved<HeroChangeResult> saved => saved.Value,
                Refused { Constraint: null } or NothingToChange => HeroChangeResult.NotAllowed,
                Refused refused => throw WriteRejected.By(refused.Constraint),
                Conflict conflict => throw WriteRejected.By(conflict.Constraint),
            };
        }, ct);

    private sealed class RequestRow
    {
        public long UserId { get; set; }
        public long HeroId { get; set; }
        public string Name { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public string? Classes { get; set; }
        public int Level { get; set; }
    }
}