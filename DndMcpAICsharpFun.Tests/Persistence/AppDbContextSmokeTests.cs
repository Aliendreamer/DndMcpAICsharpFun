using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Persistence;

[Collection("postgres")]
public sealed class AppDbContextSmokeTests(PostgresFixture pg) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task All_DbSets_are_queryable_on_a_fresh_migrated_database()
    {
        await using var db = pg.NewContext();
        (await db.Users.CountAsync(TestContext.Current.CancellationToken)).Should().Be(0);
        (await db.Campaigns.CountAsync(TestContext.Current.CancellationToken)).Should().Be(0);
        (await db.Heroes.CountAsync(TestContext.Current.CancellationToken)).Should().Be(0);
        (await db.HeroSnapshots.CountAsync(TestContext.Current.CancellationToken)).Should().Be(0);
        (await db.ChatTurns.CountAsync(TestContext.Current.CancellationToken)).Should().Be(0);
        (await db.IngestionRecords.CountAsync(TestContext.Current.CancellationToken)).Should().Be(0);
    }

    [Fact]
    public async Task HeroSnapshot_CharacterSheet_round_trips_through_the_json_column()
    {
        await using (var db = pg.NewContext())
        {
            db.HeroSnapshots.Add(new HeroSnapshot(0, 1, 1, "S1", 5,
                DateTime.UtcNow, new CharacterSheet { Race = "Dwarf", Classes = [new ClassLevel { Class = "Cleric", Level = 5 }] }));
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        await using (var db = pg.NewContext())
        {
            var snap = await db.HeroSnapshots.SingleAsync(TestContext.Current.CancellationToken);
            snap.Sheet.Level.Should().Be(5);
            snap.Sheet.Race.Should().Be("Dwarf");
            snap.Sheet.Class.Should().Be("Cleric");
        }
    }


    // Task 4.3 (audit P3): a corrupted/truncated CharacterJson row must not throw out of EF's
    // materialization (AttachLatestSnapshotsAsync batches ALL heroes' latest snapshots in one query, so
    // an unguarded JsonException would take down an entire campaign's hero list for one bad row).
    [Fact]
    public async Task HeroSnapshot_CorruptedCharacterJson_MaterializesAsAnEmptySheet_InsteadOfThrowing()
    {
        await using (var db = pg.NewContext())
        {
            // Damaged after it was saved: the trigger that makes a hero's state reads the sheet of a new version.
            db.HeroSnapshots.Add(new HeroSnapshot(0, 1, 1, "S1", 1, DateTime.UtcNow, new CharacterSheet { Race = "Dwarf" }));
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            await db.Database.ExecuteSqlAsync(
                $"""UPDATE "HeroSnapshots" SET "CharacterJson" = {"{not valid json"}""", TestContext.Current.CancellationToken);
        }

        await using var read = pg.NewContext();
        var act = async () => await read.HeroSnapshots.SingleAsync();

        var result = await act.Should().NotThrowAsync();
        result.Subject.Sheet.Should().BeEquivalentTo(new CharacterSheet());
    }
}