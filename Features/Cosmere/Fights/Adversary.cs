using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Cosmere.Fights;

public enum AdversaryRole { Minion, Rival, Boss }

/// <summary>An attack whose numbers the app can roll. A graze deals the dice alone, a hit the modifier too.</summary>
/// <param name="DamageTypes">More than one where the attacker chooses.</param>
/// <param name="Against">The defense it is compared with: the physical one unless the book names another.</param>
/// <param name="AtTimes">The book marks a number with a star: it holds only while something else in the block does.</param>
public sealed record AdversaryAttack(
    int Bonus, int Dice, int Size, int Modifier, IReadOnlyList<string> DamageTypes,
    CosmereNumber Against = CosmereNumber.PhysicalDefense, bool AtTimes = false);

/// <param name="Activation">What it costs, in the book's words; null where the book gives none.</param>
/// <param name="Attack">Null for no attack, and for one whose numbers aren't plain: its text is shown and the DM decides.</param>
public sealed record AdversaryAction(string Name, string? Activation, string Text, AdversaryAttack? Attack);

/// <param name="Deflect">0 where the book prints none, as it says itself.</param>
/// <param name="DeflectNote">The printed words when the number holds only at times; the app then asks.</param>
public sealed record Adversary(
    string Id, string Name, AdversaryRole? Role, int? Tier, int Health, int Focus, int Investiture, int Deflect, string? DeflectNote,
    int Physical, int Cognitive, int Spiritual, IReadOnlyList<AdversaryAction> Actions)
{
    public const string Kind = "stat-block";

    /// <summary>Reads a stat block; null when a number a fight needs is missing or unreadable.</summary>
    public static Adversary? Of(CosmereRecord record)
    {
        var fields = record.Fields;
        if (record.Kind != Kind || First(fields, "health") is not { } health || First(fields, "focus") is not { } focus
            || First(fields, "investiture") is not { } investiture || !fields.TryGetProperty("defenses", out var defenses)
            || First(defenses, "physical") is not { } physical || First(defenses, "cognitive") is not { } cognitive
            || First(defenses, "spiritual") is not { } spiritual)
            return null;

        var deflect = Words(fields, "deflect");
        return new(
            record.Id, record.Name, Enum.TryParse<AdversaryRole>(Words(fields, "role"), out var role) ? role : null, First(fields, "tier"),
            health, focus, investiture, First(fields, "deflect") ?? 0,
            deflect is null || AdversaryPatterns.PlainDeflect().IsMatch(deflect) ? null : deflect,
            physical, cognitive, spiritual,
            fields.TryGetProperty("actions", out var actions) && actions.ValueKind == JsonValueKind.Array
                ? [.. actions.EnumerateArray().Select(Action)]
                : []);
    }

    private static AdversaryAction Action(JsonElement action)
    {
        var text = Words(action, "text") ?? "";
        return new(Words(action, "name") ?? "", Words(action, "activation"), text, AttackOf(text));
    }

    /// <summary>The two ways the books print an attack; null for anything that isn't one of them to the letter.</summary>
    public static AdversaryAttack? AttackOf(string text)
    {
        var match = AdversaryPatterns.GrazeAndHit().Match(text);
        // A graze is the hit without its modifier; where the book prints something else, it is a rule of its own.
        if (match.Success ? match.Groups["graze"].Value != match.Groups["dice"].Value + "d" + match.Groups["size"].Value
            : !(match = AdversaryPatterns.Short().Match(text)).Success)
            return null;
        int Number(string group) => match.Groups[group] is { Success: true, Value: var v } ? int.Parse(v, CultureInfo.InvariantCulture) : 0;
        var types = match.Groups["types"].Value.Split([" or ", ", "], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var against = match.Groups["against"].Value switch
        {
            "Cognitive" => CosmereNumber.CognitiveDefense,
            "Spiritual" => CosmereNumber.SpiritualDefense,
            _ => CosmereNumber.PhysicalDefense,
        };
        return new(Number("bonus"), Number("dice"), Number("size"), Number("modifier"), types, against, match.Groups["star"].Success);
    }

    private static string? Words(JsonElement of, string name) => of.TryGetProperty(name, out var value)
        ? value.ValueKind switch
        {
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Number => value.GetRawText(),
            _ => null,
        }
        : null;

    private static int? First(JsonElement of, string name) =>
        Words(of, name) is { } words && AdversaryPatterns.LeadingNumber().Match(words) is { Success: true } number
            ? int.Parse(number.Value, CultureInfo.InvariantCulture)
            : null;
}

internal static partial class AdversaryPatterns
{
    private const string Start =
        @"^Attack:? \+(?<bonus>\d+)(?<star>\*)?(?: to hit)?(?: vs\. (?<against>Physical|Cognitive|Spiritual)(?: defense)?)?,";
    private const string Damage = @"(?<dice>\d+)d(?<size>\d+)(?: ?\+ ?(?<modifier>\d+)(?<star>\*)?)?";
    private const string Types = @"(?<types>[a-z]+(?:(?:, | or |, or )[a-z]+)*) damage";

    [GeneratedRegex(Start + @".*?\bGraze: \d+ \((?<graze>\d+d\d+)\) [a-z ,]+ damage\b.*?\bHit: \d+ \(" + Damage + @"\) " + Types + @"\b", RegexOptions.Singleline)]
    public static partial Regex GrazeAndHit();

    [GeneratedRegex(Start + @"(?:(?!Graze|Hit:|damage).)*?, " + Damage + " " + Types + @"\b", RegexOptions.Singleline)]
    public static partial Regex Short();

    [GeneratedRegex(@"^\d+")]
    public static partial Regex LeadingNumber();

    [GeneratedRegex(@"^\d+(?: \([^();]+\))?$")]
    public static partial Regex PlainDeflect();
}