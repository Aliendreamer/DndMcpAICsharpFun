using System.Collections.Frozen;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Features.Entities.CanonicalText;

public interface ISimpleEntityRenderer
{
    string Render(string name, JsonElement fields);
}

internal static partial class RendererHelpers
{
    [GeneratedRegex(@"\{@\w+\s([^|}]+)[^}]*\}")]
    private static partial Regex TagRx();
    private static readonly FrozenDictionary<string, string> SizeMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    { ["T"] = "Tiny", ["S"] = "Small", ["M"] = "Medium", ["L"] = "Large", ["H"] = "Huge", ["G"] = "Gargantuan" }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
    private static readonly FrozenDictionary<string, string> AlignMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    { ["L"] = "Lawful", ["C"] = "Chaotic", ["G"] = "Good", ["E"] = "Evil", ["N"] = "Neutral", ["U"] = "Unaligned", ["A"] = "Any" }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    public static string StripTags(string s) => TagRx().Replace(s, "$1");
    public static string MapSize(string code) => SizeMap.TryGetValue(code, out var v) ? v : code;
    public static string MapAlign(string code) => AlignMap.TryGetValue(code, out var v) ? v : code;

    public static string FirstEntryText(JsonElement fields)
    {
        if (!fields.TryGetProperty("entries", out var entries)) return string.Empty;
        if (entries.ValueKind != JsonValueKind.Array) return string.Empty;
        var first = entries.EnumerateArray().FirstOrDefault();
        if (first.ValueKind == JsonValueKind.String)
            return StripTags(first.GetString()!);
        return string.Empty;
    }

    /// <summary>
    /// All the text of a 5etools-shaped entry list: every string, and every nested block's name, entries, list items and
    /// table rows, in order, joined by spaces. Unknown shapes add nothing; never throws.
    /// </summary>
    public static string EntriesText(IEnumerable<JsonElement>? entries)
    {
        if (entries is null) return string.Empty;
        var parts = new List<string>();
        foreach (var e in entries) CollectEntryText(e, parts);
        return string.Join(' ', parts);
    }

    private static void CollectEntryText(JsonElement e, List<string> parts)
    {
        switch (e.ValueKind)
        {
            case JsonValueKind.String:
                if (StripTags(e.GetString()!).Trim() is { Length: > 0 } text) parts.Add(text);
                break;
            case JsonValueKind.Number:
                parts.Add(e.GetRawText());
                break;
            case JsonValueKind.Array:
                foreach (var x in e.EnumerateArray()) CollectEntryText(x, parts);
                break;
            case JsonValueKind.Object:
                var name = StringProp(e, "name");
                if (name.Length == 0) name = StringProp(e, "caption");
                if (name.Length > 0) parts.Add(name.EndsWith('.') || name.EndsWith(':') ? name : name + ".");
                foreach (var key in NestedTextKeys)
                    if (e.TryGetProperty(key, out var nested)) CollectEntryText(nested, parts);
                break;
        }
    }

    private static readonly string[] NestedTextKeys =
        ["headerEntries", "entry", "entries", "colLabels", "rows", "items", "footerEntries"];

    public static string StringProp(JsonElement e, string key)
    {
        return e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String
            ? v.GetString()! : string.Empty;
    }


