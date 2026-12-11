using System.Text.Json;

using DndMcpAICsharpFun.Features.Entities.CanonicalText;

namespace DndMcpAICsharpFun.Features.Chat;

public static partial class EntryCardBuilder
{
    private static Parts SpellParts(JsonElement f)
    {
        var parts = new Parts(SpellKind(f));
        parts.Fact("Casting time", CastingTime(f));
        parts.Fact("Range", RangeText(f));
        parts.Fact("Duration", DurationText(f));
        parts.Detail("Trigger", Items(f, "time").FirstOrDefault() is { ValueKind: JsonValueKind.Object } time
            && Str(time, "condition") is { } condition ? Capital(RendererHelpers.StripTags(condition).Trim()) : null);
        parts.Detail("Components", Components(f));
        parts.Detail("Classes", string.Join(", ", Strings(f, "classes")));
        parts.Section(null, Blocks(Prop(f, "entries")));
        parts.Section("At higher levels", Blocks(Prop(f, "entriesHigherLevel")));
        return parts;
    }

    private static string SpellKind(JsonElement f)
    {
        var school = Str(f, "school") is { } code ? SchoolName(code) : null;
        var level = Int(f, "level");
        var kind = (level, school) switch
        {
            (0, { } s) => $"{s} cantrip",
            (0, null) => "Cantrip",
            ({ } l, { } s) => $"{Ordinal(l)}-level {s}",
            ({ } l, null) => $"{Ordinal(l)}-level spell",
            (null, { } s) => s,
            _ => "Spell",
        };
        return Flag(f, "ritual") ? kind + " (ritual)" : kind;
    }

    private static string SchoolName(string code) => code.ToUpperInvariant() switch
    {
        "A" => "Abjuration",
        "C" => "Conjuration",
        "D" => "Divination",
        "E" => "Enchantment",
        "I" => "Illusion",
        "N" => "Necromancy",
        "T" => "Transmutation",
        "V" => "Evocation",
        _ => code,
    };

    private static string Ordinal(int n) => n switch
    {
        1 => "1st",
        2 => "2nd",
        3 => "3rd",
        _ => n.ToString(Inv) + "th",
    };

    private static string? CastingTime(JsonElement f)
    {
        if (Items(f, "time").FirstOrDefault() is not { ValueKind: JsonValueKind.Object } time) return null;
        if (Int(time, "number") is not { } number || Str(time, "unit") is not { } unit) return null;
        if (unit == "bonus") unit = "bonus action";
        return $"{number.ToString(Inv)} {(number > 1 ? unit + "s" : unit)}";
    }

    private static string? RangeText(JsonElement f)
    {
        if (Prop(f, "range") is not { ValueKind: JsonValueKind.Object } range || Str(range, "type") is not { } type) return null;
        var distance = Prop(range, "distance") ?? default;
        var distanceType = Str(distance, "type");
        var amount = Int(distance, "amount");
        switch (type)
        {
            case "special": return "Special";
            case "self" or "touch" or "sight" or "unlimited": return Capital(type);
            case "point":
                return distanceType switch
                {
                    null => null,
                    "self" or "touch" or "sight" or "unlimited" => Capital(distanceType),
                    _ when amount is { } n => $"{n.ToString(Inv)} {DistanceUnit(distanceType, n, plural: true)}",
                    _ => null,
                };
            default:
                // An area that starts at the caster: cone, line, radius, sphere, cube...
                return distanceType is not null && amount is { } size
                    ? $"Self ({size.ToString(Inv)}-{DistanceUnit(distanceType, size, plural: false)} {type})" : null;
        }
    }

    private static string DistanceUnit(string unit, int amount, bool plural) => unit switch
    {
        "feet" or "foot" => plural && amount != 1 ? "feet" : "foot",
        "mile" or "miles" => plural && amount != 1 ? "miles" : "mile",
        _ => unit,
    };

    private static string? DurationText(JsonElement f)
    {
        if (Items(f, "duration").FirstOrDefault() is not { ValueKind: JsonValueKind.Object } d) return null;
        switch (Str(d, "type"))
        {
            case "instant" or "instantaneous": return "Instantaneous";
            case "special": return "Special";
            case "permanent":
                return Strings(d, "ends").Contains("trigger") ? "Until dispelled or triggered" : "Until dispelled";
            case "timed" or "concentration":
                if (Prop(d, "duration") is not { ValueKind: JsonValueKind.Object } span
                    || Int(span, "amount") is not { } amount || Str(span, "type") is not { } unit) return null;
                var length = $"{amount.ToString(Inv)} {(amount == 1 ? unit : unit + "s")}";
                return Flag(d, "concentration") || Str(d, "type") == "concentration" ? $"Concentration, up to {length}"
                    : Flag(span, "upTo") ? $"Up to {length}" : length;
            default: return null;
        }
    }

    private static string? Components(JsonElement f)
    {
        if (Prop(f, "components") is not { ValueKind: JsonValueKind.Object } c) return null;
        var list = new List<string>();
        if (Flag(c, "v")) list.Add("V");
        if (Flag(c, "s")) list.Add("S");
        if (Prop(c, "m") is { } m)
        {
            var material = m.ValueKind == JsonValueKind.String ? m.GetString()?.Trim() : Str(m, "text");
            if (m.ValueKind is JsonValueKind.True or JsonValueKind.String or JsonValueKind.Object)
                list.Add(string.IsNullOrEmpty(material) ? "M" : $"M ({RendererHelpers.StripTags(material)})");
        }
        return list.Count > 0 ? string.Join(", ", list) : null;
    }
}