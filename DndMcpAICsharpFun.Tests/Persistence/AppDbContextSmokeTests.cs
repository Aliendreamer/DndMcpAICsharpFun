using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Persistence;

[Collection("postgres")]
public sealed class AppDbContextSmokeTests(PostgresFixture pg) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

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
        result.Subject.Sheet.Should().BeEquivalentTo(new CharacterSheet { Unreadable = true });
    }
}