using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

namespace DndMcpAICsharpFun.Tools.GapAudit;

public sealed record MatchResult(
    IReadOnlyList<(OurEntity Ours, SourceEntry Theirs)> Pairs,
    IReadOnlyList<SourceEntry> Unmatched,
    IReadOnlyList<SourceEntry> Ambiguous);

/// <summary>Pairs by edition, name and type; nothing is paired by chance.</summary>
public static class Matcher
{
    private readonly record struct Key(DndVersion Edition, string Name, EntityType Type, string Race);

    public static MatchResult Match(IReadOnlyList<OurEntity> ours, IReadOnlyList<SourceEntry> theirs)
    {
        var byKey = ours.ToLookup(o => KeyOf(o.Edition, o.Envelope.Name, o.Envelope.Type, RaceName(o)));
        var pairs = new List<(OurEntity, SourceEntry)>();
        var unmatched = new List<SourceEntry>();
        var ambiguous = new List<SourceEntry>();
        foreach (var entry in theirs)
        {
            var candidates = byKey[KeyOf(entry.Edition, entry.Name, entry.Type, entry.RaceName)].ToList();
            if (candidates.Count == 0)
            {
                unmatched.Add(entry);
                continue;
            }

            if (candidates.Count > 1)
                candidates = candidates.Where(c => c.Slug == entry.BookSlug).ToList();

            if (candidates.Count == 1)
                pairs.Add((candidates[0], entry));
            else
                ambiguous.Add(entry);
        }

        return new MatchResult(pairs, unmatched, ambiguous);
    }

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