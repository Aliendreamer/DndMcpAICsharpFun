using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Infrastructure.Postgres;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

using Npgsql;

using Respawn;
using Respawn.Graph;

using Testcontainers.PostgreSql;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// Starts one PostgreSQL container shared across the "postgres" test collection,
/// applies migrations, and exposes a Respawn-based reset so each test starts clean.
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
    public PostgreSqlContainer Container { get; } =
        new PostgreSqlBuilder("postgres:18-alpine").Build();

    private Respawner _respawner = null!;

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

        await using var conn = new NpgsqlConnection(Container.GetConnectionString());
        await conn.OpenAsync();
        _respawner = await Respawner.CreateAsync(conn, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            SchemasToInclude = ["public"],
            TablesToIgnore = [new Table("__EFMigrationsHistory")],
        });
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

    /// <summary>Reset all tables (keeps the schema/migrations). Call before each test.</summary>
    public async Task ResetAsync()
    {
        await using var conn = new NpgsqlConnection(Container.GetConnectionString());
        await conn.OpenAsync();
        // A late write of the test before (a fight's background save) can deadlock with the deletes; emptying again is safe.
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await _respawner.ResetAsync(conn);
                break;
            }
            catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.DeadlockDetected && attempt < 5)
            {
                await Task.Delay(100 * attempt);
            }
        }

        // Akka's journal and snapshot tables (schema akka) are made by the first actor system that runs; clear what exists.
        await using var akka = new NpgsqlCommand("""
            DO $$
            DECLARE t text;
            BEGIN
                FOR t IN SELECT tablename FROM pg_tables WHERE schemaname = 'akka' LOOP
                    EXECUTE format('TRUNCATE TABLE akka.%I', t);
                END LOOP;
            END $$;
            """, conn);
        await akka.ExecuteNonQueryAsync();
    }

    public async ValueTask DisposeAsync() => await Container.DisposeAsync();
}

[CollectionDefinition("postgres")]
public sealed class PostgresCollection : ICollectionFixture<PostgresFixture>;