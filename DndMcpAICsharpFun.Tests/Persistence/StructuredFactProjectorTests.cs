using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Tests;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Persistence;

[Collection("postgres")]
public sealed class StructuredFactProjectorTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly string DragonbornSlicePath =
        TestPaths.RepoFile("books/canonical/dragonborn-slice.json");

    private const string AncestryTableId = "phb14.table.draconic-ancestry";

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private StructuredFactProjector CreateProjector()
    {
        var services = new ServiceCollection();
        services.AddDbContextFactory<DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext>(options =>
            options.UseNpgsql(pg.OwnerConnectionString));
        var sp = services.BuildServiceProvider();
        return new StructuredFactProjector(
            sp.GetRequiredService<Microsoft.EntityFrameworkCore.IDbContextFactory<DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext>>());
    }

    [Fact]
    public async Task ProjectAsync_is_idempotent_and_row_count_matches_source()
    {
        // Arrange
        var loader = new CanonicalJsonLoader();
        var projector = CreateProjector();
        var file = await loader.LoadAsync(DragonbornSlicePath, CancellationToken.None);

        // Act — project twice
        var (t1, r1, c1, _, _, _, _, _) = await projector.ProjectAsync(file, CancellationToken.None);
        var (t2, r2, c2, _, _, _, _, _) = await projector.ProjectAsync(file, CancellationToken.None);

        // Assert — second run returns same counts as first
        t2.Should().Be(t1, "tables count must be identical on second run (idempotent)");
        r2.Should().Be(r1, "rows count must be identical on second run (idempotent)");
        c2.Should().Be(c1, "choice-sets count must be identical on second run (idempotent)");

        // Assert the ancestry table has exactly 10 rows in DB (not 20)
        await using var db = pg.NewContext();

        var ancestryTable = await db.StructuredTables
            .FirstAsync(t => t.CanonicalId == AncestryTableId, TestContext.Current.CancellationToken);

        var allRows = await db.StructuredTableRows
            .Where(r => r.TableId == ancestryTable.Id)
            .ToListAsync(TestContext.Current.CancellationToken);

        allRows.Should().HaveCount(10, "ancestry table has 10 rows; second run must not double-insert");

        // Assert row at index 7 contains "fire" and "15 ft. cone"
        var row7 = await db.StructuredTableRows
            .SingleAsync(r => r.TableId == ancestryTable.Id && r.RowIndex == 7, TestContext.Current.CancellationToken);

        row7.CellsJson.Should().Contain("fire", "row 7 is Red dragon with fire damage");
        row7.CellsJson.Should().Contain("15 ft. cone", "row 7 breathes in a 15 ft. cone");
    }

    [Fact]
    public async Task ProjectAsync_removes_tables_and_choice_sets_dropped_from_the_file()
    {
        var projector = CreateProjector();
        var book = new CanonicalBookMetadata("PHB", "2014", "hash-orphan", "Player's Handbook");

        static CanonicalTable Table(string id) =>
            new(id, id, ["col"], [new CanonicalTableRow([new CanonicalCell("v", null)])]);
        static CanonicalChoiceSet Choice(string id, string tableId) =>
            new(id, id, [new CanonicalChoiceOption("k", tableId, 0, null)]);

        var full = new CanonicalJsonFile("1", book, [],
            [Table("phb14.table.keep"), Table("phb14.table.drop")],
            [Choice("phb14.choiceset.keep", "phb14.table.keep"),
             Choice("phb14.choiceset.drop", "phb14.table.drop")]);

        var reduced = new CanonicalJsonFile("1", book, [],
            [Table("phb14.table.keep")],
            [Choice("phb14.choiceset.keep", "phb14.table.keep")]);

        await projector.ProjectAsync(full, CancellationToken.None);
        await projector.ProjectAsync(reduced, CancellationToken.None);

        await using var db = pg.NewContext();

        (await db.StructuredTables.AnyAsync(t => t.CanonicalId == "phb14.table.drop", TestContext.Current.CancellationToken))
            .Should().BeFalse("the dropped table must be removed on re-projection");
        (await db.StructuredTables.AnyAsync(t => t.CanonicalId == "phb14.table.keep", TestContext.Current.CancellationToken))
            .Should().BeTrue("the retained table must survive");
        (await db.ChoiceSetRows.AnyAsync(c => c.CanonicalId == "phb14.choiceset.drop", TestContext.Current.CancellationToken))
            .Should().BeFalse("the dropped choice-set must be removed on re-projection");
        (await db.ChoiceSetRows.AnyAsync(c => c.CanonicalId == "phb14.choiceset.keep", TestContext.Current.CancellationToken))
            .Should().BeTrue("the retained choice-set must survive");

        var keepId = await db.StructuredTables
            .Where(t => t.CanonicalId == "phb14.table.keep").Select(t => t.Id).FirstAsync(TestContext.Current.CancellationToken);
        (await db.StructuredTableRows.CountAsync(r => r.TableId == keepId, TestContext.Current.CancellationToken))
            .Should().Be(1, "orphaned rows of the dropped table must not remain");
    }

    [Fact]
    public async Task ProjectAsync_does_not_delete_the_multiclass_slot_tables_seeded_for_the_same_book()
    {
        await new MulticlassSlotTableSeeder(new TestDb(pg)).SeedAsync(CancellationToken.None);
        var projector = CreateProjector();
        var table = new CanonicalTable("phb14.table.x", "x", ["col"], [new CanonicalTableRow([new CanonicalCell("v", null)])]);
        var phb14 = new CanonicalJsonFile("1", new CanonicalBookMetadata("PHB", "2014", "h1", "PHB"), [], [table], []);
        var phb24 = new CanonicalJsonFile("1", new CanonicalBookMetadata("XPHB", "2024", "h2", "PHB24"), [], [], []);

        await projector.ProjectAsync(phb14, CancellationToken.None);
        await projector.ProjectAsync(phb24, CancellationToken.None);

        await using var db = pg.NewContext();
        var ids = await db.StructuredTables.Select(t => t.CanonicalId).ToListAsync(TestContext.Current.CancellationToken);
        ids.Should().Contain(MulticlassSlotTableSeeder.SeededTableIds);
    }

    private static EntityEnvelope Entity(string id, EntityType type, string name, string fields = "{}") => new(
        id, type, name, "PHB", "Edition2014", 1, new FirstAppearance("PHB", "Edition2014", 1), [], [], "t",
        JsonDocument.Parse(fields).RootElement.Clone());

    private static CanonicalFeatureUse Use(string key, string entityId, UseCount count) =>
        new(key, entityId, "Feature", 1, FeatureUseKind.Counter, ["A sentence."], count, LongRest: new UsesBack(All: true));

    private static CanonicalTable RageTable(string slug)
    {
        static string Rages(int level) => level switch
        {
            >= 20 => "Unlimited",
            >= 17 => "6",
            >= 12 => "5",
            >= 6 => "4",
            >= 3 => "3",
            _ => "2",
        };
        return new CanonicalTable($"{slug}.table.barbarian", "Barbarian", ["Level", "Rages", "Late"],
            [.. Enumerable.Range(1, 20).Select(level => new CanonicalTableRow(
            [
                new CanonicalCell($"{level}th", null),
                new CanonicalCell(Rages(level), null),
                new CanonicalCell(level switch { 1 => "-", 2 => "—", 3 => " ", _ => "1" }, null),
            ]))]);
    }

    private static CanonicalJsonFile FeatureBook(string slug, string sourceBook, string edition, params CanonicalFeatureUse[] uses) =>
        new("2", new CanonicalBookMetadata(sourceBook, edition, "h", sourceBook),
            [
                Entity($"{slug}.class.barbarian", EntityType.Class, "Barbarian"),
                Entity($"{slug}.subclass.berserker", EntityType.Subclass, "Berserker", """{"className":"Barbarian"}"""),
            ],
            [RageTable(slug)], [], uses);

    private static CanonicalFeatureUse[] TwoUses(string slug) =>
    [
        Use("barbarian.rage", $"{slug}.class.barbarian", new UseCount(Column: "Rages")),
        Use("berserker.frenzy", $"{slug}.subclass.berserker", new UseCount(Number: 1)),
    ];

    private async Task<List<FeatureUseRow>> UseRowsAsync()
    {
        await using var db = pg.NewContext();
        return await db.FeatureUses.OrderBy(u => u.Edition).ThenBy(u => u.Key).ToListAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Feature_uses_projected_twice_give_the_same_rows()
    {
        var projector = CreateProjector();
        var file = FeatureBook("phb14", "PHB", "Edition2014", TwoUses("phb14"));

        var first = await projector.ProjectAsync(file, TestContext.Current.CancellationToken);
        var rows = await UseRowsAsync();
        var second = await projector.ProjectAsync(file, TestContext.Current.CancellationToken);

        first.FeatureUses.Should().Be(2);
        second.FeatureUses.Should().Be(2);
        (await UseRowsAsync()).Should().BeEquivalentTo(rows);
        rows.Should().HaveCount(2);
        rows[0].Should().BeEquivalentTo(new
        {
            Key = "barbarian.rage",
            Edition = "Edition2014",
            EntityType = "Class",
            EntityName = "Barbarian",
            SourceBook = "PHB",
        });
    }

    [Fact]
    public async Task A_feature_use_dropped_from_the_file_goes()
    {
        var projector = CreateProjector();
        await projector.ProjectAsync(FeatureBook("phb14", "PHB", "Edition2014", TwoUses("phb14")), TestContext.Current.CancellationToken);

        await projector.ProjectAsync(
            FeatureBook("phb14", "PHB", "Edition2014", TwoUses("phb14")[1]), TestContext.Current.CancellationToken);
        (await UseRowsAsync()).Select(u => u.Key).Should().Equal("berserker.frenzy");

        await projector.ProjectAsync(FeatureBook("phb14", "PHB", "Edition2014"), TestContext.Current.CancellationToken);
        (await UseRowsAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task The_2024_book_leaves_the_2014_feature_uses()
    {
        var projector = CreateProjector();
        await projector.ProjectAsync(FeatureBook("phb14", "PHB", "Edition2014", TwoUses("phb14")), TestContext.Current.CancellationToken);
        await projector.ProjectAsync(FeatureBook("phb24", "XPHB", "Edition2024", TwoUses("phb24")), TestContext.Current.CancellationToken);
        await projector.ProjectAsync(FeatureBook("phb24", "XPHB", "Edition2024"), TestContext.Current.CancellationToken);

        (await UseRowsAsync()).Select(u => (u.Edition, u.Key)).Should().Equal(
            ("Edition2014", "barbarian.rage"), ("Edition2014", "berserker.frenzy"));
    }

    [Fact]
    public async Task A_level_table_column_becomes_the_number_at_each_level_it_changes()
    {
        await CreateProjector().ProjectAsync(
            FeatureBook("phb14", "PHB", "Edition2014",
                Use("barbarian.rage", "phb14.class.barbarian", new UseCount(Column: "Rages")),
                Use("barbarian.late", "phb14.class.barbarian", new UseCount(Column: "Late")),
                Use("berserker.frenzy", "phb14.subclass.berserker", new UseCount(Column: "Rages"))),
            TestContext.Current.CancellationToken);

        var uses = await new FeatureUseSource(new TestDb(pg), new FusionCache(new FusionCacheOptions()))
            .ListAsync(DndVersion.Edition2014, TestContext.Current.CancellationToken);

        var rage = uses.Single(u => u.Use.Key == "barbarian.rage");
        rage.Use.Count!.Column.Should().BeNull();
        rage.Use.Count.ByLevel.Should().BeEquivalentTo(
            new Dictionary<int, int> { [1] = 2, [3] = 3, [6] = 4, [12] = 5, [17] = 6, [20] = -1 });
        rage.ClassName.Should().BeNull();
        uses.Single(u => u.Use.Key == "barbarian.late").Use.Count!.ByLevel
            .Should().BeEquivalentTo(new Dictionary<int, int> { [4] = 1 });
        var frenzy = uses.Single(u => u.Use.Key == "berserker.frenzy");
        frenzy.ClassName.Should().Be("Barbarian");
        frenzy.EntityType.Should().Be(EntityType.Subclass);
        frenzy.EntityName.Should().Be("Berserker");
        frenzy.Use.Count!.ByLevel![20].Should().Be(-1);
    }

    private static EntityEnvelope Thing(string id, EntityType type, string name, string fields = "{}") =>
        Entity($"dmg14.{id}", type, name, fields);

    private static CanonicalJsonFile ItemBook(IReadOnlyList<EntityEnvelope> entities, params CanonicalItemWeight[] weights) =>
        new("2", new CanonicalBookMetadata("DMG", "Edition2014", "h", "DMG"), entities, [], [], [], weights);

    private async Task<List<(string Name, decimal? Pounds, ItemWeightOrigin? Origin)>> WeightRowsAsync()
    {
        await using var db = pg.NewContext();
        var rows = await db.ItemWeights.OrderBy(w => w.Name).ToListAsync(TestContext.Current.CancellationToken);
        rows.Should().OnlyContain(w => w.Edition == "Edition2014" && w.SourceBook == "DMG");
        return [.. rows.Select(w => (w.Name, w.Pounds, w.Origin))];
    }

    [Fact]
    public async Task Every_item_name_gets_one_row_with_the_best_weight_known()
    {
        var file = ItemBook(
            [
                Thing("item.rope", EntityType.Item, "Rope", """{"weight":10}"""),
                Thing("weapon.dart", EntityType.Weapon, "Dart", """{"weight":0.25}"""),
                Thing("armor.hide", EntityType.Armor, "Hide", """{"weight":"12"}"""),
                Thing("magicitem.cloak", EntityType.MagicItem, "Cloak"),
                // Two entities of one name: the one without a weight doesn't hide the other.
                Thing("item.horn", EntityType.Item, "Horn"),
                Thing("magicitem.horn", EntityType.MagicItem, "Horn", """{"weight":2}"""),
                Thing("item.orb", EntityType.Item, "Orb"),
                Thing("magicitem.orb", EntityType.MagicItem, "orb"),
                Thing("magicitem.declined", EntityType.MagicItem, "Declined", """{"weight":1}""")
                    with { Disposition = EntityDisposition.Declined },
                Thing("monster.mimic", EntityType.Monster, "Mimic", """{"weight":300}"""),
            ],
            new CanonicalItemWeight("dmg14.magicitem.cloak", 3, ItemWeightOrigin.Foundry),
            new CanonicalItemWeight("dmg14.item.orb", 4, ItemWeightOrigin.Foundry),
            new CanonicalItemWeight("dmg14.magicitem.orb", 3, ItemWeightOrigin.FiveTools));
        var projector = CreateProjector();

        var first = await projector.ProjectAsync(file, TestContext.Current.CancellationToken);
        var rows = await WeightRowsAsync();
        var second = await projector.ProjectAsync(file, TestContext.Current.CancellationToken);

        first.ItemWeights.Should().Be(6);
        second.ItemWeights.Should().Be(6);
        (await WeightRowsAsync()).Should().Equal(rows);
        rows.Should().Equal(
            ("Cloak", 3m, ItemWeightOrigin.Foundry),
            ("Dart", 0.25m, ItemWeightOrigin.Entry),
            ("Hide", null, null),
            ("Horn", 2m, ItemWeightOrigin.Entry),
            ("Orb", 3m, ItemWeightOrigin.FiveTools),
            ("Rope", 10m, ItemWeightOrigin.Entry));

        // An entry taken out of the list, and an entity taken out of the book.
        await projector.ProjectAsync(
            ItemBook([Thing("magicitem.cloak", EntityType.MagicItem, "Cloak")]), TestContext.Current.CancellationToken);
        (await WeightRowsAsync()).Should().Equal(("Cloak", null, null));
    }

    [Fact]
    public async Task A_column_use_waits_for_the_class_table()
    {
        var file = FeatureBook("phb14", "PHB", "Edition2014", TwoUses("phb14")) with { Tables = [] };

        var counts = await CreateProjector().ProjectAsync(file, TestContext.Current.CancellationToken);

        counts.FeatureUses.Should().Be(1);
        (await UseRowsAsync()).Select(u => u.Key).Should().Equal("berserker.frenzy");
    }

    private static CanonicalJsonFile ChargeBook(
        string sourceBook, string edition, IReadOnlyList<EntityEnvelope> entities, params CanonicalItemCharge[] charges) =>
        new("2", new CanonicalBookMetadata(sourceBook, edition, "h", sourceBook), entities, ItemCharges: charges);

    private static CanonicalItemCharge Charges(string id, int charges) =>
        new($"dmg14.{id}", charges, [$"It has {charges} charges."]);

    private async Task<ItemChargeBook> ChargeBookAsync() =>
        await new ItemChargeSource(new TestDb(pg), new FusionCache(new FusionCacheOptions()))
            .GetAsync(TestContext.Current.CancellationToken);

    [Fact]
    public async Task Item_charges_are_projected_and_replaced_with_the_book()
    {
        var projector = CreateProjector();
        var lastCharge = new LastCharge(20, [new(ChargeOutcome.Destroyed, 1)]);
        var file = ChargeBook("DMG", "Edition2014",
            [
                Thing("magicitem.wand", EntityType.MagicItem, "Wand", """{"reqAttune":"by a spellcaster"}"""),
                Thing("magicitem.gem", EntityType.MagicItem, "Gem", """{"reqAttune":false}"""),
            ],
            Charges("magicitem.wand", 7) with { Regain = "1d6+1", When = ChargeTime.Dawn, LastCharge = lastCharge },
            Charges("magicitem.gem", 50));

        var first = await projector.ProjectAsync(file, TestContext.Current.CancellationToken);
        var second = await projector.ProjectAsync(file, TestContext.Current.CancellationToken);
        await projector.ProjectAsync(
            ChargeBook("XDMG", "Edition2024", [Thing("magicitem.wand", EntityType.MagicItem, "Wand")], Charges("magicitem.wand", 9)),
            TestContext.Current.CancellationToken);

        first.ItemCharges.Should().Be(2);
        second.ItemCharges.Should().Be(2);
        var book = await ChargeBookAsync();
        book.Find(" wand ", DndVersion.Edition2014).Should().BeEquivalentTo(
            new ItemCharge("Wand", 7, "1d6+1", lastCharge, ["It has 7 charges."], NeedsAttunement: true));
        book.Find("Wand", DndVersion.Edition2024)!.Max.Should().Be(9, "the hero's edition picks the entry");
        book.Find("GEM", DndVersion.Edition2024).Should().BeEquivalentTo(
            new ItemCharge("Gem", 50, null, null, ["It has 50 charges."], NeedsAttunement: false),
            "an item only the other edition has uses that one");
        book.Find("Rope", DndVersion.Edition2014).Should().BeNull();

        // The entry taken out of the list goes; the other book's stays.
        await projector.ProjectAsync(
            ChargeBook("DMG", "Edition2014", [Thing("magicitem.gem", EntityType.MagicItem, "Gem")], Charges("magicitem.gem", 40)),
            TestContext.Current.CancellationToken);
        book = await ChargeBookAsync();
        book.Find("Gem", DndVersion.Edition2014)!.Max.Should().Be(40);
        book.Find("Wand", DndVersion.Edition2014)!.Max.Should().Be(9);
    }
}