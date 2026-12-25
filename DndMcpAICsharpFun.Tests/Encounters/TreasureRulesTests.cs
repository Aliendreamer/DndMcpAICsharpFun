using System.Text;
using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Encounters.Treasure;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.PopularBuilds;

namespace DndMcpAICsharpFun.Tests.Encounters;

public sealed class TreasureRulesTests
{
    private const string Recording = "DndMcpAICsharpFun.Tests/Encounters/Recordings/treasure-unmatched.txt";
    private const DndVersion Old = DndVersion.Edition2014;
    private const DndVersion New = DndVersion.Edition2024;

    private static readonly IReadOnlyList<CatalogItem> Catalog =
    [
        Magic("Cloak of Protection"), Magic("Potion of Healing"), Magic("Wand of Web"), Magic("Driftglobe"),
        new("Shield", "Shield", "Mundane", "PHB"), new("Leather", "Light Armor", "Mundane", "PHB"),
        new("Longsword", "Martial Melee Weapon", "Mundane", "PHB"),
        Magic("Shield, +1, +2, or +3") with { Bonuses = [1, 2, 3] },
        Magic("Armor, +1, +2, or +3") with { Bonuses = [1, 2, 3] },
        Magic("Weapon, +1, +2, or +3") with { Bonuses = [1, 2, 3] },
    ];

    private static CatalogItem Magic(string name) => new(name, "Wondrous Item", "Rare", "DMG", Magic: true);

    private static EncounterMonster Monster(string id, double cr, int count = 1) => new(id, id, count, cr, 0);

    private static CanonicalTreasureTable Table(
        string key, TreasureTableKind kind, TreasureTableRow[] rows, int? from = null, int? to = null, int? worth = null,
        string? rarity = null, TreasureTheme? theme = null, TreasureDice[]? coins = null) =>
        new("e", kind, key, from, to, worth, rarity, theme, coins, rows);

    private static TreasureTableRow Named(int from, int to, params string[] names) => new(from, to, Names: names);

    private static TreasureBook Book(DndVersion edition, params CanonicalTreasureTable[] tables) => new(
    [
        .. tables.Select(t => new TreasureTableDbRow
        {
            Edition = edition.ToString(), SourceBook = "b", Key = t.Key, TableJson = JsonSerializer.Serialize(t),
        }),
    ]);

    private static readonly TreasureBook Individual = Book(Old,
        Table("individual-0-4", TreasureTableKind.Individual,
            [new(1, 50, Coins: [new(2, 6, 1, Coin.Silver)]), new(51, 100, Coins: [new(1, 4, 1, Coin.Gold)])], 0, 4),
        Table("individual-5-10", TreasureTableKind.Individual, [new(1, 100, Coins: [new(3, 6, 100, Coin.Gold)])], 5, 10));

    private static readonly TreasureBook Hoard2014 = Book(Old,
        Table("hoard-0-4", TreasureTableKind.Hoard, [new(1, 100)], 0, 4, coins: [new(1, 6, 1, Coin.Copper)]),
        Table("hoard-5-10", TreasureTableKind.Hoard,
            [new(1, 100, Coins: [new(1, 1, 7, Coin.Platinum)], Valuables: new("gems", new(3, 4, 1)), Items: [new("items-a", new(1, 6, 1, Minus: 1))])],
            5, 10, coins: [new(2, 6, 10, Coin.Gold)]),
        Table("gems", TreasureTableKind.Gemstones, [Named(1, 6, "Azurite", "Quartz"), Named(7, 12, "Pearl")], worth: 50),
        Table("items-a", TreasureTableKind.MagicItems,
            [Named(1, 50, "+1 shield"), Named(51, 90, "cloak of protection", "Wand of Web"), Named(91, 100, "+1 Weapon")]));

    private static readonly TreasureBook Hoard2024 = Book(New,
        Table("hoard-0-4", TreasureTableKind.Hoard, [new(1, 100, Items: [new("rarity-0-4", new(2, 1, 1))])], 0, 4),
        Table("rarity-0-4", TreasureTableKind.MagicItems, [new(1, 100, Rarity: "common")]),
        Table("arcana", TreasureTableKind.MagicItems, [Named(1, 8, "Driftglobe")], rarity: "common", theme: TreasureTheme.Arcana),
        Table("relics", TreasureTableKind.MagicItems, [Named(1, 4, "Potion of Healing")], rarity: "common", theme: TreasureTheme.Relics));

    private static RewardRoll Roll(
        TreasureBook book, DndVersion edition, RewardKind kind, EncounterMonster[] monsters, TreasureTheme? theme = null,
        params int[] faces) =>
        TreasureRules.Roll(book, edition, kind, theme, monsters, ItemNames.Of(Catalog, book, edition), new ScriptedRandom(faces));

