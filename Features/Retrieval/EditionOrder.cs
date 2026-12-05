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

    /// <summary>The other edition keeps up to this many of the returned slots (min(2, max(1, topK / 3))).</summary>
    public const int OtherEditionSlots = 2;

    /// <summary>
    /// The first <paramref name="topK"/> hits with the preferred edition (or unknown edition) ahead. The other
    /// edition keeps up to <see cref="OtherEditionSlots"/> of the slots, its best hits in relevance order after the
    /// preferred ones; when it has fewer hits the preferred edition takes the rest. Lore hits keep their
    /// positions but are ordered by edition among themselves (preferred or unknown first), with no reservation.
    /// </summary>
    public static IReadOnlyList<T> Prefer<T>(
        IReadOnlyList<T> hits, DndVersion preferred, Func<T, DndVersion?> edition, Func<T, bool> isLore, int topK)
    {
        var preferredHits = new List<T>();
        var otherHits = new List<T>();
        foreach (var hit in hits.Where(h => !isLore(h)))
        {
            var e = edition(hit);
            if (e is null || e == preferred) preferredHits.Add(hit);
            else otherHits.Add(hit);
        }

        var slots = hits.Take(topK).Count(h => !isLore(h));
        var reserved = Math.Min(Math.Min(OtherEditionSlots, Math.Max(1, topK / 3)), Math.Min(otherHits.Count, slots));
        var sequence = preferredHits.Take(slots - reserved)
            .Concat(otherHits)
            .Concat(preferredHits.Skip(slots - reserved))
            .ToList();

        // Lore keeps the slots Lore held, filled preferred-edition (or unknown) first, relevance order within each.
        var loreHits = hits.Where(isLore).ToList();
        var loreSequence = loreHits.Where(h => edition(h) is null || edition(h) == preferred)
            .Concat(loreHits.Where(h => edition(h) is { } e && e != preferred))
            .ToList();

        var result = new List<T>(hits.Count);
        var next = 0;
        var nextLore = 0;
        foreach (var hit in hits)
            result.Add(isLore(hit) ? loreSequence[nextLore++] : sequence[next++]);
        return result.Take(topK).ToList();
    }

    /// <summary>"[2014] text"; the text unchanged when the edition is unknown.</summary>
    public static string Tag(DndVersion? edition, string? text) =>
        edition is { } e ? $"[{Year(e)}] {text}" : text ?? string.Empty;
}
