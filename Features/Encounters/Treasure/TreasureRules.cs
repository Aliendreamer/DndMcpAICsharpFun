using System.Collections.Frozen;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Equipment;

namespace DndMcpAICsharpFun.Features.Encounters.Treasure;

/// <summary>Rolls, splits and checks an encounter's reward. Pure.</summary>
public static class TreasureRules
{
    private const int MaxLines = 50;
    private const int MaxName = 200;
    private static readonly FrozenSet<string> Unpicked =
        new[] { "weapon", "armor" }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    /// <summary>Rolls a reward on the edition's tables: what each monster carries, or a hoard of the strongest one.</summary>
    public static RewardRoll Roll(
        TreasureBook book, DndVersion edition, RewardKind kind, TreasureTheme? theme,
        IReadOnlyList<EncounterMonster> monsters, ItemNames names, IRandomSource random)
    {
        if (kind == RewardKind.None) return new(EncounterReward.Empty, null);
        if (!book.Has(edition)) return new(null, $"There are no treasure tables for {Year(edition)}.");

        var roller = new Roller(book, edition, theme, names, random);
        if (kind == RewardKind.Individual)
        {
            foreach (var line in monsters) roller.Carried(line.Cr, line.Count);
        }
        else if (monsters.Count == 0)
        {
            return new(null, "A hoard needs a monster.");
        }
        else
        {
            roller.Hoard(monsters.Max(m => m.Cr));
        }

        return roller.Missing is { } missing
            ? new(null, missing)
            : new(roller.Reward(kind, Key(edition, monsters)), null);
    }

    /// <summary>
    /// A printed item name as a reward's item, known when it can be given as it is: under the name "Give magic item" offers
    /// it by, when it does, else under the name a treasure table prints. An open one (<see cref="Open"/>) and a name no table
    /// prints are not.
    /// </summary>
    public static RewardItem Item(string printed, ItemNames names)
    {
        if (Gift(printed, names) is { } gift) return new(gift, true);
        // Whatever the gift list holds, even none: a bonus on some weapon or some armour is never an item.
        if (Plus(printed) is var (_, rest) && Unpicked.Contains(rest)) return new(printed, false);
        if (Open(printed, names) is not null) return new(printed, false);
        return names.Printed.TryGetValue(printed, out var book) ? new(book, true) : new(printed, false);
    }

    /// <summary>The kind and bonus of an item the DM still has to pick ("+1 Weapon"); null for every other name.</summary>
    public static OpenItem? Open(string printed, ItemNames names) =>
        Gift(printed, names) is null && Plus(printed) is var (bonus, rest) && names.Kinds.TryGetValue(rest, out var kind)
            ? new(kind, bonus)
            : null;

    /// <summary>The name of the gift list that is the printed one; null when there is none.</summary>
    private static string? Gift(string printed, ItemNames names)
    {
        if (names.Gifts.TryGetValue(printed, out var gift)) return gift;
        // The books print "+1 shield"; the gift list composes "Shield +1".
        if (Plus(printed) is not var (bonus, rest)) return null;
        if (names.Gifts.TryGetValue(MagicVariantName.Compose(rest, bonus), out gift)) return gift;

        // The books print "+1 leather armor"; the item is "Leather".
        const string word = " armor";
        return rest.EndsWith(word, StringComparison.OrdinalIgnoreCase)
            && names.Armours.TryGetValue(rest[..^word.Length].TrimEnd(), out var armour)
            && names.Gifts.TryGetValue(MagicVariantName.Compose(armour, bonus), out gift)
                ? gift
                : null;
    }

    /// <summary>"+1 shield" as its bonus and the rest; null for a name that does not start with a bonus.</summary>
    private static (int Bonus, string Name)? Plus(string printed)
    {
        var space = printed.IndexOf(' ');
        return printed.StartsWith('+') && space > 0 && MagicVariantName.Split($"x {printed[..space]}").Bonus is > 0 and var bonus
            ? (bonus, printed[(space + 1)..].Trim())
            : null;
    }

    /// <summary>Stands for the monsters and edition a reward was rolled for; the order of the lines doesn't matter.</summary>
    public static string Key(DndVersion edition, IReadOnlyList<EncounterMonster> monsters) =>
        $"{Year(edition)}:" + string.Join(",", monsters.GroupBy(m => m.Id, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => $"{g.Key}*{g.Sum(m => m.Count)}"));

    /// <summary>Each kind of coin split evenly; the left-over pieces go one each to the first heroes.</summary>
    public static IReadOnlyList<Coins> Split(Coins total, int heroes) =>
    [
        .. Enumerable.Range(0, Math.Max(0, heroes)).Select(hero => Enum.GetValues<Coin>().Aggregate(
            new Coins(),
            (part, coin) => part.With(coin, total.Of(coin) / heroes + (hero < total.Of(coin) % heroes ? 1 : 0)))),
    ];

