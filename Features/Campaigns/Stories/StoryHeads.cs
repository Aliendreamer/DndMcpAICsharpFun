using System.Globalization;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Campaigns.Stories;

public closed record StoryChange
{
    /// <summary>-7 loses, +5 regains; <paramref name="Sets"/>: "has 12".</summary>
    public sealed record Hp(int Amount, bool Sets) : StoryChange;

    public sealed record Slots(int SlotLevel, int Count) : StoryChange;

    public sealed record PactSlots(int Count) : StoryChange;

    public sealed record HitDice(int Size, int Count) : StoryChange;

    public sealed record Uses(string Name, int Count) : StoryChange;

    public sealed record Experience(int Amount) : StoryChange;

    public sealed record Treasure(Coins Coins, IReadOnlyList<StoryItem> Items) : StoryChange;

    /// <summary>The hit points of one fight, step by step, as one change.</summary>
    public sealed record Fight(IReadOnlyList<StoryFightStep> Steps) : StoryChange;
}

public sealed record StoryItem(string Name, int Quantity, bool Secret);

public enum XpTo { Unsaid, Each, Shared, Hero }

public sealed record XpHead(XpTo To, string Subject, int? Amount);

public sealed record TreasureHead(string Subject, bool Party, Coins Coins, IReadOnlyList<StoryItem> Items, string? Problem);

/// <summary>
/// Reads the head lines of the tags that change heroes and the stash. What can't be read gives a problem in words instead
/// of a guess. The subject is what stands for the hero; matching it to one is the planner's.
/// </summary>
public static partial class StoryHeads
{
    /// <summary>What one story may give one hero, as <c>app_hero_receive</c> takes it.</summary>
    public const int MaxQuantity = 999, MaxItems = 50, MaxName = 200, MaxExperience = 1_000_000;

    private const string HpUnread = "End the line with a change, like -7, +5 or 12.";
    private const string SpentUnread = "Say what was spent after the name: slot 1, pact or hit die d8, then x2 for two.";
    private const string UseUnread = "Say what was used after the name, then x2 for two uses.";
    private const string NoColon = "Write who gets it before a colon, like Mira: 50 gp.";
    private const string NothingGiven = "Say what they got.";
    private const string NotCoins = "Write coins as cp, sp, ep, gp or pp, and how many of an item after its name, like Rope x2.";
    private const string CoinRange = "Give 1 to 1,000,000 of a coin.";
    private const string ItemName = "An item's name has 1 to 200 characters.";
    private const string QuantityRange = "Give 1 to 999 of an item.";
    private const string TooManyItems = "One line gives at most 50 items.";
    private const string NoSecrets = "The stash has no secret items.";
    private const string Secret = "(secret)";
    private const string Party = "party";

    public static (string Subject, StoryChange? Change, string? Problem) Hp(string head)
    {
        var match = HpLine().Match(head.Trim());
        if (!match.Success || Number(match.Groups["n"].Value) is not { } amount) return (head.Trim(), null, HpUnread);
        var sign = match.Groups["sign"].Value;
        return (match.Groups["who"].Value, new StoryChange.Hp(sign == "-" ? -amount : amount, sign.Length == 0), null);
    }

    public static (string Subject, StoryChange? Change, string? Problem) Spent(string head)
    {
        var match = SpentLine().Match(head.Trim());
        if (!match.Success || Count(match.Groups["n"]) is not { } count) return (head.Trim(), null, SpentUnread);
        StoryChange? change =
            match.Groups["pact"].Success ? new StoryChange.PactSlots(count)
            : match.Groups["slot"].Success
                ? Number(match.Groups["slot"].Value) is { } level ? new StoryChange.Slots(level, count) : null
                : Number(match.Groups["die"].Value) is { } size ? new StoryChange.HitDice(size, count) : null;
        return (match.Groups["who"].Value, change, change is null ? SpentUnread : null);
    }

    /// <summary>Where the hero's name ends is known only with the heroes: the subject is the name and what was used, and the
    /// change has an empty name for the planner to fill in.</summary>
    public static (string Subject, StoryChange? Change, string? Problem) Use(string head)
    {
        var match = CountedLine().Match(head.Trim());
        var subject = match.Groups["rest"].Value;
        return Count(match.Groups["n"]) is { } count && subject.Any(char.IsWhiteSpace)
            ? (subject, new StoryChange.Uses("", count), null)
            : (head.Trim(), null, UseUnread);
    }

