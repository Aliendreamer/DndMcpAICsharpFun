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
public sealed class ResolveSpellSaveDcTests(PostgresFixture pg) : IAsyncLifetime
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

    private async Task<ResolvedFact> ResolveForSheet(CharacterSheet sheet, string feature)
    {
        var dbf = DbFactory();

        await using var db = pg.NewContext();
        var added = new HeroSnapshot(0, 1, 1, feature, sheet.Level, DateTime.UtcNow, sheet);
        db.HeroSnapshots.Add(added);
        await db.SaveChangesAsync();
        // The id of the row just added: an earlier one can sit under hero 1 too once it was moved to a new hero.
        var snapshotId = added.Id;

        var heroes = new HeroRepository(dbf, TimeProvider.System, pg.Gate);
        var svc = new CharacterResolutionService(dbf, heroes);
        return await svc.ResolveOwnedAsync(pg, snapshotId, feature, DndVersion.Edition2014);
    }

    [Fact]
    public async Task Each_caster_class_and_subclass_reports_its_own_dc_and_attack()
    {
        var sheet = new CharacterSheet
        {
            Classes = [new() { Class = "Cleric", Level = 3 }, new() { Class = "Wizard", Level = 2 }],
            Wisdom = 16,       // Cleric: mod +3
            Intelligence = 14, // Wizard: mod +2
        };
        // total level 5 -> PB +3
        var dc = await ResolveForSheet(sheet, "spell save dc");

        dc.Components.Should().Contain(c => c.Label == "Cleric save DC" && c.Value == "14"); // 8+3+3
        dc.Components.Should().Contain(c => c.Label == "Wizard save DC" && c.Value == "13"); // 8+3+2

        var attack = await ResolveForSheet(sheet, "spell attack");

        attack.Components.Should().Contain(c => c.Label == "Cleric spell attack" && c.Value == "+6"); // 3+3
        attack.Components.Should().Contain(c => c.Label == "Wizard spell attack" && c.Value == "+5"); // 3+2

        foreach (var (cls, subclass) in new[] { ("Fighter", "Eldritch Knight"), ("Rogue", "Arcane Trickster") })
        {
            var third = new CharacterSheet
            {
                Classes = [new() { Class = cls, Subclass = subclass, Level = 7 }],
                Intelligence = 16, // +3, proficiency +3
            };

            var fact = await ResolveForSheet(third, "spell save dc");

            fact.Components.Should().ContainSingle(c => c.Value == "14", subclass);
        }

        var none = new CharacterSheet { Classes = [new() { Class = "Barbarian", Level = 5 }] };
        (await ResolveForSheet(none, "spell save dc")).Confidence.Should().Be("needsReview");
    }
}