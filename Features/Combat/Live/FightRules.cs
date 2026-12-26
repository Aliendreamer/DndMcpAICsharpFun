using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>
/// The fight's rules as pure functions: <see cref="Decide"/> says whether a command is allowed and what it changes,
/// <see cref="Apply"/> makes the change. Same behavior as the tracker's repository writes, plus what a Player may do.
/// </summary>
public static class FightRules
{
    public const int MaxPlayerNameLength = 100;
    public const int MaxConcentrationLength = 100;

    /// <summary>Three successes are stable, three failures dead.</summary>
    public const int DeathSaveLimit = 3;

    /// <summary>A condition that breaks concentration the moment a fighter gains it.</summary>
    public static bool EndsConcentration(Condition condition) =>
        condition is Condition.Incapacitated or Condition.Paralyzed or Condition.Petrified or Condition.Stunned or Condition.Unconscious;

    /// <summary>The Constitution save DC after damage: half the damage rounded down, at least 10; 2024 caps it at 30.</summary>
    public static int ConcentrationSaveDc(int damage, DndVersion edition)
    {
        var dc = Math.Max(10, Math.Max(0, damage) / 2);
        return edition == DndVersion.Edition2024 ? Math.Min(30, dc) : dc;
    }

    private static readonly (FightRefusal, FightChanged?) Unchanged = (FightRefusal.None, null);

    public static (FightRefusal Refusal, FightChanged? Change) Decide(FightState state, FightCaller caller, FightCommand command) =>
        command switch
        {
            SetInitiative c => DecideInitiative(state, caller, c),
            AdjustHp c => DecideAdjustHp(state, caller, c),
            GainTempHp c => DecideGainTempHp(state, caller, c),
            EndMyTurn c => DecideEndMyTurn(state, caller, c),
            SetConcentration c => DecideConcentration(state, caller, c),
            TakeDeathSave c => DecideTakeDeathSave(state, caller, c),
            CountDeathSave c => DecideCountDeathSave(state, caller, c),
            _ when !IsDm(caller) => (FightRefusal.NotAllowed, null),
            SetDeathSaves c => DecideSetDeathSaves(state, c),
            AddDeathFailure c => DecideAddDeathFailure(state, c),
            UndoHp c => DecideUndoHp(state, c.Step),
            SetMaxHp c => DecideSetMaxHp(state, c),
            ToggleCondition c => DecideConditions(state, c.FighterId, c.Condition, timers =>
            {
                var existing = timers.FirstOrDefault(t => t.Condition == c.Condition);
                if (existing is not null) { timers.Remove(existing); return false; }
                timers.Add(new ConditionTimer(c.Condition, null));
                return true;
            }),
            SetConditionRounds c => DecideConditions(state, c.FighterId, c.Condition, timers =>
            {
                var found = false;
                for (var i = 0; i < timers.Count; i++)
                    if (timers[i].Condition == c.Condition) { timers[i] = timers[i] with { RoundsRemaining = c.Rounds }; found = true; }
                return found;
            }),
            RemoveFighter c => DecideRemove(state, c),
            MoveFighter c => DecideMove(state, c),
            NextTurn => DecideNextTurn(state),
            SetPlayerName c => DecidePlayerName(state, c),
            SetHidden c => DecideField(state, c.FighterId, f => f.Hidden == c.Hidden ? f : f with { Hidden = c.Hidden }),
            SetShowAll c => c.On == state.ShowAll
                ? Unchanged
                : (FightRefusal.None, new FightChanged(null, null, null, c.On)),
        };

    public static FightState Apply(FightState state, FightChanged change)
    {
        var fighters = state.Fighters.ToList();
        var removed = new HashSet<long>(state.RemovedIds);

        if (change.Removed is { } ids)
            foreach (var id in ids)
            {
                removed.Add(id);
                fighters.RemoveAll(f => f.Id == id);
            }

        if (change.Set is { } set)
            foreach (var fighter in set)
            {
                if (removed.Contains(fighter.Id)) continue;
                var at = fighters.FindIndex(f => f.Id == fighter.Id);
                if (at >= 0) fighters[at] = fighter;
                else fighters.Add(fighter);
            }

        var next = state with { Fighters = fighters, RemovedIds = removed };
        if (change.Turn is { } turn)
            next = next with { Round = turn.Round, CurrentTurnId = turn.CurrentTurnId, FirstTurnPassed = turn.FirstTurnPassed };
        if (change.ShowAll is { } showAll) next = next with { ShowAll = showAll };
        if (change.Lines is not null || change.Dropped is not null)
        {
            var dropped = change.Dropped?.ToHashSet() ?? [];
            next = next with
            {
                Lines = [.. (state.Lines ?? []).Where(l => !dropped.Contains(l.Seq)), .. change.Lines ?? []],
            };
        }
        return next;
    }

