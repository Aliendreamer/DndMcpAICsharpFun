using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Cosmere.Play;
using DndMcpAICsharpFun.Features.Dice;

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
    long? HeroId = null,
    IReadOnlyList<BuffDieLog>? Buffs = null,
    // The hero's exhaustion when it changed this roll: the level, what 2024 took off the total (not part of Bonus), and
    // whether 2014's disadvantage cancelled the player's advantage.
    int? Exhaustion = null,
    int ExhaustionPenalty = 0,
    bool AdvantageCancelled = false,
    // The hero's conditions that changed this roll, by what they did; any in FailsFrom means no dice were rolled.
    // ConditionsUnknown: the hero's fight did not answer, so the roll was made without them.
    [property: JsonConverter(typeof(ConditionNamesConverter))] IReadOnlyList<Condition>? AdvantageFrom = null,
    [property: JsonConverter(typeof(ConditionNamesConverter))] IReadOnlyList<Condition>? DisadvantageFrom = null,
    [property: JsonConverter(typeof(ConditionNamesConverter))] IReadOnlyList<Condition>? FailsFrom = null,
    bool ConditionsUnknown = false,
    // The 2014 variant Encumbrance gave this roll disadvantage.
    bool HeavyLoad = false,
    // Typed into a pasted story: a total with no dice behind it.
    bool FromStory = false,
    // The names of the Bastion boons that gave this roll advantage.
    IReadOnlyList<string>? AdvantageFromBoons = null,
    // A test of a Cosmere campaign, with what is still to be chosen or spent; the fields above repeat it for the log.
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] TestRoll? Test = null);

/// <summary>One die of a table roll in the log; <c>Kept</c> is false for the d20 that advantage or disadvantage dropped.</summary>
public sealed record RolledDieLog(int Size, int Face, bool Kept);

/// <summary>One buff die of a table roll (Bless, Bane, Hex, Hunter's Mark) with its face; a reroll reads it to know the buffs.</summary>
public sealed record BuffDieLog([property: JsonConverter(typeof(JsonStringEnumConverter))] RollBuff Buff, int Face);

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
    IReadOnlyList<CombatCombatantLog> Combatants,
    // What happened, as every member may read it; null in old entries and for a fight without any.
    IReadOnlyList<CombatRoundLog>? RoundLog = null,
    bool FromStory = false);

/// <summary>One round of an ended fight, in words that hold no secret.</summary>
public sealed record CombatRoundLog(int Round, IReadOnlyList<string> Lines);