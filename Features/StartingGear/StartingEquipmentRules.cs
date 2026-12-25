using System.Globalization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.StartingGear;

public enum GearPart { Class, Background }

/// <summary>The packages of the books, the gold a 2014 class rolls instead of them, or nothing yet.</summary>
public enum GearMode { Package, Gold, Later }

/// <summary>Which choice of a package: its place in the package's list.</summary>
public readonly record struct OptionSlot(GearPart Part, int Choice);

/// <summary>Which open pick of an option: the choice, the option's key, and the pick's place in the option.</summary>
public readonly record struct PickSlot(GearPart Part, int Choice, string? Option, int Pick);

/// <summary>What the books give a hero of this class and background; null for a part they give nothing for.</summary>
public sealed record StartingPackages(CanonicalStartingEquipment? Class, CanonicalStartingEquipment? Background)
{
    public static readonly StartingPackages None = new(null, null);

    public bool Any => Class is not null || Background is not null;

    public CanonicalStartingEquipment? Of(GearPart part) => part switch
    {
        GearPart.Class => Class,
        GearPart.Background => Background,
        _ => throw new ArgumentOutOfRangeException(nameof(part), part, "Unknown part."),
    };
}

/// <summary>What the player chose for a new hero.</summary>
/// <param name="Options">The key of the option taken, for every choice with more than one.</param>
/// <param name="Picks">The items picked where the package leaves it open.</param>
/// <param name="RolledGold">Mode Gold: the gold pieces the server rolled.</param>
/// <param name="Basket">What is bought.</param>
public sealed record GearChoice(
    GearMode Mode,
    IReadOnlyDictionary<OptionSlot, string> Options,
    IReadOnlyDictionary<PickSlot, IReadOnlyList<string>> Picks,
    int? RolledGold,
    IReadOnlyList<PackageItem> Basket)
{
    public static readonly GearChoice Later = new(
        GearMode.Later, new Dictionary<OptionSlot, string>(), new Dictionary<PickSlot, IReadOnlyList<string>>(), null, []);
}

/// <summary>What a choice comes to. All money is in copper pieces.</summary>
/// <param name="Problem">Why a hero can't be made with it, the first thing still open included; null when it can.</param>
public sealed record StartingGearResult(IReadOnlyList<EquipmentLine> Items, long Money, long Cost, string? Problem)
{
    public long Left => Money - Cost;

    /// <summary>What is left, in gold, silver and copper.</summary>
    public Coins Coins => new(
        Gold: (int)Math.Clamp(Left / 100, 0, Coins.Max), Silver: (int)(Math.Max(Left, 0) / 10 % 10), Copper: (int)(Math.Max(Left, 0) % 10));
}

/// <summary>A new hero's equipment: what the packages give, what the gold buys and what is worn. Pure; the New hero page
/// and the service that saves the hero ask the same methods.</summary>
public static class StartingEquipmentRules
{
    // The kinds of item a new hero can buy, by the names the books' item types have.
    private static readonly HashSet<string> Sold = new(StringComparer.OrdinalIgnoreCase)
    {
        "Adventuring Gear", "Ammunition", "Artisan's Tools", "Tool", "Gaming Set", "Instrument", "Spellcasting Focus",
        "Light Armor", "Medium Armor", "Heavy Armor", "Shield", "Melee Weapon", "Ranged Weapon",
    };

    /// <summary>The ordinary gear of the edition's core book that has a price.</summary>
    public static IReadOnlyList<CatalogItem> Shop(IEnumerable<CatalogItem> catalog, DndVersion edition)
    {
        var core = CoreBook(edition);
        return [.. catalog.Where(i => !i.Magic && i.Price > 0 && Sold.Contains(i.Category)
            && string.Equals(i.Source, core, StringComparison.OrdinalIgnoreCase))
            .OrderBy(i => i.Name, StringComparer.OrdinalIgnoreCase)];
    }

    internal static string CoreBook(DndVersion edition) => edition == DndVersion.Edition2024 ? "XPHB" : "PHB";

    /// <summary>What an item costs; a part of a copper piece costs a whole one.</summary>
    public static long Cost(decimal price, int quantity) => (long)Math.Ceiling(price * quantity);

    public static StartingGearResult Work(StartingPackages books, GearChoice choice, Func<string, decimal?> price)
    {
        var items = new List<EquipmentLine>();
        long money = 0;
        string? problem = null;
        void Refuse(string why) => problem ??= why;

        switch (choice.Mode)
        {
            case GearMode.Later:
                return new StartingGearResult([], 0, 0, null);
            case GearMode.Gold:
                if (books.Class?.Gold is not { } dice) Refuse("The books on file give this class no gold to start with");
                else if (choice.RolledGold is not { } gold) Refuse("Roll the starting gold");
                else if (gold < dice.Dice * dice.Times || gold > dice.Dice * dice.Sides * dice.Times || gold % dice.Times != 0)
                    Refuse("That gold can't be rolled with this class's dice");
                else money = gold * 100L;
                break;
            case GearMode.Package:
                if (!books.Any) Refuse("The books on file have no starting equipment for this class and background");
                foreach (var part in Enum.GetValues<GearPart>())
                    if (books.Of(part) is { } package) money += Take(part, package, choice, items, Refuse);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(choice), choice.Mode, "Unknown mode.");
        }

