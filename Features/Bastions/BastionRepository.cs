using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Bastions;

/// <summary>The Stores after one unit was taken (or an error: not found, stale, or the item is gone) and the row's new version.</summary>
public sealed record StoreTake(List<StoreItem>? Stores, uint Version, string? Error);

/// <summary>The Stores' gold, the History and the version after a spend, or an error.</summary>
public sealed record GoldSpend(string? Error, int StoreGold, List<BastionChange> History, uint Version);

/// <summary>The turn length, the History and the version after a DM set it, or an error.</summary>
public sealed record TurnDaysSet(string? Error, int TurnDays, List<BastionChange> History, uint Version);

/// <summary>Persists Bastions, their hero links and turn log behind the campaign access gate. A Bastion's plan, links,
/// Stores and campaign change only by its owner; turns by the owner or the campaign's Owner and Co-DM (R5). Campaign members
/// read each other's Bastions; anything else behaves as not found.</summary>
public sealed class BastionRepository(
    IDbContextFactory<AppDbContext> dbf, TimeProvider time, CampaignAccess access, ILiveAnnouncer? live = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    /// <summary>Tells the campaign's open pages that a Bastion changed. A Bastion in no campaign is nobody else's business.
    /// Called after the write has committed and changed a row.</summary>
    private void Announce(long? campaignId, long bastionId)
    {
        if (live is null) return;
        foreach (var signal in Signals(campaignId, bastionId)) signal.Send(live);
    }

    private static IReadOnlyList<LiveSignal> Signals(long? campaignId, long bastionId) =>
        campaignId is { } id
            ? [LiveSignal.Campaign(id, CampaignPart.Bastions, bastionId)]
            : LiveSignal.None("a Bastion in no campaign is nobody else's business");

    public async Task<Bastion> CreateAsync(long userId, string name, int funLevel = 0)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var bastion = new Bastion { UserId = userId, Name = name, FunLevel = funLevel, CreatedAt = time.GetUtcNow().UtcDateTime };
        db.Bastions.Add(bastion);
        await db.SaveChangesAsync();
        return bastion;
    }

    public async Task<List<Bastion>> ListAsync(long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var list = await db.Bastions.AsNoTracking()
            .Where(b => b.UserId == userId)
            .OrderBy(b => b.Name).ThenBy(b => b.Id)
            .ToListAsync();
        await DropOrphanPicksAsync(db, list);
        return list;
    }

    public async Task<Bastion?> GetAsync(long id, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var bastion = await db.Bastions.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        if (bastion is null || !await CanReadRowAsync(bastion.UserId, bastion.CampaignId, userId)) return null;
        await DropOrphanPicksAsync(db, [bastion]);
        return bastion;
    }

    /// <summary>A user reads their own Bastions and, for one in a campaign, those of every member (any role, a public watcher
    /// included); row-level security already hides the rest.</summary>
    private async Task<bool> CanReadRowAsync(long ownerId, long? campaignId, long userId) =>
        ownerId == userId
        || (campaignId is { } c && await access.ForAsync(c, userId) is { CanSee: true });

    /// <summary>The Bastion's owner, or the Owner/Co-DM of its live campaign, may take and save turns (R5).</summary>
    private async Task<bool> CanTurnAsync(long ownerId, long? campaignId, long userId)
    {
        if (campaignId is not { } c) return ownerId == userId;
        if (await access.ForAsync(c, userId) is not { } info) return false;
        var row = ownerId == userId ? RowOwner.Self
            : ownerId == info.OwnerUserId ? RowOwner.CampaignOwner
            : RowOwner.OtherMember;
        return info.CanEdit(CampaignTable.BastionTurns, row);
    }

    private async Task<bool> CanReadAsync(AppDbContext db, long id, long userId)
    {
        var row = await db.Bastions.AsNoTracking().Where(b => b.Id == id)
            .Select(b => new { b.UserId, b.CampaignId }).FirstOrDefaultAsync();
        return row is not null && await CanReadRowAsync(row.UserId, row.CampaignId, userId);
    }

    /// <summary>The heroes linked to a Bastion (ids), empty when the caller cannot see the Bastion.</summary>
    public async Task<List<long>> ListHeroIdsAsync(long id, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        if (!await CanReadAsync(db, id, userId)) return [];
        return await db.BastionHeroes.AsNoTracking()
            .Where(l => l.BastionId == id)
            .Select(l => l.HeroId).OrderBy(h => h).ToListAsync();
    }

    /// <summary>The linked hero ids of the user's own Bastions among <paramref name="ids"/>, in one query.</summary>
    public async Task<ILookup<long, long>> ListOwnHeroIdsAsync(IReadOnlyCollection<long> ids, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var links = await db.BastionHeroes.AsNoTracking()
            .Where(l => ids.Contains(l.BastionId) && db.Bastions.Any(b => b.Id == l.BastionId && b.UserId == userId))
            .OrderBy(l => l.HeroId).ToListAsync();
        return links.ToLookup(l => l.BastionId, l => l.HeroId);
    }

    /// <summary>Saves the planner's fields (name, fun level/ticks, turn length, special and basic picks, history); play
    /// state is never written here. The campaign changes only through <see cref="SetCampaignAsync"/>. Returns an error
    /// string (not found, or <see cref="StaleMessage"/> when the row's version is not the bastion's) or null, and then
    /// <c>bastion.Version</c> is the new version.</summary>
    public async Task<string?> SaveAsync(Bastion bastion, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync<string?>(async () =>
        {
            db.ChangeTracker.Clear();
            await using var tx = await db.Database.BeginTransactionAsync();
            var row = await LockAsync(db, bastion.Id, userId);
            if (row is null) return NotFoundMessage;
            if (row.Version != bastion.Version) return StaleMessage;
            if (row.CampaignId is not null && row.TurnDays != bastion.TurnDays) return TurnDaysByDmMessage;
            // Only the planner's fields are written; the play state (day, pending work, busy days, stores, gold) stays as
            // the row has it.
            row.Name = bastion.Name;
            row.FunLevel = bastion.FunLevel;
            row.FunTicks = bastion.FunTicks;
            row.TurnDays = bastion.TurnDays;
            var current = row.Layout.Special;
            row.Layout = new BastionLayout
            {
                Special = bastion.Layout.Special
                    .Select(p => p with
                    {
                        BusyUntilDay = current.FirstOrDefault(q =>
                            q.HeroId == p.HeroId && q.Facility.Equals(p.Facility, StringComparison.OrdinalIgnoreCase))?.BusyUntilDay,
                    }).ToList(),
                Basic = bastion.Layout.Basic,
                Pending = row.Layout.Pending,
            };
            row.History = bastion.History;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            bastion.Version = row.Version;
            Announce(row.CampaignId, row.Id);
            return null;
        });
    }

    public const string NotFoundMessage = "Bastion not found.";
    public const string TurnDaysByDmMessage = "In a campaign only its Owner and Co-DMs change the turn length.";

    /// <summary>Sets the turn length of a Bastion in a campaign, for the campaign's Owner and Co-DMs only: the length decides
    /// which turns are due for the Bastion's owner. Outside a campaign it is part of the plan (<see cref="SaveAsync"/>).</summary>
    public async Task<TurnDaysSet> SetTurnDaysAsync(long id, int days, long userId, uint expectedVersion)
    {
        // Why nothing was written; every try that writes nothing sets it.
        var stopped = NotFoundMessage;
        Change<(long? CampaignId, TurnDaysSet Set)> Stop(string why)
        {
            stopped = why;
            return Change.Nothing<(long? CampaignId, TurnDaysSet Set)>();
        }

        var result = await _write.RunInTransactionAsync(
            async db =>
            {
                var row = await LockAnyAsync(db, id);
                if (row?.CampaignId is not { } campaignId || !await CanTurnAsync(row.UserId, campaignId, userId))
                    return Stop(NotFoundMessage);
                if (await access.ForAsync(campaignId, userId) is not { CanRunSessionPrep: true }) return Stop(TurnDaysByDmMessage);
                if (row.Version != expectedVersion) return Stop(StaleMessage);
                if (row.TurnDays != days)
                {
                    row.History = [.. row.History, TurnDaysChange(row.TurnDays, days)];
                    row.TurnDays = days;
                    await db.SaveChangesAsync();
                }
                return Change.Done<(long? CampaignId, TurnDaysSet Set)>((campaignId, new(null, days, row.History, row.Version)));
            },
            saved => Signals(saved.CampaignId, id),
            CancellationToken.None);
        return result is Saved<(long? CampaignId, TurnDaysSet Set)> done
            ? done.Value.Set
            : new(result is NothingToChange ? stopped : NotFoundMessage, 0, [], 0);
    }

    private BastionChange TurnDaysChange(int from, int to) =>
        new(time.GetUtcNow().UtcDateTime, BastionService.TurnDaysText(from, to));

    /// <summary>Deletes the Bastion with its links and turns (FK cascade). Heroes and campaigns stay.</summary>
    public async Task DeleteAsync(long id, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        // The campaign is read in the same context, before the row is gone.
        var campaignId = live is null
            ? null
            : await LiveLookup.BeforeWriteAsync(
                async () => await db.Bastions.AsNoTracking().Where(b => b.Id == id && b.UserId == userId)
                    .Select(b => b.CampaignId).FirstOrDefaultAsync(),
                (long?)null, live, "the campaign of a Bastion");
        var deleted = await db.Bastions.Where(b => b.Id == id && b.UserId == userId).ExecuteDeleteAsync();
        if (deleted > 0) Announce(campaignId, id);
    }

    public async Task<LinkResult> LinkHeroAsync(long id, long heroId, long userId, uint? expectedVersion = null)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var tx = await db.Database.BeginTransactionAsync();
            var bastion = await LockAsync(db, id, userId);
            if (bastion is null) return LinkResult.NotFound;
            if (expectedVersion is { } v && bastion.Version != v) return LinkResult.Stale;
            var row = await (from h in db.Heroes.AsNoTracking()
                             join c in db.Campaigns.AsNoTracking() on h.CampaignId equals c.Id into cs
                             from c in cs.DefaultIfEmpty()
                             where h.Id == heroId && h.UserId == userId
                             select new { h.CampaignId, CampaignEdition = (DndVersion?)c.Edition, h.PracticeEdition })
                .FirstOrDefaultAsync();
            if (row is null) return LinkResult.NotFound;
            if ((row.CampaignEdition ?? row.PracticeEdition) != DndVersion.Edition2024) return LinkResult.WrongEdition;
            if (bastion.CampaignId is not null && row.CampaignId != bastion.CampaignId) return LinkResult.OtherCampaign;
            if (await db.BastionHeroes.AnyAsync(l => l.BastionId == id && l.HeroId == heroId)) return LinkResult.Ok;
            db.BastionHeroes.Add(new BastionHero(id, heroId));
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            Announce(bastion.CampaignId, id);
            return LinkResult.Ok;
        });
    }

    /// <summary>Removes the link and that hero's special facility picks; the turn log is untouched.</summary>
    public async Task<LinkResult> UnlinkHeroAsync(long id, long heroId, long userId, uint? expectedVersion = null)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var tx = await db.Database.BeginTransactionAsync();
            var bastion = await LockAsync(db, id, userId);
            if (bastion is null) return LinkResult.NotFound;
            if (expectedVersion is { } v && bastion.Version != v) return LinkResult.Stale;
            var unlinked = await db.BastionHeroes.Where(l => l.BastionId == id && l.HeroId == heroId).ExecuteDeleteAsync();
            bastion.Layout = new BastionLayout
            {
                Special = bastion.Layout.Special.Where(p => p.HeroId != heroId).ToList(),
                Basic = bastion.Layout.Basic,
                Pending = bastion.Layout.Pending,
            };
            var saved = await db.SaveChangesAsync();
            await tx.CommitAsync();
            if (unlinked + saved > 0) Announce(bastion.CampaignId, id);
            return LinkResult.Ok;
        });
    }

    /// <summary>Sets or clears (null) the Bastion's campaign. The campaign must be the user's 2024 campaign and every
    /// linked hero must belong to it.</summary>
    public async Task<LinkResult> SetCampaignAsync(long id, long? campaignId, long userId, uint? expectedVersion = null)
    {
        // Why nothing was written; set again by every try.
        var stopped = LinkResult.Ok;
        Change<(long? From, long? To)> Stop(LinkResult why)
        {
            stopped = why;
            return Change.Nothing<(long? From, long? To)>();
        }

        var result = await _write.RunInTransactionAsync(
            async db =>
            {
                stopped = LinkResult.Ok;
                var bastion = await LockAsync(db, id, userId);
                if (bastion is null) return Stop(LinkResult.NotFound);
                if (expectedVersion is { } v && bastion.Version != v) return Stop(LinkResult.Stale);
                if (campaignId is { } target)
                {
                    // The Bastion's owner brings it in as Owner, Co-DM or Player of a live 2024 campaign that uses Bastions.
                    var info = await access.ForAsync(target, userId);
                    if (info is not { CanUseInChat: true }) return Stop(LinkResult.NotFound);
                    if (info.IsFrozen) return Stop(LinkResult.Frozen);
                    if (info.Edition != DndVersion.Edition2024) return Stop(LinkResult.WrongEdition);
                    if (!info.UsesBastions) return Stop(LinkResult.NoBastions);
                    var foreign = await (from l in db.BastionHeroes.AsNoTracking()
                                         join h in db.Heroes.AsNoTracking() on l.HeroId equals h.Id
                                         where l.BastionId == id && h.CampaignId != campaignId
                                         select l.HeroId).AnyAsync();
                    if (foreign) return Stop(LinkResult.OtherCampaign);
                }
                var previousCampaignId = bastion.CampaignId;
                // A Bastion that joins starts counting on the campaign's day: nothing is due at once.
                if (campaignId is { } joined && joined != previousCampaignId)
                {
                    bastion.LastTurnDay = await CampaignDayAsync(db, joined);
                    // A length the owner chose outside does not come in with a player: here the DMs set it.
                    if (bastion.TurnDays != Bastion.DefaultTurnDays
                        && await access.ForAsync(joined, userId) is not { CanRunSessionPrep: true })
                    {
                        bastion.History = [.. bastion.History, TurnDaysChange(bastion.TurnDays, Bastion.DefaultTurnDays)];
                        bastion.TurnDays = Bastion.DefaultTurnDays;
                    }
                }
                bastion.CampaignId = campaignId;
                return await db.SaveChangesAsync() > 0
                    ? Change.Done<(long? From, long? To)>((previousCampaignId, campaignId))
                    : Change.Nothing<(long? From, long? To)>();
            },
            // Both the campaign it left and the one it joined show a different Bastion list.
            moved => moved.To == moved.From
                ? Signals(moved.From, id)
                : [.. Signals(moved.From, id), .. Signals(moved.To, id)],
            CancellationToken.None);
        return result switch
        {
            Saved<(long?, long?)> => LinkResult.Ok,
            NothingToChange => stopped,
            Refused { Constraint: null } => LinkResult.NotFound,
            Refused refused => throw WriteRejected.By(refused.Constraint),
            Conflict conflict => throw WriteRejected.By(conflict.Constraint),
        };
    }

    /// <summary>Appends a turn to the Bastion's log; null when the Bastion is not the user's.</summary>
    public async Task<BastionTurn?> AddTurnAsync(long id, BastionTurn turn, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var owner = await db.Bastions.AsNoTracking().Where(b => b.Id == id)
            .Select(b => new { b.UserId, b.CampaignId }).FirstOrDefaultAsync();
        if (owner is null || !await CanTurnAsync(owner.UserId, owner.CampaignId, userId)) return null;
        turn.Id = 0;
        turn.BastionId = id;
        turn.CreatedAt = time.GetUtcNow().UtcDateTime;
        var result = await _write.RunAsync(
            async write =>
            {
                write.BastionTurns.Add(turn);
                await write.SaveChangesAsync();
                return Change.Done(turn);
            },
            _ => Signals(owner.CampaignId, id),
            CancellationToken.None);
        return result switch
        {
            Saved<BastionTurn> saved => saved.Value,
            Refused { Constraint: null } => null,
            Refused refused => throw WriteRejected.By(refused.Constraint),
            Conflict conflict => throw WriteRejected.By(conflict.Constraint),
            NothingToChange => throw WriteRejected.By(null),
        };
    }

    /// <summary>Saves a finished turn and the Bastion's new state (day, layout, stores, gold, history) in one
    /// transaction. In a campaign the Bastion's owner takes only turns that are due (<see cref="BastionDue"/>), the Owner and
    /// Co-DMs any time. A due turn moves <see cref="Bastion.LastTurnDay"/> by the turn length, an early one sets it to the
    /// campaign's day. Returns an error string (null on success); a turn number that is already taken, because another
    /// turn was saved meanwhile, comes back as an error and nothing is changed. The <paramref name="gifts"/> are written
    /// on their heroes in the same transaction, all or nothing, and their lines join the turn's.</summary>
    /// <param name="historyText">The History entry of the turn, made once its lines are all there; null keeps
    /// <paramref name="bastion"/>'s History as it is.</param>
    public async Task<string?> SaveTurnAsync(
        Bastion bastion, BastionTurn turn, long userId, int expectedDay, IReadOnlyList<BoonGift>? gifts = null,
        Func<BastionTurnRecord, string>? historyText = null)
    {
        // Why nothing was written; every try that writes nothing sets it.
        var stopped = NotFoundMessage;
        List<string> lines = [.. turn.Record.Lines];
        List<long> heroIds = [.. (gifts ?? []).Select(g => g.HeroId).Distinct().Order()];
        var result = await _write.RunInTransactionAsync(
            async db =>
            {
                var row = await LockAnyAsync(db, bastion.Id);
                if (row is null || !await CanTurnAsync(row.UserId, row.CampaignId, userId))
                {
                    stopped = NotFoundMessage;
                    return Change.Nothing<(long Id, long? CampaignId, uint Version, int LastTurnDay)>();
                }
                if (row.Version != bastion.Version || row.Day != expectedDay)
                {
                    stopped = StaleMessage;
                    return Change.Nothing<(long Id, long? CampaignId, uint Version, int LastTurnDay)>();
                }
                if (row.CampaignId is { } campaignId)
                {
                    var today = await CampaignDayAsync(db, campaignId);
                    var due = BastionDue.Of(today, row.LastTurnDay, row.TurnDays);
                    if (due.Count > 0)
                    {
                        row.LastTurnDay += row.TurnDays;
                    }
                    else if (await access.ForAsync(campaignId, userId) is { CanRunSessionPrep: true })
                    {
                        row.LastTurnDay = today;
                    }
                    else
                    {
                        stopped = due.NotYetText;
                        return Change.Nothing<(long Id, long? CampaignId, uint Version, int LastTurnDay)>();
                    }
                }
                row.Day = bastion.Day;
                row.Layout = bastion.Layout;
                row.Stores = bastion.Stores;
                row.StoreGold = bastion.StoreGold;
                turn.Record.Lines = [.. lines];
                if (gifts is { Count: > 0 })
                {
                    // Only a Bastion in a campaign has a day to count a bonus from.
                    if (row.CampaignId is not { } campaign)
                    {
                        stopped = NotFoundMessage;
                        return Change.Nothing<(long Id, long? CampaignId, uint Version, int LastTurnDay)>();
                    }
                    var (given, refusal) = await GiveAsync(db, row.Id, campaign, userId, gifts);
                    if (refusal is not null)
                    {
                        stopped = refusal;
                        return Change.Nothing<(long Id, long? CampaignId, uint Version, int LastTurnDay)>();
                    }
                    turn.Record.Lines.AddRange(given);
                }
                row.History = historyText is null
                    ? bastion.History
                    : [.. bastion.History, new BastionChange(time.GetUtcNow().UtcDateTime, historyText(turn.Record))];
                turn.Id = 0;
                turn.BastionId = bastion.Id;
                turn.CreatedAt = time.GetUtcNow().UtcDateTime;
                db.BastionTurns.Add(turn);
                await db.SaveChangesAsync();
                return Change.Done<(long Id, long? CampaignId, uint Version, int LastTurnDay)>(
                    (row.Id, row.CampaignId, row.Version, row.LastTurnDay));
            },
            saved => saved.CampaignId is { } campaign
                ? [.. Signals(campaign, saved.Id), .. heroIds.Select(h => LiveSignal.Campaign(campaign, CampaignPart.Party, h))]
                : Signals(saved.CampaignId, saved.Id),
            CancellationToken.None);
        switch (result)
        {
            case Saved<(long Id, long? CampaignId, uint Version, int LastTurnDay)> saved:
                if (historyText is not null)
                    bastion.History = [.. bastion.History, new BastionChange(turn.CreatedAt, historyText(turn.Record))];
                bastion.Version = saved.Value.Version;
                bastion.LastTurnDay = saved.Value.LastTurnDay;
                return null;
            case NothingToChange:
                return stopped;
            case Refused { Constraint: null }:
                return NotFoundMessage;
            case Conflict: // the turn number was taken meanwhile
                return StaleMessage;
            default: // a foreign key
                throw WriteRejected.By(result is Refused refused ? refused.Constraint : null);
        }
    }

    // Writes the bonuses on their heroes, inside the turn's transaction. The Bastion's row is held already; the heroes'
    // rows are taken by id. A hero gets one when the caller may change it (row-level security) and it is linked to the
    // Bastion, or the caller runs the campaign and it is of the party. A hero in a fight gets it too.
    private async Task<(List<string> Lines, string? Refusal)> GiveAsync(
        AppDbContext db, long bastionId, long campaignId, long userId, IReadOnlyList<BoonGift> gifts)
    {
        var runs = await access.ForAsync(campaignId, userId) is { CanRunSessionPrep: true };
        var lines = new string[gifts.Count];
        foreach (var group in gifts.Select((gift, at) => (Gift: gift, At: at)).GroupBy(g => g.Gift.HeroId).OrderBy(g => g.Key))
        {
            var heroId = group.Key;
            var held = await HeroStateAccess.LockAsync(db, heroId, CancellationToken.None);
            // Read after the lock: leaving the campaign waits for this row.
            var hero = await HeroStateAccess.HeroAsync(db, heroId, CancellationToken.None);
            var name = hero?.Name ?? "That hero";
            if (held is null || hero is null || hero.CampaignId != campaignId
                || !(await db.BastionHeroes.AnyAsync(l => l.BastionId == bastionId && l.HeroId == heroId)
                     || (runs && hero.Standing == HeroStanding.Active)))
                return ([], BastionBonusTexts.CantGet(name));

            var next = held;
            foreach (var (gift, at) in group)
            {
                if (next.Boons.Any(b => b.Key == gift.Bonus.Key && !BoonRules.Ended(b, hero.Day)))
                    return ([], BastionBonusTexts.AlreadyHas(name, gift.Bonus));
                (next, var given) = BoonRules.Give(next, gift.Bonus, hero.Day, gift.Level, gift.Picks);
                if (!given) return ([], BastionBonusTexts.Full(name, BoonRules.Max));
                lines[at] = BastionBonusTexts.Given(gift, name, hero.Day + gift.Bonus.Days);
            }

            await HeroStateAccess.SaveAsync(db, held, next, time, CancellationToken.None);
        }

        return ([.. lines], null);
    }

    public const string StaleMessage = "This Bastion changed in another tab. Reload and try again.";

    /// <summary>The highest turn number of the Bastion's log (0 when none or not visible to the caller); reads one number, not the turns.</summary>
    public async Task<int> LastTurnNumberAsync(long id, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        if (!await CanReadAsync(db, id, userId)) return 0;
        return await db.BastionTurns.AsNoTracking()
            .Where(t => t.BastionId == id)
            .MaxAsync(t => (int?)t.Number) ?? 0;
    }

    /// <summary>The turn log, newest turn first; empty when the caller cannot see the Bastion.</summary>
    public async Task<List<BastionTurn>> ListTurnsAsync(long id, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        if (!await CanReadAsync(db, id, userId)) return [];
        return await db.BastionTurns.AsNoTracking()
            .Where(t => t.BastionId == id)
            .OrderByDescending(t => t.Number)
            .ToListAsync();
    }

    /// <summary>Takes one unit of a stored item out of the Bastion's Stores (an item left at 0 is removed). Reads the row's
    /// current Stores, so a stale page can't take what is gone. Returns the Stores afterwards, or null when the Bastion is
    /// not the user's or the item is not there.</summary>
    public async Task<StoreTake> TakeFromStoresAsync(long id, string itemName, long userId, uint? expectedVersion = null)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var tx = await db.Database.BeginTransactionAsync();
            var row = await LockAsync(db, id, userId);
            if (row is null) return new StoreTake(null, 0, NotFoundMessage);
            if (expectedVersion is { } v && row.Version != v) return new StoreTake(null, row.Version, StaleMessage);
            var stores = row.Stores.ToList();
            var i = stores.FindIndex(s => s.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase) && s.Quantity > 0);
            if (i < 0) return new StoreTake(null, row.Version, GoneMessage);
            if (stores[i].Quantity <= 1) stores.RemoveAt(i);
            else stores[i] = stores[i] with { Quantity = stores[i].Quantity - 1 };
            row.Stores = stores;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            Announce(row.CampaignId, id);
            return new StoreTake(stores, row.Version, null);
        });
    }

    public const string GoneMessage = "Not in the Stores any more.";

    /// <summary>Takes <paramref name="amount"/> GP out of the Stores' gold and adds one History entry; refused with an error
    /// string for a stale version, a bad amount or too little gold. Returns the new gold, history and version.</summary>
    public async Task<GoldSpend> SpendGoldAsync(long id, int amount, string note, long userId, uint? expectedVersion = null)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var tx = await db.Database.BeginTransactionAsync();
            var row = await LockAsync(db, id, userId);
            if (row is null) return new GoldSpend(NotFoundMessage, 0, [], 0);
            if (expectedVersion is { } v && row.Version != v) return new GoldSpend(StaleMessage, row.StoreGold, row.History, row.Version);
            if (amount < 1) return new GoldSpend("Enter a number of GP above 0.", row.StoreGold, row.History, row.Version);
            if (amount > row.StoreGold)
                return new GoldSpend($"The Stores only have {row.StoreGold} GP.", row.StoreGold, row.History, row.Version);
            row.StoreGold -= amount;
            row.History = [.. row.History, new BastionChange(time.GetUtcNow().UtcDateTime, note)];
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            Announce(row.CampaignId, id);
            return new GoldSpend(null, row.StoreGold, row.History, row.Version);
        });
    }

    /// <summary>Reads the Bastion row with a row lock (SELECT ... FOR UPDATE) inside the caller's transaction, so turns and
    /// Stores changes of the same Bastion run one after the other.</summary>
    private static async Task<Bastion?> LockAsync(AppDbContext db, long id, long userId) =>
        (await db.Bastions
            .FromSql($"SELECT *, xmin FROM \"Bastions\" WHERE \"Id\" = {id} AND \"UserId\" = {userId} FOR UPDATE")
            .ToListAsync()).FirstOrDefault();

    /// <summary>Like <see cref="LockAsync"/> for any Bastion the caller's row-level security lets them update; the caller
    /// checks who may act on it.</summary>
    private static async Task<Bastion?> LockAnyAsync(AppDbContext db, long id) =>
        (await db.Bastions
            .FromSql($"SELECT *, xmin FROM \"Bastions\" WHERE \"Id\" = {id} FOR UPDATE")
            .ToListAsync()).FirstOrDefault();

    /// <summary>Puts one unit back into the Stores (used when a give-away could not be completed).</summary>
    public async Task<uint?> ReturnToStoresAsync(long id, string itemName, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var tx = await db.Database.BeginTransactionAsync();
            var row = await LockAsync(db, id, userId);
            if (row is null) return (uint?)null;
            var stores = row.Stores.ToList();
            var i = stores.FindIndex(s => s.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase));
            if (i < 0) stores.Add(new StoreItem(itemName, 1));
            else stores[i] = stores[i] with { Quantity = stores[i].Quantity + 1 };
            row.Stores = stores;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            Announce(row.CampaignId, id);
            return row.Version;
        });
    }

    public async Task<List<Bastion>> ListForHeroAsync(long heroId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var list = await db.Bastions.AsNoTracking()
            .Where(b => b.UserId == userId && db.BastionHeroes.Any(l => l.BastionId == b.Id && l.HeroId == heroId))
            .OrderBy(b => b.Name).ThenBy(b => b.Id)
            .ToListAsync();
        await DropOrphanPicksAsync(db, list);
        return list;
    }

    /// <summary>Every member's Bastion in the campaign, to any role (read-only for Viewers); empty when the caller has no role in it.</summary>
    public async Task<List<Bastion>> ListForCampaignAsync(long campaignId, long userId)
    {
        if (await access.ForAsync(campaignId, userId) is not { CanSee: true }) return [];
        await using var db = await dbf.CreateDbContextAsync();
        var list = await db.Bastions.AsNoTracking()
            .Where(b => b.CampaignId == campaignId)
            .OrderBy(b => b.Name).ThenBy(b => b.Id)
            .ToListAsync();
        await DropOrphanPicksAsync(db, list);
        return list;
    }

    private static Task<int> CampaignDayAsync(AppDbContext db, long campaignId) =>
        db.Campaigns.AsNoTracking().Where(c => c.Id == campaignId).Select(c => c.Day).SingleAsync();

    /// <summary>The campaign's Bastions with a turn due, for the Game table: all of them for the Owner and Co-DMs, a
    /// Player's own for that Player. A Bastion with no linked hero takes no turns and is left out.</summary>
    public async Task<List<DueBastion>> ListDueAsync(long campaignId, long userId)
    {
        var info = await access.ForAsync(campaignId, userId);
        if (info is not { CanUseInChat: true, UsesBastions: true, IsArchived: false, Edition: DndVersion.Edition2024 }) return [];
        var all = info.CanRunSessionPrep;
        await using var db = await dbf.CreateDbContextAsync();
        var day = await CampaignDayAsync(db, campaignId);
        var rows = await db.Bastions.AsNoTracking()
            .Where(b => b.CampaignId == campaignId && (all || b.UserId == userId)
                && db.BastionHeroes.Any(l => l.BastionId == b.Id))
            .OrderBy(b => b.Name).ThenBy(b => b.Id)
            .Select(b => new { b.Id, b.Name, b.LastTurnDay, b.TurnDays })
            .ToListAsync();
        return rows.Select(b => new DueBastion(b.Id, b.Name, BastionDue.Of(day, b.LastTurnDay, b.TurnDays)))
            .Where(b => b.Due.Count > 0).ToList();
    }

    // A deleted hero's link row goes by FK cascade, but its picks sit inside the layout JSON. Hide them on read
    // (the next save persists the cleaned layout).
    private static async Task DropOrphanPicksAsync(AppDbContext db, List<Bastion> bastions)
    {
        var withHeroPicks = bastions.Where(b => b.Layout.Special.Any(p => p.HeroId is not null)).Select(b => b.Id).ToList();
        if (withHeroPicks.Count == 0) return;
        var links = (await db.BastionHeroes.AsNoTracking()
            .Where(l => withHeroPicks.Contains(l.BastionId)).ToListAsync())
            .Select(l => (l.BastionId, l.HeroId)).ToHashSet();
        foreach (var b in bastions.Where(b => withHeroPicks.Contains(b.Id)))
        {
            b.Layout = new BastionLayout
            {
                Special = b.Layout.Special.Where(p => p.HeroId is null || links.Contains((b.Id, p.HeroId.Value))).ToList(),
                Basic = b.Layout.Basic,
                Pending = b.Layout.Pending,
            };
        }
    }
}