    /// <summary>The tracked fighter, or the top of the order before the turn was ever passed.</summary>
    public static long? CurrentId(FightState state) =>
        state.CurrentTurnId ?? (state.Fighters.Count == 0 ? null : CombatantOrder.Sort(state.Fighters)[0].Id);

    // ---- who may do what ----

    /// <summary>The Owner and Co-DM run the fight.</summary>
    public static bool IsDm(FightCaller caller) => caller.Role is CampaignRole.Owner or CampaignRole.CoDm;

    /// <summary>A Player acting on the fighter that is linked to a hero they own.</summary>
    public static bool OwnsFighter(FightCaller caller, Fighter fighter) =>
        caller.Role == CampaignRole.Player && fighter.HeroId is not null && fighter.HeroOwnerId == caller.UserId;

    /// <summary>The DM always; a Player on their own fighter while its initiative is empty or the first turn is not yet passed.</summary>
    public static bool MaySetInitiative(FightState state, FightCaller caller, Fighter fighter) =>
        IsDm(caller) || (OwnsFighter(caller, fighter) && (fighter.InitiativeRoll is null || !state.FirstTurnPassed));

    /// <summary>The DM always; a Player on their own fighter.</summary>
    public static bool MayChangeHp(FightCaller caller, Fighter fighter) => IsDm(caller) || OwnsFighter(caller, fighter);

    /// <summary>The DM always; a Player on their own fighter (whenever, not only before the first turn: concentration starts mid-fight).</summary>
    public static bool MaySetConcentration(FightCaller caller, Fighter fighter) => IsDm(caller) || OwnsFighter(caller, fighter);

    /// <summary>Only a Player, on their own fighter, while it is that fighter's turn (the DM uses next turn).</summary>
    public static bool MayEndTurn(FightState state, FightCaller caller, Fighter fighter) =>
        OwnsFighter(caller, fighter) && CurrentId(state) == fighter.Id;

    // ---- commands ----

    private static Fighter? Find(FightState state, long id) => state.Fighters.FirstOrDefault(f => f.Id == id);

    // An unknown fighter is Invalid for the DM, and NotAllowed for anyone else (no hint whether it exists).
    private static FightRefusal Unknown(FightCaller caller) => IsDm(caller) ? FightRefusal.Invalid : FightRefusal.NotAllowed;

    private static (FightRefusal, FightChanged?) Changed(Fighter before, Fighter after) =>
        SameContent(before, after)
            ? Unchanged
            : (FightRefusal.None, new FightChanged([after], null, null, null));

    private static bool SameContent(Fighter a, Fighter b) =>
        a with { Conditions = [] } == b with { Conditions = [] } && a.Conditions.SequenceEqual(b.Conditions);

    private static (FightRefusal, FightChanged?) DecideInitiative(FightState state, FightCaller caller, SetInitiative c)
    {
        if (Find(state, c.FighterId) is not { } f) return (Unknown(caller), null);
        if (!MaySetInitiative(state, caller, f)) return (FightRefusal.NotAllowed, null);
        return Changed(f, f with { InitiativeRoll = c.Roll });
    }

    private static (FightRefusal, FightChanged?) DecideAdjustHp(FightState state, FightCaller caller, AdjustHp c)
    {
        if (Find(state, c.FighterId) is not { } f) return (Unknown(caller), null);
        if (!MayChangeHp(caller, f)) return (FightRefusal.NotAllowed, null);

        // In long, so no amount can overflow or turn a hit into a heal; 0 at the bottom, the maximum at the top (none: only int).
        // Damage takes temporary hit points first; healing never touches them.
        var absorbed = Math.Clamp(-(long)c.Delta, 0, Math.Max(0, f.TempHp));
        var hp = (long)f.CurrentHp + c.Delta + absorbed;
        if (f.MaxHp > 0) hp = Math.Min(hp, f.MaxHp);
        hp = Math.Clamp(hp, 0, int.MaxValue);
        // Dropping to 0 breaks concentration.
        var after = f with
        {
            CurrentHp = (int)hp,
            TempHp = f.TempHp - (int)absorbed,
            Concentration = hp == 0 ? null : f.Concentration,
        };
        var past = Math.Max(0, -(long)c.Delta - absorbed);
        return Changed(f, HasDeathSaves(f) ? DeathSavesAfterHp(f, after, past) : after);
    }