        long cost = 0;
        foreach (var bought in choice.Basket)
        {
            if (bought.Quantity is < 1 or > EquipmentLine.MaxQuantity)
            {
                Refuse($"{bought.Name}: buy 1 to {EquipmentLine.MaxQuantity}");
                continue;
            }
            if (price(bought.Name) is not { } each)
            {
                Refuse($"{bought.Name} isn't for sale");
                continue;
            }
            cost += Cost(each, bought.Quantity);
            EquipmentLines.Add(items, bought.Name, bought.Quantity);
        }
        if (cost > money) Refuse($"That costs {Text(cost - money)} more than the hero has");
        return new StartingGearResult(items, money, cost, problem);
    }

    // Adds what a package gives and returns its coins.
    private static long Take(
        GearPart part, CanonicalStartingEquipment package, GearChoice choice, List<EquipmentLine> items, Action<string> refuse)
    {
        long money = 0;
        var of = part == GearPart.Class ? "class" : "background";
        for (var c = 0; c < package.Choices.Count; c++)
        {
            var options = package.Choices[c].Options;
            if (Taken(options, part, c, choice) is not { } option)
            {
                var which = ChoiceTitle(package, c) is { } title ? $", {title.ToLowerInvariant()}" : "";
                refuse($"Starting equipment of the {of}{which}: take {string.Join(" or ", options.Select(o => o.Key))}");
                continue;
            }
            money += option.Copper;
            foreach (var item in option.Items ?? []) EquipmentLines.Add(items, item.Name, item.Quantity);
            var picks = option.Picks ?? [];
            for (var p = 0; p < picks.Count; p++)
            {
                var pick = picks[p];
                var given = choice.Picks.GetValueOrDefault(new PickSlot(part, c, option.Key, p), []);
                var known = given.Select(g => pick.From.FirstOrDefault(f => string.Equals(f, g, StringComparison.OrdinalIgnoreCase)))
                    .OfType<string>().ToList();
                if (known.Count != pick.Count || given.Count != pick.Count)
                    refuse($"Starting equipment of the {of}: pick {PickText(pick)}");
                else foreach (var name in known) EquipmentLines.Add(items, name);
            }
        }
        return money;
    }

    /// <summary>The option taken of a choice: the only one, or the one with the chosen key; null when none is.</summary>
    public static PackageOption? Taken(IReadOnlyList<PackageOption> options, GearPart part, int choiceAt, GearChoice choice) =>
        options.Count == 1
            ? options[0]
            : choice.Options.TryGetValue(new OptionSlot(part, choiceAt), out var key) ? options.FirstOrDefault(o => o.Key == key) : null;

    /// <summary>What a trained hero wears of what it has: the armour with the best armour class, unless it is better off
    /// without, and a shield. Changes nothing on the sheet.</summary>
    public static WornArmor Dress(CharacterSheet sheet)
    {
        bool Trained(string kind) => sheet.ArmorProficiencies.Any(a => a.StartsWith(kind, StringComparison.OrdinalIgnoreCase));

        var now = sheet.WornArmor;
        try
        {
            var shield = Trained("Shield") && ValueBreakdown.HasShield(sheet.EquipmentNames);
            var none = new WornArmor { Shield = shield };
            return ValueBreakdown.ArmorOptions(sheet.EquipmentNames, null)
                .Where(n => ArmorCatalog.Lookup(n) is { } armor && Trained(armor.Category.ToString()))
                .Select(n => new WornArmor { ArmorName = n, Shield = shield })
                .Append(none)
                .MaxBy(ArmorClass) ?? none;
        }
        finally
        {
            sheet.WornArmor = now;
        }

        int ArmorClass(WornArmor worn)
        {
            sheet.WornArmor = worn;
            return ValueBreakdown.ArmorClassFor(sheet) ?? 0;
        }
    }

    /// <summary>"12 gp 5 sp"; "0 gp" for nothing.</summary>
    public static string Text(decimal copper)
    {
        if (copper <= 0) return "0 gp";
        var whole = (long)copper;
        var part = copper - whole;
        var texts = new List<string>();
        if (whole / 100 is > 0 and var gold) texts.Add($"{gold.ToString("N0", CultureInfo.InvariantCulture)} gp");
        if (whole / 10 % 10 is > 0 and var silver) texts.Add($"{silver} sp");
        if (whole % 10 + part is > 0 and var pieces) texts.Add($"{pieces.ToString("0.##", CultureInfo.InvariantCulture)} cp");
        return string.Join(" ", texts);
    }

    /// <summary>"Martial weapon", "2 × Simple weapon".</summary>
    public static string PickText(PackagePick pick) => Counted(pick.Label, pick.Count);

    /// <summary>"Choice 2" of a package that lets the hero choose more than once; null when there is nothing to tell apart.</summary>
    public static string? ChoiceTitle(CanonicalStartingEquipment package, int choiceAt) =>
        package.Choices[choiceAt].Options.Count > 1 && package.Choices.Count(c => c.Options.Count > 1) > 1
            ? $"Choice {package.Choices.Take(choiceAt + 1).Count(c => c.Options.Count > 1)}"
            : null;

    /// <summary>What an option holds in one line; a dot between the items, because names have commas ("Crossbow, light").</summary>
    public static string OptionText(PackageOption option) => string.Join(" · ",
    [
        .. (option.Items ?? []).Select(i => Counted(i.Name, i.Quantity)),
        .. (option.Picks ?? []).Select(p => $"{PickText(p)} of your choice"),
        .. option.Copper > 0 ? [Text(option.Copper)] : Array.Empty<string>(),
    ]);

    private static string Counted(string name, int count) => count == 1 ? name : $"{count} × {name}";
}