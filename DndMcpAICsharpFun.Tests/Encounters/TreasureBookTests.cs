using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Encounters.Treasure;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Encounters;

/// <summary>The treasure tables on their way from a book file to a reward.</summary>
[Collection("postgres")]
public sealed class TreasureBookTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private Task<TreasureBook> StoredAsync() =>
        new TreasureSource(new TestDb(pg), new FusionCache(new FusionCacheOptions())).GetAsync(Ct);

    [Fact]
    public async Task The_tables_of_both_guides_have_every_band_and_every_table_they_draw_from()
    {
        var projector = new StructuredFactProjector(new TestDb(pg));
        foreach (var guide in new[] { "dmg14", "dmg24" })
        {
            // The loader refuses a gap in a table's rows and a draw from a table that isn't there.
            var file = await new CanonicalJsonLoader().LoadAsync(TestPaths.RepoFile($"books/canonical/{guide}.json"), Ct);
            await projector.ProjectAsync(file, Ct);
        }
        var book = await StoredAsync();

        using var _ = new AssertionScope();
        foreach (var edition in new[] { DndVersion.Edition2014, DndVersion.Edition2024 })
        {
            book.Has(edition).Should().BeTrue();
            foreach (var kind in new[] { TreasureTableKind.Individual, TreasureTableKind.Hoard })
            {
                foreach (var (cr, from, to) in new (double, int, int?)[] { (0.25, 0, 4), (5, 5, 10), (11, 11, 16), (30, 17, null) })
                {
                    var table = book.For(edition, kind, cr);
                    (table?.FromCr, table?.ToCr).Should().Be((from, to), $"{edition} {kind} for challenge {cr}");
                    table?.Rows[^1].To.Should().Be(100, $"{edition} {table.Key} is rolled with a d100");
                    foreach (var draw in (table?.Rows ?? []).SelectMany(r => (r.Items ?? []).Append(r.Valuables)).OfType<TreasureDraw>())
                        book.Table(edition, draw.Table).Should().NotBeNull($"{edition} {table!.Key} draws from {draw.Table}");
                }
            }
        }

        // A 2024 hoard names a rarity, and each theme needs a table of it.
        foreach (var cr in new[] { 0, 5, 11, 17 })
        {
            var hoard = book.For(DndVersion.Edition2024, TreasureTableKind.Hoard, cr)!;
            var rarities = book.Table(DndVersion.Edition2024, hoard.Rows[0].Items![0].Table)!;
            foreach (var row in rarities.Rows)
            {
                foreach (var theme in Enum.GetValues<TreasureTheme>())
                    book.Items(DndVersion.Edition2024, row.Rarity!, theme).Should().ContainSingle($"{theme} {row.Rarity}");
                book.Items(DndVersion.Edition2024, row.Rarity!, null).Should().HaveCount(4, "any theme");
            }
        }
    }

    // 5etools lists the rare Wand of Enemy Detection among the common items; the printed book does not.
    [Fact]
    public async Task An_item_of_a_2024_theme_table_has_the_rarity_of_its_table()
    {
        var file = await new CanonicalJsonLoader().LoadAsync(TestPaths.RepoFile("books/canonical/dmg24.json"), Ct);
        var rarities = file.Entities.Where(e => e.Type == EntityType.MagicItem && e.Fields.TryGetProperty("rarity", out _))
            .ToLookup(e => e.Name, e => e.Fields.GetProperty("rarity").GetString(), StringComparer.OrdinalIgnoreCase);

        var compared = 0;
        using var scope = new AssertionScope();
        foreach (var table in file.TreasureTables.Where(t => t.Theme is not null))
        {
            foreach (var name in table.Rows.SelectMany(r => r.Names!))
            {
                // Items with several forms are "varies" in the book.
                if (rarities[name].FirstOrDefault() is not { } rarity || rarity == "varies") continue;
                compared++;
                rarity.Should().BeEquivalentTo(table.Rarity, $"{name} is in {table.Key}");
            }
        }
        compared.Should().BePositive();
    }

    private static EntityEnvelope Entity(string id) => new(
        id, EntityType.Lore, id, "DMG", "Edition2014", 1, new FirstAppearance("DMG", "Edition2014", 1), [], [], "t",
        JsonDocument.Parse("{}").RootElement.Clone());

    private static readonly CanonicalTreasureTable Gems = new("b.lore.gems", TreasureTableKind.Gemstones, "gems-10",
        Worth: 10, Rows: [new(1, 2, Names: ["Azurite"]), new(3, 4, Names: ["Quartz"])]);

    private static readonly CanonicalTreasureTable Hoard = new("b.lore.hoard", TreasureTableKind.Hoard, "hoard-0-4",
        FromCr: 0, ToCr: 4, Coins: [new(6, 6, 100, Coin.Copper)],
        Rows: [new(1, 100, Valuables: new("gems-10", new(2, 6, 1)))]);

    private static CanonicalJsonFile Book(params CanonicalTreasureTable[] tables) => new(
        "2", new CanonicalBookMetadata("DMG", "Edition2014", "h", "DMG"),
        [Entity("b.lore.gems"), Entity("b.lore.hoard")])
    {
        TreasureTables = tables,
    };

    [Fact]
    public async Task A_rebuild_replaces_a_books_tables_and_adds_no_second_one()
    {
        var projector = new StructuredFactProjector(new TestDb(pg));
        await projector.ProjectAsync(Book(Gems, Hoard), Ct);
        await projector.ProjectAsync(Book(Gems with { Worth = 50 }), Ct);
        await projector.ProjectAsync(Book(Gems with { Worth = 50 }), Ct);
        var book = await StoredAsync();

        await using var db = pg.NewContext();
        (await db.Set<TreasureTableDbRow>().Select(r => r.Key).ToListAsync(Ct)).Should().Equal("gems-10");
        book.Table(DndVersion.Edition2014, "gems-10").Should().BeEquivalentTo(Gems with { Worth = 50 });
        book.Has(DndVersion.Edition2024).Should().BeFalse();
    }

    [Fact]
    public async Task A_broken_table_of_a_book_file_is_refused()
    {
        var path = Path.Combine(Path.GetTempPath(), $"treasure-{Guid.NewGuid():N}.json");
        (string Why, CanonicalJsonFile File)[] broken =
        [
            ("unknown entity", Book(Gems with { EntityId = "b.lore.other" })),
            ("twice", Book(Gems, Gems)),
            ("a gap", Book(Gems with { Rows = [new(1, 1, Names: ["Azurite"]), new(3, 4, Names: ["Quartz"])] })),
            ("short of its die", Book(Gems with { Rows = [new(1, 3, Names: ["Azurite"])] })),
            ("an unknown table", Book(Hoard)),
            ("dice without sides", Book(Gems, Hoard with { Coins = [new(6, 0, 100, Coin.Copper)] })),
            ("money without a coin", Book(Gems, Hoard with { Coins = [new(6, 6, 100)] })),
            ("a row that gives nothing to name", Book(Gems with { Rows = [new(1, 4)] })),
        ];
        try
        {
            using var _ = new AssertionScope();
            foreach (var (why, file) in broken.Prepend(("good", Book(Gems, Hoard))))
            {
                await new CanonicalJsonWriter().WriteAsync(path, file, Ct);
                CanonicalJsonLoader.Invalidate(path);
                var load = () => new CanonicalJsonLoader().LoadAsync(path, Ct);
                if (why == "good") (await load()).TreasureTables.Should().BeEquivalentTo(file.TreasureTables);
                else await load.Should().ThrowAsync<CanonicalJsonSchemaException>(why);
            }
        }
        finally
        {
            File.Delete(path);
        }
    }
}