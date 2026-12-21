using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>One change the model asked for: add a monster, remove it (or some copies), or set its count. Names only.</summary>
public sealed record ProposedChange(string Op, string Monster, int? Count);

/// <summary>A proposal as the model wrote it, before the app checks it.</summary>
public sealed record RawProposal(string Title, string Note, IReadOnlyList<ProposedChange> Changes);

/// <summary>
/// A proposal the app checked: the changes that resolved to real monsters, the resulting list and its rating, which
/// the app computed itself. <see cref="Dropped"/> counts the changes that named an unknown monster or made no sense.
/// </summary>
public sealed record EncounterProposal(
    string Title,
    string Note,
    IReadOnlyList<string> ChangeTexts,
    IReadOnlyList<EncounterMonster> Monsters,
    LiveRating Rating,
    int Dropped);

/// <summary>
/// Turns the model's proposals into checked ones. Pure: names are matched against the current list and the filtered
/// monster list only (an unknown name is dropped, never invented), counts are clamped, and the rating comes from
/// <see cref="LiveRating"/>, never from the model.
/// </summary>
public static class ProposalResolver
{
    public const int MaxCount = 50;
    public const int MaxProposals = 3;
    private const int MaxNoteChars = 240;

    public static IReadOnlyList<EncounterProposal> Resolve(
        IReadOnlyList<RawProposal> raw,
        IReadOnlyList<EncounterMonster> current,
        IReadOnlyList<MonsterRef> pool,
        IReadOnlyList<int> party,
        DndVersion ed,
        Difficulty target)
    {
        var result = new List<EncounterProposal>();
        foreach (var p in raw)
        {
            var lines = current.ToList();
            var texts = new List<string>();
            var dropped = 0;
            foreach (var c in p.Changes)
            {
                var text = Apply(c, lines, pool);
                if (text is null) dropped++;
                else texts.Add(text);
            }

            if (texts.Count == 0 || lines.Count == 0) continue;
            if (Same(lines, current)) continue;
            if (result.Any(r => Same(r.Monsters, lines))) continue;

            var rating = LiveRating.Compute(party, EncounterMonster.Flatten(lines), ed, target);
            var note = (p.Note ?? "").Trim();
            if (note.Length > MaxNoteChars) note = note[..MaxNoteChars].TrimEnd() + "…";
            var title = string.IsNullOrWhiteSpace(p.Title) ? $"Option {result.Count + 1}" : p.Title.Trim();
            result.Add(new EncounterProposal(title.Length > 60 ? title[..60] : title, note, texts, lines, rating, dropped));
            if (result.Count == MaxProposals) break;
        }
        return result;
    }

    /// <summary>Applies one change to <paramref name="lines"/>; returns what it did, or null when it was dropped.</summary>
    private static string? Apply(ProposedChange c, List<EncounterMonster> lines, IReadOnlyList<MonsterRef> pool)
    {
        var name = (c.Monster ?? "").Trim();
        if (name.Length == 0) return null;
        var op = (c.Op ?? "").Trim().ToLowerInvariant();
        var inList = lines.FindIndex(l => Matches(l.Name, name));

        switch (op)
        {
            case "add":
            {
                var n = Math.Clamp(c.Count ?? 1, 1, MaxCount);
                if (inList >= 0)
                {
                    var l = lines[inList];
                    var total = Math.Min(MaxCount, l.Count + n);
                    if (total == l.Count) return null;
                    lines[inList] = l with { Count = total };
                    return $"+{total - l.Count} {l.Name}";
                }
                var m = Find(pool, name);
                if (m is null) return null;
                lines.Add(new EncounterMonster(m.Id, m.Name, n, m.Cr, m.Xp, m.InitiativeModifier, m.AverageHp, m.HpFormula, m.Ac));
                return $"+{n} {m.Name}";
            }
            case "remove":
            {
                if (inList < 0) return null;
                var l = lines[inList];
                if (c.Count is { } k && k > 0 && k < l.Count)
                {
                    lines[inList] = l with { Count = l.Count - k };
                    return $"-{k} {l.Name}";
                }
                lines.RemoveAt(inList);
                return $"remove {l.Name}";
            }
            case "set" or "change":
            {
                if (c.Count is not { } n0) return null;
                if (n0 <= 0)
                {
                    if (inList < 0) return null;
                    var gone = lines[inList];
                    lines.RemoveAt(inList);
                    return $"remove {gone.Name}";
                }
                var n = Math.Clamp(n0, 1, MaxCount);
                if (inList >= 0)
                {
                    var l = lines[inList];
                    if (l.Count == n) return null;
                    lines[inList] = l with { Count = n };
                    return $"{l.Name} x{n}";
                }
                var m = Find(pool, name);
                if (m is null) return null;
                lines.Add(new EncounterMonster(m.Id, m.Name, n, m.Cr, m.Xp, m.InitiativeModifier, m.AverageHp, m.HpFormula, m.Ac));
                return $"+{n} {m.Name}";
            }
            default:
                return null;
        }
    }

    private static MonsterRef? Find(IReadOnlyList<MonsterRef> pool, string name) =>
        pool.FirstOrDefault(m => Matches(m.Name, name));

    /// <summary>Case-insensitive exact name, also when the model wrote a plural with a trailing s.</summary>
    private static bool Matches(string monster, string asked) =>
        monster.Equals(asked, StringComparison.OrdinalIgnoreCase)
        || (asked.Length > 3 && asked.EndsWith('s') && monster.Equals(asked[..^1], StringComparison.OrdinalIgnoreCase));

    private static bool Same(IReadOnlyList<EncounterMonster> a, IReadOnlyList<EncounterMonster> b) =>
        a.Count == b.Count
        && a.OrderBy(l => l.Id, StringComparer.Ordinal).Zip(b.OrderBy(l => l.Id, StringComparer.Ordinal))
            .All(z => z.Item1.Id == z.Item2.Id && z.Item1.Count == z.Item2.Count);
}
