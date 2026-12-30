using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Cosmere.Fights;

/// <summary>Goes one phase on or back, from the one the page showed: pressed twice it goes once.</summary>
public sealed record MovePhase(int Round, FightPhase Phase, bool Back = false);

/// <summary>A fighter begins its turn in the phase that is open.</summary>
public sealed record TakeTurn(int Fighter);

public sealed record EndTurn(int Fighter);

/// <param name="By">Below zero gives some back.</param>
public sealed record UseActions(int Fighter, int By);

public sealed record SetReaction(int Fighter, bool Ready);

public sealed record SetSurprised(int Fighter, bool Surprised);

public sealed record SetHidden(int Fighter, bool Hidden);

public sealed record SetDefeated(int Fighter, bool Defeated);

/// <summary>Changes the health, focus or Investiture of someone the DM plays.</summary>
public sealed record ChangeNumber(int Fighter, CosmereNumber Number, int By);

/// <summary>Someone joins; those who are not heroes and share a name get numbers.</summary>
public sealed record Join(IReadOnlyList<Fighter> Fighters);

public sealed record Leave(int Fighter);

public readonly union FightStep(
    MovePhase, TakeTurn, EndTurn, UseActions, SetReaction, SetSurprised, SetHidden, SetDefeated, ChangeNumber, Join, Leave);

/// <summary>How a round goes, by the book: fast heroes, fast enemies, slow heroes, slow enemies. Pure. It counts and never
/// forbids what a talent might give; what a player may do on their own is asked apart.</summary>
public static class FightTurns
{
    public const int MostActions = 9;
    public const int MostFighters = 60;
    public const int MostLines = 300;

    private const int Phases = 4;

    public static bool IsFast(this FightPhase phase) => phase is FightPhase.FastHeroes or FightPhase.FastEnemies;

    public static bool IsHeroes(this FightPhase phase) => phase is FightPhase.FastHeroes or FightPhase.SlowHeroes;

    /// <summary>The actions of a turn that begins now.</summary>
    public static int ActionsOf(TurnNumbers turns, FightPhase phase, bool surprised) =>
        Math.Max(0, (phase.IsFast() ? turns.Fast : turns.Slow) - (surprised ? turns.Surprised : 0));

    /// <summary>Whether the fighter's turn belongs into the open phase: a boss has one in both of the enemies', and someone
    /// surprised has no fast one.</summary>
    public static bool MayAct(FightState fight, Fighter fighter) =>
        !fighter.Defeated && !(fighter.Surprised && fight.Phase.IsFast()) && fight.Phase.IsHeroes() == (fighter.Side == FightSide.Hero)
        && (fighter.IsBoss ? !fighter.HasTaken(fight.Phase.IsFast()) : fighter.Took is null or { Count: 0 });

    /// <summary>Those whose turn is still to come in this round.</summary>
    public static bool IsDone(FightState fight, Fighter fighter) =>
        fighter.IsBoss ? fighter.HasTaken(true) && fighter.HasTaken(false) : fighter.Took is { Count: > 0 };

    /// <summary>What a player may do with their own hero: its turn in the heroes' phases while nobody else has one, its
    /// actions, its reaction and the end of its turn.</summary>
    public static bool PlayerMay(FightState fight, FightStep step, IReadOnlySet<long> own)
    {
        return step switch
        {
            TakeTurn(var id) => Own(id) is { } hero && MayAct(fight, hero) && (fight.Acting is null || fight.Acting == id),
            EndTurn(var id) => Own(id) is not null && fight.Acting == id,
            UseActions(var id, _) => Own(id) is not null && fight.Acting == id,
            SetReaction(var id, _) => Own(id) is { Surprised: false },
            _ => false,
        };
        Fighter? Own(int id) => fight.Fighters.FirstOrDefault(f => f.Id == id && f.HeroId is { } hero && own.Contains(hero));
    }

