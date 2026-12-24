using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Resolution;

[Collection("postgres")]
public sealed class ResolveSpellSlotsTests(PostgresFixture pg) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    // ─── helpers ────────────────────────────────────────────────────────────

    private IDbContextFactory<AppDbContext> DbFactory()
    {
        var services = new ServiceCollection();
        services.AddDbContextFactory<AppDbContext>(opts =>
            opts.UseNpgsql(pg.OwnerConnectionString));
        var sp = services.BuildServiceProvider();
        return sp.GetRequiredService<IDbContextFactory<AppDbContext>>();
    }

    private async Task<ResolvedFact> ResolveSpellSlotsForSheet(CharacterSheet sheet)
    {
        var dbf = DbFactory();

        await using var db = pg.NewContext();
        var added = new HeroSnapshot(0, 1, 1, "SpellSlots", sheet.Level, DateTime.UtcNow, sheet);
        db.HeroSnapshots.Add(added);
        await db.SaveChangesAsync();
        // The id of the row just added: an earlier one can sit under hero 1 too once it was moved to a new hero.
        var snapshotId = added.Id;

        var heroes = new HeroRepository(dbf, TimeProvider.System, pg.Gate);
        var svc = new CharacterResolutionService(dbf, heroes);
        return await svc.ResolveOwnedAsync(pg, snapshotId, "spell slots", DndVersion.Edition2014);
    }

    // ─── tests ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task Multiclass_slots_come_from_the_combined_row_with_pact_magic_apart()
    {
        await new MulticlassSlotTableSeeder(DbFactory()).SeedAsync(TestContext.Current.CancellationToken);
        var sheet = new CharacterSheet
        {
            Classes = [new() { Class = "Paladin", Level = 6 }, new() { Class = "Sorcerer", Level = 2 }],
            Charisma = 16,
        };

        var fact = await ResolveSpellSlotsForSheet(sheet);

        fact.Feature.Should().Be("spell slots");
        // combined caster level 5 -> 4/3/2 first/second/third
        fact.Components.Should().Contain(c => c.Label == "level 1 slots" && c.Value == "4");
        fact.Components.Should().Contain(c => c.Label == "level 3 slots" && c.Value == "2");
        fact.Components.First(c => c.Label == "level 1 slots").Provenance!.SourceBook.Should().Be("PHB");
        fact.Confidence.Should().Be("ok");

        var withPact = new CharacterSheet
        {
            Classes = [new() { Class = "Warlock", Level = 3 }, new() { Class = "Sorcerer", Level = 2 }],
            Charisma = 16,
        };

        var mixed = await ResolveSpellSlotsForSheet(withPact);

        // combined level counts only the Sorcerer (2) -> 3/0 slots
        mixed.Components.Should().Contain(c => c.Label == "level 1 slots" && c.Value == "3");
        // pact is separate and carries no table provenance
        var pact = mixed.Components.Single(c => c.Label == "pact magic");
        pact.Value.Should().Contain("2");  // 2 slots at 2nd level
        pact.Provenance.Should().BeNull();

        var martial = new CharacterSheet
        {
            Classes = [new() { Class = "Rogue", Level = 3 }, new() { Class = "Fighter", Level = 2 }],
        };

        var none = await ResolveSpellSlotsForSheet(martial);

        none.Value.Should().Contain("no spellcasting");
        none.Confidence.Should().Be("needsReview");
    }
}