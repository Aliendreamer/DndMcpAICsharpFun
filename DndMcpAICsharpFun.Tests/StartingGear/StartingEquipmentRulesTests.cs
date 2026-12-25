using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.StartingGear;

namespace DndMcpAICsharpFun.Tests.StartingGear;

public sealed class StartingEquipmentRulesTests
{
    private static PackageOption Option(string? key, int copper, params PackageItem[] items) => new(key, items, null, copper);

    // A 2014 class: chain mail or leather with a bow, any martial weapon, and 5d4 x 10 gp instead of it all.
    private static readonly CanonicalStartingEquipment Fighter = new("fighter",
    [
        new([Option("A", 0, new PackageItem("Chain mail", 1)), Option("B", 0, new PackageItem("Leather", 1), new PackageItem("Arrow", 20))]),
        new([new PackageOption(null, null, [new PackagePick("Martial weapon", 2, ["Longsword", "Battleaxe"])])]),
    ], new StartingGold(5, 4, 10));

    private static readonly CanonicalStartingEquipment Acolyte =
        new("acolyte", [new([Option(null, 1500, new PackageItem("Pouch", 1))])]);

    private static readonly StartingPackages Books = new(Fighter, Acolyte);

    private static decimal? Price(string name) => name switch
    {
        "Chain mail" => 7500,
        "Longsword" => 1500,
        "Torch" => 1,
        "Sling bullet" => 0.2m,
        _ => null,
    };

    private static GearChoice Package(params PackageItem[] basket) => new(
        GearMode.Package,
        new Dictionary<OptionSlot, string> { [new(GearPart.Class, 0)] = "A" },
        new Dictionary<PickSlot, IReadOnlyList<string>>
        {
            [new(GearPart.Class, 1, null, 0)] = ["Longsword", "Longsword"],
        },
        null, basket);

    private static GearChoice Gold(int rolled, params PackageItem[] basket) =>
        new(GearMode.Gold, new Dictionary<OptionSlot, string>(), new Dictionary<PickSlot, IReadOnlyList<string>>(), rolled, basket);

    [Fact]
    public void A_package_gives_the_chosen_options_the_picks_and_the_coins_of_both_parts()
    {
        var gear = StartingEquipmentRules.Work(Books, Package(), Price);

        using var _ = new AssertionScope();
        gear.Problem.Should().BeNull();
        gear.Items.Should().BeEquivalentTo(
            [new EquipmentLine("Chain mail"), new EquipmentLine("Longsword", 2), new EquipmentLine("Pouch")]);
        gear.Money.Should().Be(1500);
    }

    [Fact]
    public void The_gold_replaces_the_package_of_the_background_too()
    {
        var gear = StartingEquipmentRules.Work(Books, Gold(120, new PackageItem("Chain mail", 1)), Price);

        using var _ = new AssertionScope();
        gear.Problem.Should().BeNull();
        gear.Items.Should().BeEquivalentTo([new EquipmentLine("Chain mail")]);
        gear.Left.Should().Be(4500);
    }

    [Fact]
    public void Deciding_later_gives_nothing()
    {
        var gear = StartingEquipmentRules.Work(Books, GearChoice.Later, Price);

        (gear.Problem, gear.Items.Count, gear.Left).Should().Be((null, 0, 0L));
    }