    /// <summary>Copies a raw numeric property as an <c>int</c>, else <c>null</c> — safe against
    /// a JSON <c>null</c>/wrong-kind value (e.g. backfilled <c>"value": null</c>), which would
    /// otherwise make <see cref="JsonElement.TryGetInt32"/> throw <see cref="InvalidOperationException"/>
    /// (it only returns <c>false</c> for overflow/format issues on a Number-kind element — a
    /// non-Number ValueKind throws).</summary>
    public static int? IntProp(JsonElement e, string key)
    {
        return e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var n)
            ? n : null;
    }


    /// <summary>Safely reads a nested "sub-property" of a JsonElement (e.g. the "ac" inside an
    /// AC-source object, or the "cr" inside a lair-CR object) as a display string, tolerating
    /// EITHER a String or a Number ValueKind — 5etools-derived data is inconsistent about which
    /// shape a given sub-property takes, and both <see cref="JsonElement.GetString"/> and
    /// <see cref="JsonElement.TryGetInt32"/> THROW <see cref="InvalidOperationException"/> for a
    /// ValueKind they don't expect (TryGetXxx on JsonElement only "tries" for overflow/parse
    /// failures on an already-correct-kind element, not for the wrong ValueKind). Returns
    /// <c>null</c> if the property is missing or is neither a String nor a Number.</summary>
    public static string? NumberOrStringProp(JsonElement e, string key)
    {
        if (!e.TryGetProperty(key, out var v)) return null;
        return v.ValueKind switch
        {
            JsonValueKind.String => v.GetString(),
            JsonValueKind.Number => v.GetRawText(),
            _ => null,
        };
    }

    public static IEnumerable<string> StringArray(JsonElement e, string key)
    {
        if (!e.TryGetProperty(key, out var arr) || arr.ValueKind != JsonValueKind.Array)
            return Enumerable.Empty<string>();
        return arr.EnumerateArray()
            .Where(x => x.ValueKind == JsonValueKind.String)
            .Select(x => x.GetString()!);
    }


    /// <summary>
    /// Extracts a (feature name, level) pair from a class/subclass feature entry, which may be either
    /// a pipe-delimited reference string (e.g. "Rage|Barbarian|PHB||1") or an object with a named
    /// feature-reference property (e.g. "classFeature"/"subclassFeature") plus a numeric "level".
    /// <paramref name="minParts"/> is the minimum number of pipe-delimited segments required for the
    /// string form to be considered valid (class and subclass feature strings use different minimums).
    /// </summary>
    public static (string Name, int Level)? ExtractFeatureEntry(JsonElement element, string objectKey, int minParts = 2)
    {
        if (element.ValueKind == JsonValueKind.String)
        {
            var raw = element.GetString() ?? string.Empty;
            var parts = raw.Split('|');
            if (parts.Length >= minParts && int.TryParse(parts[^1], out var lv))
                return (parts[0], lv);
            return null;
        }
        if (element.ValueKind == JsonValueKind.Object
            && element.TryGetProperty(objectKey, out var cf) && cf.ValueKind == JsonValueKind.String
            && element.TryGetProperty("level", out var lv2) && lv2.ValueKind == JsonValueKind.Number
            && lv2.TryGetInt32(out var levelInt))
        {
            var raw = cf.GetString() ?? string.Empty;
            var name = raw.Split('|')[0];
            return (name, levelInt);
        }
        return null;
    }


    private static readonly FrozenDictionary<string, string> AbilityNameMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["str"] = "Strength",
        ["dex"] = "Dexterity",
        ["con"] = "Constitution",
        ["int"] = "Intelligence",
        ["wis"] = "Wisdom",
        ["cha"] = "Charisma",
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Renders a 5etools feat/race/etc. "prerequisite" array (e.g.
    /// <c>[{"race":[{"name":"halfling"}]}]</c>, <c>[{"ability":[{"dex":13}]}]</c>,
    /// <c>[{"spellcasting":true}]</c>) as readable prose instead of dumping the raw JSON. Each
    /// element of the outer array is an alternative (joined with " or "); each key within one
    /// element's object is an additional requirement (joined with ", "). Unknown/malformed keys
    /// or shapes are skipped rather than surfaced as raw JSON — this never throws.
    /// </summary>
    public static string FormatPrerequisite(JsonElement prerequisite)
    {
        if (prerequisite.ValueKind != JsonValueKind.Array) return string.Empty;

        var orParts = new List<string>();
        foreach (var entry in prerequisite.EnumerateArray())
        {
            if (entry.ValueKind != JsonValueKind.Object) continue;

            var andParts = new List<string>();
            foreach (var prop in entry.EnumerateObject())
            {
                var part = FormatPrerequisiteKey(prop.Name, prop.Value);
                if (!string.IsNullOrEmpty(part)) andParts.Add(part);
            }
            if (andParts.Count > 0) orParts.Add(string.Join(", ", andParts));
        }
        return string.Join(" or ", orParts);
    }

    /// <summary>
    /// A 5etools prerequisite array as a short sentence for a picker: "Level 4; Strength 13 or Dexterity 13". Parts every
    /// alternative shares (the level) come first; the rest differ per alternative and are joined with "or". Covers level,
    /// ability (any of), proficiency, spellcasting, feature, feat, species, background and free text. A separate method:
    /// <see cref="FormatPrerequisite"/> feeds the stored canonical text and is left as it was.
    /// </summary>
    public static string FormatPrerequisiteReadable(JsonElement prerequisite)
    {
        if (prerequisite.ValueKind != JsonValueKind.Array) return string.Empty;
        var alternatives = new List<List<string>>();
        foreach (var entry in prerequisite.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.Object))
        {
            var parts = entry.EnumerateObject()
                .Select(p => ReadablePrerequisitePart(p.Name, p.Value))
                .Where(t => t.Length > 0).ToList();
            if (parts.Count > 0) alternatives.Add(parts);
        }
        if (alternatives.Count == 0) return string.Empty;

        var common = alternatives[0].Where(p => alternatives.All(a => a.Contains(p))).ToList();
        var rest = alternatives
            .Select(a => a.Where(p => !common.Contains(p)).ToList())
            .Where(a => a.Count > 0)
            .Select(a => string.Join(", ", a)).ToList();
        var sentence = new List<string>(common);
        if (rest.Count > 0) sentence.Add(string.Join(" or ", rest));
        return string.Join("; ", sentence);
    }

    private static string ReadablePrerequisitePart(string key, JsonElement value)
    {
        switch (key)
        {
            case "level":
                if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var level)) return $"Level {level}";
                if (value.ValueKind == JsonValueKind.Object && value.TryGetProperty("level", out var nested)
                    && nested.ValueKind == JsonValueKind.Number && nested.TryGetInt32(out var nestedLevel))
                {
                    var cls = value.TryGetProperty("class", out var c) && c.ValueKind == JsonValueKind.Object ? StringProp(c, "name") : "";
                    return string.IsNullOrEmpty(cls) ? $"Level {nestedLevel}" : $"Level {nestedLevel} {Capitalize(cls)}";
                }
                return string.Empty;
            case "ability":
                if (value.ValueKind != JsonValueKind.Array) return string.Empty;
                // Each object is one alternative; the abilities inside one object are all required.
                return string.Join(" or ", value.EnumerateArray().Where(g => g.ValueKind == JsonValueKind.Object)
                    .Select(g => string.Join(" and ", g.EnumerateObject()
                        .Where(p => AbilityNameMap.ContainsKey(p.Name) && p.Value.ValueKind == JsonValueKind.Number)
                        .Select(p => $"{AbilityNameMap[p.Name]} {p.Value.GetInt32()}")))
                    .Where(s => s.Length > 0));
            case "proficiency":
                if (value.ValueKind != JsonValueKind.Array) return string.Empty;
                return string.Join(", ", value.EnumerateArray().Where(p => p.ValueKind == JsonValueKind.Object).Select(p =>
                {
                    var armor = StringProp(p, "armor");
                    var weapon = StringProp(p, "weapon");
                    return armor.Length > 0 ? $"Proficiency with {armor} armor"
                        : weapon.Length > 0 ? $"Proficiency with {weapon} weapons" : string.Empty;
                }).Where(s => s.Length > 0));
            case "spellcasting" or "spellcasting2020":
                return value.ValueKind == JsonValueKind.True ? "The ability to cast at least one spell" : string.Empty;
            case "spellcastingFeature":
                return value.ValueKind == JsonValueKind.True ? "The Spellcasting or Pact Magic feature" : string.Empty;
            case "spellcastingPrepared":
                return value.ValueKind == JsonValueKind.True ? "The ability to prepare spells" : string.Empty;
            case "feature":
                return NamedList("Feature", value);
            case "feat":
                return NamedList("Feat", value);
            case "race":
                if (value.ValueKind != JsonValueKind.Array) return string.Empty;
                var species = value.EnumerateArray().Where(r => r.ValueKind == JsonValueKind.Object).Select(r =>
                {
                    var name = Capitalize(StringProp(r, "name"));
                    var sub = StringProp(r, "subrace");
                    return sub.Length > 0 ? $"{name} ({Capitalize(sub)})" : name;
                }).Where(s => s.Length > 0).ToList();
                return species.Count > 0 ? $"Species: {string.Join(" or ", species)}" : string.Empty;
            case "background":
                if (value.ValueKind != JsonValueKind.Array) return string.Empty;
                var backgrounds = value.EnumerateArray().Where(b => b.ValueKind == JsonValueKind.Object)
                    .Select(b => Capitalize(StringProp(b, "name"))).Where(s => s.Length > 0).ToList();
                return backgrounds.Count > 0 ? $"Background: {string.Join(" or ", backgrounds)}" : string.Empty;
            case "other":
                var text = FormatPrerequisiteBestEffort(value);
                // An extraction that could not read the prerequisite left a diagnostic here; it is not a prerequisite.
                return text.StartsWith("mixed and/or not understood", StringComparison.OrdinalIgnoreCase) ? string.Empty : text;
            default:
                return string.Empty;
        }
    }

    private static string NamedList(string label, JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Array) return string.Empty;
        var names = value.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String)
            .Select(e => Capitalize(e.GetString() ?? "")).Where(s => s.Length > 0).ToList();
        return names.Count > 0 ? $"{label}: {string.Join(" or ", names)}" : string.Empty;
    }

    private static string Capitalize(string s) => s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s[1..];

    /// <summary>A 5etools proficiency array as prose: fixed names ({"insight": true}), open picks ({"any": 2} reads
    /// "any 2 of your choice") and {"choose": {"from": [...], "count": n}} ("choose n from a, b").</summary>
    public static string FormatProficiencies(JsonElement array)
    {
        var parts = new List<string>();
        if (array.ValueKind != JsonValueKind.Array) return string.Empty;
        foreach (var el in array.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.Object))
            foreach (var p in el.EnumerateObject())
            {
                if (p.Value.ValueKind == JsonValueKind.True)
                    parts.Add(p.Name);
                else if (p.Name.StartsWith("any", StringComparison.OrdinalIgnoreCase) && p.Value.ValueKind == JsonValueKind.Number)
                    parts.Add($"any {p.Value.GetInt32()} of your choice");
                else if (p.Name == "choose" && p.Value.ValueKind == JsonValueKind.Object)
                {
                    var count = p.Value.TryGetProperty("count", out var c) && c.ValueKind == JsonValueKind.Number ? c.GetInt32() : 1;
                    var from = StringArray(p.Value, "from").ToList();
                    parts.Add(from.Count > 0 ? $"choose {count} from {string.Join(", ", from)}" : $"choose {count} of your choice");
                }
            }
        return string.Join(", ", parts);
    }

    /// <summary>A 5etools speed: a number, or an object with walk/fly/swim/climb/burrow ("30 ft., fly 30 ft.").</summary>
    public static string FormatSpeed(JsonElement speed)
    {
        if (speed.ValueKind == JsonValueKind.Number) return $"{speed.GetInt32()} ft.";
        if (speed.ValueKind != JsonValueKind.Object) return string.Empty;
        var parts = new List<string>();
        foreach (var p in speed.EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.Number)
                     .OrderBy(p => p.Name == "walk" ? 0 : 1))
            parts.Add(p.Name == "walk" ? $"{p.Value.GetInt32()} ft." : $"{p.Name} {p.Value.GetInt32()} ft.");
        return string.Join(", ", parts);
    }

    private static string FormatPrerequisiteKey(string key, JsonElement value) => key switch
    {
        "race" => FormatPrerequisiteRace(value),
        "ability" => FormatPrerequisiteAbility(value),
        "spellcasting" => value.ValueKind == JsonValueKind.True
            ? "The ability to cast at least one spell" : string.Empty,
        "level" => FormatPrerequisiteLevel(value),
        "proficiency" or "other" => FormatPrerequisiteBestEffort(value),
        _ => string.Empty,
    };

    private static string FormatPrerequisiteRace(JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Array) return string.Empty;
        var names = value.EnumerateArray()
            .Where(e => e.ValueKind == JsonValueKind.Object)
            .Select(e => StringProp(e, "name"))
            .Where(n => !string.IsNullOrEmpty(n))
            .ToList();
        return names.Count > 0 ? string.Join(" or ", names) : string.Empty;
    }

    private static string FormatPrerequisiteAbility(JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Array) return string.Empty;
        var orGroups = new List<string>();
        foreach (var group in value.EnumerateArray())
        {
            if (group.ValueKind != JsonValueKind.Object) continue;
            var abilityParts = new List<string>();
            foreach (var prop in group.EnumerateObject())
            {
                if (!AbilityNameMap.TryGetValue(prop.Name, out var fullName)) continue;
                if (prop.Value.ValueKind == JsonValueKind.Number && prop.Value.TryGetInt32(out var score))
                    abilityParts.Add($"{fullName} {score}");
            }
            if (abilityParts.Count > 0) orGroups.Add(string.Join(", ", abilityParts));
        }
        return string.Join(" or ", orGroups);
    }

    private static string FormatPrerequisiteLevel(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var level))
            return $"Level {level}";
        if (value.ValueKind == JsonValueKind.Object && value.TryGetProperty("level", out var nested)
            && nested.ValueKind == JsonValueKind.Number && nested.TryGetInt32(out var nestedLevel))
            return $"Level {nestedLevel}";
        return string.Empty;
    }

    private static string FormatPrerequisiteBestEffort(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.String) return value.GetString() ?? string.Empty;
        if (value.ValueKind == JsonValueKind.Array)
        {
            var parts = value.EnumerateArray()
                .Select(FormatPrerequisiteBestEffortElement)
                .Where(s => !string.IsNullOrEmpty(s));
            return string.Join(", ", parts);
        }
        return FormatPrerequisiteBestEffortElement(value);
    }

    private static string FormatPrerequisiteBestEffortElement(JsonElement e)
    {
        if (e.ValueKind == JsonValueKind.String) return e.GetString() ?? string.Empty;
        if (e.ValueKind != JsonValueKind.Object) return string.Empty;
        var scalarParts = e.EnumerateObject()
            .Where(p => p.Value.ValueKind == JsonValueKind.String)
            .Select(p => p.Value.GetString()!);
        return string.Join(" ", scalarParts);
    }
}

