using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>
/// The rating of the encounter being built, recomputed on every change: the XP totals, the 2014 group multiplier
/// (1.0 in 2024), the band, the party's band boundaries and the room left to the target band. Every number comes from
/// <see cref="EncounterMath"/> through <see cref="EncounterAssessor"/>.
/// </summary>
public sealed record LiveRating(
    Difficulty Band,
    int TotalXp,
    double Multiplier,
    int AdjustedXp,
    IReadOnlyList<BandBoundary> Boundaries,
    Difficulty Target,
    int XpToTarget,
    string RoomText,
    EncounterAssessment Assessment)
{
    private static readonly EncounterAssessor Assessor = new();

    /// <param name="party">One level per hero.</param>
    /// <param name="target">The band the builder is aiming for (Deadly counts as Hard in 2024, which has no Deadly).</param>
    public static LiveRating Compute(IReadOnlyList<int> party, IReadOnlyList<MonsterRef> monsters, DndVersion ed, Difficulty target)
    {
        var a = Assessor.Assess(party, monsters, ed);
        var multiplier = EncounterMath.Multiplier(monsters.Count, party.Count, ed);
        var effective = ed == DndVersion.Edition2024 && target == Difficulty.Deadly ? Difficulty.Hard : target;
        var boundary = a.Boundaries.FirstOrDefault(b => b.Band == effective);
        // The least total that rates as the target: 2014 has it as the band's start; in 2024 it is one XP over the
        // budget below (the first band starts with any monster).
        var least = boundary?.MinXp
            ?? (a.Boundaries.LastOrDefault(b => b.Band < effective) is { } below ? below.Xp + 1 : 0);
        var left = boundary is null ? 0 : Math.Max(0, least - a.AdjustedXp);
        var max = boundary?.MaxXp;
        // Over the target's own 2024 budget; always 0 in 2014.
        var overTarget = max is { } cap ? Math.Max(0, a.AdjustedXp - cap) : 0;
        string Name(Difficulty band) => DifficultyNames.Of(band, ed);
        var reached = max is { } limit && limit > a.AdjustedXp
            ? $"{Name(effective)} reached · room for {limit - a.AdjustedXp} XP"
            : $"{Name(effective)} reached";
        var over = a.XpOverBudget is { } x ? $"{x} XP over the {Name(a.Boundaries[^1].Band)} budget" : null;
        var text = monsters.Count == 0
            ? "Add a monster to rate the encounter."
            : left > 0
                ? $"+{left} XP to {Name(effective)}"
                : a.Difficulty > effective
                    ? $"Above {Name(effective)}: already {Name(a.Difficulty)}" + (over is null ? "" : $", {over}")
                    : over ?? reached;
        return new LiveRating(a.Difficulty, a.TotalMonsterXp, multiplier, a.AdjustedXp, a.Boundaries, effective, left, text, a)
        {
            Edition = ed,
            XpOverTarget = overTarget,
        };
    }

    /// <summary>How far a 2024 encounter is over the target band's budget; always 0 in 2014.</summary>
    public int XpOverTarget { get; init; }

    /// <summary>Rated as the target band and, in 2024, within its budget.</summary>
    public bool OnTarget => Band == Target && XpOverTarget == 0;

    /// <summary>The rules year the encounter was rated by.</summary>
    public DndVersion Edition { get; init; }

    /// <summary>The rating as the page says it (<see cref="DifficultyNames"/>).</summary>
    public string BandName => DifficultyNames.Of(Band, Edition);

    /// <summary>"Easy 100 · Medium 200 · Hard 300 · Deadly 400": where each band starts for the party (2014), or
    /// "Low up to 100 · …": the most each takes (2024).</summary>
    public string BoundaryText =>
        string.Join(" · ", Boundaries.Select(b => DifficultyNames.Of(b.Band, Edition) + (b.MaxXp is { } max ? $" up to {max}" : $" {b.MinXp}")));
}
