using System.Collections.Concurrent;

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
/// A migrated database of the run's one <see cref="PostgresServer"/>, borrowed by one test class (see
/// <see cref="DatabaseCollectionFactory"/>), with a reset so each test starts clean.
/// </summary>
public sealed class PostgresFixture(PostgresServer server) : IAsyncLifetime
{
    private readonly ConcurrentDictionary<DbSessionContext, DbContextOptions<AppDbContext>> _appOptions = new();
    private DbContextOptions<AppDbContext>? _ownerOptions;
    private string? _database;

    /// <summary>The server's container. Never connect with its own connection string: use <see cref="OwnerConnectionString"/>.</summary>
    public PostgreSqlContainer Container => server.Container;

    /// <summary>Connection string of the owner login (a superuser) to this fixture's database.</summary>
    public string OwnerConnectionString =>
        server.OwnerConnectionString(_database ?? throw new InvalidOperationException("The fixture has no database yet."));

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
        var b = new NpgsqlConnectionStringBuilder(OwnerConnectionString) { Username = role, Password = role };
        return b.ConnectionString;
    }

    /// <summary>Options as the app would be configured: owner login plus the given runtime login.</summary>
    public PostgresOptions OptionsFor(string appUser, string appPassword)
    {
        var b = new NpgsqlConnectionStringBuilder(OwnerConnectionString);
        return new PostgresOptions
        {
            Host = b.Host!, Port = b.Port, Database = b.Database!, Username = b.Username!, Password = b.Password!,
            AppUser = appUser, AppPassword = appPassword,
        };
    }

    public async ValueTask InitializeAsync()
    {
        _database = await server.RentAsync();
        await ResetAsync(); // rows of the class that had it before
    }

    /// <summary>An OWNER-login context, for arranging and asserting; code under test uses <see cref="TestDb"/>.</summary>
    public AppDbContext NewContext() =>
        new(_ownerOptions ??= new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(OwnerConnectionString).Options);

    /// <summary>
    /// The runtime login's options, built once per session object as in the app: building them costs more than most queries,
    /// and a test opens the database up to 100 times. Same retrying configuration as production (EnableRetryOnFailure), so a
    /// repository that opens a bare transaction fails here too instead of only in the running app.
    /// </summary>
    public DbContextOptions<AppDbContext> AppOptions(DbSessionContext session) =>
        _appOptions.GetOrAdd(session, s => new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(AppConnectionString, o => o.EnableRetryOnFailure())
            .AddInterceptors(new DbSessionInterceptor(s), new LookOnlyCommandInterceptor(), new LookOnlyInterceptor()).Options);

    /// <summary>
    /// Empties all tables (keeps the schema/migrations). Call before each test. Plain deletes, not TRUNCATE: on tables this
    /// small a TRUNCATE costs about 150 ms (new files for every table and index), the deletes about 3 ms.
    /// </summary>
    public async Task ResetAsync()
    {
        await using var conn = new NpgsqlConnection(OwnerConnectionString);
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
        await using var conn = new NpgsqlConnection(OwnerConnectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("""
            SELECT coalesce(string_agg(format('%s, open for %s: %s', usename, date_trunc('second', now() - xact_start), left(query, 200)), '; '), 'none found')
            FROM pg_stat_activity
            WHERE datname = current_database() AND state LIKE 'idle in transaction%'
            """, conn);
        return (string)(await cmd.ExecuteScalarAsync())!;
    }

    public ValueTask DisposeAsync()
    {
        if (_database is not null) server.Return(_database);
        return ValueTask.CompletedTask;
    }
}

/// <summary>Each class in it is a collection of its own, see <see cref="DatabaseCollectionFactory"/>.</summary>
[CollectionDefinition(Name)]
public sealed class PostgresCollection : ICollectionFixture<PostgresFixture>
{
    public const string Name = "postgres";
}

/// <summary>Tests that change or check what the logins of the whole server may do: one class after another.</summary>
[CollectionDefinition(Name)]
public sealed class PostgresRolesCollection : ICollectionFixture<PostgresFixture>
{
    public const string Name = "postgres-roles";
}
