using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Encounters.Treasure;

/// <summary>What one hero gets: coins, and items by their position in the reward's items.</summary>
/// <param name="SecretItems">Those of <paramref name="Items"/> that only the hero's owner and the DMs see.</param>
public sealed record HeroShare(
    long HeroId, Coins Coins, IReadOnlyList<int> Items, IReadOnlyList<int>? SecretItems = null);

/// <summary>A hero a reward can go to.</summary>
public sealed record RewardHero(long HeroId, string Name);

/// <summary>A reward that waits to be given.</summary>
/// <param name="Reward">Its items are marked against what can be given now.</param>
/// <param name="Heroes">The active heroes of the encounter's newest ended fight.</param>
/// <param name="Split">The coins proposed for each of <paramref name="Heroes"/>, in their order.</param>
/// <param name="Edition">With <paramref name="Monsters"/>, what a reward that can't be read is rolled anew for.</param>
public sealed record RewardOffer(
    long CampaignEncounterId, long CampaignId, string Encounter, EncounterReward Reward,
    IReadOnlyList<RewardHero> Heroes, IReadOnlyList<Coins> Split,
    DndVersion Edition, IReadOnlyList<EncounterMonster> Monsters);

/// <summary>Why a reward was not given.</summary>
public enum RewardRefusal
{
    None, NotAllowed, Given, FightRunning, NotFought, NoReward, Unreadable, Changed, BadShare, TooManyCoins, UnknownItem,
    HeroNotOffered, HeroInFight, SheetUnreadable, PurseFull, SheetChanged,
}

/// <param name="Hero">The hero the refusal is about, when it is about one the caller can read.</param>
public sealed record RewardGiveResult(RewardRefusal Refusal, string? Hero = null);

/// <summary>The refusals in words.</summary>
public static class RewardRefusalText
{
    /// <summary>Why the database's gift function stopped a give.</summary>
    public static RewardRefusal Of(GiftResult answer) => answer switch
    {
        GiftResult.Unreadable => RewardRefusal.SheetUnreadable,
        GiftResult.InFight => RewardRefusal.HeroInFight,
        GiftResult.Changed => RewardRefusal.SheetChanged,
        _ => RewardRefusal.NotAllowed,
    };

    public static string Of(RewardGiveResult result)
    {
        var hero = result.Hero ?? "a hero";
        return result.Refusal switch
        {
            RewardRefusal.None => "The reward was given.",
            RewardRefusal.NotAllowed => "Only the Owner and Co-DMs of a live campaign give a reward.",
            RewardRefusal.Given => "That reward has already been given.",
            RewardRefusal.FightRunning => "A fight of this encounter is running.",
            RewardRefusal.NotFought => "No fight of this encounter has ended yet.",
            RewardRefusal.NoReward => "This encounter has no reward.",
            RewardRefusal.Unreadable => "The stored reward can't be read.",
            RewardRefusal.Changed => "The reward was changed in the meantime. Look at it again.",
            RewardRefusal.BadShare => "Each hero and each item is handed out at most once, and no share is negative.",
            RewardRefusal.TooManyCoins => "That is more coin than the reward holds.",
            RewardRefusal.UnknownItem => $"An item for {hero} can't be given as it is; pick the exact one first.",
            RewardRefusal.HeroNotOffered => $"{hero} was not in that fight or is no longer active.",
            RewardRefusal.HeroInFight => $"{hero} is in a running fight.",
            RewardRefusal.SheetUnreadable => $"The sheet of {hero} can't be read.",
            RewardRefusal.PurseFull => $"The purse of {hero} can't hold that much.",
            RewardRefusal.SheetChanged => $"The sheet of {hero} was changed in the meantime. Try again.",
            _ => throw new ArgumentOutOfRangeException(nameof(result), result.Refusal, "Unknown refusal."),
        };
    }
}

