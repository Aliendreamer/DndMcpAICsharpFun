using System.Text.Json;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Cosmere.Heroes;

/// <summary>The dice of a kit's money.</summary>
public sealed record KitMoney(int Times, int Dice, int Sides);

/// <param name="Items">What the kit gives without a choice; its best armour is worn.</param>
/// <param name="Choices">What the player chooses or remembers, in the book's words.</param>
/// <param name="Money">Null when the kit has none.</param>
/// <param name="Expertise">The expertise it adds; null when it adds none.</param>
public sealed record KitContent(IReadOnlyList<CosmereItem> Items, IReadOnlyList<string> Choices, KitMoney? Money, string? Expertise);

/// <summary>Reads what a starting kit gives from its entry. Pure.</summary>
public static partial class StartingKits
{
    private const string Armor = "armor";
    private const string Equipment = "equipment";
    private const string Nothing = "None";

    public static KitContent Read(CosmereRecord kit, HeroRulebook book, int? era)
    {
        var fields = kit.Fields.EnumerateObject().Where(f => f.Value.ValueKind == JsonValueKind.String)
            .Select(f => (f.Name, Text: f.Value.GetString() ?? "")).Where(f => f.Text.Length > 0 && f.Text != Nothing).ToList();

        var worn = fields.Where(f => f.Name == Armor).SelectMany(f => ArmorsIn(f.Text, book)).ToList();
        var best = worn.MaxBy(CosmereSheetRules.DeflectOf);
        List<CosmereItem> items =
        [
            .. worn.Select(a => new CosmereItem(a.Name, Worn: a == best, RecordId: a.Id)),
            .. fields.Where(f => f.Name == Equipment).SelectMany(f => ItemsIn(f.Text)).Select(name => new CosmereItem(name)),
        ];

        KitMoney? money = null;
        List<string> choices = [];
        foreach (var (name, text) in fields.Where(f => f.Name is not (Armor or Equipment)))
        {
            var offers = Dice().Matches(text);
            if (offers.Count == 0) choices.Add(text);
            // One amount for each era, or one for all.
            else if (offers.FirstOrDefault(m => era is null || !m.Groups["era"].Success || Int(m, "era", 0) == era) is { } offer)
                money = new KitMoney(Int(offer, "times", 1), Int(offer, "dice", 1), Int(offer, "sides", 1));
        }

        var added = kit.Fields.TryGetProperty(SheetCheck.KitExpertise, out var said) ? Expertise().Match(said.GetString() ?? "") : null;
        return new KitContent(items, choices, money, added is { Success: true } ? added.Groups["name"].Value : null);
    }

    private static IEnumerable<CosmereRecord> ArmorsIn(string text, HeroRulebook book)
    {
        // The longest name first, so "leather coat" isn't also "leather".
        foreach (var armor in book.Records.Values.Where(r => r.Kind == HeroRecords.Armor).OrderByDescending(r => r.Name.Length))
        {
            var found = new Regex($@"\b{Regex.Escape(armor.Name)}\b", RegexOptions.IgnoreCase).Match(text);
            if (!found.Success) continue;
            text = text.Remove(found.Index, found.Length);
            yield return armor;
        }
    }

    private static IEnumerable<string> ItemsIn(string text)
    {
        var from = 0;
        var depth = 0;
        for (var i = 0; i <= text.Length; i++)
        {
            if (i < text.Length && text[i] == '(') depth++;
            if (i < text.Length && text[i] == ')') depth--;
            if (i < text.Length && (text[i] != ',' || depth > 0)) continue;
            var item = Lead().Replace(text[from..i].Trim(), "");
            if (item.Length > 0) yield return char.ToUpperInvariant(item[0]) + item[1..];
            from = i + 1;
        }
    }

    private static int Int(Match match, string group, int otherwise) =>
        match.Groups[group].Success ? int.Parse(match.Groups[group].ValueSpan) : otherwise;

    [GeneratedRegex(@"(?:(?<times>\d+) × )?(?<dice>\d+)d(?<sides>\d+)(?: \w+ Era (?<era>\d))?")]
    private static partial Regex Dice();

    [GeneratedRegex(@"^You gain the (?<name>.+?)(?: \w+)? expertise\b")]
    private static partial Regex Expertise();

    [GeneratedRegex(@"^(?:and )?(?:an? )?", RegexOptions.IgnoreCase)]
    private static partial Regex Lead();
}