using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Combat.Live;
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
    public async Task SyncFightAsync(FightState state, IReadOnlyCollection<long> dirtyIds, CancellationToken ct)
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
                        .SetProperty(x => x.ConditionsJson, conditions)
                        .SetProperty(x => x.AddedOrder, fighter.AddedOrder)
                        .SetProperty(x => x.PlayerName, fighter.PlayerName)
                        .SetProperty(x => x.Hidden, fighter.Hidden), ct);
            }

            var removed = state.RemovedIds.Where(dirtyIds.Contains).ToArray();
            if (removed.Length > 0)
                await db.Combatants
                    .Where(x => x.CombatId == combatId && removed.Contains(x.Id))
                    .ExecuteDeleteAsync(ct);

            await db.Combats
                .Where(c => c.Id == combatId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(c => c.Round, state.Round)
                    .SetProperty(c => c.CurrentTurnCombatantId, state.CurrentTurnId)
                    .SetProperty(c => c.FirstTurnPassed, state.FirstTurnPassed)
                    .SetProperty(c => c.ShowAllToPlayers, state.ShowAll), ct);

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
                r.Row.Conditions, r.Row.AddedOrder))
            .ToList();
        return new FightState(
            combat.Id, combat.CampaignId, combat.Name, combat.Edition, combat.Round, combat.CurrentTurnCombatantId,
            combat.FirstTurnPassed, combat.ShowAllToPlayers, fighters, new HashSet<long>());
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
        db.Combats.Add(combat);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Lost a concurrent-start race: the DB unique index rejected the second Active combat.
            // Honor the same contract as the pre-check — no new active combat was created.
            return null;
        }
        Announce(campaignId);
        return combat.Id;
    }

    public async Task<Combat?> GetActiveAsync(long campaignId, long userId)
    {
        if (!await CanReadAsync(campaignId, userId)) return null;
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Combats.AsNoTracking()
            .Where(c => c.CampaignId == campaignId && c.Status == CombatStatus.Active)
            .OrderByDescending(c => c.Id)
            .FirstOrDefaultAsync();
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

    public async Task<IReadOnlyList<Combat>> GetHistoryAsync(long campaignId, long userId)
    {
        if (!await CanReadAsync(campaignId, userId)) return [];
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Combats.AsNoTracking()
            .Where(c => c.CampaignId == campaignId && c.Status == CombatStatus.Ended)
            .OrderByDescending(c => c.EndedAt)
            .ThenByDescending(c => c.Id)
            .ToListAsync();
    }

    public async Task EndAsync(long combatId, long campaignId, long userId)
    {
        if (!await CanRunAsync(campaignId, userId)) return;
        var now = time.GetUtcNow().UtcDateTime;
        await using var db = await dbf.CreateDbContextAsync();
        var ended = await db.Combats
            .Where(c => c.Id == combatId && c.CampaignId == campaignId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(c => c.Status, CombatStatus.Ended)
                .SetProperty(c => c.EndedAt, now));
        if (ended > 0) Announce(campaignId);
    }


    public async Task<long> AddCombatantAsync(long combatId, long campaignId, long userId, Combatant combatant)
    {
        if (!await CanRunAsync(campaignId, userId)) return 0;
        await using var db = await dbf.CreateDbContextAsync();
        if (!await IsActiveAsync(db, combatId, campaignId)) return 0;

        combatant.CombatId = combatId;
        combatant.AddedOrder = (await db.Combatants
            .Where(x => x.CombatId == combatId)
            .MaxAsync(x => (int?)x.AddedOrder) ?? -1) + 1;
        db.Combatants.Add(combatant);
        await db.SaveChangesAsync();
        Announce(campaignId);
        return combatant.Id;
    }

    public async Task SetInitiativeAsync(long combatantId, long combatId, long campaignId, long userId, int? roll)
    {
        if (!await CanRunAsync(campaignId, userId)) return;
        await using var db = await dbf.CreateDbContextAsync();
        if (!await IsActiveAsync(db, combatId, campaignId)) return;

        // Only the roll: HP and conditions another DM changed meanwhile stay as they are.
        var updated = await db.Combatants
            .Where(x => x.Id == combatantId && x.CombatId == combatId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.InitiativeRoll, roll));
        if (updated > 0) Announce(campaignId);
    }

    /// <summary>Puts a condition on, or takes it off, the conditions the database holds now.</summary>
    public Task ToggleConditionAsync(long combatantId, long combatId, long campaignId, long userId, Condition condition) =>
        ChangeConditionsAsync(combatantId, combatId, campaignId, userId, timers =>
        {
            var existing = timers.FirstOrDefault(t => t.Condition == condition);
            if (existing is not null) timers.Remove(existing);
            else timers.Add(new ConditionTimer(condition, null));
        });

    /// <summary>Sets the rounds of one condition the combatant has now; a condition that is gone is not brought back.</summary>
    public Task SetConditionRoundsAsync(
        long combatantId, long combatId, long campaignId, long userId, Condition condition, int? rounds) =>
        ChangeConditionsAsync(combatantId, combatId, campaignId, userId, timers =>
        {
            for (var i = 0; i < timers.Count; i++)
                if (timers[i].Condition == condition) timers[i] = timers[i] with { RoundsRemaining = rounds };
        });

    // Read the conditions, change them, and write only if the column still holds what was read (compare and swap); if
    // another change got in between, read again. No change is lost and HP and initiative are never written.
    private async Task ChangeConditionsAsync(
        long combatantId, long combatId, long campaignId, long userId, Action<List<ConditionTimer>> change)
    {
        if (!await CanRunAsync(campaignId, userId)) return;
        await using var db = await dbf.CreateDbContextAsync();
        if (!await IsActiveAsync(db, combatId, campaignId)) return;

        const int attempts = 50;
        for (var attempt = 0; attempt < attempts; attempt++)
        {
            var held = await db.Combatants.AsNoTracking()
                .Where(x => x.Id == combatantId && x.CombatId == combatId)
                .Select(x => x.ConditionsJson)
                .FirstOrDefaultAsync();
            if (held is null) return;

            var timers = CombatantConditions.Deserialize(held).ToList();
            change(timers);
            var next = CombatantConditions.Serialize(timers);
            if (next == held) return;

            var updated = await db.Combatants
                .Where(x => x.Id == combatantId && x.CombatId == combatId && x.ConditionsJson == held)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.ConditionsJson, next));
            if (updated > 0)
            {
                Announce(campaignId);
                return;
            }
        }
        throw new InvalidOperationException("The conditions kept changing; the change was not saved.");
    }

    private static Task<bool> IsActiveAsync(AppDbContext db, long combatId, long campaignId) =>
        db.Combats.AnyAsync(c => c.Id == combatId && c.CampaignId == campaignId && c.Status == CombatStatus.Active);

    /// <summary>
    /// Hit (negative) or heal (positive): applied to the HP the database holds now, not to the HP a screen showed earlier,
    /// so two DMs hitting the same fighter both count. Stays between 0 and the maximum (no maximum: only 0).
    /// </summary>
    public async Task AdjustHpAsync(long combatantId, long combatId, long campaignId, long userId, int delta)
    {
        if (!await CanRunAsync(campaignId, userId)) return;
        await using var db = await dbf.CreateDbContextAsync();
        if (!await IsActiveAsync(db, combatId, campaignId)) return;

        var updated = await db.Combatants
            .Where(x => x.Id == combatantId && x.CombatId == combatId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.CurrentHp,
                x => Math.Max(0, x.MaxHp > 0 ? Math.Min(x.CurrentHp + delta, x.MaxHp) : x.CurrentHp + delta)));
        if (updated > 0) Announce(campaignId);
    }


    public async Task SetMaxHpAsync(long combatantId, long combatId, long campaignId, long userId, int maxHp)
    {
        if (!await CanRunAsync(campaignId, userId)) return;
        if (maxHp < 0) maxHp = 0;
        await using var db = await dbf.CreateDbContextAsync();
        if (!await IsActiveAsync(db, combatId, campaignId)) return;

        var combatant = await db.Combatants.FirstOrDefaultAsync(x => x.Id == combatantId && x.CombatId == combatId);
        if (combatant is null) return;

        // A freshly-drafted combatant (MaxHp 0) starts at full; otherwise never leave CurrentHp above the new max.
        combatant.CurrentHp = combatant.MaxHp == 0 ? maxHp : Math.Min(combatant.CurrentHp, maxHp);
        combatant.MaxHp = maxHp;
        if (await db.SaveChangesAsync() > 0) Announce(campaignId);
    }

    public async Task RemoveCombatantAsync(long combatantId, long combatId, long campaignId, long userId)
    {
        if (!await CanRunAsync(campaignId, userId)) return;
        await using var db = await dbf.CreateDbContextAsync();
        if (!await IsActiveAsync(db, combatId, campaignId)) return;

        // Re-anchor the current turn (if we're removing the acting combatant) and delete the combatant
        // atomically. The production context uses EnableRetryOnFailure, so wrap in the execution strategy;
        // use tracker-free ExecuteUpdate/ExecuteDelete so a retry recomputes from fresh DB state.
        var strategy = db.Database.CreateExecutionStrategy();
        var removed = 0;
        await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await db.Database.BeginTransactionAsync();

            var currentTurnId = await db.Combats
                .Where(c => c.Id == combatId && c.CampaignId == campaignId)
                .Select(c => c.CurrentTurnCombatantId)
                .FirstOrDefaultAsync();

            if (currentTurnId == combatantId)
            {
                var combatants = await db.Combatants.AsNoTracking()
                    .Where(x => x.CombatId == combatId)
                    .ToListAsync();
                var ordered = CombatantOrder.Sort(combatants);
                var idx = -1;
                for (var i = 0; i < ordered.Count; i++)
                {
                    if (ordered[i].Id == combatantId) { idx = i; break; }
                }
                long? nextId = (idx >= 0 && ordered.Count > 1)
                    ? ordered[(idx + 1) % ordered.Count].Id
                    : null;

                await db.Combats
                    .Where(c => c.Id == combatId && c.CampaignId == campaignId)
                    .ExecuteUpdateAsync(s => s.SetProperty(c => c.CurrentTurnCombatantId, nextId));
            }

            removed = await db.Combatants
                .Where(x => x.Id == combatantId && x.CombatId == combatId)
                .ExecuteDeleteAsync();

            await tx.CommitAsync();
        });
        if (removed > 0) Announce(campaignId);
    }

    public async Task AdvanceTurnAsync(long combatId, long campaignId, long userId)
    {
        if (!await CanRunAsync(campaignId, userId)) return;
        await using var db = await dbf.CreateDbContextAsync();
        var combat = await db.Combats
            .FirstOrDefaultAsync(c => c.Id == combatId && c.CampaignId == campaignId);
        if (combat is null) return;

        var combatants = await db.Combatants.Where(x => x.CombatId == combatId).ToListAsync();
        if (combatants.Count == 0) return;

        var ordered = CombatantOrder.Sort(combatants);
        // The current combatant is the tracked one, or (before the first advance) the top of the order.
        var currentId = combat.CurrentTurnCombatantId ?? ordered[0].Id;

        var pos = -1;
        for (var i = 0; i < ordered.Count; i++)
        {
            if (ordered[i].Id == currentId) { pos = i; break; }
        }

        // pos == -1 means the tracked combatant was removed; re-anchor to the top without bumping the round.
        var next = pos + 1;
        if (next >= ordered.Count)
        {
            next = 0;
            combat.Round += 1;

            // Round rollover: tick timed conditions on every combatant; expire any reaching 0.
            foreach (var cmb in combatants)
            {
                var timers = cmb.Conditions;
                if (timers.Count == 0) continue;
                var ticked = timers
                    .Select(t => t.RoundsRemaining is int r ? t with { RoundsRemaining = r - 1 } : t)
                    .Where(t => t.RoundsRemaining is null || t.RoundsRemaining > 0)
                    .ToList();
                cmb.Conditions = ticked; // writes ConditionsJson on the tracked entity
            }
        }

        combat.CurrentTurnCombatantId = ordered[next].Id;
        if (await db.SaveChangesAsync() > 0) Announce(campaignId);
    }

    public async Task DeleteAsync(long combatId, long campaignId, long userId)
    {
        if (!await CanRunAsync(campaignId, userId)) return;
        await using var db = await dbf.CreateDbContextAsync();
        // Combatants cascade at the DB level via the FK, but the parent delete is ownership-scoped,
        // so an intruder's DeleteAsync removes nothing.
        var deleted = await db.Combats
            .Where(c => c.Id == combatId && c.CampaignId == campaignId)
            .ExecuteDeleteAsync();
        if (deleted > 0) Announce(campaignId);
    }


    public async Task MoveCombatantAsync(long combatantId, long combatId, long campaignId, long userId, bool up)
    {
        if (!await CanRunAsync(campaignId, userId)) return;
        await using var db = await dbf.CreateDbContextAsync();
        if (!await IsActiveAsync(db, combatId, campaignId)) return;

        var combatants = await db.Combatants.Where(x => x.CombatId == combatId).ToListAsync(); // tracked
        var ordered = CombatantOrder.Sort(combatants);
        var idx = -1;
        for (var i = 0; i < ordered.Count; i++)
        {
            if (ordered[i].Id == combatantId) { idx = i; break; }
        }
        if (idx < 0) return;

        var neighborIdx = up ? idx - 1 : idx + 1;
        if (neighborIdx < 0 || neighborIdx >= ordered.Count) return;

        var target = ordered[idx];
        var neighbor = ordered[neighborIdx];
        if (!CombatantOrder.AreTied(target, neighbor)) return; // only genuine ties swap

        (target.AddedOrder, neighbor.AddedOrder) = (neighbor.AddedOrder, target.AddedOrder);
        // One atomic write on the two tracked entities.
        if (await db.SaveChangesAsync() > 0) Announce(campaignId);
    }
}