public sealed class RaceCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var sb = new StringBuilder();
        var sizes = RendererHelpers.StringArray(f, "size")
            .Select(RendererHelpers.MapSize).ToList();
        var sizeText = sizes.Count > 0 ? string.Join("/", sizes) : "Unknown";
        sb.Append($"{name} — {sizeText} race.");
        if (f.TryGetProperty("speed", out var spd))
        {
            var spdText = RendererHelpers.FormatSpeed(spd);
            if (spdText.Length > 0) sb.Append($" Speed: {spdText}");
        }
        var traits = RendererHelpers.StringArray(f, "traitTags").ToList();
        if (traits.Count > 0) sb.Append($" Traits: {string.Join(", ", traits)}.");
        var summary = RendererHelpers.FirstEntryText(f);
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}

public sealed class SubraceCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var raceName = RendererHelpers.StringProp(f, "raceName");
        var sb = new StringBuilder($"{name}");
        if (!string.IsNullOrEmpty(raceName)) sb.Append($" ({raceName} subrace).");
        var summary = RendererHelpers.FirstEntryText(f);
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}

public sealed class BackgroundCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var sb = new StringBuilder($"{name}.");
        if (f.TryGetProperty("skillProficiencies", out var sp) && sp.ValueKind == JsonValueKind.Array)
        {
            var skills = RendererHelpers.FormatProficiencies(sp);
            if (skills.Length > 0) sb.Append($" Skills: {skills}.");
        }
        var summary = RendererHelpers.FirstEntryText(f);
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}

