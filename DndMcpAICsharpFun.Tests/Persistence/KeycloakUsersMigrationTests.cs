using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// Replays the <c>KeycloakUsers</c> migration against a throwaway database frozen at the migration just before it
/// (same approach as <see cref="CampaignEditionMigrationTests"/>): identity moves to Keycloak, so every user-owned
/// row is discarded while reference data survives.
/// </summary>
[Collection("postgres")]
public sealed class KeycloakUsersMigrationTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string PreviousMigration = "20261205103357_AddMcpApiKeys";
    private const string MigrationUnderTest = "20261207133930_KeycloakUsers";

    private static readonly string[] UserOwnedTables =
    [
        "Users", "Campaigns", "CampaignLogEntries", "ChatNotes", "ChatTurns", "Heroes", "HeroSnapshots",
        "McpApiKeys", "Notes", "Combats", "Combatants",
    ];

    private string _databaseName = null!;
    private string _connectionString = null!;

    public async ValueTask InitializeAsync()
    {
        _databaseName = $"keycloak_users_migration_test_{Guid.NewGuid():N}";

        await using var admin = new NpgsqlConnection(pg.Container.GetConnectionString());
        await admin.OpenAsync(TestContext.Current.CancellationToken);
        await using var create = admin.CreateCommand();
        create.CommandText = $"CREATE DATABASE \"{_databaseName}\"";
        await create.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);

        _connectionString = new NpgsqlConnectionStringBuilder(pg.Container.GetConnectionString())
        {
            Database = _databaseName,
        }.ConnectionString;
    }

    public async ValueTask DisposeAsync()
    {
        await using var admin = new NpgsqlConnection(pg.Container.GetConnectionString());
        await admin.OpenAsync();
        await using var drop = admin.CreateCommand();
        drop.CommandText = $"DROP DATABASE IF EXISTS \"{_databaseName}\" WITH (FORCE)";
        await drop.ExecuteNonQueryAsync();
    }

    private AppDbContext NewContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(_connectionString).Options);

    [Fact]
    public async Task FreshStartMigration_EmptiesUserOwnedTables()
    {
        var ct = TestContext.Current.CancellationToken;
        await using (var db = NewContext())
        {
            await db.Database.MigrateAsync(PreviousMigration, ct);
            await SeedPreMigrationRowsAsync(db);
            foreach (var table in UserOwnedTables)
                (await CountAsync(db, table)).Should().Be(1, $"{table} is seeded before the migration");

            await db.Database.MigrateAsync(MigrationUnderTest, ct);
        }

        await using var verify = NewContext();
        foreach (var table in UserOwnedTables)
            (await CountAsync(verify, table)).Should().Be(0, $"{table} is user-owned data and must be discarded");

        (await CountAsync(verify, "Bm25BookStats")).Should().Be(1, "reference data is untouched");
        (await CountAsync(verify, "Bm25TermStats")).Should().Be(1, "reference data is untouched");

        var columns = await verify.Database
            .SqlQuery<string>($"SELECT column_name AS \"Value\" FROM information_schema.columns WHERE table_name = 'Users'")
            .ToListAsync(ct);
        columns.Should().NotContain(["PasswordHash", "IsAdmin"]);
        columns.Should().Contain(["KeycloakSubject", "Email"]);
    }

    private static async Task<int> CountAsync(AppDbContext db, string table)
    {
        var connection = db.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
            await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = $"SELECT count(*) FROM \"{table}\"";
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(TestContext.Current.CancellationToken));
    }

    /// <summary>One row per table, shaped like the schema BEFORE this migration (raw SQL: the current model differs).</summary>
    private static async Task SeedPreMigrationRowsAsync(AppDbContext db) =>
        await db.Database.ExecuteSqlRawAsync("""
            INSERT INTO "Users" ("Username", "PasswordHash") VALUES ('legacy', 'hash');
            INSERT INTO "Campaigns" ("UserId", "Name", "Description", "CreatedAt", "Edition", "AllowedBookKeys")
                VALUES (1, 'c', 'd', now(), 0, '{{}}');
            INSERT INTO "CampaignLogEntries" ("CampaignId", "UserId", "CreatedAt", "Hidden", "Kind", "PayloadJson")
                VALUES (1, 1, now(), false, 'k', '{{}}');
            INSERT INTO "Heroes" ("CampaignId", "Name", "CreatedAt") VALUES (1, 'h', now());
            INSERT INTO "HeroSnapshots" ("HeroId", "CreatedAt", "Level", "SessionLabel", "SessionNumber", "CharacterJson")
                VALUES (1, now(), 1, 's', 1, '{{}}');
            INSERT INTO "ChatNotes" ("UserId", "CoveredMessages", "Notes", "UpdatedAt") VALUES (1, 0, 'n', now());
            INSERT INTO "ChatTurns" ("UserId", "Content", "CreatedAt", "Role") VALUES (1, 'c', now(), 'user');
            INSERT INTO "McpApiKeys" ("UserId", "Name", "KeyHash", "Prefix", "CreatedAt")
                VALUES (1, 'k', 'hash', 'dndmcp_', now());
            INSERT INTO "Notes" ("UserId", "CampaignId", "Title", "Content", "CreatedAt", "UpdatedAt")
                VALUES (1, 1, 't', 'c', now(), now());
            INSERT INTO "Combats" ("UserId", "CampaignId", "CreatedAt", "Edition", "Name", "Round", "Status")
                VALUES (1, 1, now(), '2014', 'fight', 0, 'Active');
            INSERT INTO "Combatants" ("CombatId", "AddedOrder", "ConditionsJson", "CurrentHp", "InitiativeModifier",
                                      "IsPlayer", "MaxHp", "Name")
                VALUES (1, 0, '[]', 1, 0, false, 1, 'g');
            INSERT INTO "Bm25BookStats" ("FileHash", "DocumentCount", "TermDfJson", "TotalTokenLength") VALUES ('h', 1, '{{}}', 1);
            INSERT INTO "Bm25TermStats" ("Term", "DocumentFrequency") VALUES ('t', 1);
            """);
}