    [Fact]
    public void What_is_still_open_or_changed_by_hand_is_refused()
    {
        var one = new PickSlot(GearPart.Class, 1, null, 0);
        (string Why, GearChoice Choice)[] refused =
        [
            ("no option", Package() with { Options = new Dictionary<OptionSlot, string>() }),
            ("an option that isn't there", Package() with { Options = new Dictionary<OptionSlot, string> { [new(GearPart.Class, 0)] = "C" } }),
            ("one pick of two", Package() with { Picks = new Dictionary<PickSlot, IReadOnlyList<string>> { [one] = ["Longsword"] } }),
            ("an empty pick", Package() with { Picks = new Dictionary<PickSlot, IReadOnlyList<string>> { [one] = ["Longsword", ""] } }),
            ("a pick from outside the list", Package() with { Picks = new Dictionary<PickSlot, IReadOnlyList<string>> { [one] = ["Longsword", "Club"] } }),
            ("three picks of two", Package() with { Picks = new Dictionary<PickSlot, IReadOnlyList<string>> { [one] = ["Longsword", "Longsword", "Longsword"] } }),
            ("more than 5d4 x 10", Gold(210)),
            ("less than 5d4 x 10", Gold(40)),
            ("no multiple of 10", Gold(125)),
            ("no roll", Gold(120) with { RolledGold = null }),
            ("too expensive", Package(new PackageItem("Chain mail", 1))),
            ("no price", Package(new PackageItem("Cloak of Protection", 1))),
            ("less than one", Package(new PackageItem("Torch", -5))),
            ("a number no line holds", Package(new PackageItem("Torch", int.MaxValue))),
        ];

        using var _ = new AssertionScope();
        foreach (var (why, choice) in refused)
            StartingEquipmentRules.Work(Books, choice, Price).Problem.Should().NotBeNull(why);
        StartingEquipmentRules.Work(new StartingPackages(Fighter with { Gold = null }, Acolyte), Gold(120), Price)
            .Problem.Should().NotBeNull("a class without gold");
        StartingEquipmentRules.Work(new StartingPackages(null, null), Package(), Price)
            .Problem.Should().NotBeNull("the books have no package");
    }

    [Fact]
    public void The_change_is_paid_out_in_the_largest_coins_up_to_gold()
    {
        // 15 gp less a torch and 3 sling bullets: a part of a copper costs a whole one.
        var gear = StartingEquipmentRules.Work(
            Books, Package(new PackageItem("Torch", 1), new PackageItem("Sling bullet", 3)), Price);

        using var _ = new AssertionScope();
        gear.Cost.Should().Be(2);
        gear.Coins.Should().Be(new Coins(Gold: 14, Silver: 9, Copper: 8));
    }

    [Fact]
    public void Only_the_ordinary_gear_of_the_core_book_with_a_price_is_sold()
    {
        static CatalogItem Item(string name, string category, decimal? price, string source = "PHB", bool magic = false) =>
            new(name, category, magic ? "Rare" : "Mundane", source, Magic: magic, Price: price);

        StartingEquipmentRules.Shop(
        [
            Item("Torch", "Adventuring Gear", 1),
            Item("Chain mail", "Heavy Armor", 7500),
            Item("Shawm", "Instrument", 200, "SCAG"),
            Item("Trinket", "Adventuring Gear", null),
            Item("Unarmed Strike", "Melee Weapon", 0),
            Item("Warhorse", "Mount", 40000),
            Item("Inn stay", "Food and Drink", 50),
            Item("Flame Tongue", "Melee Weapon", 100, magic: true),
        ], DndVersion.Edition2014).Select(i => i.Name).Should().Equal("Chain mail", "Torch");
    }

    [Fact]
    public void The_best_armour_the_hero_is_trained_with_is_worn()
    {
        static CharacterSheet Hero(string[] trained, params EquipmentLine[] carried) => new()
        {
            Dexterity = 14,
            Constitution = 16,
            Wisdom = 10,
            ArmorProficiencies = [.. trained],
            Equipment = [.. carried],
        };
        string[] all = ["Light armor", "Medium armor", "Heavy armor", "Shields"];
        (string Why, CharacterSheet Sheet, string Armor, bool Shield)[] cases =
        [
            ("best of two", Hero(all, "Leather", "Chain mail", "Shield"), "Chain Mail", true),
            ("2024 names", Hero(all, "Studded Leather Armor"), "Studded Leather", false),
            ("not trained", Hero(["Light armor"], "Chain mail", "Leather", "Shield"), "Leather", false),
            ("no training", Hero([], "Leather"), "", false),
            ("nothing", Hero(all), "", false),
        ];

        using var _ = new AssertionScope();
        foreach (var (why, sheet, armor, shield) in cases)
        {
            var worn = StartingEquipmentRules.Dress(sheet);
            (worn.ArmorName, worn.Shield).Should().Be((armor, shield), why);
        }

        // A Barbarian with 10 + 2 + 3 is better off without leather armour (11 + 2).
        var barbarian = Hero(all, "Leather", "Shield");
        barbarian.Classes = [new ClassLevel { Class = "Barbarian", Level = 1 }];
        var bare = StartingEquipmentRules.Dress(barbarian);
        (bare.ArmorName, bare.Shield).Should().Be(("", true));
    }
}