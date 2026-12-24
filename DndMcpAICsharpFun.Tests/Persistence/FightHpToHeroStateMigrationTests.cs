using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>Taking back <c>FightHpToHeroState</c> restores <c>app_save_fight_hp</c> exactly as it was.</summary>
[Collection("postgres")]
public sealed class FightHpToHeroStateMigrationTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string PreviousMigration = "20261223195455_HeroStates";
    private const string ThisMigration = "20261223200524_FightHpToHeroState";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly string _databaseName = $"fight_hp_migration_test_{Guid.NewGuid():N}";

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

    private static Task<string> FunctionAsync(AppDbContext db) => db.Database.SqlQuery<string>(
        $"""SELECT pg_get_functiondef('app_save_fight_hp(bigint, integer)'::regprocedure) AS "Value" """).SingleAsync(Ct);

    [Fact]
    public async Task Down_restores_the_old_fight_hp_function_and_Up_replaces_it_again()
    {
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(new NpgsqlConnectionStringBuilder(pg.Container.GetConnectionString())
            {
                Database = _databaseName,
            }.ConnectionString).Options);
        await db.Database.MigrateAsync(PreviousMigration, Ct);
        var old = await FunctionAsync(db);

        await db.Database.MigrateAsync(ThisMigration, Ct);
        var replaced = await FunctionAsync(db);
        await db.Database.MigrateAsync(PreviousMigration, Ct);

        replaced.Should().Contain("HeroStates").And.NotContain("HeroSnapshots");
        (await FunctionAsync(db)).Should().Be(old);
    }
}
