using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// Replays the <c>RemoveEntitiesExtractingStatus</c> migration against a throwaway database frozen at the
/// migration before it: a row left in the removed <c>EntitiesExtracting</c> status is rewritten to
/// <c>JsonIngested</c>, and every other status is untouched. Same isolation approach as
/// <see cref="CampaignEditionMigrationTests"/> (throwaway database on the shared container).
/// </summary>
[Collection("postgres")]
public sealed class RemoveEntitiesExtractingMigrationTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string PreviousMigration = "20261213153548_BastionVersion";

    private string _databaseName = null!;
    private string _connectionString = null!;

    public async ValueTask InitializeAsync()
    {
        _databaseName = $"status_migration_test_{Guid.NewGuid():N}";

        await using var admin = new NpgsqlConnection(pg.Container.GetConnectionString());
        await admin.OpenAsync();
        await using (var create = admin.CreateCommand())
        {
            create.CommandText = $"CREATE DATABASE \"{_databaseName}\"";
            await create.ExecuteNonQueryAsync();
        }

        var builder = new NpgsqlConnectionStringBuilder(pg.Container.GetConnectionString())
        {
            Database = _databaseName,
        };
        _connectionString = builder.ConnectionString;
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
    public async Task Migration_rewrites_a_leftover_EntitiesExtracting_row_and_leaves_other_statuses_alone()
    {
        await using (var db = NewContext())
        {
            await db.Database.MigrateAsync(PreviousMigration, TestContext.Current.CancellationToken);
            await InsertRecordAsync(db, "stuck.pdf", "EntitiesExtracting");
            await InsertRecordAsync(db, "done.pdf", "EntitiesIngested");
            await db.Database.MigrateAsync(TestContext.Current.CancellationToken);
        }

        await using var verify = NewContext();
        var statuses = await verify.Database
            .SqlQueryRaw<string>("""SELECT "Status" AS "Value" FROM "IngestionRecords" WHERE "FileName" = 'stuck.pdf'""")
            .ToListAsync(TestContext.Current.CancellationToken);
        var untouched = await verify.Database
            .SqlQueryRaw<string>("""SELECT "Status" AS "Value" FROM "IngestionRecords" WHERE "FileName" = 'done.pdf'""")
            .ToListAsync(TestContext.Current.CancellationToken);

        statuses.Should().ContainSingle().Which.Should().Be("JsonIngested");
        untouched.Should().ContainSingle().Which.Should().Be("EntitiesIngested");
    }

    private static async Task InsertRecordAsync(AppDbContext db, string fileName, string status) =>
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "IngestionRecords"
                ("BookType", "CreatedAt", "DisplayName", "FileHash", "FileName", "FilePath", "Status", "Version")
            VALUES ('Core', now(), {fileName}, {fileName}, {fileName}, {fileName}, {status}, '2014')
            """);
}
