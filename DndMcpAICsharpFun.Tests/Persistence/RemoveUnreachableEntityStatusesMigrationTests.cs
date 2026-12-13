using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// Replays the <c>RemoveUnreachableEntityStatuses</c> migration against a throwaway database frozen at the
/// migration before it: rows left in the removed <c>EntitiesExtracted</c> / <c>EntitiesFailed</c> statuses are
/// rewritten to <c>JsonIngested</c>, and every other status is untouched. Same isolation approach as
/// <see cref="RemoveEntitiesExtractingMigrationTests"/> (throwaway database on the shared container).
/// </summary>
[Collection("postgres")]
public sealed class RemoveUnreachableEntityStatusesMigrationTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string PreviousMigration = "20261213195343_RemoveEntitiesExtractingStatus";

    private string _databaseName = null!;
    private string _connectionString = null!;

    public async ValueTask InitializeAsync()
    {
        _databaseName = $"status_migration2_test_{Guid.NewGuid():N}";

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
    public async Task Migration_rewrites_leftover_EntitiesExtracted_and_EntitiesFailed_rows_and_leaves_other_statuses_alone()
    {
        await using (var db = NewContext())
        {
            await db.Database.MigrateAsync(PreviousMigration, TestContext.Current.CancellationToken);
            await InsertRecordAsync(db, "extracted.pdf", "EntitiesExtracted");
            await InsertRecordAsync(db, "failed.pdf", "EntitiesFailed");
            await InsertRecordAsync(db, "done.pdf", "EntitiesIngested");
            await db.Database.MigrateAsync(TestContext.Current.CancellationToken);
        }

        await using var verify = NewContext();
        var extracted = await StatusOfAsync(verify, "extracted.pdf");
        var failed = await StatusOfAsync(verify, "failed.pdf");
        var untouched = await StatusOfAsync(verify, "done.pdf");

        extracted.Should().Be("JsonIngested");
        failed.Should().Be("JsonIngested");
        untouched.Should().Be("EntitiesIngested");
    }

    private static async Task<string> StatusOfAsync(AppDbContext db, string fileName)
    {
        var rows = await db.Database
            .SqlQuery<string>($"""SELECT "Status" AS "Value" FROM "IngestionRecords" WHERE "FileName" = {fileName}""")
            .ToListAsync(TestContext.Current.CancellationToken);
        return rows.Should().ContainSingle().Subject;
    }

    private static async Task InsertRecordAsync(AppDbContext db, string fileName, string status) =>
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "IngestionRecords"
                ("BookType", "CreatedAt", "DisplayName", "FileHash", "FileName", "FilePath", "Status", "Version")
            VALUES ('Core', now(), {fileName}, {fileName}, {fileName}, {fileName}, {status}, '2014')
            """);
}
