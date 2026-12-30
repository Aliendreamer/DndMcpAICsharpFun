using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Cosmere.Fights;

/// <summary>
/// Adds heroes who came into the session to the campaign's running Cosmere fight. Apart from the fight's service, which
/// needs the attendance that calls this. In system mode: the save that brought them in was checked, and a player may not
/// write the fight.
/// </summary>
public sealed partial class CosmereLateHeroes(
    IDbContextFactory<AppDbContext> dbf, DbSessionContext session, ILogger<CosmereLateHeroes> logger, ILiveAnnouncer? live = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    /// <summary>Nothing happens without a running fight or for a hero already in it. Never throws: what was saved stays
    /// saved, and the DM has "+ Add fighters".</summary>
    public async Task AddAsync(long campaignId, IReadOnlyCollection<long> heroIds)
    {
        try
        {
            using var system = session.EnterSystemMode("cosmere late heroes", quiet: true);
            await _write.RunOnceInTransactionAsync(
                async db =>
                {
                    var fight = (await db.CosmereFights
                        .FromSql($"""SELECT * FROM "CosmereFights" WHERE "CampaignId" = {campaignId} AND "EndedAt" IS NULL FOR UPDATE""")
                        .AsNoTracking().ToListAsync()).SingleOrDefault();
                    if (fight is null) return Change.Nothing<bool>();
                    var there = fight.State.Fighters.Where(f => f.HeroId is not null).Select(f => f.HeroId!.Value).ToList();
                    var joining = await db.CosmereHeroes
                        .Where(h => h.CampaignId == campaignId && h.Standing == HeroStanding.Active && heroIds.Contains(h.Id)
                                    && !there.Contains(h.Id))
                        .OrderBy(h => h.Id).Select(h => new Fighter(0, FightSide.Hero, h.Name, HeroId: h.Id)).ToListAsync();
                    // A full fight: the join of the session stands, and the DM sees who is missing.
                    if (joining.Count == 0 || fight.State.Fighters.Count + joining.Count > FightTurns.MostFighters)
                        return Change.Nothing<bool>();
                    var next = FightTurns.Apply(fight.State, new Join(joining));
                    await db.CosmereFights.Where(f => f.Id == fight.Id).ExecuteUpdateAsync(s => s.SetProperty(f => f.State, next));
                    return Change.Done(true);
                },
                _ => [LiveSignal.Campaign(campaignId, CampaignPart.Combat)], CancellationToken.None);
        }
        catch (Exception ex)
        {
            LogNotAdded(logger, campaignId, ex.GetType().Name);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "The Cosmere fight of campaign {CampaignId} did not take in who came into the session: {Error}")]
    private static partial void LogNotAdded(ILogger logger, long campaignId, string error);
}