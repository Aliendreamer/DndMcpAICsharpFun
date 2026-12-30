using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Corrections;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>Heroes behind the campaign access gate; a hero the caller may not see or change reads as not found.</summary>
public sealed class HeroRepository(
    IDbContextFactory<AppDbContext> dbf, TimeProvider time, CampaignAccess access, ILiveAnnouncer? live = null,
    IFightLateHeroes? late = null)
{
    private readonly LateHeroes _late = new(dbf, late);
    /// <summary>The label of a copied hero's first version.</summary>
    public const string CopiedLabel = "Copied";

    private readonly CampaignWriter _write = new(dbf, live);

    /// <summary>The campaign's heroes, empty when the caller has no role in it (nor admin).</summary>
    public async Task<List<Hero>> GetByCampaignAsync(long campaignId, long userId)
    {
        if (await access.ForAsync(campaignId, userId) is not { CanSee: true } info) return [];
        await using var db = await dbf.CreateDbContextAsync();
        var heroes = await db.Heroes.AsNoTracking()
            .Where(h => h.CampaignId == campaignId)
            .OrderBy(h => h.CreatedAt)
            .ToListAsync();
        await AttachLatestSnapshotsAsync(db, heroes);
        foreach (var hero in heroes) HideSecrets(hero, info.Viewer, userId);
        return heroes;
    }

    /// <summary>Takes the secret items off a hero read for someone who may not see them (<see cref="SecretItems"/>).</summary>
    private static void HideSecrets(Hero hero, CampaignViewer? viewer, long userId)
    {
        var sees = CampaignPermissions.SeesSecrets(viewer, hero.UserId == userId);
        if (hero.LatestSnapshot is { } latest)
            hero.LatestSnapshot = latest with { Sheet = SecretItems.For(latest.Sheet, sees) };
        // The state was read for this call alone, so it is changed in place.
        if (!sees) hero.State?.ItemCharges.RemoveAll(i => i.Secret);
    }

    /// <summary>The party: the active heroes of <see cref="GetByCampaignAsync"/>.</summary>
    public async Task<List<Hero>> GetPartyAsync(long campaignId, long userId) =>
        (await GetByCampaignAsync(campaignId, userId)).Where(h => h.Standing == HeroStanding.Active).ToList();

    public async Task<List<HeroWithCampaign>> GetAllByUserAsync(long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var rows = await (from h in db.Heroes.AsNoTracking()
                          join c in db.Campaigns.AsNoTracking() on h.CampaignId equals c.Id into cs
                          from c in cs.DefaultIfEmpty()
                          where h.UserId == userId
                          orderby c.Name, h.Name
                          select new { Hero = h, CampaignName = c.Name, CampaignEdition = (DndVersion?)c.Edition }).ToListAsync();
        var heroes = rows.Select(r => r.Hero).ToList();
        await AttachLatestSnapshotsAsync(db, heroes);
        return rows.Select(r => new HeroWithCampaign(r.Hero, r.CampaignName, r.CampaignEdition ?? r.Hero.PracticeEdition)).ToList();
    }

    public async Task<Hero?> GetByIdAsync(long id)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var hero = await db.Heroes.AsNoTracking().FirstOrDefaultAsync(h => h.Id == id);
        if (hero is null) return null;
        await AttachLatestAsync(db, hero);
        return hero;
    }

    /// <summary>True when <paramref name="userId"/> is the user this request or circuit runs as.</summary>
    public bool IsSessionUser(long userId) => access.IsSessionUser(userId);

    /// <summary>The snapshots of a hero owned by <paramref name="userId"/>; empty for another user's hero.</summary>
    public async Task<List<HeroSnapshotMeta>> GetSnapshotsAsync(long userId, long heroId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.HeroSnapshots.AsNoTracking()
            .Where(s => s.HeroId == heroId && db.Heroes.Any(h => h.Id == heroId && h.UserId == userId))
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new HeroSnapshotMeta(s.Id, s.HeroId, s.SessionNumber, s.SessionLabel, s.Level, s.CreatedAt))
            .ToListAsync();
    }

    public async Task<HeroSnapshot?> GetSnapshotAsync(long snapshotId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.HeroSnapshots.AsNoTracking().FirstOrDefaultAsync(s => s.Id == snapshotId);
    }

    /// <summary>Loads a snapshot only if its hero is the caller's own, or the caller is Owner or Co-DM of the hero's
    /// campaign (the access gate); null otherwise (per-user access to character-scoped resolution).</summary>
    public async Task<HeroSnapshot?> GetSnapshotForUserAsync(long snapshotId, long userId)
    {
        if (!await access.CanUseHeroSnapshotAsync(snapshotId, userId)) return null;
        await using var db = await dbf.CreateDbContextAsync();
        return await db.HeroSnapshots.AsNoTracking().FirstOrDefaultAsync(s => s.Id == snapshotId);
    }

    /// <summary>Like <see cref="GetSnapshotForUserAsync"/>, plus the owning campaign's edition.</summary>
    public async Task<(HeroSnapshot Snapshot, DndVersion Edition)?> GetSnapshotWithEditionForUserAsync(long snapshotId, long userId)
    {
        if (!await access.CanUseHeroSnapshotAsync(snapshotId, userId)) return null;
        await using var db = await dbf.CreateDbContextAsync();
        var row = await (
            from s in db.HeroSnapshots.AsNoTracking()
            join h in db.Heroes.AsNoTracking() on s.HeroId equals h.Id
            join c in db.Campaigns.AsNoTracking() on h.CampaignId equals c.Id into cs
            from c in cs.DefaultIfEmpty()
            where s.Id == snapshotId
            select new { Snapshot = s, CampaignEdition = (DndVersion?)c.Edition, h.PracticeEdition }).FirstOrDefaultAsync();
        if (row is null) return null;
        var edition = row.CampaignEdition ?? row.PracticeEdition;
        return edition is null ? null : (row.Snapshot, edition.Value);
    }

    [Obsolete("Test setup only; the UI brings heroes in with MoveToCampaignAsync")]
    public async Task<long> CreateAsync(long campaignId, string name)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var ownerId = await db.Campaigns.AsNoTracking()
            .Where(c => c.Id == campaignId).Select(c => c.UserId).SingleAsync();
        var heroId = await AddHeroWithFirstSnapshotAsync(db,
            () => new Hero(0, campaignId, name, time.GetUtcNow().UtcDateTime) { UserId = ownerId },
            id => new HeroSnapshot(0, id, 0, "Created", 0, time.GetUtcNow().UtcDateTime, new CharacterSheet()));
        live?.CampaignChanged(campaignId, CampaignPart.Party, heroId);
        return heroId;
    }

    /// <summary>Creates a hero with no campaign, owned by <paramref name="userId"/>, plus its first snapshot. An imported
    /// <paramref name="state"/> is stored with them, so no hero exists with half its data.</summary>
    public async Task<long> CreatePracticeAsync(
        long userId, string name, DndVersion edition, CharacterSheet sheet, string snapshotLabel = "Created", int? buildId = null,
        HeroState? state = null)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var now = time.GetUtcNow().UtcDateTime;
        return await AddHeroWithFirstSnapshotAsync(db,
            () => new Hero(0, null, name, now) { UserId = userId, PracticeEdition = edition, BuildId = buildId },
            id => new HeroSnapshot(0, id, 0, snapshotLabel, sheet.Level, now, sheet), state);
    }

    /// <summary>Saves the hero and its first snapshot in one transaction: the snapshot needs the hero's generated id, so
    /// it is two saves, and a failure of the second must not leave a hero without a snapshot.</summary>
    private static async Task<long> AddHeroWithFirstSnapshotAsync(
        AppDbContext db, Func<Hero> newHero, Func<long, HeroSnapshot> newSnapshot, HeroState? state = null)
    {
        // The context retries on failure, which forbids a raw user-initiated transaction outside an execution strategy.
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await db.Database.BeginTransactionAsync();
            db.ChangeTracker.Clear(); // a retry starts from nothing: the rolled-back rows are gone
            var hero = newHero();
            db.Heroes.Add(hero);
            await db.SaveChangesAsync();
            db.HeroSnapshots.Add(newSnapshot(hero.Id));
            await db.SaveChangesAsync();
            if (state is not null)
            {
                // The first version made the row; the given state replaces what it started with.
                var row = await db.HeroStates.AsTracking().SingleAsync(s => s.HeroId == hero.Id);
                row.CurrentHp = state.CurrentHp;
                row.TempHp = state.TempHp;
                row.UsedSlots = state.UsedSlots;
                row.UsedPactSlots = state.UsedPactSlots;
                row.SpentHitDice = state.SpentHitDice;
                row.Exhaustion = state.Exhaustion;
                row.UsedFeatures = state.UsedFeatures;
                row.OwnCounters = state.OwnCounters;
                row.Coins = state.Coins;
                row.ItemCharges = state.ItemCharges;
                await db.SaveChangesAsync();
            }
            await tx.CommitAsync();
            return hero.Id;
        });
    }

    /// <summary>Links (or, with null, unlinks) the hero's followed build; false when the hero is not owned by
    /// <paramref name="userId"/>.</summary>
    public async Task<bool> SetBuildAsync(long heroId, long userId, int? buildId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var campaignId = await CampaignOfHeroAsync(db, heroId);
        var rows = await db.Heroes
            .Where(h => h.Id == heroId && h.UserId == userId)
            .ExecuteUpdateAsync(u => u.SetProperty(h => h.BuildId, buildId));
        if (rows == 1) AnnounceParty(campaignId, heroId);
        return rows == 1;
    }

    /// <summary>Tells the campaign's open pages that a hero changed; a practice hero (no campaign) is nobody else's business.</summary>
    private void AnnounceParty(long? campaignId, long heroId) => Tell(PartySignals(campaignId, heroId));

    private void AnnounceHeroLeft(long? campaignId, long heroId) => Tell(HeroLeftSignals(campaignId, heroId));

    private void Tell(IReadOnlyList<LiveSignal> signals)
    {
        if (live is null) return;
        foreach (var signal in signals) signal.Send(live);
    }

    private static IReadOnlyList<LiveSignal> PartySignals(long? campaignId, long heroId) =>
        campaignId is { } id
            ? [LiveSignal.Campaign(id, CampaignPart.Party, heroId)]
            : LiveSignal.None("a practice hero is nobody else's business");

    /// <summary>A hero left its campaign (moved out or deleted): the party changed, and so did the Bastions, whose links to the
    /// hero went with it.</summary>
    private static IReadOnlyList<LiveSignal> HeroLeftSignals(long? campaignId, long heroId) =>
        campaignId is { } id
            ? [.. PartySignals(id, heroId), LiveSignal.Campaign(id, CampaignPart.Bastions)]
            : LiveSignal.None("a practice hero is nobody else's business");

    /// <summary>The campaign the hero is in, read before the write that may move or delete it; null when it is in none or
    /// the read fails (a lookup never fails the save). Skipped when no announcer is set.</summary>
    private async Task<long?> CampaignOfHeroAsync(AppDbContext db, long heroId)
    {
        if (live is null) return null;
        return await LiveLookup.BeforeWriteAsync(
            async () => await db.Heroes.AsNoTracking().Where(h => h.Id == heroId).Select(h => h.CampaignId).FirstOrDefaultAsync(),
            (long?)null, live, "the campaign of a hero");
    }

    /// <summary>The hero plus its effective edition (campaign's, else the practice edition), only if owned by
    /// <paramref name="userId"/>; null otherwise.</summary>
    public async Task<(Hero Hero, DndVersion Edition)?> GetForUserAsync(long heroId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var row = await (from h in db.Heroes.AsNoTracking()
                         join c in db.Campaigns.AsNoTracking() on h.CampaignId equals c.Id into cs
                         from c in cs.DefaultIfEmpty()
                         where h.Id == heroId && h.UserId == userId
                         select new { Hero = h, CampaignEdition = (DndVersion?)c.Edition }).FirstOrDefaultAsync();
        if (row is null) return null;
        var edition = row.CampaignEdition ?? row.Hero.PracticeEdition;
        if (edition is null) return null;
        await AttachLatestAsync(db, row.Hero);
        return (row.Hero, edition.Value);
    }

    /// <summary>The hero plus its effective edition for any hero the caller may see: their own, or one in a campaign where
    /// they hold a role (public watchers included). Row security hides the rest (a practice hero is its owner's alone), so
    /// the filter has no user; whether the caller may edit is the access gate's decision, not this read's. Null when
    /// the hero is hidden or does not exist.</summary>
    public async Task<(Hero Hero, DndVersion Edition)?> GetVisibleAsync(long heroId, long userId)
    {
        // Row security reads as the session's user; asking on behalf of anyone else reads as not found.
        if (!access.IsSessionUser(userId)) return null;
        await using var db = await dbf.CreateDbContextAsync();
        var row = await (from h in db.Heroes.AsNoTracking()
                         join c in db.Campaigns.AsNoTracking() on h.CampaignId equals c.Id into cs
                         from c in cs.DefaultIfEmpty()
                         where h.Id == heroId
                         select new { Hero = h, CampaignEdition = (DndVersion?)c.Edition }).FirstOrDefaultAsync();
        if (row is null) return null;
        var edition = row.CampaignEdition ?? row.Hero.PracticeEdition;
        if (edition is null) return null;
        await AttachLatestAsync(db, row.Hero);
        var info = row.Hero.CampaignId is { } campaignId ? await access.ForAsync(campaignId, userId) : null;
        HideSecrets(row.Hero, info?.Viewer, userId);
        return (row.Hero, edition.Value);
    }

    /// <summary>The snapshots of a hero the caller may see (<see cref="GetVisibleAsync"/>); empty when it is hidden.</summary>
    public async Task<List<HeroSnapshotMeta>> GetVisibleSnapshotsAsync(long heroId, long userId)
    {
        if (!access.IsSessionUser(userId)) return [];
        await using var db = await dbf.CreateDbContextAsync();
        return await db.HeroSnapshots.AsNoTracking()
            .Where(s => s.HeroId == heroId && db.Heroes.Any(h => h.Id == heroId))
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new HeroSnapshotMeta(s.Id, s.HeroId, s.SessionNumber, s.SessionLabel, s.Level, s.CreatedAt))
            .ToListAsync();
    }

    /// <summary>The user's practice heroes of one edition (in no campaign), oldest first: what the Party tab's
    /// "+ Add hero" offers for a campaign of that edition.</summary>
    public async Task<List<Hero>> GetPracticeHeroesAsync(long userId, DndVersion edition)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var heroes = await db.Heroes.AsNoTracking()
            .Where(h => h.UserId == userId && h.CampaignId == null && h.PracticeEdition == edition)
            .OrderBy(h => h.CreatedAt)
            .ThenBy(h => h.Id)
            .ToListAsync();
        await AttachLatestSnapshotsAsync(db, heroes);
        return heroes;
    }

    /// <summary>Moves the user's own practice hero into a live campaign of the same edition where they are Owner,
    /// Co-DM or Player. A campaign the user cannot see or play in reads as not found; an archived one is frozen.</summary>
    public async Task<MoveResult> MoveToCampaignAsync(long heroId, long campaignId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var hero = await db.Heroes.AsNoTracking().FirstOrDefaultAsync(h => h.Id == heroId && h.UserId == userId);
        if (hero is null) return MoveResult.NotFound;
        if (hero.CampaignId is not null) return MoveResult.AlreadyInCampaign;
        var target = await access.ForAsync(campaignId, userId);
        if (target is not { CanUseInChat: true }) return MoveResult.NotFound;
        if (target.IsFrozen) return MoveResult.Frozen;
        if (target.Edition != hero.PracticeEdition) return MoveResult.EditionMismatch;
        var notMoved = MoveResult.NotFound;
        var result = await _late.TellAsync(campaignId, () => _write.RunInTransactionAsync(
            async write =>
            {
                // The campaign's lock before the hero's row, as the functions that change who plays take them.
                await write.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(7007, {(int)campaignId})");
                var rows = await write.Heroes
                    .Where(h => h.Id == heroId && h.UserId == userId && h.CampaignId == null)
                    .ExecuteUpdateAsync(u => u
                        .SetProperty(h => h.CampaignId, campaignId)
                        .SetProperty(h => h.PracticeEdition, (DndVersion?)null));
                if (rows == 1) return Change.Done(true);
                var stillThere = await write.Heroes.AsNoTracking().AnyAsync(h => h.Id == heroId && h.UserId == userId);
                notMoved = stillThere ? MoveResult.AlreadyInCampaign : MoveResult.NotFound;
                return Change.Nothing<bool>();
            },
            _ => PartySignals(campaignId, heroId),
            CancellationToken.None), CancellationToken.None);
        return Moved(result, notMoved);
    }

    /// <summary>Copies a saved version of the user's own hero into a live campaign of the same edition where they are Owner,
    /// Co-DM or Player: a new hero with that sheet, full hit points and nothing used up. The original is not touched. Only
    /// the hero's owner may, also when its own campaign is archived; any other version reads as not found.</summary>
    public async Task<HeroCopyResult> CopyToCampaignAsync(long snapshotId, long campaignId, string name, long userId)
    {
        var trimmed = name.Trim();
        if (trimmed.Length is 0 or > HeroJson.MaxNameLength) return new(null, HeroCopyRefusal.BadName);
        if (!access.IsSessionUser(userId)) return new(null, HeroCopyRefusal.NotFound);
        await using var db = await dbf.CreateDbContextAsync();
        var source = await (
            from s in db.HeroSnapshots.AsNoTracking()
            join h in db.Heroes.AsNoTracking() on s.HeroId equals h.Id
            join c in db.Campaigns.AsNoTracking() on h.CampaignId equals c.Id into cs
            from c in cs.DefaultIfEmpty()
            where s.Id == snapshotId && h.UserId == userId
            select new { s.HeroId, s.Sheet, h.BuildId, CampaignEdition = (DndVersion?)c.Edition, h.PracticeEdition })
            .FirstOrDefaultAsync();
        if (source is null) return new(null, HeroCopyRefusal.NotFound);
        if (source.Sheet.Unreadable) return new(null, HeroCopyRefusal.Unreadable);
        var target = await access.ForAsync(campaignId, userId);
        if (target is not { CanUseInChat: true }) return new(null, HeroCopyRefusal.NotFound);
        if (target.IsFrozen) return new(null, HeroCopyRefusal.Frozen);
        if (target.Edition != (source.CampaignEdition ?? source.PracticeEdition)) return new(null, HeroCopyRefusal.EditionMismatch);

        // The player's own counters go with the hero, full, and so do the coins of now.
        var stored = await db.HeroStates.AsNoTracking().FirstOrDefaultAsync(s => s.HeroId == source.HeroId);
        var own = stored?.OwnCounters.Select(c => c with { Used = 0 }).ToList() ?? [];
        var coins = stored?.Coins ?? new Coins();

        // The state row is made from the first version, which has to say "full".
        var sheet = source.Sheet;
        sheet.CurrentHitPoints = sheet.MaxHitPoints;
        var result = await _late.TellAsync(campaignId, () => _write.RunInTransactionAsync(
            async write =>
            {
                var now = time.GetUtcNow().UtcDateTime;
                var copy = new Hero(0, campaignId, trimmed, now) { UserId = userId, BuildId = source.BuildId };
                write.Heroes.Add(copy);
                await write.SaveChangesAsync(); // the version needs the hero's id
                write.HeroSnapshots.Add(new HeroSnapshot(0, copy.Id, 0, CopiedLabel, sheet.Level, now, sheet));
                await write.SaveChangesAsync();
                if (own.Count > 0 || coins.Total > 0)
                {
                    var state = await write.HeroStates.AsTracking().SingleAsync(s => s.HeroId == copy.Id);
                    state.OwnCounters = own;
                    state.Coins = coins;
                    await write.SaveChangesAsync();
                }

                return Change.Done(copy.Id);
            },
            heroId => PartySignals(campaignId, heroId),
            CancellationToken.None), CancellationToken.None);
        return result switch
        {
            Saved<long> saved => new(saved.Value, HeroCopyRefusal.None),
            Refused { Constraint: null } or NothingToChange => new(null, HeroCopyRefusal.NotFound),
            Refused refused => throw WriteRejected.By(refused.Constraint),
            Conflict { Constraint: OneActive } => new(null, HeroCopyRefusal.PlaceTaken),
            Conflict conflict => throw WriteRejected.By(conflict.Constraint),
        };
    }

    /// <summary>The database's refusal to delete a dead hero while a fight runs.</summary>
    private const string DeadInFight = "Heroes_dead_in_fight";

    /// <summary>The database's rule of one active hero per person and campaign.</summary>
    internal const string OneActive = "UX_Heroes_OneActive";

    /// <summary>How a move ended: done, left as it was for <paramref name="notMoved"/>, or refused by the database.</summary>
    private static MoveResult Moved(WriteResult<bool> result, MoveResult notMoved) => result switch
    {
        Saved<bool> => MoveResult.Moved,
        NothingToChange => notMoved,
        Refused { Constraint: null } => MoveResult.NotFound,
        Refused refused => throw WriteRejected.By(refused.Constraint),
        Conflict { Constraint: OneActive } => MoveResult.PlaceTaken,
        Conflict conflict => throw WriteRejected.By(conflict.Constraint),
    };

    /// <summary>Takes the user's own hero out of its campaign back to practice, keeping the campaign's edition. Refused
    /// (<see cref="MoveResult.Frozen"/>) when the campaign is archived; not found when the hero is not the caller's, is
    /// in no campaign, or the caller may not change it there (a Viewer). For the heroes of every game.</summary>
    public async Task<MoveResult> MoveOutAsync(long heroId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var hero = await db.HeroesOfAnyGame.AsNoTracking().FirstOrDefaultAsync(h => h.Id == heroId && h.UserId == userId);
        if (hero?.CampaignId is not { } campaignId) return MoveResult.NotFound;
        var source = await access.ForAsync(campaignId, userId);
        if (source is null) return MoveResult.NotFound;
        if (source.IsFrozen) return MoveResult.Frozen;
        if (!source.CanEdit(CampaignTable.Heroes, RowOwner.Self)) return MoveResult.NotFound;
        // One definer function re-checks the caller, leaves the hero's fights and foreign Bastion links, and returns it to practice.
        var result = await _write.RunAsync(
            async write =>
            {
                var moved = await write.Database.SqlQuery<bool>($"SELECT app_return_hero({heroId}) AS \"Value\"").SingleAsync();
                return moved ? Change.Done(true) : Change.Nothing<bool>();
            },
            _ => HeroLeftSignals(campaignId, heroId),
            CancellationToken.None);
        return Moved(result, MoveResult.NotFound);
    }

    /// <summary>Adds a snapshot to a hero the caller may change: their own, or (as Co-DM) the Owner's party hero. Any
    /// other hero id, or a campaign frozen or hidden from the caller, throws <see cref="UnauthorizedAccessException"/>
    /// and saves nothing; so does a hero in a running fight, with <see cref="HeroInFightException"/>.</summary>
    /// <param name="basedOn">The id of the version the sheet was worked out from (0: the hero had none). When another one
    /// was saved since, <see cref="HeroChangedException"/> is thrown and nothing is saved. Null saves over whatever is there,
    /// except a sheet that can't be read (<see cref="UnreadableSheetException"/>).</param>
    /// <param name="editedFrom">The id of the version an editor was opened from (0: the hero had none). It saves over later
    /// versions, except that their equipment is not undone (<see cref="EquipmentEdit"/>,
    /// <see cref="HeroItemsChangedException"/>), and never over a DM's correction
    /// (<see cref="HeroCorrectedException"/>).</param>
    public async Task SaveSnapshotAsync(
        long userId, long heroId, int sessionNumber, string sessionLabel, CharacterSheet sheet, long? basedOn = null,
        long? editedFrom = null)
    {
        // It lacks the secret items, so saving it would lose them.
        if (sheet.Filtered) throw new InvalidOperationException("A sheet read without its secret items is never saved.");
        await using var db = await dbf.CreateDbContextAsync();
        var hero = await db.Heroes.AsNoTracking().Where(h => h.Id == heroId)
            .Select(h => new { h.UserId, h.CampaignId }).FirstOrDefaultAsync();
        if (hero is null || !await CanChangeAsync(hero.UserId, hero.CampaignId, userId))
            throw new UnauthorizedAccessException("Hero not found");
        var result = await _write.RunInTransactionAsync(
            async write =>
            {
                var now = time.GetUtcNow().UtcDateTime;
                var saved = await WithCurrentHpAsync(write, heroId, hero.CampaignId is null, sheet, now);
                // Read after the state row is held, so a save that was running at the same moment is seen here.
                var latest = await LatestSnapshotAsync(write, heroId);
                if (latest?.Sheet.Unreadable == true) throw new UnreadableSheetException();
                if (basedOn is { } read && (latest?.Id ?? 0) != read) throw new HeroChangedException();
                if (editedFrom is { } opened && latest is not null && latest.Id != opened)
                {
                    // Saving over the DM's correction would make the History say what is no longer true.
                    if (await write.Database
                            .SqlQuery<bool>($"""SELECT app_hero_corrected_since({heroId}, {opened}) AS "Value" """)
                            .SingleAsync())
                        throw new HeroCorrectedException();
                    var basis = await write.HeroSnapshots.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.Id == opened && s.HeroId == heroId);
                    saved = EquipmentEdit.Over(basis?.Sheet ?? new CharacterSheet(), saved, latest.Sheet)
                            ?? throw new HeroItemsChangedException();
                }

                write.HeroSnapshots.Add(new HeroSnapshot(0, heroId, sessionNumber, sessionLabel, saved.Level, now, saved));
                await write.SaveChangesAsync();
                return Change.Done(true);
            },
            _ => PartySignals(hero.CampaignId, heroId),
            CancellationToken.None);
        switch (result)
        {
            case Saved<bool>:
                return;
            case Refused { Constraint: null }:
                throw new UnauthorizedAccessException("Hero not found");
            case Refused { Constraint: HeroInFightException.Constraint }:
                throw new HeroInFightException();
            default: // a foreign key or uniqueness rule
                throw WriteRejected.By(result is Refused refused ? refused.Constraint : null);
        }
    }

    /// <summary>Repairs a hero whose newest version can't be read: the newest older version that can be read is saved again
    /// as the newest one, or an empty sheet when there is none. The broken version stays in the history, and what the hero
    /// has used up stays as it is. Null, and nothing saved, when the newest version can be read. Who may save the hero may
    /// repair it; anyone else gets <see cref="UnauthorizedAccessException"/>.</summary>
    /// <summary>
    /// The Owner or a Co-DM corrects the sheet and hit points of a hero that is not theirs: a new version, the hit points
    /// and the History's entry, all or nothing.
    /// </summary>
    /// <param name="seen">The id of the version the DM opened; another newest one refuses.</param>
    /// <param name="day">The DM's own day, the entry's date.</param>
    public async Task<CorrectionResult> CorrectAsync(
        long heroId, long seen, CharacterSheet sheet, HpCorrection hp, string reason, DateOnly day,
        CancellationToken ct = default)
    {
        // It lacks the secret items, so saving it would lose them.
        if (sheet.Filtered) throw new InvalidOperationException("A sheet read without its secret items is never saved.");
        await using var read = await dbf.CreateDbContextAsync(ct);
        var hero = await (from h in read.Heroes.AsNoTracking()
                          join c in read.Campaigns.AsNoTracking() on h.CampaignId equals c.Id
                          where h.Id == heroId && c.Edition != null
                          select new { h.Name, h.Standing, CampaignId = c.Id, Edition = c.Edition!.Value }).FirstOrDefaultAsync(ct);
        if (hero is null) return CorrectionResult.NotAllowed;

        var refused = CorrectionResult.NotAllowed;
        var result = await _write.RunOnceInTransactionAsync(
            async db =>
            {
                refused = await CorrectInAsync(db);
                return refused == CorrectionResult.Changed ? Change.Done(true) : Change.Nothing<bool>();
            },
            _ =>
            [
                LiveSignal.Campaign(hero.CampaignId, CampaignPart.Party, heroId),
                LiveSignal.Campaign(hero.CampaignId, CampaignPart.History),
            ],
            ct);
        return result switch
        {
            Saved<bool> => CorrectionResult.Changed,
            NothingToChange => refused,
            _ => CorrectionResult.NotAllowed,
        };

        async Task<CorrectionResult> CorrectInAsync(AppDbContext db)
        {
            // The function's own locks, taken before the state row as it takes them.
            await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(7007, {(int)hero.CampaignId})", ct);
            await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(7005, {(int)hero.CampaignId})", ct);
            // Only who may change the hero's state gets the row. A dead hero's is nobody's to change: it is read as
            // it is and stays so, and the function locks it.
            var dead = hero.Standing == HeroStanding.Dead;
            var state = dead
                ? await db.HeroStates.AsNoTracking().FirstOrDefaultAsync(s => s.HeroId == heroId, ct)
                : (await db.HeroStates
                    .FromSql($"""SELECT * FROM "HeroStates" WHERE "HeroId" = {heroId} FOR UPDATE""")
                    .AsNoTracking().ToListAsync(ct)).SingleOrDefault();
            var latest = await LatestSnapshotAsync(db, heroId);
            if (state is null || latest is null) return CorrectionResult.NotAllowed;
            if (latest.Sheet.Unreadable) return CorrectionResult.Unreadable;
            if (latest.Id != seen) return CorrectionResult.Stale;

            var hpTyped = hp.Hp != hp.SeenHp;
            var tempTyped = hp.TempHp != hp.SeenTempHp;
            var (newHp, newTemp) = (state.CurrentHp, state.TempHp);
            // As the pages show it: exhaustion halves the maximum and leaves the stored number above it.
            int Shown(int stored, CharacterSheet of) =>
                Math.Clamp(stored, 0, ExhaustionRules.MaxHp(hero.Edition, state.Exhaustion, of.MaxHitPoints));
            var shownHp = Shown(state.CurrentHp, latest.Sheet);
            if (dead)
            {
                if (hpTyped || tempTyped) return CorrectionResult.Dead;
            }
            else
            {
                // What the DM typed is over what they saw, not over damage taken since.
                if (hpTyped && shownHp != hp.SeenHp || tempTyped && state.TempHp != hp.SeenTempHp)
                    return CorrectionResult.Stale;
                var maximum = ExhaustionRules.MaxHp(hero.Edition, state.Exhaustion, sheet.MaxHitPoints);
                if (hpTyped && (hp.Hp < 0 || hp.Hp > maximum)
                    || tempTyped && (hp.TempHp < 0 || hp.TempHp > HeroStateRules.MaxAmount))
                    return CorrectionResult.BadHp;
                newHp = hpTyped
                    ? hp.Hp
                    : HeroStateRules.HpAfterNewMaximum(
                        state.CurrentHp, latest.Sheet.MaxHitPoints, sheet.MaxHitPoints, practice: false);
                if (tempTyped) newTemp = hp.TempHp;
            }

            var saved = JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(sheet))!;
            saved.CurrentHitPoints = newHp;
            var text = CorrectionTexts.Of(
                latest.Sheet, saved,
                new HpChange(shownHp, Shown(newHp, saved), state.TempHp, newTemp, hpTyped, tempTyped), reason);
            if (text is { Open: null, Secret: null }) return CorrectionResult.NothingChanged;

            var title = $"Correction: {hero.Name}";
            if (title.Length > HistoryRepository.TitleMax) title = title[..HistoryRepository.TitleMax];
            return Enum.Parse<CorrectionResult>(await db.Database
                .SqlQuery<string>($"""
                    SELECT app_correct_hero({heroId}, {seen}, {JsonSerializer.Serialize(saved)}, {saved.Level},
                        {(dead ? (int?)null : newHp)}::integer, {(dead ? (int?)null : newTemp)}::integer, {day}, {title},
                        {text.Open}::text, {text.Secret}::text) AS "Value"
                    """)
                .SingleAsync(ct));
        }
    }

    public async Task<SheetRepair?> RepairSheetAsync(long userId, long heroId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var hero = await db.Heroes.AsNoTracking().Where(h => h.Id == heroId)
            .Select(h => new { h.UserId, h.CampaignId }).FirstOrDefaultAsync();
        if (hero is null || !await CanChangeAsync(hero.UserId, hero.CampaignId, userId))
            throw new UnauthorizedAccessException("Hero not found");
        // Saved versions never change, so the one to go back to is looked up before the state row is held.
        var good = await NewestReadableAsync(db, heroId);
        var sheet = good?.Sheet ?? new CharacterSheet();
        var label = good is null ? "Repaired: empty sheet" : $"Repaired from {good.CreatedAt:yyyy-MM-dd}";
        var result = await _write.RunInTransactionAsync(
            async write =>
            {
                var now = time.GetUtcNow().UtcDateTime;
                // The broken version's maximum is unknown: only what is above the repaired sheet's own maximum is cut.
                var saved = await WithCurrentHpAsync(
                    write, heroId, hero.CampaignId is null, sheet, now, oldMaximum: sheet.MaxHitPoints);
                if ((await LatestSnapshotAsync(write, heroId))?.Sheet.Unreadable != true) return Change.Nothing<SheetRepair>();
                write.HeroSnapshots.Add(new HeroSnapshot(0, heroId, 0, label, saved.Level, now, saved));
                await write.SaveChangesAsync();
                return Change.Done(new SheetRepair(good?.CreatedAt, saved.Level));
            },
            _ => PartySignals(hero.CampaignId, heroId),
            CancellationToken.None);
        return result switch
        {
            Saved<SheetRepair> done => done.Value,
            NothingToChange => null,
            Refused { Constraint: null } => throw new UnauthorizedAccessException("Hero not found"),
            Refused { Constraint: HeroInFightException.Constraint } => throw new HeroInFightException(),
            _ => throw WriteRejected.By(result is Refused refused ? refused.Constraint : null),
        };
    }

    // One version at a time: a sheet is large, and nearly always the first older one can be read.
    private static async Task<HeroSnapshot?> NewestReadableAsync(AppDbContext db, long heroId)
    {
        var ids = await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == heroId)
            .OrderByDescending(s => s.CreatedAt).Select(s => s.Id).ToListAsync();
        foreach (var id in ids)
        {
            var version = await db.HeroSnapshots.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
            if (version is { Sheet.Unreadable: false }) return version;
        }
        return null;
    }

    /// <summary>The sheet to store: the hero's state says what the current hit points are (moved to the new maximum), and
    /// the version gets a copy of them; the caller's sheet is left alone. The state row is held until the save is stored,
    /// so a step pressed at the same moment waits and is not lost. Someone who may not change the hero gets no row, and
    /// the insert that follows is refused.</summary>
    /// <param name="oldMaximum">The maximum the current hit points belong to; null: the newest version's.</param>
    private static async Task<CharacterSheet> WithCurrentHpAsync(
        AppDbContext db, long heroId, bool practice, CharacterSheet sheet, DateTime now, int? oldMaximum = null)
    {
        var rows = await db.HeroStates
            .FromSql($"""SELECT * FROM "HeroStates" WHERE "HeroId" = {heroId} FOR UPDATE""")
            .AsTracking().ToListAsync();
        if (rows.SingleOrDefault() is not { } state) return sheet;

        var latest = oldMaximum is null ? (await LatestSnapshotAsync(db, heroId))?.Sheet : null;
        var oldMax = oldMaximum ?? latest?.MaxHitPoints ?? 0;
        var hp = HeroStateRules.HpAfterNewMaximum(
            state.CurrentHp, oldMax, sheet.MaxHitPoints, practice, levelUp: latest is not null && sheet.Level > latest.Level);
        // A practice hero that has all the hit points its exhaustion leaves keeps all of them, and no more than those: what
        // it lost before stays lost. A campaign hero's hit points rise only with a level.
        if (practice)
        {
            var edition = await db.Heroes.Where(h => h.Id == heroId).Select(h => h.PracticeEdition).SingleAsync()
                          ?? DndVersion.Edition2014;
            if (state.CurrentHp >= ExhaustionRules.MaxHp(edition, state.Exhaustion, oldMax))
                hp = Math.Max(hp, ExhaustionRules.MaxHp(edition, state.Exhaustion, sheet.MaxHitPoints));
        }

        state.CurrentHp = hp;
        // Every new version counts as a change of the hero, also with the same hit points: a long rest previewed from
        // the older sheet must not go through.
        state.UpdatedAt = now;

        var copy = JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(sheet))!;
        copy.CurrentHitPoints = hp;
        return copy;
    }

    /// <summary>Writes the HP the DM approved at the end of an active fight onto the combatant's hero, whoever plays it.
    /// The database checks the caller (Owner or Co-DM) and changes only the hero's current and temporary hit points and
    /// <paramref name="conditions"/> (null: left as they are); false when it refused. At 0 hit points a hero that is not
    /// stable is marked dead and has no conditions.</summary>
    public async Task<bool> SaveFightHpAsync(
        long combatantId, int hp, int tempHp, IReadOnlyList<Condition>? conditions = null)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var target = await FightHeroAsync(db, combatantId);
        // Without a list the database leaves the hero's conditions as they are.
        var json = conditions is null ? null : JsonSerializer.Serialize(conditions.Select(c => c.ToString()));
        var saved = await db.Database
            .SqlQuery<bool>($"SELECT app_save_fight_hp({combatantId}, {hp}, {tempHp}, {json}::jsonb) AS \"Value\"")
            .SingleAsync();
        if (saved && target is { } t) live?.CampaignChanged(t.CampaignId, CampaignPart.Party, t.HeroId);
        return saved;
    }

    /// <summary>The campaign and hero of a combatant, read in the save's own context before the write; null when it has no
    /// hero, cannot be read or no announcer is set.</summary>
    private async Task<(long CampaignId, long HeroId)?> FightHeroAsync(AppDbContext db, long combatantId)
    {
        if (live is null) return null;
        return await LiveLookup.BeforeWriteAsync<(long CampaignId, long HeroId)?>(async () =>
        {
            var row = await (from x in db.Combatants.AsNoTracking()
                             join c in db.Combats.AsNoTracking() on x.CombatId equals c.Id
                             where x.Id == combatantId && x.HeroId != null
                             select new { c.CampaignId, HeroId = x.HeroId!.Value }).FirstOrDefaultAsync();
            return row is null ? null : (row.CampaignId, row.HeroId);
        }, null, live, "the campaign and hero of a combatant");
    }

    private async Task<bool> CanChangeAsync(long heroOwnerId, long? campaignId, long userId)
    {
        if (campaignId is not { } id) return heroOwnerId == userId;
        var info = await access.ForAsync(id, userId);
        if (info is null) return false;
        var row = heroOwnerId == userId ? RowOwner.Self
            : heroOwnerId == info.OwnerUserId ? RowOwner.CampaignOwner
            : RowOwner.OtherMember;
        return info.CanEdit(CampaignTable.Heroes, row);
    }

    /// <summary>Deletes a hero (and its snapshots) only if it is owned by
    /// <paramref name="userId"/> — mirrors <see cref="CampaignRepository.DeleteAsync"/>'s ownership
    /// scoping so this method is safe to wire up to a future "delete hero" endpoint (audit P3: this
    /// used to take a bare hero id with no ownership check).</summary>
    public async Task<HeroDeleteResult> DeleteAsync(long id, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var owned = await db.Heroes.AnyAsync(h => h.Id == id && h.UserId == userId);
        if (!owned) return HeroDeleteResult.Done;
        var campaignId = await CampaignOfHeroAsync(db, id);
        // Campaigns where this hero is asked for: the request goes with the hero, and their DMs are told.
        var asked = await db.HeroRequests.Where(r => r.HeroId == id && r.UserId == userId)
            .Select(r => r.CampaignId).ToListAsync();
        // Wrap the multi-statement delete in the retrying execution strategy: the context is configured
        // with EnableRetryOnFailure, which forbids a raw user-initiated BeginTransactionAsync.
        var strategy = db.Database.CreateExecutionStrategy();
        var deleted = 0;
        try
        {
            await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await db.Database.BeginTransactionAsync();
                await db.HeroSnapshots.Where(s => s.HeroId == id).ExecuteDeleteAsync();
                deleted = await db.Heroes.Where(h => h.Id == id).ExecuteDeleteAsync();
                await tx.CommitAsync();
            });
        }
        catch (PostgresException e) when (e.ConstraintName == DeadInFight)
        {
            return HeroDeleteResult.DeadInFight;
        }
        catch (PostgresException e) when (e.ConstraintName == HeroInFightException.Constraint)
        {
            return HeroDeleteResult.InFight;
        }

        if (deleted > 0)
        {
            AnnounceHeroLeft(campaignId, id);
            foreach (var other in asked.Where(c => c != campaignId)) Tell(PartySignals(other, id));
        }

        return HeroDeleteResult.Done;
    }

    private static Task<HeroSnapshot?> LatestSnapshotAsync(AppDbContext db, long heroId) =>
        db.HeroSnapshots.AsNoTracking()
            .Where(s => s.HeroId == heroId)
            .OrderByDescending(s => s.CreatedAt)
            .FirstOrDefaultAsync();

    private static async Task AttachLatestAsync(AppDbContext db, Hero hero)
    {
        hero.LatestSnapshot = await LatestSnapshotAsync(db, hero.Id);
        hero.State = await db.HeroStates.AsNoTracking().FirstOrDefaultAsync(s => s.HeroId == hero.Id);
    }

    // Load every hero's latest snapshot and state in one query each instead of one query per hero (NET-02).
    private static async Task AttachLatestSnapshotsAsync(AppDbContext db, IReadOnlyCollection<Hero> heroes)
    {
        if (heroes.Count == 0) return;
        var heroIds = heroes.Select(h => h.Id).ToList();
        var latest = await db.HeroSnapshots.AsNoTracking()
            .Where(s => heroIds.Contains(s.HeroId))
            .GroupBy(s => s.HeroId)
            .Select(g => g.OrderByDescending(s => s.CreatedAt).First())
            .ToListAsync();
        var byHero = latest.ToDictionary(s => s.HeroId);
        var states = await db.HeroStates.AsNoTracking()
            .Where(s => heroIds.Contains(s.HeroId))
            .ToDictionaryAsync(s => s.HeroId);
        foreach (var h in heroes)
        {
            h.LatestSnapshot = byHero.GetValueOrDefault(h.Id);
            h.State = states.GetValueOrDefault(h.Id);
        }
    }
}

public enum MoveResult { Moved, NotFound, EditionMismatch, AlreadyInCampaign, Frozen, PlaceTaken }

public enum HeroCopyRefusal { None, BadName, NotFound, EditionMismatch, Frozen, PlaceTaken, Unreadable }

/// <summary>What a repaired hero went back to: the day of the older version, or null for an empty sheet.</summary>
public sealed record SheetRepair(DateTime? From, int Level);

/// <summary>A dead hero is not deleted while its campaign has a running fight, and no hero while it fights itself.</summary>
public enum HeroDeleteResult { Done, DeadInFight, InFight }

/// <summary>The new hero's id, or why there is none.</summary>
public sealed record HeroCopyResult(long? HeroId, HeroCopyRefusal Refusal);