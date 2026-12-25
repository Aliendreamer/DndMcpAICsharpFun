using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Combat.Live;

public enum HealthState { Unhurt, Hurt, Bloodied, Down }

public sealed record PlayerFighter(
    long Id, string Name, bool IsMine, bool IsPlayer, bool IsCurrent, int? Initiative, int? CurrentHp, int? MaxHp,
    int? Ac, HealthState? State, IReadOnlyList<ConditionTimer> Conditions, bool CanSetInitiative, bool CanChangeHp, bool CanEndTurn,
    string? Concentration = null, int TempHp = 0, int Exhaustion = 0,
    // Heroes only; null for monsters and typed fighters.
    int? DeathSuccesses = null, int? DeathFailures = null, bool CanRollDeathSave = false);

public sealed record PlayerFightView(string FightName, int Round, bool DmIsActing, IReadOnlyList<PlayerFighter> Fighters);

public static class PlayerFightViews
{
    /// <summary>
    /// What a player or viewer receives, whatever the caller's role (the DM's own view is the full state, not this).
    /// Hidden fighters are left out entirely, monsters show numbers only with "show everything" on, and a fighter shows the
    /// name the DM set for players.
    /// </summary>
    public static PlayerFightView For(
        FightState state, FightCaller caller, IReadOnlyDictionary<long, int>? exhaustion = null)
    {
        var currentId = FightRules.CurrentId(state);
        var dmIsActing = state.Fighters.Any(f => f.Hidden && f.Id == currentId);
        var fighters = CombatantOrder.Sort(state.Fighters.Where(f => !f.Hidden))
            .Select(f => Mask(state, caller, f, f.Id == currentId,
                f.HeroId is { } hero ? exhaustion?.GetValueOrDefault(hero) ?? 0 : 0))
            .ToList();
        return new PlayerFightView(state.Name, state.Round, dmIsActing, fighters);
    }

    private static PlayerFighter Mask(FightState state, FightCaller caller, Fighter f, bool isCurrent, int exhaustion)
    {
        var mine = FightRules.OwnsFighter(caller, f);
        var showNumbers = f.IsPlayer || state.ShowAll;
        return new PlayerFighter(
            f.Id,
            f.PlayerName ?? f.Name,
            mine,
            f.IsPlayer,
            isCurrent,
            f.InitiativeRoll,
            showNumbers ? f.CurrentHp : null,
            showNumbers ? f.MaxHp : null,
            state.ShowAll ? f.Ac : null,
            !f.IsPlayer ? StateOf(f.CurrentHp, f.MaxHp) : null,
            f.Conditions,
            FightRules.MaySetInitiative(state, caller, f) && mine,
            FightRules.MayChangeHp(caller, f) && mine,
            FightRules.MayEndTurn(state, caller, f),
            f.IsPlayer ? f.Concentration : null,
            showNumbers ? f.TempHp : 0,
            exhaustion,
            FightRules.HasDeathSaves(f) ? f.DeathSuccesses : null,
            FightRules.HasDeathSaves(f) ? f.DeathFailures : null,
            mine && FightRules.MayTakeDeathSave(state, f));
    }

    private static HealthState? StateOf(int currentHp, int maxHp) =>
        maxHp <= 0 ? null
        : currentHp <= 0 ? HealthState.Down
        : currentHp >= maxHp ? HealthState.Unhurt
        : (long)currentHp * 2 <= maxHp ? HealthState.Bloodied
        : HealthState.Hurt;
}