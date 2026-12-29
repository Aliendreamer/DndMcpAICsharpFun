using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Corrections;

namespace DndMcpAICsharpFun.Features.Cosmere.Heroes;

/// <summary>What a correction changed on a Cosmere sheet, for the History. Pure.</summary>
public static class CosmereChanges
{
    private const int LongestShown = 120;

    /// <summary>One line for each value of <see cref="SheetEdit"/> that differs: a correction changes no other.</summary>
    public static IReadOnlyList<string> Between(CosmereSheet before, CosmereSheet after, HeroRulebook book) =>
        [.. Open(before, after, book), .. Numbers(before, after)];

    /// <summary>
    /// The text everyone reads and the one for the hero's owner and the DMs. With a secret item on either sheet, the open
    /// one has no item of them, no number changed by hand (the item may be why) and no reason.
    /// </summary>
    public static CorrectionText Texts(CosmereSheet before, CosmereSheet after, HeroRulebook book, string reason)
    {
        var hidden = before.Equipment.Concat(after.Equipment).Any(i => i.Secret);
        var all = Between(before, after, book);
        return CorrectionTexts.Split(
            all, hidden ? Open(CosmereSecrets.For(before, sees: false), CosmereSecrets.For(after, sees: false), book) : all, hidden, reason);
    }

    // What no item can be the reason of, and the items.
    private static List<string> Open(CosmereSheet before, CosmereSheet after, HeroRulebook book)
    {
        List<string> lines = [];
        void Text(string label, string? was, string? now)
        {
            if ((was ?? "") != (now ?? "")) lines.Add($"{label}: {Shown(was)} → {Shown(now)}");
        }
        void List(string label, IEnumerable<string> was, IEnumerable<string> now)
        {
            var (old, current) = (was.ToList(), now.ToList());
            lines.AddRange(SheetChanges.Without(current, old).Select(x => $"{label}: + {x}"));
            lines.AddRange(SheetChanges.Without(old, current).Select(x => $"{label}: − {x}"));
        }

        Text("Form", Name(before.Form), Name(after.Form));
        if (before.Ideals != after.Ideals) lines.Add(SheetChanges.Line("Ideals spoken", before.Ideals, after.Ideals));
        List("Goal of a power reached", Reached(before), Reached(after));
        List("Equipment", before.Equipment.Select(HeroItems.Text), after.Equipment.Select(HeroItems.Text));
        List("Goals", before.Goals.Select(Goal), after.Goals.Select(Goal));
        Text("Purpose", before.Purpose, after.Purpose);
        Text("Obstacle", before.Obstacle, after.Obstacle);
        Text("Connections", before.Connections, after.Connections);
        Text("Notes", before.Notes, after.Notes);
        return lines;

        string? Name(string? id) => id is null ? null : book.Records.GetValueOrDefault(id)?.Name ?? id;
    }

    private static IEnumerable<string> Numbers(CosmereSheet before, CosmereSheet after) =>
        from number in Enum.GetValues<CosmereNumber>()
        let was = before.Adjustments.GetValueOrDefault(number)
        let now = after.Adjustments.GetValueOrDefault(number)
        where was != now
        select SheetChanges.Line($"{CosmereSheetRules.Title(number)} by hand", was, now);

    private static IEnumerable<string> Reached(CosmereSheet sheet) => sheet.Powers.Where(p => p.Full).Select(p => p.Name);

    private static string Goal(CosmereGoal goal) => $"{goal.Text} ({goal.Marks} of {CosmereGoal.Reached})";

    private static string Shown(string? text) => string.IsNullOrWhiteSpace(text) ? SheetChanges.Nothing
        : text.Length <= LongestShown ? text : text[..LongestShown] + "…";
}

/// <summary>A Cosmere sheet as someone may see it. Pure.</summary>
public static class CosmereSecrets
{
    /// <summary>The sheet itself for who sees secrets and for one without any; else a copy without the secret items, marked
    /// <see cref="CosmereSheet.Filtered"/>.</summary>
    public static CosmereSheet For(CosmereSheet sheet, bool sees) => sees || !sheet.Equipment.Any(i => i.Secret)
        ? sheet
        : sheet with { Equipment = [.. sheet.Equipment.Where(i => !i.Secret)], Filtered = true };
}

/// <summary>The items a hero can have. Pure.</summary>
public static class HeroItems
{
    private static readonly HashSet<string> Kinds =
        [HeroRecords.Weapon, HeroRecords.Armor, HeroRecords.Equipment, HeroRecords.Fabrial];

    /// <summary>The book's items of the hero's era, by name.</summary>
    public static IReadOnlyDictionary<string, CosmereRecord> InTheBook(HeroRulebook book, int? era) => book.Records.Values
        .Where(r => Kinds.Contains(r.Kind) && (era is null || r.Era() is not { } its || its == era))
        .GroupBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
        .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

    /// <summary>The book's item of this name, or one of the player's own words.</summary>
    public static CosmereItem Of(string name, IReadOnlyDictionary<string, CosmereRecord> items)
    {
        var record = items.GetValueOrDefault(name.Trim());
        return new CosmereItem(record?.Name ?? name.Trim(), RecordId: record?.Id);
    }

    /// <summary>An item as one line, with everything that is said of it.</summary>
    public static string Text(CosmereItem item) =>
        item.Name + (item.Quantity > 1 ? $" × {item.Quantity}" : "") + (item.Worn ? " (worn)" : "")
        + (item.Carried ? "" : " (not carried)") + (item.Secret ? " (secret)" : "");
}