public sealed class FeatCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var sb = new StringBuilder($"{name}.");
        if (f.TryGetProperty("prerequisite", out var pre) && pre.ValueKind == JsonValueKind.Array)
        {
            var preText = RendererHelpers.FormatPrerequisite(pre);
            if (preText.Length > 0) sb.Append($" Prerequisite: {preText}.");
        }
        var summary = RendererHelpers.FirstEntryText(f);
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}

public sealed class ItemCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var type = RendererHelpers.StringProp(f, "type");
        var sb = new StringBuilder($"{name}.");
        if (!string.IsNullOrEmpty(type)) sb.Append($" Type: {type}.");
        var value = RendererHelpers.IntProp(f, "value");
        if (value.HasValue) sb.Append($" Value: {value.Value / 100} gp.");
        var summary = RendererHelpers.FirstEntryText(f);
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}

public sealed class MagicItemCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var rarity = RendererHelpers.StringProp(f, "rarity");
        var type = RendererHelpers.StringProp(f, "type");
        var sb = new StringBuilder($"{name}. {rarity} magic item");
        if (!string.IsNullOrEmpty(type)) sb.Append($" ({type})");
        sb.Append('.');
        var reqAttune = f.TryGetProperty("reqAttune", out var ra)
            && ra.ValueKind != JsonValueKind.False && ra.ValueKind != JsonValueKind.Null;
        if (reqAttune) sb.Append(" Requires attunement.");
        var summary = RendererHelpers.FirstEntryText(f);
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}

