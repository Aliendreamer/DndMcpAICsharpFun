using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>A spell as the books print it, for the hero page popup. <c>Level</c> 0 is a cantrip.</summary>
public sealed record SpellInfo(
    string Name, int Level, string School, string CastingTime, string Range, string Components,
    string Duration, string Text, string Source);

/// <summary>The spells a hero's classes can take, under a heading ("Cantrips", "Level 1", ...).</summary>
public sealed record SpellOptionGroup(string Heading, IReadOnlyList<string> Names);

public interface ISpellInfoService
{
    /// <summary>The spell of that exact name in the edition, or null when the books on file do not have it.</summary>
    Task<SpellInfo?> GetAsync(string name, DndVersion edition, CancellationToken ct);
}

/// <summary>Exact-name spell lookup (payload filter, no embedding), cached per edition and name.</summary>
public sealed class SpellInfoService(IEntityRetrievalService retrieval, IFusionCache cache) : ISpellInfoService
{
    private static readonly TimeSpan MissingDuration = TimeSpan.FromMinutes(5);

    public async Task<SpellInfo?> GetAsync(string name, DndVersion edition, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        var trimmed = name.Trim();
        return await cache.GetOrSetAsync<SpellInfo?>($"levelup:spellinfo:{edition}:{trimmed.ToLowerInvariant()}", async (ctx, token) =>
        {
            var hit = await FindAsync(trimmed, edition, token);
            var info = hit is null ? null : Build(hit);
            if (info is null) ctx.Options.Duration = MissingDuration;
            return info;
        }, token: ct);
    }

