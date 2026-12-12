using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>
/// Cantrip and spell counts a subclass grants (Eldritch Knight, Arcane Trickster, any subclass with progression data),
/// read from the subclass entity: 2014 <c>cantripProgression</c> / <c>spellsKnownProgression</c>, 2024 the
/// "Spells Prepared" column of <c>subclassTableGroups</c> (with the same fallbacks the other way round). Index 0 is
/// class level 1. Counts are totals at each class level; the engine takes differences.
/// </summary>
public sealed record SubclassSpellTable(int[] Cantrips, int[] Spells, string Source)
{
    private const int Levels = 20;

    /// <summary>The table of a subclass, or null when its entity carries no cantrip or spell counts.</summary>
    public static SubclassSpellTable? From(SubclassFields? sub, DndVersion edition)
    {
        if (sub is null) return null;
        var cantrips = Array(sub.CantripProgression) ?? Column(sub.SubclassTableGroups, "cantrip");
        var spells = edition == DndVersion.Edition2024
            ? Column(sub.SubclassTableGroups, "prepared") ?? Array(sub.SpellsKnownProgression) ?? Column(sub.SubclassTableGroups, "spells known")
            : Array(sub.SpellsKnownProgression) ?? Column(sub.SubclassTableGroups, "spells known") ?? Column(sub.SubclassTableGroups, "prepared");
        if (cantrips is null && spells is null) return null;
        return new SubclassSpellTable(cantrips ?? new int[Levels], spells ?? new int[Levels], sub.Source ?? "book data");
    }

    public int CantripsKnown(int classLevel) => At(Cantrips, classLevel);

    public int SpellsKnown(int classLevel) => At(Spells, classLevel);

    private static int At(int[] table, int classLevel) =>
        classLevel < 1 ? 0 : table[Math.Min(Math.Min(classLevel, Levels), table.Length) - 1];

    private static int[]? Array(JsonElement? e)
    {
        if (e is not { ValueKind: JsonValueKind.Array } arr) return null;
        var list = arr.EnumerateArray().Select(v => v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var n) ? n : 0).ToArray();
        return list.Length == 0 ? null : Pad(list);
    }

    // The column whose label contains <label> in the first table group that has one (labels are 5etools tags such as
    // "{@filter Spells Prepared|spells|...}").
    private static int[]? Column(JsonElement? groups, string label)
    {
        if (groups is not { ValueKind: JsonValueKind.Array } arr) return null;
        foreach (var group in arr.EnumerateArray())
        {
            if (group.ValueKind != JsonValueKind.Object
                || !group.TryGetProperty("colLabels", out var labels) || labels.ValueKind != JsonValueKind.Array
                || !group.TryGetProperty("rows", out var rows) || rows.ValueKind != JsonValueKind.Array) continue;
            var index = labels.EnumerateArray().ToList().FindIndex(l =>
                l.ValueKind == JsonValueKind.String && l.GetString()!.Contains(label, StringComparison.OrdinalIgnoreCase));
            if (index < 0) continue;
            var values = rows.EnumerateArray().Select(r =>
                r.ValueKind == JsonValueKind.Array && r.GetArrayLength() > index
                && r[index].ValueKind == JsonValueKind.Number && r[index].TryGetInt32(out var n) ? n : 0).ToArray();
            if (values.Length > 0) return Pad(values);
        }
        return null;
    }

    private static int[] Pad(int[] values)
    {
        var padded = new int[Levels];
        for (var i = 0; i < Levels; i++) padded[i] = values[Math.Min(i, values.Length - 1)];
        return padded;
    }

    /// <summary>The 2014 school limit note; null for 2024 (no school limit) and for subclasses without one.</summary>
    public static string? SchoolNote(string subclass, DndVersion edition)
    {
        if (edition == DndVersion.Edition2024) return null;
        var schools = subclass.Equals("Eldritch Knight", StringComparison.OrdinalIgnoreCase) ? "abjuration or evocation"
            : subclass.Equals("Arcane Trickster", StringComparison.OrdinalIgnoreCase) ? "enchantment or illusion"
            : null;
        return schools is null ? null : $"{subclass}: {schools}, except at levels 3, 8, 14 and 20";
    }
}