public sealed class WeaponCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var cat = RendererHelpers.StringProp(f, "weaponCategory");
        var dmg = RendererHelpers.StringProp(f, "dmg1");
        var dmgType = RendererHelpers.StringProp(f, "dmgType");
        var sb = new StringBuilder($"{name}.");
        if (!string.IsNullOrEmpty(cat)) sb.Append($" {cat} weapon.");
        if (!string.IsNullOrEmpty(dmg)) sb.Append($" Damage: {dmg} {dmgType}.");
        var summary = RendererHelpers.FirstEntryText(f);
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}

public sealed class ArmorCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var type = RendererHelpers.StringProp(f, "type");
        var sb = new StringBuilder($"{name}. {type} armor.");
        var ac = RendererHelpers.IntProp(f, "ac");
        if (ac.HasValue) sb.Append($" AC: {ac.Value}.");
        var summary = RendererHelpers.FirstEntryText(f);
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}

public sealed class GodCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var pantheon = RendererHelpers.StringProp(f, "pantheon");
        var symbol = RendererHelpers.StringProp(f, "symbol");
        var aligns = RendererHelpers.StringArray(f, "alignment")
            .Select(RendererHelpers.MapAlign).ToList();
        var domains = RendererHelpers.StringArray(f, "domains").ToList();
        var sb = new StringBuilder($"{name}.");
        if (!string.IsNullOrEmpty(pantheon)) sb.Append($" {pantheon} pantheon.");
        if (aligns.Count > 0) sb.Append($" Alignment: {string.Join(" ", aligns)}.");
        if (domains.Count > 0) sb.Append($" Domains: {string.Join(", ", domains)}.");
        if (!string.IsNullOrEmpty(symbol)) sb.Append($" Symbol: {symbol}.");
        var summary = RendererHelpers.FirstEntryText(f);
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}

