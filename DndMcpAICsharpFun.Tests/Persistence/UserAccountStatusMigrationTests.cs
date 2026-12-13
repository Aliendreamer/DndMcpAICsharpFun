using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// Replays the <c>UserAccountStatus</c> migration against a throwaway database frozen at the migration before it:
/// users that existed beforehand become <c>Active</c> with a creation date.
/// </summary>
[Collection("postgres")]
public sealed class UserAccountStatusMigrationTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string PreviousMigration = "20261213201055_RemoveUnreachableEntityStatuses";

    private string _databaseName = null!;
    private string _connectionString = null!;

    public async ValueTask InitializeAsync()
    {
        _databaseName = $"user_status_migration_test_{Guid.NewGuid():N}";

        await using var admin = new NpgsqlConnection(pg.Container.GetConnectionString());
        await admin.OpenAsync();
        await using (var create = admin.CreateCommand())
        {
            create.CommandText = $"CREATE DATABASE \"{_databaseName}\"";
            await create.ExecuteNonQueryAsync();
        }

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
    public async Task existing_users_become_active()
    {
        await using (var db = NewContext())
        {
            await db.Database.MigrateAsync(PreviousMigration, TestContext.Current.CancellationToken);
            await db.Database.ExecuteSqlAsync($"""INSERT INTO "Users" ("Username", "KeycloakSubject") VALUES ('old', 'sub-old')""", TestContext.Current.CancellationToken);
            await db.Database.MigrateAsync(TestContext.Current.CancellationToken);
        }

        await using var verify = NewContext();
        var user = await verify.Users.AsNoTracking().SingleAsync(u => u.Username == "old", TestContext.Current.CancellationToken);

        user.Status.Should().Be(DndMcpAICsharpFun.Domain.UserStatus.Active);
        user.CreatedAt.Should().BeAfter(DateTimeOffset.UtcNow.AddMinutes(-10));
        user.DeletedAt.Should().BeNull();
        user.PurgeAfter.Should().BeNull();
    }
}