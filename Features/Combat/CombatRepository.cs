using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Combat;

/// <summary>
/// Persistence for combats and their combatants behind the campaign access gate: the Owner and Co-DM of a campaign run
/// its combats (whoever started one), everyone else reads nothing and their commands change nothing. A live campaign only.
/// Uses short-lived contexts from <see cref="IDbContextFactory{AppDbContext}"/> (Blazor-safe).
/// </summary>
public sealed class CombatRepository(
    IDbContextFactory<AppDbContext> dbf, TimeProvider time, CampaignAccess access, ILiveAnnouncer? live = null,
    DbSessionContext? session = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    // ---- the live fight's background work: runs for no user, in quiet system mode ----

    // These methods read and write rows no user owns; without the session they could not enter system mode, so they refuse.
    private IDisposable SystemMode(string reason) =>
        (session ?? throw new InvalidOperationException(
            $"{nameof(CombatRepository)} needs a {nameof(DbSessionContext)} for the live fight's system-mode work"))
        .EnterSystemMode(reason, quiet: true);

    /// <summary>Of the given fights, the ones that are still running.</summary>
    public async Task<IReadOnlyList<long>> ActiveIdsAsync(IReadOnlyCollection<long> combatIds, CancellationToken ct)
    {
        using var _ = SystemMode("fight-cleanup");
        await using var db = await dbf.CreateDbContextAsync(ct);
        var ids = combatIds.ToArray();
        return await db.Combats.AsNoTracking()
            .Where(c => ids.Contains(c.Id) && c.Status == CombatStatus.Active)
            .Select(c => c.Id)
            .ToListAsync(ct);
    }

    /// <summary>
    /// Writes what changed in the live fight to the tables, in one transaction: the dirty fighters, the removed ones and the
    /// fight row. Only updates and deletes, so a removed fighter is never brought back.
    /// </summary>
    public async Task SyncFightAsync(
        FightState state, IReadOnlyCollection<long> dirtyIds, bool linesChanged, CancellationToken ct)
    {
        using var _ = SystemMode("fight-sync");
        await using var db = await dbf.CreateDbContextAsync(ct);
        var combatId = state.CombatId;
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await db.Database.BeginTransactionAsync(ct);

            foreach (var fighter in state.Fighters.Where(f => dirtyIds.Contains(f.Id)))
            {
                var conditions = CombatantConditions.Serialize(fighter.Conditions);
                await db.Combatants
                    .Where(x => x.Id == fighter.Id && x.CombatId == combatId)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(x => x.InitiativeRoll, fighter.InitiativeRoll)
                        .SetProperty(x => x.MaxHp, fighter.MaxHp)
                        .SetProperty(x => x.CurrentHp, fighter.CurrentHp)
                        .SetProperty(x => x.TempHp, fighter.TempHp)
                        .SetProperty(x => x.HeroMaxHp, fighter.HeroMaxHp)
                        .SetProperty(x => x.ConditionsJson, conditions)
                        .SetProperty(x => x.AddedOrder, fighter.AddedOrder)
                        .SetProperty(x => x.PlayerName, fighter.PlayerName)
                        .SetProperty(x => x.Hidden, fighter.Hidden)
                        .SetProperty(x => x.Concentration, fighter.Concentration)
                        .SetProperty(x => x.DeathSuccesses, fighter.DeathSuccesses)
                        .SetProperty(x => x.DeathFailures, fighter.DeathFailures)
                        .SetProperty(x => x.DeathSaveRound, fighter.DeathSaveRound), ct);
            }

            var removed = state.RemovedIds.Where(dirtyIds.Contains).ToArray();
            if (removed.Length > 0)
                await db.Combatants
                    .Where(x => x.CombatId == combatId && removed.Contains(x.Id))
                    .ExecuteDeleteAsync(ct);

            // CampaignEncounterId is never written here: the fight's copy of it is the one it was loaded with, and writing
            // it after the encounter was removed would break the foreign key, so the fight could never be saved.
            await db.Combats
                .Where(c => c.Id == combatId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(c => c.Round, state.Round)
                    .SetProperty(c => c.CurrentTurnCombatantId, state.CurrentTurnId)
                    .SetProperty(c => c.FirstTurnPassed, state.FirstTurnPassed)
                    .SetProperty(c => c.ShowAllToPlayers, state.ShowAll), ct);

            // Only when they changed: most writes of a fight add no line, and the list may be long.
            if (linesChanged)
            {
                var lines = FightLineJson.Write(state.Lines ?? []);
                await db.Combats
                    .Where(c => c.Id == combatId)
                    .ExecuteUpdateAsync(s => s.SetProperty(c => c.LinesJson, lines), ct);
            }

            await tx.CommitAsync(ct);
        });
    }

    /// <summary>The running fight as its rows hold it; null when there is no such fight or it is no longer running.</summary>
    public async Task<FightState?> LoadFightAsync(long combatId, CancellationToken ct)
    {
        using var _ = SystemMode("fight-load");
        await using var db = await dbf.CreateDbContextAsync(ct);
        var combat = await db.Combats.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == combatId && c.Status == CombatStatus.Active, ct);
        if (combat is null) return null;

        var rows = await (from x in db.Combatants.AsNoTracking()
                          where x.CombatId == combatId
                          join h in db.Heroes.AsNoTracking() on x.HeroId equals h.Id into heroes
                          from h in heroes.DefaultIfEmpty()
                          select new { Row = x, OwnerId = h == null ? (long?)null : h.UserId }).ToListAsync(ct);

        var fighters = rows
            .Select(r => new Fighter(
                r.Row.Id, r.Row.HeroId, r.OwnerId, r.Row.Name,
                string.IsNullOrWhiteSpace(r.Row.PlayerName) ? null : r.Row.PlayerName, r.Row.Hidden, r.Row.IsPlayer,
                r.Row.InitiativeRoll, r.Row.InitiativeModifier, r.Row.MaxHp, r.Row.CurrentHp, r.Row.Ac,
                r.Row.Conditions, r.Row.AddedOrder, r.Row.Concentration, r.Row.TempHp, r.Row.HeroMaxHp,
                r.Row.DeathSuccesses, r.Row.DeathFailures, r.Row.DeathSaveRound))
            .ToList();
        return new FightState(
            combat.Id, combat.CampaignId, combat.Name, combat.Edition, combat.Round, combat.CurrentTurnCombatantId,
            combat.FirstTurnPassed, combat.ShowAllToPlayers, fighters, new HashSet<long>(), combat.CampaignEncounterId,
            combat.LinesJson is null ? null : FightLineJson.Read(combat.LinesJson));
    }

    /// <summary>Who owns the campaign; the fight acts as them when nobody asked for a change.</summary>
    public async Task<long?> FindCampaignOwnerAsync(long campaignId, CancellationToken ct)
    {
        using var _ = SystemMode("fight-owner");
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.Campaigns.AsNoTracking()
            .Where(c => c.Id == campaignId)
            .Select(c => (long?)c.UserId)
            .FirstOrDefaultAsync(ct);
    }

    /// <summary>The id of the campaign's running fight, if any.</summary>
    public async Task<long?> FindActiveIdAsync(long campaignId, CancellationToken ct)
    {
        using var _ = SystemMode("fight-find");
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.Combats.AsNoTracking()
            .Where(c => c.CampaignId == campaignId && c.Status == CombatStatus.Active)
            .Select(c => (long?)c.Id)
            .FirstOrDefaultAsync(ct);
    }

    /// <summary>Tells the campaign's open pages the fight changed; called after the write has committed and changed a row.</summary>
    // Without the fight's id: the message reaches players and viewers, who may not read fights.
    private void Announce(long campaignId) => live?.CampaignChanged(campaignId, CampaignPart.Combat);

    private async Task<bool> CanReadAsync(long campaignId, long userId) =>
        await access.ForAsync(campaignId, userId) is { } info
        && CampaignPermissions.Allows(info.Viewer, CampaignTable.Combats, CampaignAction.Read, RowOwner.Self, info.IsArchived);

    private async Task<bool> CanRunAsync(long campaignId, long userId) =>
        await access.ForAsync(campaignId, userId) is { } info && info.CanEdit(CampaignTable.Combats, RowOwner.Self);

    public async Task<long?> StartAsync(long userId, long campaignId, string name, DndVersion edition)
    {
        if (!await CanRunAsync(campaignId, userId)) return null;
        await using var db = await dbf.CreateDbContextAsync();
        var hasActive = await db.Combats
            .AnyAsync(c => c.CampaignId == campaignId && c.Status == CombatStatus.Active);
        if (hasActive) return null;

        var combat = new Combat
        {
            CampaignId = campaignId,
            UserId = userId,
            Name = name,
            Edition = edition,
            Status = CombatStatus.Active,
            Round = 1,
            CreatedAt = time.GetUtcNow().UtcDateTime,
        };
        var result = await _write.RunAsync(
            async write =>
            {
                write.Combats.Add(combat);
                await write.SaveChangesAsync();
                return Change.Done(combat.Id);
            },
            _ => [LiveSignal.Campaign(campaignId, CampaignPart.Combat)],
            CancellationToken.None);
        return result switch
        {
            Saved<long> saved => saved.Value,
            // The rules refused the insert (a role changed since the check above), or a second fight was started meanwhile
            // and the unique index rejected this one: no new fight, the same quiet answer as the checks.
            Refused { Constraint: null } => null,
            Conflict => null,
            Refused refused => throw WriteRejected.By(refused.Constraint),
            NothingToChange => throw WriteRejected.By(null),
        };
    }

    /// <summary>A campaign's encounter as its Owner or Co-DM reads it; null when it isn't there.</summary>
    public async Task<CampaignEncounter?> GetEncounterAsync(long campaignEncounterId, long campaignId, long userId)
    {
        if (!await CanRunAsync(campaignId, userId)) return null;
        await using var db = await dbf.CreateDbContextAsync();
        return await db.CampaignEncounters.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == campaignEncounterId && e.CampaignId == campaignId);
    }

    /// <summary>
    /// A new fight of an encounter with its fighters, in one transaction. A hero's fighter takes its hit points from the
    /// locked state row, as in <see cref="AddCombatantAsync"/>; the rows are locked in hero id order, so two such writes
    /// cannot wait for each other. Nothing is written when a fight already runs.
    /// </summary>
    public async Task<(FightRefusal Refusal, long CombatId)> StartWithFightersAsync(
        long userId, long campaignId, long campaignEncounterId, string name, DndVersion edition,
        IReadOnlyList<Combatant> fighters)
    {
        if (!await CanRunAsync(campaignId, userId)) return (FightRefusal.NotAllowed, 0);
        var createdAt = time.GetUtcNow().UtcDateTime;
        var result = await _write.RunInTransactionAsync(
            async db =>
            {
                if (await db.Combats.AnyAsync(c => c.CampaignId == campaignId && c.Status == CombatStatus.Active))
                    return Change.Nothing<Started>();

                var combat = new Combat
                {
                    CampaignId = campaignId,
                    UserId = userId,
                    Name = name,
                    Edition = edition,
                    Status = CombatStatus.Active,
                    Round = 1,
                    CreatedAt = createdAt,
                    CampaignEncounterId = campaignEncounterId,
                };
                db.Combats.Add(combat);
                await db.SaveChangesAsync();

                // The list was made before the start: with the campaign's lock held now, a hero that died or was
                // replaced meanwhile stays out.
                var heroIds = fighters.Where(f => f.HeroId is not null).Select(f => f.HeroId!.Value).ToArray();
                // Found, not refused: one its player took out is no longer visible here at all.
                var still = await db.Heroes
                    .Where(h => heroIds.Contains(h.Id) && h.CampaignId == campaignId && h.Standing == HeroStanding.Active)
                    .Select(h => h.Id)
                    .ToListAsync();
                var joining = fighters.Where(f => f.HeroId is not { } id || still.Contains(id)).ToList();
                for (var i = 0; i < joining.Count; i++)
                {
                    joining[i].Id = 0; // a try that lost its connection may have set it
                    joining[i].CombatId = combat.Id;
                    joining[i].AddedOrder = i;
                }
                foreach (var fighter in joining.Where(f => f.HeroId is not null).OrderBy(f => f.HeroId))
                    await TakeHeroHpAsync(db, fighter);
                db.Combatants.AddRange(joining);
                await db.SaveChangesAsync();
                // Here and not after the answer: a start answered too late is committed all the same.
                var linked = await SessionRepository.LinkToOpenSessionAsync(db, campaignId, campaignEncounterId, createdAt);
                return Change.Done(new Started(combat.Id, linked));
            },
            started => started.Linked
                ? [LiveSignal.Campaign(campaignId, CampaignPart.Combat), LiveSignal.Campaign(campaignId, CampaignPart.Sessions)]
                : [LiveSignal.Campaign(campaignId, CampaignPart.Combat)],
            CancellationToken.None);
        return result switch
        {
            Saved<Started> saved => (FightRefusal.None, saved.Value.CombatId),
            // Conflict: the unique index rejected a second running fight that was started meanwhile.
            NothingToChange or Conflict => (FightRefusal.AlreadyRunning, 0),
            Refused { Constraint: null } => (FightRefusal.NotAllowed, 0),
            Refused { Constraint: EncounterKey } => (FightRefusal.EncounterGone, 0),
            Refused refused => throw WriteRejected.By(refused.Constraint),
        };
    }

    private const string EncounterKey = "FK_Combats_CampaignEncounters";

    private sealed record Started(long CombatId, bool Linked);

    private static async Task TakeHeroHpAsync(AppDbContext db, Combatant combatant)
    {
        if (combatant.HeroId is { } heroId
            && await HeroStateAccess.LockAsync(db, heroId, CancellationToken.None) is { } state)
        {
            // Exhaustion may halve the maximum: from the locked level and the hero's own sheet, so a second try of the
            // transaction does not halve it again.
            if (await HeroStateAccess.HeroAsync(db, heroId, CancellationToken.None) is { } hero)
            {
                combatant.HeroMaxHp = Math.Max(0, hero.Sheet.MaxHitPoints);
                combatant.MaxHp = ExhaustionRules.MaxHp(hero.Edition, state.Exhaustion, hero.Sheet.MaxHitPoints);
            }

            combatant.CurrentHp = Math.Min(state.CurrentHp, combatant.MaxHp);
            combatant.TempHp = Math.Max(0, state.TempHp);
            // Without a round count: they last until someone takes them off.
            combatant.Conditions = [.. state.Conditions.Select(c => new ConditionTimer(c))];
        }
    }

    public async Task<Combat?> GetByIdAsync(long combatId, long campaignId, long userId)
    {
        if (!await CanReadAsync(campaignId, userId)) return null;
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Combats.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == combatId && c.CampaignId == campaignId);
    }

    public async Task<IReadOnlyList<Combatant>> GetCombatantsAsync(long combatId, long campaignId, long userId)
    {
        if (!await CanReadAsync(campaignId, userId)) return [];
        await using var db = await dbf.CreateDbContextAsync();
        var owns = await db.Combats
            .AnyAsync(c => c.Id == combatId && c.CampaignId == campaignId);
        if (!owns) return [];
        return await db.Combatants.AsNoTracking()
            .Where(x => x.CombatId == combatId)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PastFight>> GetHistoryAsync(long campaignId, long userId)
    {
        if (!await CanReadAsync(campaignId, userId)) return [];
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Combats.AsNoTracking()
            .Where(c => c.CampaignId == campaignId && c.Status == CombatStatus.Ended)
            .OrderByDescending(c => c.EndedAt)
            .ThenByDescending(c => c.Id)
            .Select(c => new PastFight(c.Id, c.Name, c.Round, c.EndedAt, c.FromStory, c.LinesJson != null))
            .ToListAsync();
    }

    /// <summary>One fight's lines with the DM's values, for who may read the fight; empty for everyone else.</summary>
    public async Task<IReadOnlyList<FightLine>> GetLinesAsync(long combatId, long campaignId, long userId)
    {
        if (!await CanReadAsync(campaignId, userId)) return [];
        await using var db = await dbf.CreateDbContextAsync();
        return FightLineJson.Read(await db.Combats.AsNoTracking()
            .Where(c => c.Id == combatId && c.CampaignId == campaignId)
            .Select(c => c.LinesJson)
            .FirstOrDefaultAsync());
    }

    public async Task EndAsync(long combatId, long campaignId, long userId, bool defeated = false)
    {
        if (!await CanRunAsync(campaignId, userId)) return;
        var now = time.GetUtcNow().UtcDateTime;
        await using var db = await dbf.CreateDbContextAsync();
        var encounter = await db.Combats
            .Where(c => c.Id == combatId && c.CampaignId == campaignId)
            .Select(c => c.CampaignEncounterId)
            .FirstOrDefaultAsync();
        var ended = await db.Combats
            .Where(c => c.Id == combatId && c.CampaignId == campaignId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(c => c.Status, CombatStatus.Ended)
                .SetProperty(c => c.EndedAt, now)
                .SetProperty(c => c.Defeated, c => defeated && c.CampaignEncounterId != null));
        if (ended == 0) return;
        Announce(campaignId);
        // Without an id: the message reaches players, who know nothing of encounters.
        if (encounter is not null) live?.CampaignChanged(campaignId, CampaignPart.Encounters);
    }


    /// <summary>
    /// A hero's fighter starts with the hit points its state holds (at most its maximum), not with those the caller read:
    /// the state row is locked, so a rest or a change being saved is waited for. Joining the fight locks the same row.
    /// </summary>
    public async Task<long> AddCombatantAsync(long combatId, long campaignId, long userId, Combatant combatant)
    {
        if (!await CanRunAsync(campaignId, userId)) return 0;
        var result = await _write.RunInTransactionAsync(
            async db =>
            {
                if (!await IsActiveAsync(db, combatId, campaignId)) return Change.Nothing<long>();

                combatant.Id = 0; // a try that lost its connection may have set it
                combatant.CombatId = combatId;
                await TakeHeroHpAsync(db, combatant);
                combatant.AddedOrder = (await db.Combatants
                    .Where(x => x.CombatId == combatId)
                    .MaxAsync(x => (int?)x.AddedOrder) ?? -1) + 1;
                db.Combatants.Add(combatant);
                await db.SaveChangesAsync();
                return Change.Done(combatant.Id);
            },
            _ => [LiveSignal.Campaign(campaignId, CampaignPart.Combat)],
            CancellationToken.None);
        return result switch
        {
            Saved<long> saved => saved.Value,
            Refused { Constraint: null } or NothingToChange => 0,
            Refused refused => throw WriteRejected.By(refused.Constraint),
            Conflict conflict => throw WriteRejected.By(conflict.Constraint),
        };
    }

    private static Task<bool> IsActiveAsync(AppDbContext db, long combatId, long campaignId) =>
        db.Combats.AnyAsync(c => c.Id == combatId && c.CampaignId == campaignId && c.Status == CombatStatus.Active);
}