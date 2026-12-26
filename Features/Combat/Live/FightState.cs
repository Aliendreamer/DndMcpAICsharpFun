using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>One participant of the running fight, as the fight holds it (the real values, before any masking for players).</summary>
public sealed record Fighter(
    long Id, long? HeroId, long? HeroOwnerId, string Name, string? PlayerName, bool Hidden, bool IsPlayer,
    int? InitiativeRoll, int InitiativeModifier, int MaxHp, int CurrentHp, int? Ac,
    IReadOnlyList<ConditionTimer> Conditions, int AddedOrder, string? Concentration = null, int TempHp = 0,
    int? HeroMaxHp = null, int DeathSuccesses = 0, int DeathFailures = 0, int? DeathSaveRound = null,
    // A save taken in DeathSaveRound that is not counted yet. No column: it is journaled, and a fight that comes back
    // from its rows has lost the roll (the DM corrects the counts).
    bool DeathSavePending = false);

/// <summary>
/// The whole running fight. The collections do not compare by content under record equality, so compare their contents.
/// <paramref name="RemovedIds"/> remembers removed fighters so a later sync or restart does not bring them back.
/// </summary>
public sealed record FightState(
    long CombatId, long CampaignId, string Name, DndVersion Edition, int Round, long? CurrentTurnId,
    bool FirstTurnPassed, bool ShowAll, IReadOnlyList<Fighter> Fighters, IReadOnlySet<long> RemovedIds,
    long? CampaignEncounterId = null,
    // What happened in each round, with the DM's values. Null: a fight that began before lines were kept and had none
    // since. Never part of what players get.
    IReadOnlyList<FightLine>? Lines = null);

/// <summary>The turn marker after a pass or a removal.</summary>
public sealed record FightTurn(int Round, long? CurrentTurnId, bool FirstTurnPassed);

/// <summary>
/// What a command changed, as results and not intents: null means unchanged. A command stores at most one of these.
/// <paramref name="Set"/> holds whole fighters (replaced by id, or added); <paramref name="Removed"/> holds ids.
/// </summary>
public sealed record FightChanged(
    IReadOnlyList<Fighter>? Set, IReadOnlyList<long>? Removed, FightTurn? Turn, bool? ShowAll,
    // Lines this change adds, and the numbers of those an undo takes back.
    IReadOnlyList<FightLine>? Lines = null, IReadOnlyList<int>? Dropped = null);

/// <summary>Who sends a command: the signed-in user and their role in the fight's campaign (null when they have none).</summary>
public sealed record FightCaller(long UserId, CampaignRole? Role);

public enum FightRefusal { None, NoFight, NotAllowed, NotYourTurn, Invalid, AlreadyRunning, LookOnly, EncounterGone, HpChanged }

/// <summary>What one hit or heal changed, enough to take it back: <see cref="UndoHp"/>.</summary>
public sealed record HpStep(
    long FighterId, int Before, int After, string? ConcentrationBefore, int TempBefore = 0, int TempAfter = 0,
    int DeathSuccessesBefore = 0, int DeathFailuresBefore = 0, int DeathSuccessesAfter = 0, int DeathFailuresAfter = 0,
    bool ProneAdded = false,
    // The numbers of the lines this step added to the fight's rounds; undo drops them.
    IReadOnlyList<int>? Lines = null);

/// <summary>The outcome of a hit or heal; <see cref="Step"/> is null when nothing changed.</summary>
public sealed record HpAdjusted(FightRefusal Refusal, HpStep? Step);