    public static XpHead Xp(string head)
    {
        var text = head.Trim();
        int? amount = null;
        var match = AmountAtEnd().Match(text);
        if (match.Success)
        {
            text = match.Groups["rest"].Value.TrimEnd();
            if (match.Groups["sign"].Value != "-"
                && Number(match.Groups["n"].Value) is { } n and > 0 and <= MaxExperience)
            {
                amount = n;
            }
        }

        if (text.Length == 0) return new(XpTo.Unsaid, "", amount);
        if (text.Equals("each", StringComparison.OrdinalIgnoreCase)) return new(XpTo.Each, "", amount);
        if (text.Equals("shared", StringComparison.OrdinalIgnoreCase)) return new(XpTo.Shared, "", amount);
        return new(XpTo.Hero, text, amount);
    }

    /// <summary>One thing per line in the body, commas in the head.</summary>
    public static TreasureHead Treasure(string head, string body)
    {
        var colon = head.IndexOf(':');
        var subject = colon < 0 ? head.Trim() : head[..colon].Trim();
        var party = subject.Equals(Party, StringComparison.OrdinalIgnoreCase);
        if (colon < 0 || subject.Length == 0) return Wrong(NoColon);

        const StringSplitOptions clean = StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries;
        var things = head[(colon + 1)..].Split(',', clean).Concat(body.Split('\n', clean)).ToList();
        if (things.Count == 0) return Wrong(NothingGiven);

        var coins = new Coins();
        var items = new List<StoryItem>();
        foreach (var thing in things)
        {
            var money = CoinAmount().Match(thing);
            if (money.Success)
            {
                var coin = CoinOf(money.Groups["coin"].Value);
                if (Number(money.Groups["n"].Value) is not { } n || n < 1 || n > Coins.Max - coins.Of(coin))
                    return Wrong(CoinRange);
                coins = coins.With(coin, coins.Of(coin) + n);
            }
            else if (StartsWithNumber().IsMatch(thing))
            {
                return Wrong(NotCoins);
            }
            else
            {
                var name = thing;
                var secret = CutSecret(ref name);
                var times = CountedLine().Match(name);
                var quantity = Count(times.Groups["n"]);
                name = times.Groups["rest"].Value.TrimEnd();
                secret |= CutSecret(ref name);
                if (quantity is not { } q || q > MaxQuantity) return Wrong(QuantityRange);
                if (name.Length is 0 or > MaxName) return Wrong(ItemName);
                items.Add(new StoryItem(name, q, secret));
            }
        }

        if (items.Count > MaxItems) return Wrong(TooManyItems);
        if (party && items.Any(i => i.Secret)) return Wrong(NoSecrets);
        return new(subject, party, coins, items, null);

        TreasureHead Wrong(string problem) => new(subject, party, new Coins(), [], problem);
    }

    private static int? Number(string digits) =>
        int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n : null;

    /// <summary>The count after an "x": 1 without one, null when it is not at least 1.</summary>
    private static int? Count(Group digits) =>
        !digits.Success ? 1 : Number(digits.Value) is { } n and > 0 ? n : null;

    private static bool CutSecret(ref string name)
    {
        if (!name.EndsWith(Secret, StringComparison.OrdinalIgnoreCase)) return false;
        name = name[..^Secret.Length].TrimEnd();
        return true;
    }

    private static Coin CoinOf(string word) => word.ToLowerInvariant() switch
    {
        "cp" => Coin.Copper,
        "sp" => Coin.Silver,
        "ep" => Coin.Electrum,
        "gp" => Coin.Gold,
        "pp" => Coin.Platinum,
        _ => throw new ArgumentOutOfRangeException(nameof(word), word, "Unknown coin."),
    };

    [GeneratedRegex(@"^(?<who>.+?)\s+(?<sign>[+-]?)(?<n>[0-9]+)$")]
    private static partial Regex HpLine();

    [GeneratedRegex(
        @"^(?<who>.+?)\s+(?:slot\s+(?<slot>[0-9]+)|(?<pact>pact)|hit\s+die\s+d(?<die>[0-9]+))(?:\s+x(?<n>[0-9]+))?$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex SpentLine();

    [GeneratedRegex(@"^(?<rest>.*?)(?:(?:^|\s+)x(?<n>[0-9]+))?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex CountedLine();

    [GeneratedRegex(@"^(?<rest>(?:.*\s)?)(?<sign>[+-]?)(?<n>[0-9]+)$")]
    private static partial Regex AmountAtEnd();

    [GeneratedRegex(@"^(?<n>[+-]?[0-9]+)\s*(?<coin>cp|sp|ep|gp|pp)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex CoinAmount();

    // "1" and "50 gold", not "10-foot Pole" or "+1 Weapon".
    [GeneratedRegex(@"^-?[0-9][0-9.]*(\s|$)")]
    private static partial Regex StartsWithNumber();
}