    /// <returns>The fight after the step; the same one when there is nothing to change.</returns>
    public static FightState Apply(FightState fight, FightStep step) => step switch
    {
        MovePhase move => Move(fight, move),
        TakeTurn(var id) => Take(fight, id),
        EndTurn(var id) => fight.Acting == id ? End(fight) : fight,
        UseActions(var id, var by) => Change(fight, id, f => f with { Actions = Math.Clamp(f.Actions - by, 0, MostActions) }),
        SetReaction(var id, var ready) => Change(fight, id, f => f with { Reaction = ready }),
        SetSurprised(var id, var surprised) => Change(fight, id, f => f with { Surprised = surprised, Reaction = !surprised }),
        SetHidden(var id, var hidden) => Hide(fight, id, hidden),
        SetDefeated(var id, var defeated) => Defeat(fight, id, defeated),
        ChangeNumber(var id, var number, var by) => Number(fight, id, number, by),
        Join(var fighters) => Add(fight, fighters),
        Leave(var id) => fight with { Acting = fight.Acting == id ? null : fight.Acting, Fighters = [.. fight.Fighters.Where(f => f.Id != id)] },
    };

    private static FightState Move(FightState fight, MovePhase move)
    {
        if ((fight.Round, fight.Phase) != (move.Round, move.Phase)) return fight;
        fight = End(fight);
        if (move.Back)
        {
            // Not past the round's start: who acted before it is no longer known.
            return fight.Phase == FightPhase.FastHeroes ? fight : fight with { Phase = fight.Phase - 1 };
        }

        return (int)fight.Phase + 1 < Phases
            ? fight with { Phase = fight.Phase + 1 }
            : fight with
            {
                Round = fight.Round + 1,
                Phase = FightPhase.FastHeroes,
                Fighters = [.. fight.Fighters.Select(f => f with { Took = null })],
            };
    }

    private static FightState Take(FightState fight, int id)
    {
        if (fight.Acting == id || fight.Fighters.FirstOrDefault(f => f.Id == id) is not { Defeated: false } fighter) return fight;
        var fast = fight.Phase.IsFast();
        return Change(End(fight), id, f => f with
        {
            Took = [.. fighter.Took ?? [], new TurnTaken(fast)],
            Actions = ActionsOf(fight.Turns, fight.Phase, f.Surprised),
            Reaction = !f.Surprised,
        }) with
        { Acting = id };
    }

    // What is left of the actions is lost, and surprise ends with the first turn.
    private static FightState End(FightState fight) => fight.Acting is not { } id
        ? fight
        : Change(fight, id, f => f with { Actions = 0, Surprised = false }) with { Acting = null };

    private static FightState Defeat(FightState fight, int id, bool defeated)
    {
        if (fight.Fighters.FirstOrDefault(f => f.Id == id) is not { } fighter || fighter.Side == FightSide.Hero || fighter.Defeated == defeated)
            return fight;
        if (defeated && fight.Acting == id) fight = End(fight);
        fight = Change(fight, id, f => f with { Defeated = defeated });
        return Say(fight, defeated ? $"{fighter.Name} is defeated." : $"{fighter.Name} is back in the fight.", fighter.Hidden);
    }

    private static FightState Number(FightState fight, int id, CosmereNumber number, int by)
    {
        if (fight.Fighters.FirstOrDefault(f => f.Id == id) is not { Foe: { } foe }) return fight;
        var changed = number switch
        {
            CosmereNumber.Health => foe with { Health = Within(foe.Health, foe.MostHealth) },
            CosmereNumber.Focus => foe with { Focus = Within(foe.Focus, foe.MostFocus) },
            CosmereNumber.Investiture => foe with { Investiture = Within(foe.Investiture, foe.MostInvestiture) },
            _ => foe,
        };
        fight = Change(fight, id, f => f with { Foe = changed });
        // The book defeats a minion at its first injury; about everyone else the DM decides.
        return changed is { Health: 0, Role: AdversaryRole.Minion } && foe.Health > 0 ? Defeat(fight, id, true) : fight;
        int Within(int now, int most) => Math.Clamp(now + by, 0, most);
    }

    private static FightState Add(FightState fight, IReadOnlyList<Fighter> joining)
    {
        var next = fight.NextId;
        var here = fight.Fighters.Select(f => f.HeroId).OfType<long>().ToHashSet();
        var added = joining.Where(f => f.HeroId is not { } hero || here.Add(hero)).Take(MostFighters - fight.Fighters.Count)
            .Select(f => Entering(f) with { Id = next++ }).ToList();
        return added.Count == 0 ? fight : fight with { NextId = next, Fighters = Numbered([.. fight.Fighters, .. added]) };
    }

