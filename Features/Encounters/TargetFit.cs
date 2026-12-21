using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>
/// Brings an advisor proposal into the target band by changing monster counts only (the model picks monsters; the
/// app does the math). Raises the count of the strongest monster that does not overshoot the target, or lowers counts
/// while the encounter is above it. Pure.
/// </summary>
public static partial class TargetFit
{
    /// <summary>The most monsters a fitted proposal may hold.</summary>
    public const int MaxMonsters = 20;
    private const int MaxSteps = 60;

    public static EncounterProposal Fit(EncounterProposal p, IReadOnlyList<int> party, DndVersion ed, Difficulty target)
    {
        var lines = p.Monsters.ToList();
        var rating = p.Rating;
        var goal = rating.Target;
        var changed = false;
        for (var step = 0; step < MaxSteps && rating.Band != goal; step++)
        {
            var next = rating.Band < goal ? Raise(lines, party, ed, target, goal) : Lower(lines, party, ed, target, goal);
            if (next is null) break;
            (lines, rating) = next.Value;
            changed = true;
        }
        if (!changed) return p;
        var note = rating.Band == goal
            ? $"counts set by the app to reach {goal}"
            : $"counts set by the app; still {rating.Band}";
        return p with { Monsters = lines, Rating = rating, ChangeTexts = [.. p.ChangeTexts, note] };
    }

    // +1 of the strongest monster whose extra copy keeps the encounter at or below the goal band.
    private static (List<EncounterMonster>, LiveRating)? Raise(
        List<EncounterMonster> lines, IReadOnlyList<int> party, DndVersion ed, Difficulty target, Difficulty goal)
    {
        if (lines.Sum(l => l.Count) >= MaxMonsters) return null;
        foreach (var i in Enumerable.Range(0, lines.Count).OrderByDescending(i => lines[i].Xp))
        {
            if (lines[i].Count >= ProposalResolver.MaxCount) continue;
            var tried = lines.ToList();
            tried[i] = tried[i] with { Count = tried[i].Count + 1 };
            var r = LiveRating.Compute(party, EncounterMonster.Flatten(tried), ed, target);
            if (r.Band <= goal) return (tried, r);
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

    /// <summary>
    /// The difficulty a request names ("make it deadly", "a hard fight", 2024's low/moderate/high), the last one
    /// mentioned; null when it names none. 2024 has no Deadly: it reads as Hard (High).
    /// </summary>
    public static Difficulty? FromRequest(string? request, DndVersion ed)
    {
        if (string.IsNullOrWhiteSpace(request)) return null;
        Difficulty? found = null;
        foreach (Match m in DifficultyWord().Matches(request))
        {
            found = m.Value.ToLowerInvariant() switch
            {
                "easy" or "low" => Difficulty.Easy,
                "medium" or "moderate" => Difficulty.Medium,
                "hard" or "high" or "tough" => Difficulty.Hard,
                _ => ed == DndVersion.Edition2024 ? Difficulty.Hard : Difficulty.Deadly,
            };
        }
        return found;
    }

    [GeneratedRegex(@"\b(easy|low|medium|moderate|hard|high|tough|deadly|lethal)\b", RegexOptions.IgnoreCase)]
    private static partial Regex DifficultyWord();
}