    // ---- death saves ----

    /// <summary>Only a hero's fighter with a maximum makes death saves.</summary>
    public static bool HasDeathSaves(Fighter f) => f.HeroId is not null && f.MaxHp > 0;

    // At 0 hit points, not stable and not dead.
    private static bool IsDying(Fighter f) =>
        HasDeathSaves(f) && f is { CurrentHp: 0, DeathSuccesses: < DeathSaveLimit, DeathFailures: < DeathSaveLimit };

    // The round of the last save stays: a hero healed and down again in the same turn has made this turn's save.
    private static Fighter WithoutDeathSaves(Fighter f) =>
        f with { DeathSuccesses = 0, DeathFailures = 0, DeathSavePending = false };

    // "past" is the damage beyond the temporary hit points; what is left over of it at least the maximum kills.
    private static Fighter DeathSavesAfterHp(Fighter before, Fighter after, long past)
    {
        if (after.CurrentHp > 0) return WithoutDeathSaves(after);
        if (before.CurrentHp > 0)
        {
            var conditions = after.Conditions.Any(t => t.Condition == Condition.Prone)
                ? after.Conditions
                : [.. after.Conditions, new ConditionTimer(Condition.Prone)];
            return after with
            {
                DeathSuccesses = 0,
                DeathFailures = past - before.CurrentHp >= before.MaxHp ? DeathSaveLimit : 0,
                Conditions = conditions,
            };
        }

        if (past == 0) return after;
        var stable = before.DeathSuccesses >= DeathSaveLimit;
        var failures = (stable ? 0 : before.DeathFailures) + (past >= before.MaxHp ? DeathSaveLimit : 1);
        return after with
        {
            DeathSuccesses = stable ? 0 : before.DeathSuccesses,
            DeathFailures = Math.Min(DeathSaveLimit, failures),
        };
    }

    /// <summary>Whether this turn's death save of the fighter can still be taken (who may is <see cref="MayChangeHp"/>).</summary>
    public static bool MayTakeDeathSave(FightState state, Fighter fighter) =>
        IsDying(fighter) && CurrentId(state) == fighter.Id && fighter.DeathSaveRound != state.Round;

    private static (FightRefusal, FightChanged?) DecideTakeDeathSave(FightState state, FightCaller caller, TakeDeathSave c)
    {
        if (Find(state, c.FighterId) is not { } f) return (Unknown(caller), null);
        if (!MayChangeHp(caller, f)) return (FightRefusal.NotAllowed, null);
        if (!IsDying(f)) return (FightRefusal.Invalid, null);
        if (!MayTakeDeathSave(state, f)) return (FightRefusal.NotYourTurn, null);
        return Changed(f, f with { DeathSaveRound = state.Round, DeathSavePending = true });
    }

    // The turn, and with it the round, may have passed since the save was taken.
    private static (FightRefusal, FightChanged?) DecideCountDeathSave(FightState state, FightCaller caller, CountDeathSave c)
    {
        if (Find(state, c.FighterId) is not { } f) return (Unknown(caller), null);
        if (!MayChangeHp(caller, f)) return (FightRefusal.NotAllowed, null);
        var reserved = f.DeathSavePending && f.DeathSaveRound is { } round && state.Round - round is 0 or 1;
        if (!reserved || !IsDying(f) || c.Face is < 1 or > 20) return (FightRefusal.Invalid, null);

        if (c.Face == 20) return Changed(f, WithoutDeathSaves(f with { CurrentHp = 1 }));

        var success = c.Face != 1 && c.Total >= 10;
        var successes = f.DeathSuccesses + (success ? 1 : 0);
        var failures = Math.Min(DeathSaveLimit, f.DeathFailures + (success ? 0 : c.Face == 1 ? 2 : 1));
        return Changed(f, f with
        {
            DeathSuccesses = successes,
            DeathFailures = successes >= DeathSaveLimit ? 0 : failures,
            DeathSavePending = false,
        });
    }

