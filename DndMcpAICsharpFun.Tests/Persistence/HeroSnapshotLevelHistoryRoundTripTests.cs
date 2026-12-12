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
    public async Task Sheet_with_history_baseline_and_origin_round_trips()
    {
        var sheet = new CharacterSheet
        {
            Race = "Dwarf",
            Classes = [new ClassLevel { Class = "Fighter", Level = 2 }],
            BaseScores = new AbilityScores(15, 14, 13, 12, 10, 8),
            Origin = new HeroOrigin
            {
                Species = "Dwarf", Background = "Soldier", ScoreMethod = "array",
                Increases = new() { ["STR"] = 2, ["CON"] = 1 }, OriginFeat = "Savage Attacker", CustomOrigin = true,
            },
            LevelHistory =
            [
                new LevelStep { Level = 1, Class = "Fighter", ClassLevel = 1, Choices = new() { ["fightingStyle"] = "Defense" } },
                new LevelStep { Level = 2, Class = "Fighter", ClassLevel = 2 },
            ],
            Baseline = new CharacterSheet { Race = "Dwarf", Strength = 16 },
        };

        var reloaded = (await RoundTrip(sheet, "LevelHistoryRoundTrip", 1)).Sheet;

        reloaded.BaseScores.Should().Be(new AbilityScores(15, 14, 13, 12, 10, 8));
        reloaded.Origin!.Increases.Should().Contain("STR", 2);
        reloaded.Origin.OriginFeat.Should().Be("Savage Attacker");
        reloaded.Origin.CustomOrigin.Should().BeTrue();
        reloaded.LevelHistory.Should().HaveCount(2);
        reloaded.LevelHistory[0].Choices["fightingStyle"].Should().Be("Defense");
        reloaded.Baseline!.Strength.Should().Be(16);
        reloaded.Baseline.Baseline.Should().BeNull();
        reloaded.Baseline.LevelHistory.Should().BeEmpty();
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

    [Fact]
    public void Null_baseline_is_omitted_from_json()
    {
        var json = JsonSerializer.Serialize(new CharacterSheet());
        json.Should().NotContain("Baseline").And.NotContain("\"Origin\"").And.NotContain("BaseScores");
    }
}
