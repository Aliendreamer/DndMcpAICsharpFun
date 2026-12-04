using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Features.Retrieval.Entities;

/// <summary>
/// A spell whose damage or healing grows by a die per slot level reaches the chat with each slot's dice worked out:
/// the 8B chat model reads "the damage increases by 3d6 for each slot level above 6th" over "10d6 + 40" and answers
/// a 7th-level Disintegrate with 9d6 more. The line is appended to the served text; the stored text is unchanged.
/// </summary>
public static partial class SpellSlotDice
{
    private const int MaxSlot = 9;

    /// <summary>
    /// The served <paramref name="text"/> (the whole spell or a piece of it) with a "… by slot level" line worked out
    /// from the spell's <paramref name="full"/> text; unchanged when the increase or its base roll is not clear.
    /// </summary>
    public static string Append(string text, string full) => Line(full) is { } line ? $"{text.TrimEnd()}\n{line}" : text;

    /// <summary>The "Damage by slot level: 6th 10d6 + 40, 7th 13d6 + 40, …" line, or null.</summary>
    internal static string? Line(string text)
    {
        var inc = Increase().Match(text);
        if (!inc.Success) return null;
        var count = int.Parse(inc.Groups["n"].Value);
        var die = inc.Groups["d"].Value;
        var baseSlot = int.Parse(inc.Groups["slot"].Value);
        if (baseSlot is < 1 or >= MaxSlot) return null;
        // A sentence that grows two rolls ("the Clenched Fist increases by 2d8 and the Grasping Hand by 2d6") has no
        // one line.
        var from = text.LastIndexOf('.', inc.Index) + 1;
        var to = text.IndexOf('.', inc.Index + inc.Length);
        if (Dice().Matches(text[from..(to < 0 ? text.Length : to)]).Count > 1) return null;

        // The base roll is the first one of the same die before the increase ("10d6 + 40 force damage").
        var roll = Dice().Matches(text[..inc.Index]).FirstOrDefault(m => m.Groups["d"].Value == die);
        if (roll is null) return null;
        var baseCount = int.Parse(roll.Groups["n"].Value);
        var plus = roll.Groups["plus"].Success ? $" + {roll.Groups["plus"].Value}"
            // "1d8 + your spellcasting ability modifier", "2d8 plus your spellcasting ability modifier"
            : Modifier().IsMatch(text[(roll.Index + roll.Length)..]) ? " + modifier" : "";

        var what = inc.Groups["what"].Value.ToLowerInvariant() == "healing" ? "Healing" : "Damage";
        var slots = Enumerable.Range(baseSlot + 1, MaxSlot - baseSlot)
            .Select(s => $"{Ordinal(s)} {baseCount + count * (s - baseSlot)}d{die}{plus}");
        return $"{what} by slot level: {Ordinal(baseSlot)} {baseCount}d{die}{plus}, {string.Join(", ", slots)}.";
    }

    internal static string Ordinal(int n) => n switch { 1 => "1st", 2 => "2nd", 3 => "3rd", _ => $"{n}th" };

    // 2014 "the damage increases by 3d6 for each slot level above 6th"; 2024 "The damage increases by 1d6 for each
    // spell slot level above 3"; "the healing increases by 1d8 for each slot level above 1st". Not "every two".
    // Stored texts break lines anywhere ("for each\nslot level"), and the scan keeps a line-end hyphen ("damage in-
    // creases"): words are parted by any white space, "increases" may carry the hyphen.
    [GeneratedRegex(@"\b(?<what>damage|healing)\b[^.]{0,60}?\bin(?:-\s*)?creases?\s+by\s+(?<n>\d+)d(?<d>\d+)\s+for\s+each\s+(?:spell\s+)?slot\s+level\s+above\s+(?<slot>\d)(?:st|nd|rd|th)?\b",
        RegexOptions.IgnoreCase)]
    private static partial Regex Increase();

    [GeneratedRegex(@"\b(?<n>\d+)d(?<d>\d+)(?:\s*\+\s*(?<plus>\d+)\b)?")]
    private static partial Regex Dice();

    [GeneratedRegex(@"^\s*(?:\+|plus)\s+your\s+[\w\s]{0,40}?modifier", RegexOptions.IgnoreCase)]
    private static partial Regex Modifier();
}
