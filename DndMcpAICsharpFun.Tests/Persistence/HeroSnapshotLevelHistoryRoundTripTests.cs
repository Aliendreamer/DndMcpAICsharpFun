using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Persistence;

[Collection("postgres")]
public sealed class HeroSnapshotLevelHistoryRoundTripTests(PostgresFixture pg) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<HeroSnapshot> RoundTrip(CharacterSheet sheet, string label, int session)
    {
        long id;
        await using (var db = pg.NewContext())
        {
            db.HeroSnapshots.Add(new HeroSnapshot(0, 1, session, label, sheet.Level, DateTime.UtcNow, sheet));
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            id = await db.HeroSnapshots.Where(s => s.HeroId == 1 && s.SessionNumber == session).Select(s => s.Id)
                .FirstAsync(TestContext.Current.CancellationToken);
        }
        await using var db2 = pg.NewContext();
        return await db2.HeroSnapshots.SingleAsync(s => s.Id == id, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Old_sheet_without_new_fields_loads_with_empty_history_and_null_rest()
    {
        var old = new CharacterSheet { Race = "Elf" };
        var reloaded = (await RoundTrip(old, "OldSheet", 2)).Sheet;
        reloaded.LevelHistory.Should().BeEmpty();
        reloaded.BaseScores.Should().BeNull();
        reloaded.Origin.Should().BeNull();
        reloaded.Baseline.Should().BeNull();

        var legacy = JsonSerializer.Deserialize<CharacterSheet>("""{"Race":"Elf","Strength":12}""")!;
        legacy.LevelHistory.Should().BeEmpty();
        legacy.Baseline.Should().BeNull();
    }
}