    /// <summary>"Wolf" twice becomes "Wolf 1" and "Wolf 2"; a number once given stays. One that was hidden from the start
    /// counts for no name the players see, or a number would give it away: it has a name for the DMs until it is shown.</summary>
    public static IReadOnlyList<Fighter> Numbered(IEnumerable<Fighter> fighters)
    {
        List<Fighter> all = [.. fighters];
        var used = all.Where(f => f.Kind is null).Select(f => f.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var twice = all.Where(f => f is { HeroId: null, Kind: null }).GroupBy(f => f.Name, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() > 1 || used.Contains($"{g.Key} 1")).Select(g => g.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < all.Count; i++)
        {
            if (all[i] is { HeroId: null, Kind: null, Hidden: false } f && twice.Contains(f.Name)) all[i] = f with { Name = Free(f.Name, n => $"{f.Name} {n}") };
        }

        used.UnionWith(all.Select(f => f.Name));
        for (var i = 0; i < all.Count; i++)
        {
            if (all[i] is { Kind: { } kind } f && f.Name == kind
                && all.Exists(o => o.Id != f.Id && (o.Kind ?? o.Name).StartsWith(kind, StringComparison.OrdinalIgnoreCase)))
                all[i] = f with { Name = Free(kind, n => $"{kind} (hidden {n})") };
        }

        return Seated(all);

        string Free(string name, Func<int, string> numbered)
        {
            var number = 1;
            while (!used.Add(numbered(number))) number++;
            return numbered(number);
        }
    }

    /// <summary>Gives each fighter the players see a place to wait on the map, the first free one of its side. It stays, so
    /// nobody moves when another is shown or joins, and a hidden one takes none, so no gap tells of it.</summary>
    public static IReadOnlyList<Fighter> Seated(IReadOnlyList<Fighter> fighters)
    {
        List<Fighter> all = [.. fighters];
        for (var i = 0; i < all.Count; i++)
        {
            if (all[i] is not { Slot: null, Hidden: false } f) continue;
            var taken = all.Where(o => (o.Side == FightSide.Hero) == (f.Side == FightSide.Hero)).Select(o => o.Slot).ToHashSet();
            var free = 0;
            while (taken.Contains(free)) free++;
            all[i] = f with { Slot = free };
        }

        return all;
    }

    public static FightState Put(FightState fight, TokenPlace place) =>
        fight.Places?.Contains(place) == true ? fight : fight with
        {
            Places = [.. (fight.Places ?? []).Where(p => (p.Map, p.Fighter) != (place.Map, place.Fighter)), place],
        };

    public static FightState Resize(FightState fight, TokenSize size) =>
        fight.Sizes?.Contains(size) == true ? fight : fight with
        {
            Sizes = [.. (fight.Sizes ?? []).Where(s => s.Map != size.Map), size],
        };

    /// <summary>One who is hidden from the start waits for its name.</summary>
    internal static Fighter Entering(Fighter f) => f.Hidden && f.HeroId is null ? f with { Kind = f.Name } : f;

    private static FightState Hide(FightState fight, int id, bool hidden)
    {
        fight = Change(fight, id, f => f.Side == FightSide.Hero ? f
            : !hidden && f.Kind is { } kind ? f with { Hidden = false, Kind = null, Name = kind } : f with { Hidden = hidden });
        return hidden ? fight : fight with { Fighters = Numbered(fight.Fighters) };
    }

    public static FightState Say(FightState fight, string text, bool secret) =>
        fight.Lines.Count >= MostLines ? fight : fight with { Lines = [.. fight.Lines, new(fight.Round, text, secret)] };

    private static FightState Change(FightState fight, int id, Func<Fighter, Fighter> change)
    {
        var at = fight.Fighters.ToList().FindIndex(f => f.Id == id);
        if (at < 0) return fight;
        var changed = change(fight.Fighters[at]);
        if (changed == fight.Fighters[at]) return fight;
        List<Fighter> all = [.. fight.Fighters];
        all[at] = changed;
        return fight with { Fighters = all };
    }
}