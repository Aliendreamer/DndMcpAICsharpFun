using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Infrastructure.Postgres;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

using Npgsql;

using Testcontainers.PostgreSql;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// Starts one PostgreSQL container shared across the "postgres" test collection,
/// applies migrations, and exposes a reset so each test starts clean.
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
    public PostgreSqlContainer Container { get; } =
        new PostgreSqlBuilder("postgres:18-alpine").Build();

    /// <summary>Test-only passwords for the runtime login and the deliberately unsafe login.</summary>
    public const string AppRole = "dnd_app", BadAppRole = "bad_app", SuperAppRole = "super_app";

    /// <summary>The ambient database identity shared by every <see cref="TestDb"/> in the collection.</summary>
    public DbSessionContext Session { get; } = new(NullLogger<DbSessionContext>.Instance);

    /// <summary>The campaign access gate over the runtime login and the shared session, for repositories under test.</summary>
    public DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess Gate =>
        new(new TestDb(this), Session, NullLogger<DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess>.Instance);

    /// <summary>Connection string of the runtime login (row-level security applies to it).</summary>
    public string AppConnectionString => ConnectionFor(AppRole);

    public string ConnectionFor(string role)
    {
        var b = new NpgsqlConnectionStringBuilder(Container.GetConnectionString()) { Username = role, Password = role };
        return b.ConnectionString;
    }

    /// <summary>Options as the app would be configured: owner login plus the given runtime login.</summary>
    public PostgresOptions OptionsFor(string appUser, string appPassword)
    {
        var b = new NpgsqlConnectionStringBuilder(Container.GetConnectionString());
        return new PostgresOptions
        {
            Host = b.Host!, Port = b.Port, Database = b.Database!, Username = b.Username!, Password = b.Password!,
            AppUser = appUser, AppPassword = appPassword,
        };
    }

    public async ValueTask InitializeAsync()
    {
        await Container.StartAsync();
        await CreateRolesAsync();
        await using var db = NewContext();
        await db.Database.MigrateAsync();
    }

    // The roles live outside the migrations (created by a script in production); password = role name.
    private async Task CreateRolesAsync()
    {
        await using var conn = new NpgsqlConnection(Container.GetConnectionString());
        await conn.OpenAsync();
        var database = conn.Database;
        var sql = $"""
            CREATE ROLE {AppRole} LOGIN PASSWORD '{AppRole}' NOSUPERUSER NOBYPASSRLS NOCREATEDB NOCREATEROLE;
            GRANT CONNECT ON DATABASE "{database}" TO {AppRole};
            CREATE ROLE {BadAppRole} LOGIN PASSWORD '{BadAppRole}' NOSUPERUSER BYPASSRLS NOCREATEDB NOCREATEROLE;
            GRANT CONNECT ON DATABASE "{database}" TO {BadAppRole};
            CREATE ROLE {SuperAppRole} LOGIN PASSWORD '{SuperAppRole}' SUPERUSER;
            """;
        await using var cmd = new NpgsqlCommand(sql, conn);
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>An OWNER-login context, for arranging and asserting; code under test uses <see cref="TestDb"/>.</summary>
    public AppDbContext NewContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(Container.GetConnectionString()).Options);

    /// <summary>
    /// Empties all tables (keeps the schema/migrations). Call before each test. Plain deletes, not TRUNCATE: on tables this
    /// small a TRUNCATE costs about 150 ms (new files for every table and index), the deletes about 3 ms.
    /// </summary>
    public async Task ResetAsync()
    {
        await using var conn = new NpgsqlConnection(Container.GetConnectionString());
        await conn.OpenAsync();
        // A late write of the test before (a fight's background save) can deadlock with the deletes; emptying again is safe.
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await using var reset = new NpgsqlCommand(ResetSql, conn);
                await reset.ExecuteNonQueryAsync();
                return;
            }
            catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected && attempt < 5)
            {
                await Task.Delay(100 * attempt);
            }
            catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.LockNotAvailable)
            {
                throw new InvalidOperationException(
                    $"A test before this one left a transaction open, so the tables can't be emptied: {await OpenTransactionsAsync()}", e);
            }
        }
    }

    // The replica role switches triggers and foreign keys off for this transaction, so the order does not matter and nothing
    // reacts to the deletes. Akka's journal and snapshot tables (schema akka) are made by the first actor system that runs.
    private const string ResetSql = """
        DO $$
        DECLARE t record;
        BEGIN
            SET LOCAL session_replication_role = replica;
            SET LOCAL lock_timeout = '5s';
            FOR t IN SELECT schemaname, tablename FROM pg_tables
                     WHERE schemaname IN ('public', 'akka') AND tablename <> '__EFMigrationsHistory' LOOP
                EXECUTE format('DELETE FROM %I.%I', t.schemaname, t.tablename);
            END LOOP;
        END $$;
        """;

    private async Task<string> OpenTransactionsAsync()
    {
        await using var conn = new NpgsqlConnection(Container.GetConnectionString());
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("""
            SELECT coalesce(string_agg(format('%s, open for %s: %s', usename, date_trunc('second', now() - xact_start), left(query, 200)), '; '), 'none found')
            FROM pg_stat_activity
            WHERE datname = current_database() AND state LIKE 'idle in transaction%'
            """, conn);
        return (string)(await cmd.ExecuteScalarAsync())!;
    }

    public async ValueTask DisposeAsync() => await Container.DisposeAsync();
}

[CollectionDefinition("postgres")]
public sealed class PostgresCollection : ICollectionFixture<PostgresFixture>;