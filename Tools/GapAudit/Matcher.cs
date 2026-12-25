using System.Text.Json;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

namespace DndMcpAICsharpFun.Tools.GapAudit;

public sealed record MatchResult(
    IReadOnlyList<(OurEntity Ours, SourceEntry Theirs)> Pairs,
    IReadOnlyList<SourceEntry> Unmatched,
    IReadOnlyList<SourceEntry> Ambiguous);

/// <summary>Pairs by edition, name and type; nothing is paired by chance.</summary>
public static partial class Matcher
{
    private readonly record struct Key(DndVersion Edition, string Name, EntityType Type, string Race);

    public static MatchResult Match(
        IReadOnlyList<OurEntity> ours, IReadOnlyList<SourceEntry> theirs, IReadOnlyDictionary<string, string>? titles = null)
    {
        var byName = ours.ToLookup(o => KeyOf(o.Edition, o.Envelope.Name, o.Envelope.Type, RaceName(o)));
        var turned = ours
            .Where(o => Turned(o.Envelope.Name) is not null)
            .ToLookup(o => KeyOf(o.Edition, Turned(o.Envelope.Name)!, o.Envelope.Type, RaceName(o)));
        var pairs = new List<(OurEntity, SourceEntry)>();
        var unmatched = new List<SourceEntry>();
        var ambiguous = new List<SourceEntry>();
        foreach (var entry in theirs)
        {
            // "Lantern, Hooded" is our "Hooded Lantern": the name as written first, then turned round.
            var key = KeyOf(entry.Edition, entry.Name, entry.Type, entry.RaceName);
            var candidates = byName[key].ToList();
            if (candidates.Count == 0)
                candidates = turned[key].ToList();
            if (candidates.Count == 0 && Turned(entry.Name) is { } other)
                candidates = byName[KeyOf(entry.Edition, other, entry.Type, entry.RaceName)].ToList();

            if (candidates.Count == 0)
            {
                unmatched.Add(entry);
                continue;
            }

            if (candidates.Count > 1)
                candidates = OfNamedBook(candidates, [.. entry.Books.Select(b => titles?.GetValueOrDefault(b) ?? b)]);

            if (candidates.Count == 1)
                pairs.Add((candidates[0], entry));
            else
                ambiguous.Add(entry);
        }

        return new MatchResult(pairs, unmatched, ambiguous);
    }

    // The books the source names, the first one first; the candidates stay as they are when we hold none of them.
    private static List<OurEntity> OfNamedBook(List<OurEntity> candidates, IReadOnlyList<string> books)
    {
        foreach (var book in books)
        {
            var key = BookKey(book);
            var named = candidates
                .Where(c => BookKey(c.BookTitle) == key
                    || string.Equals(c.Envelope.SourceBook, book, StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (named.Count > 0)
                return named;
        }

        return candidates;
    }

    /// <summary>A title without what differs between projects: the year, "… Presents:" and the possessive.</summary>
    public static string BookKey(string title)
    {
        title = title.Replace('’', '\'').ToLowerInvariant();
        var presents = title.IndexOf("presents:", StringComparison.Ordinal);
        if (presents >= 0)
            title = title[(presents + "presents:".Length)..];
        title = Year().Replace(title.Replace("'s ", " ", StringComparison.Ordinal), "");
        // Spaces too: one of our files writes "PlayerHandbook".
        return EntityNameKey.Normalize(title).Replace(" ", "", StringComparison.Ordinal);
    }

    /// <summary>"Rope, hempen (50 feet)" as "hempen Rope (50 feet)"; null for a name without one comma.</summary>
    public static string? Turned(string name)
    {
        var bracket = name.IndexOf(" (", StringComparison.Ordinal);
        var (words, tail) = bracket < 0 ? (name, "") : (name[..bracket], name[bracket..]);
        var parts = words.Split(", ");
        return parts.Length == 2 ? $"{parts[1]} {parts[0]}{tail}" : null;
    }

    [GeneratedRegex(@"\b20\d\d\b")]
    private static partial Regex Year();

    // The books print one thing as an item, a magic item, a weapon or an armour: they are one group.
    private static Key KeyOf(DndVersion edition, string name, EntityType type, string? race) => new(
        edition,
        EntityNameKey.Normalize(name),
        type is EntityType.MagicItem or EntityType.Weapon or EntityType.Armor ? EntityType.Item : type,
        type == EntityType.Subrace ? EntityNameKey.Normalize(race ?? "") : "");

    private static string? RaceName(OurEntity entity) =>
        entity.Envelope.Fields.ValueKind == JsonValueKind.Object
        && entity.Envelope.Fields.TryGetProperty("raceName", out var race)
        && race.ValueKind == JsonValueKind.String
            ? race.GetString()
            : null;
}