    private static (FightRefusal, FightChanged?) DecideSetDeathSaves(FightState state, SetDeathSaves c)
    {
        if (Find(state, c.FighterId) is not { } f
            || !HasDeathSaves(f) || f.CurrentHp != 0
            || c.Successes is < 0 or > DeathSaveLimit || c.Failures is < 0 or > DeathSaveLimit
            || c is { Successes: DeathSaveLimit, Failures: DeathSaveLimit })
            return (FightRefusal.Invalid, null);
        // A stable hero that gets a failure is not stable any more; three successes leave no failures.
        var successes = c.Successes ?? (c.Failures > 0 && f.DeathSuccesses >= DeathSaveLimit ? 0 : f.DeathSuccesses);
        return Changed(f, f with
        {
            DeathSuccesses = successes,
            DeathFailures = successes >= DeathSaveLimit ? 0 : c.Failures ?? f.DeathFailures,
        });
    }

    // As a hit at 0 counts it: a stable hero starts again with its first failure.
    private static (FightRefusal, FightChanged?) DecideAddDeathFailure(FightState state, AddDeathFailure c)
    {
        if (Find(state, c.FighterId) is not { } f
            || !HasDeathSaves(f) || f.CurrentHp != 0 || f.DeathFailures >= DeathSaveLimit)
            return (FightRefusal.Invalid, null);
        var stable = f.DeathSuccesses >= DeathSaveLimit;
        return Changed(f, f with
        {
            DeathSuccesses = stable ? 0 : f.DeathSuccesses,
            DeathFailures = stable ? 1 : f.DeathFailures + 1,
        });
    }

    private static (FightRefusal, FightChanged?) DecideGainTempHp(FightState state, FightCaller caller, GainTempHp c)
    {
        if (Find(state, c.FighterId) is not { } f) return (Unknown(caller), null);
        if (!MayChangeHp(caller, f)) return (FightRefusal.NotAllowed, null);
        if (f.HeroId is null || c.Amount is < 1 or > HeroStateRules.MaxAmount) return (FightRefusal.Invalid, null);
        return Changed(f, f with { TempHp = Math.Max(f.TempHp, c.Amount) });
    }

    /// <summary>Exhaustion halves the maximum of the hero's fighter, or stops doing so; its HP is at most that. Null when
    /// nothing changes. Worked out from the maximum the hero joined with, never from the sheet: only the DM sets another one,
    /// and a player who edits the sheet during the fight must not get it into the fight this way.</summary>
    public static FightChanged? FollowMaxHp(FightState state, long heroId, bool halved)
    {
        if (state.Fighters.FirstOrDefault(f => f.HeroId == heroId) is not { HeroMaxHp: { } own } f) return null;
        var max = halved ? ExhaustionRules.Half(own) : own;
        return Changed(f, f with { MaxHp = max, CurrentHp = Math.Min(f.CurrentHp, max) }).Item2;
    }

    /// <summary>What a hit or heal changed, from the fight before it and its change.</summary>
    public static HpStep StepOf(FightState before, AdjustHp command, FightChanged change)
    {
        var was = before.Fighters.First(f => f.Id == command.FighterId);
        var now = change.Set!.First(f => f.Id == command.FighterId);
        return new HpStep(
            was.Id, was.CurrentHp, now.CurrentHp, was.Concentration, was.TempHp, now.TempHp,
            was.DeathSuccesses, was.DeathFailures, now.DeathSuccesses, now.DeathFailures,
            now.Conditions.Any(t => t.Condition == Condition.Prone) && !was.Conditions.Any(t => t.Condition == Condition.Prone));
    }

    private static (FightRefusal, FightChanged?) DecideUndoHp(FightState state, HpStep step)
    {
        if (Find(state, step.FighterId) is not { } f) return (FightRefusal.Invalid, null);
        // Someone else's later hit or heal is never wiped out.
        if (f.CurrentHp != step.After || f.TempHp != step.TempAfter
            || f.DeathSuccesses != step.DeathSuccessesAfter || f.DeathFailures != step.DeathFailuresAfter)
            return (FightRefusal.HpChanged, null);

        var hp = Math.Max(0, step.Before);
        if (f.MaxHp > 0) hp = Math.Min(hp, f.MaxHp); // lowered since the hit
        // Given back only when the hit itself ended it (a drop to 0) and the fighter could hold it again.
        var concentration = step.After == 0 && f.Concentration is null && !f.Conditions.Any(t => EndsConcentration(t.Condition))
            ? step.ConcentrationBefore
            : f.Concentration;
        // A heal from 0 taken back leaves a fighter at 0, who concentrates on nothing.
        var (refusal, change) = Changed(f, f with
        {
            CurrentHp = hp,
            TempHp = Math.Max(0, step.TempBefore),
            Concentration = hp == 0 ? null : concentration,
            DeathSuccesses = step.DeathSuccessesBefore,
            DeathFailures = step.DeathFailuresBefore,
            Conditions = step.ProneAdded ? f.Conditions.Where(t => t.Condition != Condition.Prone).ToList() : f.Conditions,
        });

        // The hit's lines go too. A number is used again once dropped, so only this fighter's lines are.
        var dropped = (state.Lines ?? [])
            .Where(l => l.Who?.Id == f.Id && step.Lines?.Contains(l.Seq) == true)
            .Select(l => l.Seq)
            .ToList();
        return dropped.Count == 0
            ? (refusal, change)
            : (refusal, (change ?? new FightChanged(null, null, null, null)) with { Dropped = dropped });
    }