public sealed class TrapCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var trapType = RendererHelpers.StringProp(f, "trapHazType");
        var sb = new StringBuilder($"{name}.");
        if (!string.IsNullOrEmpty(trapType)) sb.Append($" {trapType} trap.");
        var summary = RendererHelpers.FirstEntryText(f);
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}

public sealed class ConditionCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var summary = RendererHelpers.FirstEntryText(f);
        return string.IsNullOrEmpty(summary) ? name : $"{name}. {summary}";
    }
}

public sealed class DiseasePoisonCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var summary = RendererHelpers.FirstEntryText(f);
        return string.IsNullOrEmpty(summary) ? name : $"{name}. {summary}";
    }
}

public sealed class VehicleMountCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var vType = RendererHelpers.StringProp(f, "vehicleType");
        var sb = new StringBuilder($"{name}.");
        if (!string.IsNullOrEmpty(vType)) sb.Append($" {vType}.");
        var summary = RendererHelpers.FirstEntryText(f);
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}

public sealed class BastionFacilityCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var sb = new StringBuilder($"{name}.");
        var level = RendererHelpers.IntProp(f, "level");
        if (level.HasValue) sb.Append($" Level {level.Value} bastion facility.");
        var prerequisite = RendererHelpers.StringProp(f, "prerequisite");
        if (!string.IsNullOrEmpty(prerequisite)) sb.Append($" Prerequisite: {prerequisite}.");
        var orders = RendererHelpers.StringArray(f, "orders").ToList();
        if (orders.Count > 0) sb.Append($" Orders: {string.Join(", ", orders)}.");
        var summary = RendererHelpers.FirstEntryText(f);
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}

