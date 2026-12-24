using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>Taking back <c>FightTempHp</c> restores <c>app_save_fight_hp</c> exactly as it was.</summary>
[Collection("postgres")]
public sealed class FightTempHpMigrationTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string PreviousMigration = "20261224094629_FightEncounter";
    private const string OldSignature = "app_save_fight_hp(bigint, integer)";
    private const string NewSignature = "app_save_fight_hp(bigint, integer, integer)";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly string _databaseName = $"fight_temp_migration_test_{Guid.NewGuid():N}";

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

    // The definition, its owner and who may run it; null when there is no such function.
    private static Task<string?> FunctionAsync(AppDbContext db, string signature) => db.Database.SqlQuery<string?>(
        $"""
        SELECT (SELECT pg_get_functiondef(p.oid) || pg_get_userbyid(p.proowner) || p.proacl::text
                  FROM pg_proc p WHERE p.oid = to_regprocedure({signature})) AS "Value"
        """).SingleAsync(Ct);

    [Fact]
    public async Task Down_restores_the_old_fight_hp_function_and_Up_replaces_it_again()
    {
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(new NpgsqlConnectionStringBuilder(pg.Container.GetConnectionString())
            {
                Database = _databaseName,
            }.ConnectionString).Options);
        await db.Database.MigrateAsync(PreviousMigration, Ct);
        var old = await FunctionAsync(db, OldSignature);

        await db.Database.MigrateAsync(cancellationToken: Ct);
        var dropped = await FunctionAsync(db, OldSignature);
        var replaced = await FunctionAsync(db, NewSignature);
        await db.Database.MigrateAsync(PreviousMigration, Ct);

        dropped.Should().BeNull();
        replaced.Should().Contain("\"TempHp\"").And.Contain("SECURITY DEFINER").And.Contain("search_path")
            .And.Contain("dnd_app=X").And.NotContain("{=X", "not for everyone").And.NotContain(",=X");
        (await FunctionAsync(db, NewSignature)).Should().BeNull();
        (await FunctionAsync(db, OldSignature)).Should().Be(old);
    }
}
