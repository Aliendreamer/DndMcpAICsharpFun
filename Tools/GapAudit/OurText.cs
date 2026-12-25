using System.Text.Json;
using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Tools.GapAudit;

/// <summary>Whether a value of ours stands in the text of our own book: then a source that differs is not right about it.</summary>
public static class OurText
{
    // The schools by the letter our fields hold.
    private static readonly Dictionary<string, string> Schools = new(StringComparer.Ordinal)
    {
        ["A"] = "abjuration",
        ["C"] = "conjuration",
        ["D"] = "divination",
        ["E"] = "enchantment",
        ["V"] = "evocation",
        ["I"] = "illusion",
        ["N"] = "necromancy",
        ["T"] = "transmutation",
    };

    // A spell's school stands in its first lines; further down a school may be any word of the text.
    private const int SpellHeading = 120;

    public static bool Prints(OurEntity ours, string field)
    {
        if (!ours.Envelope.Fields.TryGetProperty(field, out var value))
            return false;

        var text = ours.Envelope.CanonicalText ?? "";
        return field switch
        {
            "hp" when value.ValueKind == JsonValueKind.Object && value.TryGetProperty("average", out var average) =>
                Stands(text, "Hit Points|HP", average.ToString()),
            "ac" when Number(value) is { } ac => Stands(text, "Armor Class|AC", ac),
            "cr" => Stands(text, "Challenge|CR", value.ValueKind == JsonValueKind.Object && value.TryGetProperty("cr", out var cr)
                ? cr.ToString()
                : value.ToString()),
            "school" when value.ValueKind == JsonValueKind.String && Schools.TryGetValue(value.GetString()!, out var school) =>
                text[..Math.Min(text.Length, SpellHeading)].Contains(school, StringComparison.OrdinalIgnoreCase),
            _ => false,
        };
    }

    // "ac": [17] or [{"ac": 17, "from": [...]}].
    private static string? Number(JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Array || value.GetArrayLength() == 0)
            return null;

        var first = value[0];
        return first.ValueKind == JsonValueKind.Object
            ? first.TryGetProperty("ac", out var ac) ? ac.ToString() : null
            : first.ToString();
    }

    private static bool Stands(string text, string label, string number) =>
        number.Length > 0 && Regex.IsMatch(text, $@"\b(?:{label})\b[ .:]*{Regex.Escape(number)}(?![\d/])", RegexOptions.IgnoreCase);
}