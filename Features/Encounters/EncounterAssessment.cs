using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>
/// A single monster's identity and XP contribution to an encounter, as evaluated by
/// <see cref="EncounterAssessor"/>.
/// </summary>
public sealed record MonsterRef(string Id, string Name, double Cr, int Xp, int InitiativeModifier = 0, int AverageHp = 0, string? HpFormula = null, [property: JsonIgnore] int? Ac = null, [property: JsonIgnore] IReadOnlyList<string>? Environments = null, [property: JsonIgnore] string? CreatureType = null);

/// <summary>
/// Where <see cref="Band"/> lies for a specific party. 2014 has <see cref="MinXp"/>: the least total monster XP (after the
/// multiplier) that reaches it. 2024 has <see cref="MaxXp"/>: the band's budget, the most (raw) XP it takes.
/// </summary>
public sealed record BandBoundary(
    Difficulty Band,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? MinXp,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? MaxXp = null)
{
    /// <summary>The party's table number for the band, whichever end it is.</summary>
    [JsonIgnore]
    public int Xp => MinXp ?? MaxXp!.Value;
}

/// <summary>
/// The result of rating a party+monster list encounter: its difficulty, XP totals, the party's
/// band boundaries (so a caller can say "Deadly starts at N", or in 2024 "up to N XP"), and the monsters assessed.
/// <see cref="XpOverBudget"/> is set only for a 2024 encounter above the High budget.
/// </summary>
public sealed record EncounterAssessment(
    Difficulty Difficulty,
    int TotalMonsterXp,
    int AdjustedXp,
    IReadOnlyList<BandBoundary> Boundaries,
    IReadOnlyList<MonsterRef> Monsters,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? XpOverBudget = null);