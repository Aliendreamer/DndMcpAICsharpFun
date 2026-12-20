using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using NpgsqlTypes;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>
/// Each hero's aura state on the Game table (standing in an Aura of Protection, aura switched on). Row-level security
/// decides who may change which hero; a refusal reads as <c>false</c>, never as an error. A hero without a row has
/// <see cref="AuraState.Default"/>.
/// </summary>
public sealed class HeroAuraRepository(IDbContextFactory<AppDbContext> dbf, ILiveAnnouncer? live = null)
{
    /// <summary>Postgres SQLSTATE for a row-level security refusal.</summary>
    private const string InsufficientPrivilege = "42501";

    /// <summary>Postgres SQLSTATE for a foreign key that points at nothing (a hero that is gone).</summary>
    private const string ForeignKeyViolation = "23503";

    /// <summary>The stored states of the campaign's heroes that have one. Rows left behind by a hero that moved to another
    /// campaign are ignored.</summary>
    public async Task<IReadOnlyDictionary<long, AuraState>> ForCampaignAsync(long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var rows = await (from a in db.HeroAuraStates.AsNoTracking()
                          join h in db.Heroes.AsNoTracking() on a.HeroId equals h.Id
                          where a.CampaignId == campaignId && h.CampaignId == campaignId
                          select new { a.HeroId, a.InAura, a.AuraOn }).ToListAsync(ct);
        return rows.ToDictionary(r => r.HeroId, r => new AuraState(r.InAura, r.AuraOn));
    }

    /// <summary>Sets one hero's aura state; a null value is left as it is (a new row takes the default). False when the
    /// change is refused (no right, hero not in the campaign, archived campaign, look-only session).</summary>
    public async Task<bool> SetAsync(long campaignId, long heroId, bool? inAura, bool? auraOn, CancellationToken ct)
    {
        var defaults = AuraState.Default;
        var inAuraParam = new NpgsqlParameter("inAura", NpgsqlDbType.Boolean) { Value = (object?)inAura ?? DBNull.Value };
        var auraOnParam = new NpgsqlParameter("auraOn", NpgsqlDbType.Boolean) { Value = (object?)auraOn ?? DBNull.Value };
        try
        {
            await using var db = await dbf.CreateDbContextAsync(ct);
            var changed = await db.Database.ExecuteSqlAsync($"""
                INSERT INTO "HeroAuraStates" AS t ("HeroId", "CampaignId", "InAura", "AuraOn")
                VALUES ({heroId}, {campaignId}, COALESCE({inAuraParam}, {defaults.InAura}),
                        COALESCE({auraOnParam}, {defaults.AuraOn}))
                ON CONFLICT ("HeroId") DO UPDATE SET
                    "CampaignId" = EXCLUDED."CampaignId",
                    "InAura" = COALESCE({inAuraParam},
                        CASE WHEN t."CampaignId" = EXCLUDED."CampaignId" THEN t."InAura" ELSE {defaults.InAura} END),
                    "AuraOn" = COALESCE({auraOnParam},
                        CASE WHEN t."CampaignId" = EXCLUDED."CampaignId" THEN t."AuraOn" ELSE {defaults.AuraOn} END)
                """, ct);
            if (changed == 0) return false;
        }
        catch (LookOnlyException)
        {
            return false;
        }
        catch (PostgresException e) when (e.SqlState is InsufficientPrivilege or ForeignKeyViolation)
        {
            return false;
        }

        live?.CampaignChanged(campaignId, CampaignPart.Party, heroId);
        return true;
    }
}