    private static (FightRefusal, FightChanged?) DecideSetMaxHp(FightState state, SetMaxHp c)
    {
        if (Find(state, c.FighterId) is not { } f) return (FightRefusal.Invalid, null);
        var max = Math.Max(0, c.MaxHp);
        // A freshly drafted fighter (max 0) starts at full; otherwise the current HP never stays above the new maximum.
        var current = f.MaxHp == 0 ? max : Math.Min(f.CurrentHp, max);
        // From here the maximum is the DM's: exhaustion no longer changes it.
        var after = f with { MaxHp = max, CurrentHp = current, HeroMaxHp = null };
        // Above 0, or without a maximum, there are no death saves.
        return Changed(f, current > 0 || max == 0 ? WithoutDeathSaves(after) : after);
    }

    // The change says whether the touched condition is now on the fighter; one that ends concentration then ends it.
    private static (FightRefusal, FightChanged?) DecideConditions(
        FightState state, long fighterId, Condition touched, Func<List<ConditionTimer>, bool> change)
    {
        if (Find(state, fighterId) is not { } f) return (FightRefusal.Invalid, null);
        var timers = f.Conditions.ToList();
        var present = change(timers);
        var concentration = present && EndsConcentration(touched) ? null : f.Concentration;
        return Changed(f, f with { Conditions = timers, Concentration = concentration });
    }

    private static (FightRefusal, FightChanged?) DecideConcentration(FightState state, FightCaller caller, SetConcentration c)
    {
        if (Find(state, c.FighterId) is not { } f) return (Unknown(caller), null);
        if (!MaySetConcentration(caller, f)) return (FightRefusal.NotAllowed, null);
        var spell = string.IsNullOrWhiteSpace(c.Spell) ? null : c.Spell.Trim();
        if (spell is { Length: > MaxConcentrationLength } || HasNul(spell)) return (FightRefusal.Invalid, null);
        return Changed(f, f with { Concentration = spell });
    }

    private static (FightRefusal, FightChanged?) DecideField(FightState state, long fighterId, Func<Fighter, Fighter> change) =>
        Find(state, fighterId) is { } f ? Changed(f, change(f)) : (FightRefusal.Invalid, null);

    private static (FightRefusal, FightChanged?) DecidePlayerName(FightState state, SetPlayerName c)
    {
        var name = string.IsNullOrWhiteSpace(c.Name) ? null : c.Name.Trim();
        if (name is { Length: > MaxPlayerNameLength } || HasNul(name)) return (FightRefusal.Invalid, null);
        return DecideField(state, c.FighterId, f => f with { PlayerName = name });
    }

    // Postgres cannot store U+0000; accepted here it would keep the fight's rows, and so its end, from ever being written.
    private static bool HasNul(string? text) => text?.Contains('\0') == true;

    private static (FightRefusal, FightChanged?) DecideRemove(FightState state, RemoveFighter c)
    {
        if (Find(state, c.FighterId) is null) return (FightRefusal.Invalid, null);

        FightTurn? turn = null;
        List<Fighter>? ticked = null;
        if (state.CurrentTurnId == c.FighterId)
        {
            // The turn moves to the next fighter who takes one; past the last one a new round starts, as when the turn is
            // passed. The only fighter leaves nobody.
            var ordered = CombatantOrder.Sort(state.Fighters);
            var at = ordered.ToList().FindIndex(f => f.Id == c.FighterId);
            var others = ordered.Where(f => f.Id != c.FighterId).ToList();
            if (others.Count == 0)
            {
                turn = new FightTurn(state.Round, null, state.FirstTurnPassed);
            }
            else
            {
                // Without the removed fighter, the one after it stands at its place.
                var (next, wrapped) = NextStanding(others, at - 1);
                if (wrapped) ticked = TickConditions(others);
                turn = new FightTurn(wrapped ? state.Round + 1 : state.Round, others[next].Id, wrapped || state.FirstTurnPassed);
            }
        }
        return (FightRefusal.None, new FightChanged(ticked is { Count: > 0 } ? ticked : null, [c.FighterId], turn, null));
    }

