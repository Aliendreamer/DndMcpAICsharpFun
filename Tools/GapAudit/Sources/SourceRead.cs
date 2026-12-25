using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Tools.GapAudit.Sources;

/// <summary>What a reader took from a source folder, and why it left the rest.</summary>
/// <param name="NotRead">Folders and lists of the source that were never opened, with what they hold.</param>
public sealed record SourceRead(
    IReadOnlyList<SourceEntry> Entries,
    IReadOnlyDictionary<string, int> Skipped,
    IReadOnlyDictionary<string, int> NotRead)
{
    /// <summary>The titles the source gives the short keys its entries name their books by.</summary>
    public IReadOnlyDictionary<string, string> BookTitles { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
}

/// <summary>Collects one entry's values in the shape our book files write them.</summary>
internal sealed class FieldValues
{
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    private readonly Dictionary<string, JsonElement> _fields = new(StringComparer.Ordinal);

    public SortedSet<string> NotCompared { get; } = new(StringComparer.Ordinal);

    public IReadOnlyDictionary<string, JsonElement> Fields => _fields;

    public void Put<T>(string field, T? value)
    {
        if (value is not null)
            _fields[field] = JsonSerializer.SerializeToElement(value, Web);
    }

    public bool Has(string field) => _fields.ContainsKey(field);
}

/// <summary>Spellings the sources share.</summary>
internal static partial class Shapes
{
    private static readonly Dictionary<string, string> Schools = new(StringComparer.OrdinalIgnoreCase)
    {
        ["abj"] = "A",
        ["abjur"] = "A",
        ["con"] = "C",
        ["conj"] = "C",
        ["div"] = "D",
        ["enc"] = "E",
        ["ench"] = "E",
        ["evo"] = "V",
        ["evoc"] = "V",
        ["ill"] = "I",
        ["illus"] = "I",
        ["nec"] = "N",
        ["necro"] = "N",
        ["trs"] = "T",
        ["trans"] = "T",
        ["abjuration"] = "A",
        ["conjuration"] = "C",
        ["divination"] = "D",
        ["enchantment"] = "E",
        ["evocation"] = "V",
        ["illusion"] = "I",
        ["necromancy"] = "N",
        ["transmutation"] = "T",
    };

    /// <summary>Our one-letter school, or null for a word that is none.</summary>
    public static string? School(string? text) => text is null ? null : Schools.GetValueOrDefault(text.Trim());

    public static int? Copper(decimal amount, string? coin)
    {
        var each = coin?.Trim().ToLowerInvariant() switch
        {
            "cp" => 1,
            "sp" => 10,
            "ep" => 50,
            "gp" => 100,
            "pp" => 1000,
            _ => 0,
        };
        var copper = amount * each;
        return copper > 0 && copper == decimal.Truncate(copper) && copper <= int.MaxValue ? (int)copper : null;
    }

    /// <summary>Our text for a challenge rating: 0.25 is "1/4".</summary>
    public static string? Challenge(string? text)
    {
        text = text?.Trim();
        if (string.IsNullOrEmpty(text))
            return null;
        if (text is "1/8" or "1/4" or "1/2")
            return text;
        if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var number) || number < 0)
            return null;

        return number switch
        {
            0.125m => "1/8",
            0.25m => "1/4",
            0.5m => "1/2",
            _ when number == decimal.Truncate(number) => ((int)number).ToString(CultureInfo.InvariantCulture),
            _ => null,
        };
    }

    public static int? Whole(string? text) =>
        int.TryParse(text?.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number) ? number : null;

    public static decimal? Number(string? text) =>
        decimal.TryParse(text?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var number) ? number : null;

    /// <summary>A Hit Die written as "d12" or 12, as our class entities hold it.</summary>
    public static object? HitDie(string? text) =>
        Whole(text?.Trim().TrimStart('d', 'D')) is { } faces and > 0 ? new { number = 1, faces } : null;

    /// <summary>The source's own text speaks of charges: only then is a number of uses a number of charges.</summary>
    public static bool SpeaksOfCharges(string? text) => text is not null && Charges().IsMatch(text);

    [GeneratedRegex(@"\bcharges?\b", RegexOptions.IgnoreCase)]
    private static partial Regex Charges();

    /// <summary>The folders under a source that are not opened, with the number of files each holds.</summary>
    public static Dictionary<string, int> FoldersNotRead(string directory, IEnumerable<string> read, string pattern)
    {
        var opened = read.ToHashSet(StringComparer.Ordinal);
        return Directory.EnumerateDirectories(directory)
            .Select(path => (Name: Path.GetFileName(path), Files: Directory.EnumerateFiles(path, pattern, SearchOption.AllDirectories).Count()))
            .Where(f => !opened.Contains(f.Name) && f.Files > 0 && !f.Name.StartsWith('.'))
            .ToDictionary(f => "folder " + f.Name, f => f.Files, StringComparer.Ordinal);
    }

    public static void Count(this Dictionary<string, int> skipped, string reason) =>
        skipped[reason] = skipped.GetValueOrDefault(reason) + 1;
}