using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// Replays the <c>HeroRests</c> migration against a throwaway database (same approach as
/// <see cref="CampaignMembersMigrationTests"/>): it adds its columns, function, trigger and policy, and takes all of it back.
/// </summary>
[Collection("postgres")]
public sealed class HeroRestsMigrationTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string PreviousMigration = "20261223200524_FightHpToHeroState";
    private const string MigrationUnderTest = "20261223221331_HeroRests";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly string _databaseName = $"hero_rests_migration_test_{Guid.NewGuid():N}";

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

    private static async Task<List<string>> ObjectsAsync(AppDbContext db) => await db.Database.SqlQuery<string>($"""
        SELECT column_name::text AS "Value" FROM information_schema.columns
         WHERE table_name = 'HeroStates' AND column_name IN ('ShortRest', 'LastLongRestAt')
        UNION ALL SELECT proname::text FROM pg_proc WHERE proname IN ('app_rest_log_add', 'app_rest_close_for_fight')
        UNION ALL SELECT tgname::text FROM pg_trigger WHERE tgname = 'Combatants_close_short_rest'
        UNION ALL SELECT 'policy allows Rest' FROM pg_policies
         WHERE policyname = 'CampaignLogEntries_insert' AND with_check LIKE '%Rest%'
        """).ToListAsync(Ct);

    [Fact]
    public async Task Up_adds_everything_and_Down_followed_by_Up_works()
    {
        string[] all =
        [
            "ShortRest", "LastLongRestAt", "app_rest_log_add", "app_rest_close_for_fight",
            "Combatants_close_short_rest", "policy allows Rest",
        ];
        await using var db = NewContext();
        await db.Database.MigrateAsync(PreviousMigration, Ct);
        (await ObjectsAsync(db)).Should().BeEmpty();

        await db.Database.MigrateAsync(MigrationUnderTest, Ct);
        (await ObjectsAsync(db)).Should().BeEquivalentTo(all);

        await db.Database.MigrateAsync(PreviousMigration, Ct);
        (await ObjectsAsync(db)).Should().BeEmpty();
        (await db.Database.SqlQuery<int>($"""
            SELECT count(*)::int AS "Value" FROM pg_policies WHERE policyname = 'CampaignLogEntries_insert'
            """).SingleAsync(Ct)).Should().Be(1);

        await db.Database.MigrateAsync(MigrationUnderTest, Ct);
        (await ObjectsAsync(db)).Should().BeEquivalentTo(all);
    }
}
