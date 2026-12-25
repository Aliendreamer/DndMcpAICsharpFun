namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>A request to change the running fight. Closed: a new one does not build until <see cref="FightRules"/> decides it.</summary>
public closed record FightCommand;

public sealed record SetInitiative(long FighterId, int? Roll) : FightCommand;

/// <summary>Hit (negative) or heal (positive), added to the HP the fight holds now.</summary>
public sealed record AdjustHp(long FighterId, int Delta) : FightCommand;

/// <summary>Temporary hit points for a hero's fighter (the DM, or its player); the larger of the old and new number counts.</summary>
public sealed record GainTempHp(long FighterId, int Amount) : FightCommand;

/// <summary>Takes a hit or heal back (DM only); refused once the fighter's HP is no longer what that step left.</summary>
public sealed record UndoHp(HpStep Step) : FightCommand;

public sealed record SetMaxHp(long FighterId, int MaxHp) : FightCommand;

public sealed record ToggleCondition(long FighterId, Condition Condition) : FightCommand;

public sealed record SetConditionRounds(long FighterId, Condition Condition, int? Rounds) : FightCommand;

public sealed record RemoveFighter(long FighterId) : FightCommand;

public sealed record MoveFighter(long FighterId, bool Up) : FightCommand;

/// <summary>The DM passes the turn.</summary>
public sealed record NextTurn : FightCommand;

/// <summary>A player passes their own fighter's turn; names the round so a late or repeated press does nothing.</summary>
public sealed record EndMyTurn(long FighterId, int Round) : FightCommand;

public sealed record SetPlayerName(long FighterId, string? Name) : FightCommand;

public sealed record SetHidden(long FighterId, bool Hidden) : FightCommand;

/// <summary>The spell the fighter concentrates on; null or blank ends it.</summary>
public sealed record SetConcentration(long FighterId, string? Spell) : FightCommand;

public sealed record SetShowAll(bool On) : FightCommand;

/// <summary>Reserves this turn's death save of a hero at 0 hit points (the DM, or its player). No dice here.</summary>
public sealed record TakeDeathSave(long FighterId) : FightCommand;

/// <summary>Applies what the server rolled for the reserved death save: the die's face and the total with bonuses.</summary>
public sealed record CountDeathSave(long FighterId, int Face, int Total) : FightCommand;

/// <summary>The DM corrects a hero's death saves; three successes are stable. A null count stays as the fight holds it.</summary>
public sealed record SetDeathSaves(long FighterId, int? Successes, int? Failures) : FightCommand;

/// <summary>The DM adds one failure to what the fight holds now.</summary>
public sealed record AddDeathFailure(long FighterId) : FightCommand;