    private async Task<EntityEnvelope?> FindAsync(string name, DndVersion edition, CancellationToken ct)
    {
        var ed = edition.ToString();
        foreach (var candidate in new[] { name, TitleCase(name) }.Distinct(StringComparer.Ordinal))
        {
            var rows = await retrieval.ListFullAsync(
                new EntitySearchQuery(candidate, EntityType.Spell, null, ed, null, null, null, null, null, null, null, 5) with { Name = candidate }, ct);
            var hit = rows
                .Where(r => r.Type == EntityType.Spell
                    && string.Equals(r.Name.Trim(), name, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(r.Edition, ed, StringComparison.OrdinalIgnoreCase))
                .OrderBy(r => r.Id.StartsWith("phb", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                .ThenBy(r => r.Id, StringComparer.Ordinal)
                .FirstOrDefault();
            if (hit is not null) return hit;
        }
        return null;
    }

    private static string TitleCase(string s) => string.Join(' ', s.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Select(w => char.ToUpperInvariant(w[0]) + w[1..].ToLowerInvariant()));

    private static readonly Dictionary<string, string> Schools = new(StringComparer.OrdinalIgnoreCase)
    {
        ["A"] = "Abjuration", ["C"] = "Conjuration", ["D"] = "Divination", ["E"] = "Enchantment",
        ["V"] = "Evocation", ["I"] = "Illusion", ["N"] = "Necromancy", ["T"] = "Transmutation",
    };

    /// <summary>The popup data of a spell entity: the books' fields in plain words, the text from the entries (else the
    /// canonical text). Pure, so it is tested without stores.</summary>
    public static SpellInfo Build(EntityEnvelope e)
    {
        var f = e.Fields;
        var level = f.ValueKind == JsonValueKind.Object && f.TryGetProperty("level", out var l) && l.TryGetInt32(out var n) ? n : 0;
        var school = Str(f, "school") is { Length: > 0 } code ? Schools.GetValueOrDefault(code, code) : "";
        var text = EntriesText(f);
        if (text.Length == 0) text = e.CanonicalText ?? "";
        return new SpellInfo(e.Name.Trim(), level, school, CastingTime(f), Range(f), Components(f), Duration(f), text, e.SourceBook);
    }

    private static string? Str(JsonElement f, string name) =>
        f.ValueKind == JsonValueKind.Object && f.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static int? Int(JsonElement f, string name) =>
        f.ValueKind == JsonValueKind.Object && f.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var n) ? n : null;

    private static string CastingTime(JsonElement f)
    {
        if (f.ValueKind != JsonValueKind.Object || !f.TryGetProperty("time", out var t) || t.ValueKind != JsonValueKind.Array) return "";
        return string.Join(" or ", t.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.Object).Select(x =>
        {
            var unit = Str(x, "unit") ?? "";
            var number = Int(x, "number") ?? 1;
            var label = unit == "bonus" ? "bonus action" : unit;
            var text = number == 1 ? $"1 {label}" : $"{number} {label}s";
            return Str(x, "condition") is { Length: > 0 } c ? $"{text}, {c}" : text;
        }));
    }

    private static string Range(JsonElement f)
    {
        if (f.ValueKind != JsonValueKind.Object || !f.TryGetProperty("range", out var r) || r.ValueKind != JsonValueKind.Object) return "";
        var type = Str(r, "type") ?? "";
        string? distance = null;
        if (r.TryGetProperty("distance", out var d) && d.ValueKind == JsonValueKind.Object)
        {
            var dtype = Str(d, "type") ?? "";
            var amount = Int(d, "amount");
            distance = amount is null
                ? dtype switch { "self" => "Self", "touch" => "Touch", "sight" => "Sight", "unlimited" => "Unlimited", _ => dtype }
                : $"{amount} {dtype}";
        }
        return type switch
        {
            "point" => distance ?? "",
            "special" => "Special",
            _ => distance is null ? type : $"Self ({distance} {type})",
        };
    }

    private static string Components(JsonElement f)
    {
        if (f.ValueKind != JsonValueKind.Object || !f.TryGetProperty("components", out var c) || c.ValueKind != JsonValueKind.Object) return "";
        var parts = new List<string>();
        if (c.TryGetProperty("v", out var v) && v.ValueKind == JsonValueKind.True) parts.Add("V");
        if (c.TryGetProperty("s", out var s) && s.ValueKind == JsonValueKind.True) parts.Add("S");
        if (c.TryGetProperty("m", out var m))
        {
            var material = m.ValueKind switch
            {
                JsonValueKind.String => m.GetString(),
                JsonValueKind.Object => Str(m, "text"),
                JsonValueKind.True => "",
                _ => null,
            };
            if (material is not null) parts.Add(material.Length > 0 ? $"M ({material})" : "M");
        }
        return string.Join(", ", parts);
    }

    private static string Duration(JsonElement f)
    {
        if (f.ValueKind != JsonValueKind.Object || !f.TryGetProperty("duration", out var d) || d.ValueKind != JsonValueKind.Array) return "";
        return string.Join(" or ", d.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.Object).Select(x =>
        {
            var type = Str(x, "type") ?? "";
            switch (type)
            {
                case "instant": return "Instantaneous";
                case "permanent": return "Until dispelled";
                case "special": return "Special";
                case "timed":
                    var inner = x.TryGetProperty("duration", out var td) && td.ValueKind == JsonValueKind.Object ? td : default;
                    var unit = Str(inner, "type") ?? "";
                    var amount = Int(inner, "amount") ?? 1;
                    var span = amount == 1 ? $"1 {unit}" : $"{amount} {unit}s";
                    return x.TryGetProperty("concentration", out var cc) && cc.ValueKind == JsonValueKind.True
                        ? $"Concentration, up to {span}"
                        : span;
                default: return type;
            }
        }));
    }

    /// <summary>The spell's text: each entry a paragraph, nested entries and lists flattened, then the higher-level text.</summary>
    private static string EntriesText(JsonElement f)
    {
        var paragraphs = new List<string>();
        foreach (var key in new[] { "entries", "entriesHigherLevel" })
            if (f.ValueKind == JsonValueKind.Object && f.TryGetProperty(key, out var e) && e.ValueKind == JsonValueKind.Array)
                foreach (var item in e.EnumerateArray()) Flatten(item, paragraphs);
        return string.Join("\n\n", paragraphs.Where(p => p.Length > 0));
    }

    private static void Flatten(JsonElement item, List<string> into)
    {
        switch (item.ValueKind)
        {
            case JsonValueKind.String:
                into.Add(item.GetString()!.Trim());
                break;
            case JsonValueKind.Object:
                if (Str(item, "name") is { Length: > 0 } heading && item.TryGetProperty("entries", out _)) into.Add(heading + ".");
                foreach (var key in new[] { "entries", "items" })
                    if (item.TryGetProperty(key, out var inner) && inner.ValueKind == JsonValueKind.Array)
                        foreach (var x in inner.EnumerateArray()) Flatten(x, into);
                if (Str(item, "entry") is { Length: > 0 } entry) into.Add(entry);
                break;
        }
    }
}
