using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// Replays the <c>HeroStates</c> migration against a throwaway database (same approach as
/// <see cref="CampaignMembersMigrationTests"/>): existing heroes keep their hit points, and it can be taken back.
/// </summary>
[Collection("postgres")]
public sealed class HeroStatesMigrationTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string PreviousMigration = "20261223001215_CampaignSessions";
    private const string MigrationUnderTest = "20261223195455_HeroStates";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly string _databaseName = $"hero_states_migration_test_{Guid.NewGuid():N}";

    public async ValueTask InitializeAsync() => await OnServerAsync($"CREATE DATABASE \"{_databaseName}\"");

    public async ValueTask DisposeAsync() =>
        await OnServerAsync($"DROP DATABASE IF EXISTS \"{_databaseName}\" WITH (FORCE)");

    private async Task OnServerAsync(string sql)
    {
        await using var server = new NpgsqlConnection(pg.Container.GetConnectionString());
        await server.OpenAsync();
        await using var command = server.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync();
    }

    private AppDbContext NewContext() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseNpgsql(new NpgsqlConnectionStringBuilder(pg.Container.GetConnectionString())
        {
            Database = _databaseName,
        }.ConnectionString).Options);

    private static async Task<long> HeroAsync(AppDbContext db, params string[] sheets)
    {
        var id = await db.Database.SqlQuery<long>($"""
            INSERT INTO "Heroes" ("UserId", "Name", "CreatedAt") VALUES (7, 'h', now()) RETURNING "Id" AS "Value"
            """).ToListAsync(Ct);
        var age = sheets.Length;
        foreach (var sheet in sheets)
        {
            // Oldest first.
            await db.Database.ExecuteSqlAsync($"""
                INSERT INTO "HeroSnapshots" ("HeroId", "SessionNumber", "SessionLabel", "Level", "CreatedAt", "CharacterJson")
                VALUES ({id[0]}, 1, 'L', 1, now() - make_interval(mins => {age--}), {sheet})
                """, Ct);
        }

        return id[0];
    }

    private static async Task<int> HpAsync(AppDbContext db, long hero) =>
        // Only the columns this migration made: the model has later ones.
        await db.HeroStates.Where(s => s.HeroId == hero).Select(s => s.CurrentHp).SingleAsync(Ct);

    [Fact]
    public async Task Existing_heroes_keep_their_newest_hit_points_and_Down_followed_by_Up_works()
    {
        await using var db = NewContext();
        await db.Database.MigrateAsync(PreviousMigration, Ct);
        var hurt = await HeroAsync(db,
            """{"CurrentHitPoints":30,"MaxHitPoints":30}""", """{"CurrentHitPoints":12,"MaxHitPoints":30}""");
        var none = await HeroAsync(db);
        var missing = await HeroAsync(db, """{"MaxHitPoints":30}""");
        var negative = await HeroAsync(db, """{"CurrentHitPoints":-4}""");
        var broken = await HeroAsync(db, "not a sheet");

        await db.Database.MigrateAsync(MigrationUnderTest, Ct);

        (await HpAsync(db, hurt)).Should().Be(12);
        (await HpAsync(db, none)).Should().Be(0);
        (await HpAsync(db, missing)).Should().Be(0);
        (await HpAsync(db, negative)).Should().Be(0);
        (await HpAsync(db, broken)).Should().Be(0);
        var state = await db.HeroStates.Where(s => s.HeroId == hurt)
            .Select(s => new { s.TempHp, s.UsedPactSlots, s.Exhaustion, s.UsedSlots, s.SpentHitDice })
            .SingleAsync(Ct);
        (state.TempHp, state.UsedPactSlots, state.Exhaustion).Should().Be((0, 0, 0));
        state.UsedSlots.Should().Equal(new int[9]);
        state.SpentHitDice.Should().BeEmpty();

        await db.Database.MigrateAsync(PreviousMigration, Ct);
        var later = await HeroAsync(db, """{"CurrentHitPoints":5}""");
        await db.Database.MigrateAsync(MigrationUnderTest, Ct);

        (await HpAsync(db, later)).Should().Be(5);
        (await db.HeroStates.CountAsync(Ct)).Should().Be(6);
    }
}
