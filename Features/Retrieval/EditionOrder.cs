using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Retrieval;

/// <summary>Edition helpers: the year a <see cref="DndVersion"/> is shown as, and parsing it back.</summary>
public static class EditionOrder
{
    /// <summary>"2014" or "2024".</summary>
    public static string Year(DndVersion edition) => edition == DndVersion.Edition2024 ? "2024" : "2014";

    /// <summary>Accepts "2014", "2024", "Edition2014", "Edition2024" in any case; null otherwise.</summary>
    public static DndVersion? Parse(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "2014" or "edition2014" => DndVersion.Edition2014,
        "2024" or "edition2024" => DndVersion.Edition2024,
        _ => null,
    };

    /// <summary>
    /// Puts hits of the preferred edition (or of unknown edition) ahead of the other edition, keeping relevance
    /// order inside each group. Lore hits keep their positions: places, gods and history hold for both editions.
    /// </summary>
    public static IReadOnlyList<T> Prefer<T>(
        IReadOnlyList<T> hits, DndVersion preferred, Func<T, DndVersion?> edition, Func<T, bool> isLore)
    {
        var rules = hits.Where(h => !isLore(h)).ToList();
        var ordered = rules.Where(h => edition(h) is null || edition(h) == preferred)
            .Concat(rules.Where(h => edition(h) is { } e && e != preferred))
            .GetEnumerator();
        var result = new List<T>(hits.Count);
        foreach (var hit in hits)
        {
            if (isLore(hit)) result.Add(hit);
            else { ordered.MoveNext(); result.Add(ordered.Current); }
        }
        return result;
    }

    /// <summary>"[2014] text"; the text unchanged when the edition is unknown.</summary>
    public static string Tag(DndVersion? edition, string? text) =>
        edition is { } e ? $"[{Year(e)}] {text}" : text ?? string.Empty;
}
