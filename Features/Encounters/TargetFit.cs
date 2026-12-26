using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>
/// Brings an advisor proposal into the target band by changing monster counts only (the model picks monsters; the
/// app does the math). Raises a count without overshooting the target (the strongest monster first, the weakest first
/// for <see cref="GroupSize.Many"/>; at most <see cref="FewMax"/> monsters for <see cref="GroupSize.Few"/>), or lowers
/// counts while the encounter is above it. Pure.
/// </summary>
public static class TargetFit
{
    /// <summary>The most monsters a fitted proposal may hold.</summary>
    public const int MaxMonsters = 20;
    /// <summary>The most monsters "few, strong" allows.</summary>
    public const int FewMax = 2;
    /// <summary>The fewest monsters "many, weaker" asks the model for.</summary>
    public const int ManyMin = 5;
    private const int MaxSteps = 60;

    public static EncounterProposal Fit(
        EncounterProposal p, IReadOnlyList<int> party, DndVersion ed, Difficulty target, GroupSize size = GroupSize.Any)
    {
        var lines = p.Monsters.ToList();
        var rating = p.Rating;
        var goal = rating.Target;
        var changed = false;
        for (var step = 0; step < MaxSteps && !rating.OnTarget; step++)
        {
            var next = rating.Band < goal ? Raise(lines, party, ed, target, goal, size) : Lower(lines, party, ed, target, goal);
            if (next is null) break;
            (lines, rating) = next.Value;
            changed = true;
        }
        if (!changed) return p;
        var goalName = DifficultyNames.Of(goal, ed);
        var note = rating.OnTarget
            ? $"counts set by the app to reach {goalName}"
            : rating.Band == goal
                ? $"counts set by the app; still {rating.XpOverTarget} XP over the {goalName} budget"
                : $"counts set by the app; still {rating.BandName}";
        return p with { Monsters = lines, Rating = rating, ChangeTexts = [.. p.ChangeTexts, note] };
    }

    // +1 of a monster whose extra copy keeps the encounter at or below the goal band.
    private static (List<EncounterMonster>, LiveRating)? Raise(
        List<EncounterMonster> lines, IReadOnlyList<int> party, DndVersion ed, Difficulty target, Difficulty goal, GroupSize size)
    {
        if (lines.Sum(l => l.Count) >= (size == GroupSize.Few ? FewMax : MaxMonsters)) return null;
        var order = Enumerable.Range(0, lines.Count);
        order = size == GroupSize.Many ? order.OrderBy(i => lines[i].Xp) : order.OrderByDescending(i => lines[i].Xp);
        foreach (var i in order)
        {
            if (lines[i].Count >= ProposalResolver.MaxCount) continue;
            var tried = lines.ToList();
            tried[i] = tried[i] with { Count = tried[i].Count + 1 };
            var r = LiveRating.Compute(party, EncounterMonster.Flatten(tried), ed, target);
            if (r.Band <= goal && r.XpOverTarget == 0) return (tried, r);
        }
        return null;
    }

    // -1 of the strongest monster that has copies to spare and stays at or above the goal band (never below one of each).
    private static (List<EncounterMonster>, LiveRating)? Lower(
        List<EncounterMonster> lines, IReadOnlyList<int> party, DndVersion ed, Difficulty target, Difficulty goal)
    {
        foreach (var i in Enumerable.Range(0, lines.Count).OrderByDescending(i => lines[i].Xp))
        {
            if (lines[i].Count <= 1) continue;
            var tried = lines.ToList();
            tried[i] = tried[i] with { Count = tried[i].Count - 1 };
            var r = LiveRating.Compute(party, EncounterMonster.Flatten(tried), ed, target);
            if (r.Band >= goal) return (tried, r);
        }
        return null;
    }

}