    [Fact]
    public void A_rolled_name_is_given_as_the_gift_list_has_it_else_as_the_book_prints_it_and_an_open_one_is_not()
    {
        var book = Book(Old,
            Table("items", TreasureTableKind.MagicItems,
                [Named(1, 100, "+1 weapon", "+2 Armor", "Belt of Fire Giant Strength", "+1 Ammunition")]),
            Table("gems", TreasureTableKind.Gemstones, [Named(1, 6, "Azurite")], worth: 10));
        var names = ItemNames.Of(Catalog, book, Old);
        (string Printed, string Name, bool Known, OpenItem? Open)[] rows =
        [
            ("cloak of protection", "Cloak of Protection", true, null),
            ("+1 shield", "Shield +1", true, null),
            ("Shield +1", "Shield +1", true, null),
            ("+1 longsword", "Longsword +1", true, null),
            ("+2 leather armor", "Leather +2", true, null),
            ("+1 weapon", "+1 weapon", false, new("Weapon", 1)),
            ("+2 Armor", "+2 Armor", false, new("Armor", 2)),
            ("belt of fire giant strength", "Belt of Fire Giant Strength", true, null),
            ("+1 Ammunition", "+1 Ammunition", true, null),
            ("Azurite", "Azurite", false, null),
            ("Orb of Nowhere", "Orb of Nowhere", false, null),
        ];

        using var _ = new AssertionScope();
        foreach (var row in rows)
        {
            TreasureRules.Item(row.Printed, names).Should().Be(new RewardItem(row.Name, row.Known), row.Printed);
            TreasureRules.Open(row.Printed, names).Should().Be(row.Open, row.Printed);
        }
    }

    [Fact]
    public void Individual_treasure_is_one_roll_a_line_times_its_count()
    {
        // Goblins: row 1, silver 2 + 3. Ogre: row 100, gold 3. Giant (CR 5): 1+2+3, times 100.
        var reward = Roll(Individual, Old, RewardKind.Individual,
            [Monster("goblin", 0.25, 4), Monster("ogre", 2), Monster("giant", 5, 2)], faces: [1, 2, 3, 100, 3, 1, 1, 2, 3]).Reward!;

        using var _ = new AssertionScope();
        reward.Kind.Should().Be(RewardKind.Individual);
        reward.Coins.Should().Be(new Coins(Silver: 20, Gold: 3 + 1200));
        reward.Valuables.Should().BeEmpty();
        reward.Items.Should().BeEmpty();
        reward.Edited.Should().BeFalse();
        reward.ForMonsters.Should().Be(
            TreasureRules.Key(Old, [Monster("giant", 5, 2), Monster("ogre", 2), Monster("goblin", 0.25, 4)]));
        var four = TreasureRules.Key(Old, [Monster("goblin", 0.25, 4)]);
        TreasureRules.Key(Old, [Monster("goblin", 0.25, 3)]).Should().NotBe(four);
        TreasureRules.Key(New, [Monster("goblin", 0.25, 4)]).Should().NotBe(four);
    }

    [Fact]
    public void A_2014_hoard_of_the_highest_challenge_has_coins_valuables_and_items()
    {
        var reward = Roll(Hoard2014, Old, RewardKind.Hoard, [Monster("goblin", 0.25, 4), Monster("giant", 8)], faces:
        [
            3, 4,           // 2d6 x 10 gold
            42,             // the row
            1,              // 7 platinum
            1, 1, 1,        // three gems
            2, 1,           // Quartz
            8,              // Pearl
            3, 1,           // Quartz
            5,              // 1d6 - 1 = 4 items
            10,             // +1 shield
            60, 0,          // cloak
            60, 1,          // wand
            99,             // unknown
        ]).Reward!;

        using var _ = new AssertionScope();
        reward.Coins.Should().Be(new Coins(Gold: 70, Platinum: 7));
        reward.Valuables.Should().BeEquivalentTo([new RewardValuable("Quartz", 50, 2), new RewardValuable("Pearl", 50, 1)]);
        reward.Items.Should().Equal(
            new RewardItem("Shield +1", true), new RewardItem("Cloak of Protection", true),
            new RewardItem("Wand of Web", true), new RewardItem("+1 Weapon", false));
    }