    /// <summary>Why a reward can't be kept; null when it can.</summary>
    public static string? Check(EncounterReward reward)
    {
        if (reward.IsUnreadable) return "The stored reward can't be read.";
        if (Enum.GetValues<Coin>().Any(c => reward.Coins.Of(c) is < 0 or > Coins.Max))
            return $"Each kind of coin is from 0 to {Coins.Max}.";
        if (reward.Valuables.Count > MaxLines || reward.Items.Count > MaxLines)
            return $"A reward has at most {MaxLines} gemstone and art lines and {MaxLines} items.";
        if (reward.Valuables.Any(v => v.Worth is < 0 or > Coins.Max || v.Count is < 1 or > Coins.Max))
            return $"A gemstone or art object is worth from 0 to {Coins.Max}, and there is at least one.";
        if (reward.Valuables.Select(v => v.Name).Concat(reward.Items.Select(i => i.Name))
            .Any(n => string.IsNullOrWhiteSpace(n) || n.Length > MaxName))
            return $"A name has 1 to {MaxName} characters.";
        return null;
    }

    private static string Year(DndVersion edition) => edition switch
    {
        DndVersion.Edition2014 => "2014",
        DndVersion.Edition2024 => "2024",
        _ => throw new ArgumentOutOfRangeException(nameof(edition), edition, "Unknown edition."),
    };

    /// <summary>One reward being rolled. What the tables don't answer ends up in <see cref="Missing"/>.</summary>
    private sealed class Roller(
        TreasureBook book, DndVersion edition, TreasureTheme? theme, ItemNames names, IRandomSource random)
    {
        private readonly Dictionary<Coin, long> _coins = [];
        private readonly List<RewardValuable> _valuables = [];
        private readonly List<RewardItem> _items = [];

        public string? Missing { get; private set; }

        public EncounterReward Reward(RewardKind kind, string forMonsters) => new(
            kind,
            _coins.Aggregate(new Coins(), (sum, c) => sum.With(c.Key, (int)Math.Min(c.Value, Coins.Max))),
            [
                .. _valuables.GroupBy(v => (v.Name, v.Worth))
                    .Select(g => new RewardValuable(g.Key.Name, g.Key.Worth, g.Sum(v => v.Count))),
            ],
            [.. _items],
            forMonsters);

        /// <summary>Individual treasure of one monster line: one roll, times the line's count.</summary>
        public void Carried(double cr, int count)
        {
            if (Band(TreasureTableKind.Individual, cr) is not { } table) return;
            Money(table.Coins, count);
            Money(Row(table)?.Coins, count);
        }

        public void Hoard(double cr)
        {
            if (Band(TreasureTableKind.Hoard, cr) is not { } table) return;
            Money(table.Coins, 1);
            if (Row(table) is not { } row) return;
            Money(row.Coins, 1);
            if (row.Valuables is { } valuables) Valuables(valuables);
            foreach (var draw in row.Items ?? []) Items(draw);
        }

        private CanonicalTreasureTable? Band(TreasureTableKind kind, double cr)
        {
            var table = book.For(edition, kind, cr);
            if (table is null) Missing ??= $"There is no treasure table for challenge {cr}.";
            return table;
        }

        private CanonicalTreasureTable? Table(string key)
        {
            var table = book.Table(edition, key);
            if (table is null) Missing ??= $"The treasure table {key} is missing.";
            return table;
        }

        private TreasureTableRow? Row(CanonicalTreasureTable table)
        {
            var face = random.Next(1, table.Rows[^1].To + 1);
            var row = table.Rows.FirstOrDefault(r => r.From <= face && face <= r.To);
            if (row is null) Missing ??= $"The treasure table {table.Key} has no row for {face}.";
            return row;
        }

        private long Amount(TreasureDice dice)
        {
            long sum = 0;
            for (var i = 0; i < dice.Count; i++) sum += random.Next(1, dice.Size + 1);
            return Math.Max(0, sum - dice.Minus) * dice.Times;
        }

        private void Money(IReadOnlyList<TreasureDice>? all, int times)
        {
            foreach (var dice in all ?? [])
            {
                if (dice.Coin is not { } coin) continue;
                _coins[coin] = _coins.GetValueOrDefault(coin) + Amount(dice) * times;
            }
        }

        private string? Name(TreasureTableRow row)
        {
            if (row.Names is not { Count: > 0 } names) return null;
            return names.Count == 1 ? names[0] : names[random.Next(0, names.Count)];
        }

        private void Valuables(TreasureDraw draw)
        {
            var number = Amount(draw.Amount);
            if (Table(draw.Table) is not { } table) return;
            if (table.Worth is not { } worth)
            {
                Missing ??= $"The treasure table {table.Key} has no worth.";
                return;
            }

            for (var i = 0; i < number; i++)
            {
                if (Row(table) is { } row && Name(row) is { } name) _valuables.Add(new(name, worth, 1));
            }
        }

        private void Items(TreasureDraw draw)
        {
            var number = Amount(draw.Amount);
            if (Table(draw.Table) is not { } table) return;
            for (var i = 0; i < number; i++)
            {
                if (Row(table) is not { } row) return;
                // 2024: the row gives a rarity, and the item comes from a theme's table of it.
                if (row.Rarity is { } rarity) row = Themed(rarity)!;
                if (row is null) return;
                if (Name(row) is { } name) _items.Add(Item(name, names));
            }
        }

        private TreasureTableRow? Themed(string rarity)
        {
            var tables = book.Items(edition, rarity, theme);
            if (tables.Count == 0)
            {
                Missing ??= $"There is no table of {rarity} magic items.";
                return null;
            }

            return Row(tables.Count == 1 ? tables[0] : tables[random.Next(0, tables.Count)]);
        }
    }
}