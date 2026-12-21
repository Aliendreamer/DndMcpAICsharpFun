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
        var left = boundary is null ? 0 : Math.Max(0, boundary.MinXp - a.AdjustedXp);
        var text = monsters.Count == 0
            ? "Add a monster to rate the encounter."
            : left > 0
                ? $"+{left} XP to {effective}"
                : a.Difficulty > effective
                    ? $"Above {effective}: already {a.Difficulty}"
                    : $"{effective} reached";
        return new LiveRating(a.Difficulty, a.TotalMonsterXp, multiplier, a.AdjustedXp, a.Boundaries, effective, left, text, a);
    }

    /// <summary>"Easy 100 · Medium 200 · Hard 300 · Deadly 400": where each band starts for the party.</summary>
    public string BoundaryText => string.Join(" · ", Boundaries.Select(b => $"{b.Band} {b.MinXp}"));
}
