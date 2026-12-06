using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Resolution;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Persistence;

[Collection("postgres")]
public sealed class MulticlassSlotTableSeederTests(PostgresFixture pg) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private MulticlassSlotTableSeeder CreateSeeder()
    {
        var services = new ServiceCollection();
        services.AddDbContextFactory<DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext>(options =>
            options.UseNpgsql(pg.Container.GetConnectionString()));
        var sp = services.BuildServiceProvider();
        return new MulticlassSlotTableSeeder(
            sp.GetRequiredService<IDbContextFactory<DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext>>());
    }

    [Fact]
    public async Task Seeds_20_rows_and_cites_phb_and_is_idempotent()
    {
        var seeder = CreateSeeder();
        await seeder.SeedAsync(TestContext.Current.CancellationToken);
        await seeder.SeedAsync(TestContext.Current.CancellationToken); // second call must not duplicate

        await using var db = pg.NewContext();
        var table = await db.StructuredTables
            .SingleAsync(t => t.CanonicalId == MulticlassSlotTableSeeder.TableId, TestContext.Current.CancellationToken);
        var rows = await db.StructuredTableRows
            .Where(r => r.TableId == table.Id).OrderBy(r => r.RowIndex).ToListAsync(TestContext.Current.CancellationToken);

        rows.Should().HaveCount(20);

        // Combined caster level 5 -> row index 4: 4/3/2 first/second/third-level slots.
        var cells = JsonSerializer.Deserialize<List<CanonicalCell>>(rows[4].CellsJson)!;
        cells[0].Value.Should().Be("5");   // casterLevel column
        cells[1].Value.Should().Be("4");   // 1st-level slots
        cells[2].Value.Should().Be("3");   // 2nd-level slots
        cells[3].Value.Should().Be("2");   // 3rd-level slots
        cells[1].Provenance!.SourceBook.Should().Be("PHB");
    }

    [Fact]
    public async Task Seeds_half_caster_table_with_20_rows_and_cites_phb()
    {
        var seeder = CreateSeeder();
        await seeder.SeedAsync(TestContext.Current.CancellationToken);
        await seeder.SeedAsync(TestContext.Current.CancellationToken); // second call must not duplicate

        await using var db = pg.NewContext();
        var table = await db.StructuredTables
            .SingleAsync(t => t.CanonicalId == MulticlassSlotTableSeeder.HalfCasterTableId, TestContext.Current.CancellationToken);
        var rows = await db.StructuredTableRows
            .Where(r => r.TableId == table.Id).OrderBy(r => r.RowIndex).ToListAsync(TestContext.Current.CancellationToken);

        rows.Should().HaveCount(20);

        // Paladin/Ranger level 5 -> row index 4: 4/2 first/second-level slots.
        var cells = JsonSerializer.Deserialize<List<CanonicalCell>>(rows[4].CellsJson)!;
        cells[0].Value.Should().Be("5");   // casterLevel column
        cells[1].Value.Should().Be("4");   // 1st-level slots
        cells[2].Value.Should().Be("2");   // 2nd-level slots
        cells[1].Provenance!.SourceBook.Should().Be("PHB");
    }

    [Fact]
    public async Task Seeds_third_caster_table_with_20_rows_and_cites_phb()
    {
        var seeder = CreateSeeder();
        await seeder.SeedAsync(TestContext.Current.CancellationToken);
        await seeder.SeedAsync(TestContext.Current.CancellationToken); // second call must not duplicate

        await using var db = pg.NewContext();
        var table = await db.StructuredTables
            .SingleAsync(t => t.CanonicalId == MulticlassSlotTableSeeder.ThirdCasterTableId, TestContext.Current.CancellationToken);
        var rows = await db.StructuredTableRows
            .Where(r => r.TableId == table.Id).OrderBy(r => r.RowIndex).ToListAsync(TestContext.Current.CancellationToken);

        rows.Should().HaveCount(20);

        // Eldritch Knight/Arcane Trickster level 7 -> row index 6: 4/2 first/second-level slots.
        var cells = JsonSerializer.Deserialize<List<CanonicalCell>>(rows[6].CellsJson)!;
        cells[0].Value.Should().Be("7");   // casterLevel column
        cells[1].Value.Should().Be("4");   // 1st-level slots
        cells[2].Value.Should().Be("2");   // 2nd-level slots
        cells[1].Provenance!.SourceBook.Should().Be("PHB");
    }

    [Fact]
    public async Task Seeds_2024_tables_under_phb24_ids_citing_xphb()
    {
        var seeder = CreateSeeder();
        await seeder.SeedAsync(TestContext.Current.CancellationToken);

        await using var db = pg.NewContext();
        foreach (var (id, level, expected) in new[]
        {
            // XPHB multiclass table row "5: 4 3 2" (books/canonical/phb24.json, Multiclassing).
            ("phb24.table.multiclass-spellcaster", 5, new[] { "4", "3", "2" }),
            // 5etools class-paladin/ranger XPHB rowsSpellProgression: level 1 already has 2 first-level slots.
            ("phb24.table.half-caster-slots", 1, new[] { "2", "0", "0" }),
            ("phb24.table.third-caster-slots", 3, new[] { "2", "0", "0" }),
        })
        {
            var table = await db.StructuredTables.SingleAsync(t => t.CanonicalId == id, TestContext.Current.CancellationToken);
            var rows = await db.StructuredTableRows.Where(r => r.TableId == table.Id).OrderBy(r => r.RowIndex).ToListAsync(TestContext.Current.CancellationToken);
            rows.Should().HaveCount(20);
            var cells = JsonSerializer.Deserialize<List<CanonicalCell>>(rows[level - 1].CellsJson)!;
            cells[0].Value.Should().Be(level.ToString());
            cells.Skip(1).Take(3).Select(c => c.Value).Should().Equal(expected);
            cells[1].Provenance!.SourceBook.Should().Be("XPHB");
        }
    }

    [Fact]
    public void SlotsForCasterLevel_2024_matches_the_xphb_rows_and_2014_is_unchanged()
    {
        var multi5 = MulticlassSlotTableSeeder.SlotsForCasterLevel(new(MulticlassSpellcasting.SlotKind.Multiclass, 5), DndVersion.Edition2024);
        multi5.Should().Equal(4, 3, 2, 0, 0, 0, 0, 0, 0);
        MulticlassSlotTableSeeder.SlotsForCasterLevel(new(MulticlassSpellcasting.SlotKind.Half, 1), DndVersion.Edition2024)
            .Should().Equal(2, 0, 0, 0, 0, 0, 0, 0, 0);
        MulticlassSlotTableSeeder.SlotsForCasterLevel(new(MulticlassSpellcasting.SlotKind.Half, 1), DndVersion.Edition2014).Should().OnlyContain(x => x == 0);
        MulticlassSlotTableSeeder.SlotsForCasterLevel(new(MulticlassSpellcasting.SlotKind.Third, 7), DndVersion.Edition2024)
            .Should().Equal(4, 2, 0, 0, 0, 0, 0, 0, 0);
    }
}