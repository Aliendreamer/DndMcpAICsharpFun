using System.Collections.Frozen;
using System.Globalization;
using System.Text.Json;

using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Features.Entities;

/// <summary>The tags a list can filter entries by: a monster's trait tags, and the damage types of a spell or a weapon.</summary>
public static class EntityTags
{
    private static readonly FrozenDictionary<string, string> DamageCodes = new Dictionary<string, string>
    {
        ["A"] = "acid",
        ["B"] = "bludgeoning",
        ["C"] = "cold",
        ["F"] = "fire",
        ["I"] = "poison",
        ["L"] = "lightning",
        ["N"] = "necrotic",
        ["O"] = "force",
        ["P"] = "piercing",
        ["R"] = "radiant",
        ["S"] = "slashing",
        ["T"] = "thunder",
        ["Y"] = "psychic",
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    /// <summary>The damage type behind a book's letter ("S" or "S|XPHB"); null for a letter we don't know.</summary>
    public static string? DamageTypeName(string? code) =>
        code is not null && DamageCodes.TryGetValue(code.Split('|')[0].Trim(), out var name) ? name : null;

    /// <summary>The damage types an entry deals, in lower case; empty when its data names none.</summary>
    public static IReadOnlyList<string> DamageTypes(EntityType type, JsonElement fields)
    {
        if (fields.ValueKind != JsonValueKind.Object) return [];
        if (type == EntityType.Spell)
            return [.. Strings(fields, "damageInflict").Select(DamageTypeKey)];
        return fields.TryGetProperty("dmgType", out var code) && code.ValueKind == JsonValueKind.String
            && DamageTypeName(code.GetString()) is { } name
            ? [name]
            : [];
    }

    /// <summary>The trait tags of a monster ("Amphibious", "Pack Tactics").</summary>
    public static IEnumerable<string> TraitTags(EntityType type, JsonElement fields) =>
        type == EntityType.Monster && fields.ValueKind == JsonValueKind.Object ? Strings(fields, "traitTags") : [];

    /// <summary>A damage type as it is stored, whatever way it was typed.</summary>
    public static string DamageTypeKey(string typed) => typed.Trim().ToLowerInvariant();

    /// <summary>The ways a tag may be stored: as typed, and with each word capitalised ("pack tactics" finds "Pack Tactics").</summary>
    public static IReadOnlyList<string> KeywordForms(string typed)
    {
        var asTyped = typed.Trim();
        return [.. new[] { asTyped, CultureInfo.InvariantCulture.TextInfo.ToTitleCase(asTyped.ToLowerInvariant()) }.Distinct()];
    }

    private static IEnumerable<string> Strings(JsonElement fields, string key) =>
        fields.TryGetProperty(key, out var values) && values.ValueKind == JsonValueKind.Array
            ? values.EnumerateArray().Where(v => v.ValueKind == JsonValueKind.String).Select(v => v.GetString()!)
            : [];
}