    private static (FightRefusal, FightChanged?) DecideMove(FightState state, MoveFighter c)
    {
        var ordered = CombatantOrder.Sort(state.Fighters).ToList();
        var at = ordered.FindIndex(f => f.Id == c.FighterId);
        if (at < 0) return (FightRefusal.Invalid, null);

        var neighborAt = c.Up ? at - 1 : at + 1;
        if (neighborAt < 0 || neighborAt >= ordered.Count) return Unchanged;

        var target = ordered[at];
        var neighbor = ordered[neighborAt];
        if (!CombatantOrder.AreTied(target, neighbor)) return Unchanged; // only genuine ties swap

        return (FightRefusal.None, new FightChanged(
            [target with { AddedOrder = neighbor.AddedOrder }, neighbor with { AddedOrder = target.AddedOrder }],
            null, null, null));
    }

    private static (FightRefusal, FightChanged?) DecideNextTurn(FightState state) =>
        Advance(state) is { } change ? (FightRefusal.None, change) : Unchanged;

    private static (FightRefusal, FightChanged?) DecideEndMyTurn(FightState state, FightCaller caller, EndMyTurn c)
    {
        if (Find(state, c.FighterId) is not { } f) return (Unknown(caller), null);
        if (!OwnsFighter(caller, f)) return (FightRefusal.NotAllowed, null);
        if (!MayEndTurn(state, caller, f) || c.Round != state.Round) return (FightRefusal.NotYourTurn, null);
        return Advance(state) is { } change ? (FightRefusal.None, change) : Unchanged;
    }

    /// <summary>A monster at 0 HP gets no turn, nor a hero with three failed death saves. A player at 0 does (death
    /// saves), and so does a monster whose HP was never set.</summary>
    private static bool SkipsTurn(Fighter f) =>
        f is { IsPlayer: false, MaxHp: > 0, CurrentHp: 0 }
        || (HasDeathSaves(f) && f is { CurrentHp: 0, DeathFailures: >= DeathSaveLimit });

    // The first fighter after "at" (-1: from the top) who takes a turn, going round once and back to "at" itself last;
    // Wrapped says the end of the order was passed. When nobody takes one, it is simply the next in order.
    private static (int Next, bool Wrapped) NextStanding(IReadOnlyList<Fighter> ordered, int at)
    {
        for (var step = 1; step <= ordered.Count; step++)
        {
            var i = at + step;
            if (!SkipsTurn(ordered[i % ordered.Count])) return (i % ordered.Count, i >= ordered.Count);
        }
        return ((at + 1) % ordered.Count, at + 1 >= ordered.Count);
    }

    // One pass of the turn, shared by the DM's next turn and a player's end turn. A tracked fighter that no longer exists
    // re-anchors to the top without a new round. A new round ticks every timed condition and drops the ones that reach 0.
    private static FightChanged? Advance(FightState state)
    {
        if (state.Fighters.Count == 0) return null;
        var ordered = CombatantOrder.Sort(state.Fighters);
        var currentId = state.CurrentTurnId ?? ordered[0].Id;

        var at = -1;
        for (var i = 0; i < ordered.Count; i++)
            if (ordered[i].Id == currentId) { at = i; break; }

        var (next, wrapped) = NextStanding(ordered, at);
        var round = state.Round;
        List<Fighter>? ticked = null;
        if (wrapped)
        {
            round++;
            ticked = TickConditions(state.Fighters);
        }
        return new FightChanged(ticked is { Count: > 0 } ? ticked : null, null, new FightTurn(round, ordered[next].Id, true), null);
    }

    // A new round: every timed condition loses a round, and the ones that reach 0 are gone.
    private static List<Fighter> TickConditions(IEnumerable<Fighter> fighters) =>
        fighters.Where(f => f.Conditions.Count > 0)
            .Select(f => f with
            {
                Conditions = f.Conditions
                    .Select(t => t.RoundsRemaining is int r ? t with { RoundsRemaining = r - 1 } : t)
                    .Where(t => t.RoundsRemaining is null || t.RoundsRemaining > 0)
                    .ToList(),
            })
            .ToList();
}