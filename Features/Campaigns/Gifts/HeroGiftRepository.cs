using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.Gifts;

/// <summary>How a gift ended. The database answers with these names, except <see cref="NotAnItem"/>.</summary>
public enum GiftResult { Given, NotAllowed, InFight, Changed, Unreadable, NotAnItem }

/// <summary>
/// The Owner or a Co-DM gives a magic item to an active hero of the campaign: one line more in its equipment, saved as a
/// new version by a checked database function, and one entry in the campaign's log. A look-only session throws
/// <c>LookOnlyException</c>.
/// </summary>
public sealed class HeroGiftRepository(
    IDbContextFactory<AppDbContext> dbf, IEquipmentCatalog catalog, TimeProvider clock, ILiveAnnouncer? live = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    public async Task<GiftResult> GiveAsync(long heroId, string item, CancellationToken ct = default)
    {
        await using var read = await dbf.CreateDbContextAsync(ct);
        var hero = await (from h in read.Heroes.AsNoTracking()
                          join c in read.Campaigns.AsNoTracking() on h.CampaignId equals c.Id
                          where h.Id == heroId
                          select new { h.Name, CampaignId = c.Id, c.Edition }).FirstOrDefaultAsync(ct);
        if (hero is null) return GiftResult.NotAllowed;

        var gift = MagicItemGifts.Of(await catalog.GetAsync(hero.Edition, ct))
            .FirstOrDefault(i => string.Equals(i.Name, item.Trim(), StringComparison.OrdinalIgnoreCase));
        if (gift is null) return GiftResult.NotAnItem;

        var newest = await read.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == heroId)
            .OrderByDescending(s => s.CreatedAt).FirstOrDefaultAsync(ct);
        if (newest is null) return GiftResult.NotAllowed;
        if (newest.Sheet.Unreadable) return GiftResult.Unreadable;

        var refused = GiftResult.NotAllowed;
        var written = await _write.RunInTransactionAsync(async db =>
        {
            var answer = await db.Database
                .SqlQuery<string>($"SELECT app_hero_give({heroId}, {newest.Id}, {gift.Name}) AS \"Value\"").SingleAsync(ct);
            refused = Enum.Parse<GiftResult>(answer);
            if (refused != GiftResult.Given) return Change.Nothing<bool>();

            db.CampaignLogEntries.Add(new CampaignLogEntry
            {
                CampaignId = hero.CampaignId,
                UserId = await db.Database.SqlQuery<long>($"""SELECT app_user_id() AS "Value" """).SingleAsync(ct),
                Kind = CampaignLogKind.Gift,
                CreatedAt = clock.GetUtcNow().UtcDateTime,
                PayloadJson = JsonSerializer.Serialize(new GiftLogPayload(heroId, hero.Name, gift.Name)),
            });
            await db.SaveChangesAsync(ct);
            return Change.Done(true);
        }, _ =>
        [
            LiveSignal.Campaign(hero.CampaignId, CampaignPart.Party, heroId),
            LiveSignal.Campaign(hero.CampaignId, CampaignPart.Log),
        ], ct);

        return written switch
        {
            Saved<bool> => GiftResult.Given,
            NothingToChange => refused,
            _ => GiftResult.NotAllowed,
        };
    }
}