/// <summary>
/// Gives a campaign encounter's reward to the party: in one transaction it is marked given, the coins and items arrive and
/// the log tells it, or nothing happens. The database lets only the Owner and Co-DMs of a live campaign do it. A look-only
/// session throws <c>LookOnlyException</c>.
/// </summary>
public sealed class RewardGiftRepository(
    IDbContextFactory<AppDbContext> dbf, IEquipmentCatalog catalog, ITreasureSource treasure, TimeProvider clock,
    ILiveAnnouncer? live = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    /// <summary>Null when there is nothing to give: the caller may not see it, the campaign is archived, or the encounter has
    /// no reward, gave it already or was never fought to its end.</summary>
    public async Task<RewardOffer?> ReadAsync(long campaignEncounterId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        if (await FindAsync(db, campaignEncounterId, ct) is not { ArchivedAt: null, Row: var row } found) return null;
        if (row.RewardGivenAt is not null || row.Reward is not { IsEmpty: false } stored) return null;
        if (await OfferedAsync(db, row.CampaignId, row.Id, ct) is not { Heroes: var heroes }) return null;

        var reward = stored.IsUnreadable ? stored : Marked(stored, await NamesAsync(found.Edition, ct));
        return new RewardOffer(
            row.Id, row.CampaignId, row.Name, reward, heroes, TreasureRules.Split(reward.Coins, heroes.Count),
            found.Edition, row.Monsters);
    }

    /// <summary>The rewards of a campaign that wait after a fight marked "Defeated": not empty and not given. Empty for who
    /// may not give them.</summary>
    public async Task<IReadOnlyList<RewardOffer>> ListPendingAsync(long campaignId, CancellationToken ct)
    {
        List<long> defeated;
        await using (var db = await dbf.CreateDbContextAsync(ct))
        {
            defeated = await db.CampaignEncounters.AsNoTracking()
                .Where(e => e.CampaignId == campaignId && e.RewardGivenAt == null && e.Reward != null
                            && db.Combats.Any(c => c.CampaignId == campaignId && c.CampaignEncounterId == e.Id
                                && c.Status == CombatStatus.Ended && c.Defeated))
                .OrderBy(e => e.Id).Select(e => e.Id).ToListAsync(ct);
        }

        var pending = new List<RewardOffer>();
        foreach (var id in defeated)
        {
            if (await ReadAsync(id, ct) is { } offer) pending.Add(offer);
        }

        return pending;
    }

    /// <param name="shown">The reward the DM saw; a stored one that differs refuses the give.</param>
    /// <param name="shares">What each hero gets; what no share takes stays ungiven, and the log names such items.</param>
    public async Task<RewardGiveResult> GiveAsync(
        long campaignEncounterId, EncounterReward shown, IReadOnlyList<HeroShare> shares, CancellationToken ct)
    {
        if (shown.IsUnreadable) return new(RewardRefusal.Unreadable);
        Found? found;
        await using (var read = await dbf.CreateDbContextAsync(ct))
            found = await FindAsync(read, campaignEncounterId, ct);
        if (found is null) return new(RewardRefusal.NotAllowed);

        // The books are asked before anything is locked.
        var names = await NamesAsync(found.Edition, ct);
        var seen = RewardJson.Write(Marked(shown, names));
        var campaignId = found.Row.CampaignId;

        var result = new RewardGiveResult(RewardRefusal.NotAllowed);
        var written = await _write.RunOnceInTransactionAsync(
            async db =>
            {
                // Set on every way through, so nothing is left of a try that lost its connection.
                result = await TryGiveAsync(db, found, names, seen, shares, ct);
                return result.Refusal == RewardRefusal.None ? Change.Done(true) : Change.Nothing<bool>();
            },
            _ =>
            [
                // Without an id: the message reaches players, who know nothing of encounters.
                LiveSignal.Campaign(campaignId, CampaignPart.Encounters),
                LiveSignal.Campaign(campaignId, CampaignPart.Party),
                LiveSignal.Campaign(campaignId, CampaignPart.Log),
            ],
            ct);

        return written switch
        {
            Saved<bool> => new(RewardRefusal.None),
            NothingToChange => result,
            _ => new(RewardRefusal.NotAllowed),
        };
    }

    /// <summary>
    /// The give inside its transaction. The order of the locks: the campaign's fight lock (7007, which a new fight and a
    /// change of a hero's place take first), the encounter's row (in <c>app_encounter_reward_take</c>), then the state rows
    /// of the heroes who get anything, by id, all before the first write to a hero.
    /// </summary>
    private async Task<RewardGiveResult> TryGiveAsync(
        AppDbContext db, Found found, ItemNames names, string seen, IReadOnlyList<HeroShare> shares, CancellationToken ct)
    {
        var (campaignId, encounterId) = (found.Row.CampaignId, found.Row.Id);
        await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(7007, {(int)campaignId})", ct);
        var taken = Enum.Parse<RewardAnswer>(await db.Database
            .SqlQuery<string>($"SELECT app_encounter_reward_take({encounterId}) AS \"Value\"").SingleAsync(ct));
        if (taken != RewardAnswer.Done)
        {
            return new(taken switch
            {
                RewardAnswer.Given => RewardRefusal.Given,
                RewardAnswer.InFight => RewardRefusal.FightRunning,
                RewardAnswer.NotFought => RewardRefusal.NotFought,
                _ => RewardRefusal.NotAllowed,
            });
        }

        // Read again under the row's lock: an edit since the page read it must not be given unseen.
        var stored = await db.CampaignEncounters.AsNoTracking().Where(e => e.Id == encounterId)
            .Select(e => e.Reward).SingleAsync(ct);
        if (stored is { IsUnreadable: true }) return new(RewardRefusal.Unreadable);
        if (stored is not { IsEmpty: false }) return new(RewardRefusal.NoReward);
        var reward = Marked(stored, names);
        if (RewardJson.Write(reward) != seen) return new(RewardRefusal.Changed);

        if (shares.Any(s => s.SecretItems is { } secret
                && (secret.Distinct().Count() != secret.Count || secret.Except(s.Items).Any())))
            return new(RewardRefusal.BadShare);
        var receiving = shares.Where(s => s.Coins != new Coins() || s.Items.Count > 0).OrderBy(s => s.HeroId).ToList();
        var items = receiving.SelectMany(s => s.Items).ToList();
        if (receiving.DistinctBy(s => s.HeroId).Count() != receiving.Count
            || receiving.Any(s => Enum.GetValues<Coin>().Any(c => s.Coins.Of(c) < 0))
            || items.Any(i => i < 0 || i >= reward.Items.Count) || items.Distinct().Count() != items.Count)
            return new(RewardRefusal.BadShare);
        if (Enum.GetValues<Coin>().Any(c => receiving.Sum(s => (long)s.Coins.Of(c)) > reward.Coins.Of(c)))
            return new(RewardRefusal.TooManyCoins);

        // The log is read by players, so it names the fight: a hidden encounter's fight does not bear its name.
        var (encounter, fought) = await OfferedAsync(db, campaignId, encounterId, ct) ?? (FightNames.Default, []);
        var offered = fought.ToDictionary(h => h.HeroId, h => h.Name);
        foreach (var share in receiving)
        {
            if (!offered.TryGetValue(share.HeroId, out var name))
            {
                return new(RewardRefusal.HeroNotOffered, await db.Heroes.AsNoTracking()
                    .Where(h => h.Id == share.HeroId).Select(h => h.Name).FirstOrDefaultAsync(ct));
            }

            if (share.Items.Any(i => !reward.Items[i].Known)) return new(RewardRefusal.UnknownItem, name);
        }

        var heroes = new List<(HeroShare Share, HeroInfo Hero, HeroState Row)>();
        foreach (var share in receiving)
        {
            var name = offered[share.HeroId];
            var row = await HeroStateAccess.LockAsync(db, share.HeroId, ct);
            var hero = await HeroStateAccess.HeroAsync(db, share.HeroId, ct);
            if (row is null || hero is null) return new(RewardRefusal.NotAllowed, name);
            // Neither the lock nor the coin rule asks it.
            if (await HeroStateAccess.InFightAsync(db, share.HeroId, ct)) return new(RewardRefusal.HeroInFight, name);
            if (hero.Sheet.Unreadable) return new(RewardRefusal.SheetUnreadable, name);
            heroes.Add((share, hero, row));
        }

        foreach (var (share, hero, row) in heroes)
        {
            // Adding coins asks the books for nothing.
            var books = new HeroBooks(new Dictionary<string, int?>(), [], hero.Edition);
            var next = row;
            foreach (var coin in Enum.GetValues<Coin>().Where(c => share.Coins.Of(c) > 0))
            {
                var (changed, refusal) = HeroStateRules.Apply(
                    hero.Sheet, next, new HeroStep.AddCoins(coin, share.Coins.Of(coin)), books);
                if (refusal != StepRefusal.None) return new(RewardRefusal.PurseFull, hero.Name);
                next = changed;
            }

            await HeroStateAccess.SaveAsync(db, row, next, clock, ct);
        }

        foreach (var (share, hero, _) in heroes)
        {
            foreach (var index in share.Items.Order())
            {
                var gift = new GiftLogPayload(hero.Id, hero.Name, reward.Items[index].Name, encounter);
                var secret = share.SecretItems?.Contains(index) == true;
                var answer = await HeroGiftRepository.AddAsync(db, campaignId, gift, secret, clock, ct);
                if (answer != GiftResult.Given)
                {
                    return new(RewardRefusalText.Of(answer), hero.Name);
                }
            }
        }

        var payload = new RewardLogPayload(
            encounter,
            [.. heroes.Where(h => h.Share.Coins != new Coins()).OrderBy(h => h.Hero.Name, StringComparer.Ordinal)
                .Select(h => new RewardLogHero(h.Hero.Id, h.Hero.Name, h.Share.Coins))],
            reward.Valuables,
            [.. reward.Items.Where((_, i) => !items.Contains(i)).Select(i => i.Name)]);
        // When the give was secret items and nothing else, an entry without content would hint at them.
        var onlySecrets = items.Count > 0 && receiving.Sum(s => s.SecretItems?.Count ?? 0) == items.Count
            && payload is { Heroes.Count: 0, Valuables.Count: 0, NotGiven.Count: 0 };
        if (onlySecrets) return new(RewardRefusal.None);

        db.CampaignLogEntries.Add(new CampaignLogEntry
        {
            CampaignId = campaignId,
            UserId = await db.Database.SqlQuery<long>($"""SELECT app_user_id() AS "Value" """).SingleAsync(ct),
            Kind = CampaignLogKind.Reward,
            CreatedAt = clock.GetUtcNow().UtcDateTime,
            PayloadJson = JsonSerializer.Serialize(payload),
        });
        await db.SaveChangesAsync(ct);
        return new(RewardRefusal.None);
    }

    /// <summary>An encounter the caller can see, with its campaign's edition.</summary>
    private sealed record Found(CampaignEncounter Row, DndVersion Edition, DateTime? ArchivedAt);

    private static async Task<Found?> FindAsync(AppDbContext db, long campaignEncounterId, CancellationToken ct) =>
        await (from e in db.CampaignEncounters.AsNoTracking()
               join c in db.Campaigns.AsNoTracking() on e.CampaignId equals c.Id
               where e.Id == campaignEncounterId && c.Edition != null
               select new Found(e, c.Edition!.Value, c.ArchivedAt)).FirstOrDefaultAsync(ct);

    /// <summary>The newest ended fight of the encounter: its name and the heroes offered. Null when there is none.</summary>
    private static async Task<(string Fight, IReadOnlyList<RewardHero> Heroes)?> OfferedAsync(
        AppDbContext db, long campaignId, long encounterId, CancellationToken ct)
    {
        var fight = await db.Combats.AsNoTracking()
            .Where(c => c.CampaignId == campaignId && c.CampaignEncounterId == encounterId && c.Status == CombatStatus.Ended)
            .OrderByDescending(c => c.EndedAt).ThenByDescending(c => c.Id)
            .Select(c => new { c.Id, c.Name }).FirstOrDefaultAsync(ct);
        if (fight is null) return null;

        var heroes = await db.Heroes.AsNoTracking()
            .Where(h => h.CampaignId == campaignId && h.Standing == HeroStanding.Active
                        && db.Combatants.Any(x => x.CombatId == fight.Id && x.HeroId == h.Id))
            .OrderBy(h => h.Name).ThenBy(h => h.Id)
            .Select(h => new { h.Id, h.Name }).ToListAsync(ct);
        return (fight.Name, [.. heroes.Select(h => new RewardHero(h.Id, h.Name))]);
    }

    private async Task<ItemNames> NamesAsync(DndVersion edition, CancellationToken ct) =>
        ItemNames.Of(await catalog.GetAsync(edition, ct), await treasure.GetAsync(ct), edition);

    private static EncounterReward Marked(EncounterReward reward, ItemNames names) =>
        reward with { Items = [.. reward.Items.Select(i => TreasureRules.Item(i.Name, names))] };
}