    [Fact]
    public void A_2024_item_rolls_its_rarity_then_a_theme_or_keeps_the_picked_one()
    {
        // Two items (2d1): each a rarity roll, then with "Any" a theme among those that have a table, then its die.
        var any = Roll(Hoard2024, New, RewardKind.Hoard, [Monster("goblin", 1)], faces: [1, 1, 1, 1, 1, 1, 4, 0, 8]);
        var picked = Roll(Hoard2024, New, RewardKind.Hoard, [Monster("goblin", 1)], TreasureTheme.Relics, [1, 1, 1, 1, 4, 1, 2]);

        using var _ = new AssertionScope();
        any.Reward!.Items.Select(i => i.Name).Should().Equal("Potion of Healing", "Driftglobe");
        picked.Reward!.Items.Select(i => i.Name).Should().Equal("Potion of Healing", "Potion of Healing");
    }

    [Fact]
    public void Dice_with_a_minus_never_give_less_than_nothing_and_coins_stop_at_the_most_a_hero_holds()
    {
        var book = Book(Old, Table("individual-0-4", TreasureTableKind.Individual,
            [new(1, 100, Coins: [new(1, 4, 100, Coin.Gold, Minus: 2), new(1, 4, 1_000_000, Coin.Copper)])], 0, 4));

        var reward = Roll(book, Old, RewardKind.Individual, [Monster("goblin", 1, 3)], faces: [1, 1, 4]).Reward!;

        reward.Coins.Should().Be(new Coins(Copper: Coins.Max));

        // Many strong monsters: more gold than fits in one kind, and more than fits in an int before the cap.
        var many = Roll(Individual, Old, RewardKind.Individual,
            [Monster("giant", 8, 100_000), Monster("dragon", 9, 100_000)], faces: [1, 6, 6, 6, 1, 6, 6, 6]).Reward!;
        many.Coins.Should().Be(new Coins(Gold: Coins.Max));
        TreasureRules.Check(many).Should().BeNull();
    }

    [Fact]
    public void A_reward_that_cannot_be_read_is_not_no_reward_and_is_refused()
    {
        using var _ = new AssertionScope();
        EncounterReward.Unreadable.Should().NotBe(EncounterReward.Empty);
        (EncounterReward.Empty.IsEmpty, EncounterReward.Unreadable.IsEmpty).Should().Be((true, false));
        TreasureRules.Check(EncounterReward.Unreadable).Should().NotBeNull();
    }

    [Fact]
    public void What_the_books_do_not_have_is_named_and_no_reward_is_nothing()
    {
        var holes = Book(New, Table("hoard-0-4", TreasureTableKind.Hoard, [new(1, 100, Items: [new("gone", new(1, 1, 1))])], 0, 4));

        using var _ = new AssertionScope();
        var none = Roll(Hoard2014, New, RewardKind.Hoard, [Monster("goblin", 1)]);
        none.Reward.Should().BeNull();
        none.Missing.Should().Contain("2024");
        Roll(holes, New, RewardKind.Hoard, [Monster("goblin", 1)]).Missing.Should().Contain("gone");
        Roll(Hoard2014, Old, RewardKind.Hoard, [Monster("titan", 20)]).Missing.Should().Contain("20");
        var nothing = Roll(Hoard2014, New, RewardKind.None, [Monster("goblin", 1)]);
        (nothing.Reward!.IsEmpty, nothing.Missing).Should().Be((true, null));
    }

    [Fact]
    public void A_split_gives_the_left_over_pieces_to_the_first_heroes()
    {
        var total = new Coins(101, 5, 1, 0, 9);

        using var _ = new AssertionScope();
        TreasureRules.Split(new Coins(Gold: 101), 2).Select(c => c.Gold).Should().Equal(51, 50);
        TreasureRules.Split(new Coins(Silver: 5), 3).Select(c => c.Silver).Should().Equal(2, 2, 1);
        foreach (var heroes in new[] { 1, 2, 3, 7 })
        {
            var parts = TreasureRules.Split(total, heroes);
            parts.Should().HaveCount(heroes);
            foreach (var coin in Enum.GetValues<Coin>())
                parts.Sum(p => p.Of(coin)).Should().Be(total.Of(coin), $"{coin} among {heroes}");
        }
        TreasureRules.Split(total, 0).Should().BeEmpty();
    }

    [Fact]
    public void A_bonus_without_a_weapon_or_an_armour_is_never_given_as_it_is_even_without_a_gift_list()
    {
        var book = Book(Old, Table("items", TreasureTableKind.MagicItems, [Named(1, 100, "+1 Weapon", "+2 armor")]));
        var names = ItemNames.Of([], book, Old);

        using var _ = new AssertionScope();
        TreasureRules.Item("+1 Weapon", names).Known.Should().BeFalse();
        TreasureRules.Item("+2 armor", names).Known.Should().BeFalse();
    }

