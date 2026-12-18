namespace DndMcpAICsharpFun.Features.Campaigns;

public sealed record RollLogPayload(
    string Expression,
    string Breakdown,
    int Total,
    IReadOnlyList<int> Dice,
    IReadOnlyList<int> Kept,
    string Mode,
    string? Roller = null,
    string? Purpose = null,
    IReadOnlyList<RolledDieLog>? Pool = null,
    int? Bonus = null,
    bool BonusUnknown = false,
    bool Rerolled = false,
    long? HeroId = null);

/// <summary>One die of a table roll in the log; <c>Kept</c> is false for the d20 that advantage or disadvantage dropped.</summary>
public sealed record RolledDieLog(int Size, int Face, bool Kept);

public sealed record EncounterMonsterLog(string Id, string Name, double Cr, int Xp);

public sealed record EncounterLogPayload(
    string Difficulty,
    int TotalXp,
    int AdjustedXp,
    IReadOnlyList<int> PartyLevels,
    IReadOnlyList<EncounterMonsterLog> Monsters,
    bool FullyMatched,
    string? Note);


/// <summary>One fighter in an ended fight's log. HP is null for a monster (players never see its numbers); old entries carry numbers.</summary>
public sealed record CombatCombatantLog(string Name, bool IsPlayer, int? InitiativeRoll, int? CurrentHp, int? MaxHp);

public sealed record CombatLogPayload(
    string CombatName,
    string Edition,
    int Rounds,
    IReadOnlyList<CombatCombatantLog> Combatants);