public sealed class PlaneCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var cat = RendererHelpers.StringProp(f, "category");
        var summary = RendererHelpers.FirstEntryText(f);
        var sb = new StringBuilder($"{name}.");
        if (!string.IsNullOrEmpty(cat)) sb.Append($" {cat}.");
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}

public sealed class FactionCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var hq = RendererHelpers.StringProp(f, "headquarters");
        var goals = RendererHelpers.StringArray(f, "goals").Take(2).ToList();
        var sb = new StringBuilder($"{name}.");
        if (!string.IsNullOrEmpty(hq)) sb.Append($" HQ: {hq}.");
        if (goals.Count > 0) sb.Append($" Goals: {string.Join("; ", goals)}.");
        var summary = RendererHelpers.FirstEntryText(f);
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}

public sealed class LocationCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var cat = RendererHelpers.StringProp(f, "category");
        var setting = RendererHelpers.StringProp(f, "setting");
        var sb = new StringBuilder($"{name}.");
        if (!string.IsNullOrEmpty(cat)) sb.Append($" {cat}");
        if (!string.IsNullOrEmpty(setting)) sb.Append($" in {setting}");
        sb.Append('.');
        var summary = RendererHelpers.FirstEntryText(f);
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}

public sealed class LoreCanonicalTextRenderer : ISimpleEntityRenderer
{
    public string Render(string name, JsonElement f)
    {
        var cat = RendererHelpers.StringProp(f, "category");
        var summary = RendererHelpers.FirstEntryText(f);
        var sb = new StringBuilder($"{name}.");
        if (!string.IsNullOrEmpty(cat)) sb.Append($" {cat} lore.");
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}

public sealed class RuleCanonicalTextRenderer : ISimpleEntityRenderer
{
    private static readonly FrozenDictionary<string, string> RuleTypeMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    { ["C"] = "core", ["O"] = "optional", ["V"] = "variant" }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    public string Render(string name, JsonElement f)
    {
        var ruleType = RendererHelpers.StringProp(f, "ruleType");
        var ruleDisplay = RuleTypeMap.TryGetValue(ruleType, out var d) ? d : ruleType;
        var summary = RendererHelpers.FirstEntryText(f);
        var sb = new StringBuilder($"{name}.");
        if (!string.IsNullOrEmpty(ruleDisplay)) sb.Append($" {ruleDisplay} rule.");
        if (!string.IsNullOrEmpty(summary)) sb.Append($" {summary}");
        return sb.ToString();
    }
}