    [Fact]
    public void A_stored_reward_with_a_number_for_a_name_or_one_the_rules_refuse_cannot_be_read()
    {
        const string good = """{"Kind":"Hoard","Coins":{"gold":1},"Valuables":[],"Items":[],"ForMonsters":null}""";

        using var _ = new AssertionScope();
        RewardJson.Read(good).IsUnreadable.Should().BeFalse();
        RewardJson.Read(good.Replace("\"Hoard\"", "99")).Should().Be(EncounterReward.Unreadable);
        RewardJson.Read(good.Replace("\"gold\":1", "\"gold\":-1")).Should().Be(EncounterReward.Unreadable);
    }

    [Fact]
    public void A_reward_that_was_edited_is_checked()
    {
        var good = new EncounterReward(RewardKind.Hoard, new Coins(Gold: Coins.Max),
            [.. Enumerable.Repeat(new RewardValuable(new string('a', 200), 0, 1), 50)],
            [.. Enumerable.Repeat(new RewardItem("a", false), 50)], null);
        (string Why, EncounterReward Reward)[] bad =
        [
            ("negative coin", good with { Coins = new Coins(Silver: -1) }),
            ("too many coins", good with { Coins = new Coins(Silver: Coins.Max + 1) }),
            ("negative worth", good with { Valuables = [new("a", -1, 1)] }),
            ("no count", good with { Valuables = [new("a", 1, 0)] }),
            ("51 valuables", good with { Valuables = [.. good.Valuables, good.Valuables[0]] }),
            ("51 items", good with { Items = [.. good.Items, good.Items[0]] }),
            ("an item without a name", good with { Items = [new(" ", true)] }),
            ("a long name", good with { Valuables = [new(new string('a', 201), 1, 1)] }),
        ];

        using var _ = new AssertionScope();
        TreasureRules.Check(good).Should().BeNull();
        TreasureRules.Check(EncounterReward.Empty).Should().BeNull();
        foreach (var (why, reward) in bad) TreasureRules.Check(reward).Should().NotBeNull(why);
    }

    // The names of the books' item tables that can't be given as they are, over the real book files, so a new gap
    // shows in the diff. To record again, after a change that is meant: UPDATE_RECORDING=1.
    [Fact]
    public async Task The_names_of_the_item_tables_that_cannot_be_given_are_as_recorded()
    {
        var ct = TestContext.Current.CancellationToken;
        var files = new List<CanonicalJsonFile>();
        foreach (var path in Directory.GetFiles(CanonicalBooks.Dir(), "*.json"))
        {
            var name = Path.GetFileName(path);
            if (name.EndsWith(".report.json") || name.EndsWith(".overrides.json") || name.EndsWith(".errors.json")
                || name.EndsWith(".warnings.json") || name.Contains(".progress") || name.EndsWith("-slice.json")) continue;
            files.Add(await new CanonicalJsonLoader().LoadAsync(path, ct));
        }

        var text = new StringBuilder();
        foreach (var edition in new[] { Old, New })
        {
            var ed = edition.ToString();
            var codes = files.Where(f => f.Book.Edition == ed).SelectMany(f => f.Tables)
                .Where(t => t.Id.EndsWith(".table.item-types", StringComparison.Ordinal))
                .SelectMany(t => t.Rows).DistinctBy(r => r.Cells[0].Value, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(r => r.Cells[0].Value, r => r.Cells[1].Value, StringComparer.OrdinalIgnoreCase);
            var items = files.SelectMany(f => f.Entities).Where(e => e.Edition == ed && e.Type
                is EntityType.Item or EntityType.MagicItem or EntityType.Weapon or EntityType.Armor);
            var tables = files.SelectMany(f => f.TreasureTables.Where(_ => f.Book.Edition == ed)).ToList();
            var names = ItemNames.Of(EquipmentCatalog.Build(items, codes), Book(edition, [.. tables]), edition);
            names.Gifts.Should().NotBeEmpty();

            var unmatched = tables
                .Where(t => t.Kind == TreasureTableKind.MagicItems)
                .SelectMany(t => t.Rows).SelectMany(r => r.Names ?? [])
                .Where(n => !TreasureRules.Item(n, names).Known)
                .Distinct().Order(StringComparer.Ordinal);
            foreach (var n in unmatched) text.Append($"{ed} {n}\n");
        }

        var recording = TestPaths.RepoFile(Recording);
        if (Environment.GetEnvironmentVariable("UPDATE_RECORDING") == "1")
        {
            Directory.CreateDirectory(Path.GetDirectoryName(recording)!);
            await File.WriteAllTextAsync(recording, text.ToString(), ct);
            Assert.Skip("Recorded again; nothing was compared. Read the file's diff.");
        }

        var recorded = (await File.ReadAllTextAsync(recording, ct)).ReplaceLineEndings("\n");
        text.ToString().Split('\n').Should().Equal(recorded.Split('\n'));
    }
}