using System.Collections.Concurrent;
using System.Net.Sockets;

using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Infrastructure;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using Testcontainers.PostgreSql;

using Xunit;

[assembly: AssemblyFixture(typeof(DndMcpAICsharpFun.Tests.Persistence.PostgresServer))]

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// The one PostgreSQL server of the tests, started when the first test needs it and kept running for the next run
/// (<see cref="KeptContainers"/>). The migrations run once, on a template that is made again when a migration changes; each
/// <see cref="PostgresFixture"/> borrows a copy of it, so test classes run side by side without seeing each other's rows.
/// Logins belong to the whole server: a test that changes what <c>dnd_app</c> may do goes in the collection "postgres-roles".
/// </summary>
public sealed class PostgresServer : IAsyncDisposable
{
    private const string Image = "postgres:18-alpine", TemplatePrefix = "dnd_template_";

    private static readonly string Template = TemplatePrefix + KeptContainers.Fingerprint(
        "", Directory.GetFiles(Path.Combine(Path.GetDirectoryName(TestPaths.RepoFile("DndMcpAICsharpFun.csproj"))!, "Migrations"), "*.cs"));

    private readonly Lazy<PostgreSqlContainer> _container = new(() =>
        // Every borrowed database has its own connection pools; the default of 100 connections is too few for them all.
        new PostgreSqlBuilder(Image).WithCommand("-c", "max_connections=500")
            .WithLabel(KeptContainers.Label, "postgres")
            .WithReuse(_ => KeptContainers.Fingerprint(Image + " 500", []))
            .Build());
    private readonly Lazy<Task> _started;
    private readonly ConcurrentBag<string> _free = [];
    private readonly string _run = Guid.NewGuid().ToString("N")[..8];
    private string _connection = "";
    private int _made;

    public PostgresServer() => _started = new(StartAsync);

    public PostgreSqlContainer Container => _container.Value;

    /// <summary>A migrated database nobody else uses now. It may hold rows of an earlier class.</summary>
    public async Task<string> RentAsync()
    {
        await _started.Value;
        if (_free.TryTake(out var returned)) return returned;

        var database = $"test_{_run}_{Interlocked.Increment(ref _made)}";
        // Rights on the database itself are not copied from a template, so what the migrations took away is repeated.
        await ExecuteAsync(
            $"CREATE DATABASE {database} TEMPLATE {Template}",
            $"GRANT CONNECT ON DATABASE {database} TO {PostgresFixture.AppRole}, {PostgresFixture.BadAppRole}",
            $"REVOKE TEMPORARY ON DATABASE {database} FROM PUBLIC, {PostgresFixture.AppRole}");
        return database;
    }

    public void Return(string database) => _free.Add(database);

    /// <summary>The owner login's connection string for one database.</summary>
    public string OwnerConnectionString(string database) =>
        new NpgsqlConnectionStringBuilder(_connection) { Database = database }.ConnectionString;

    /// <summary>
    /// The container's own address where this machine reaches it (Docker on Linux), else the forwarded port: forwarding costs
    /// 0.7 ms for each round trip, three times the query itself, and a test makes hundreds of them.
    /// </summary>
    private async Task<string> FastestConnectionAsync()
    {
        var forwarded = Container.GetConnectionString();
        try
        {
            using var limit = new CancellationTokenSource(TimeSpan.FromMilliseconds(500));
            using var probe = new TcpClient();
            await probe.ConnectAsync(Container.IpAddress, PostgreSqlBuilder.PostgreSqlPort, limit.Token);
            return new NpgsqlConnectionStringBuilder(forwarded)
            {
                Host = Container.IpAddress, Port = PostgreSqlBuilder.PostgreSqlPort,
            }.ConnectionString;
        }
        catch (Exception e) when (e is SocketException or OperationCanceledException or ArgumentException)
        {
            return forwarded;
        }
    }

    private async Task StartAsync()
    {
        await Container.StartAsync();
        _connection = await FastestConnectionAsync();
        await RemoveLeftoversAsync();
        // The roles live outside the migrations (created by a script in production); password = role name.
        await RoleAsync(PostgresFixture.AppRole, "NOSUPERUSER NOBYPASSRLS NOCREATEDB NOCREATEROLE");
        await RoleAsync(PostgresFixture.BadAppRole, "NOSUPERUSER BYPASSRLS NOCREATEDB NOCREATEROLE");
        await RoleAsync(PostgresFixture.SuperAppRole, "SUPERUSER");
        if ((await NamesAsync($"SELECT datname FROM pg_database WHERE datname = '{Template}'")).Count == 0) await MakeTemplateAsync();
    }

    /// <summary>Under another name until it is complete, so that a run that was stopped half way leaves no half template.</summary>
    private async Task MakeTemplateAsync()
    {
        var unfinished = $"test_{_run}_template";
        await ExecuteAsync($"CREATE DATABASE {unfinished}");
        // Not pooled: a database can only be renamed or copied while nobody is connected to it.
        var connection = new NpgsqlConnectionStringBuilder(OwnerConnectionString(unfinished)) { Pooling = false }.ConnectionString;
        await using (var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(connection).Options))
            await db.Database.MigrateAsync();
        await ExecuteAsync($"ALTER DATABASE {unfinished} RENAME TO {Template}");
    }

    /// <summary>What a stopped run or an older migration left behind. Another run that is going on now is left alone.</summary>
    private async Task RemoveLeftoversAsync()
    {
        const string left = @"(datname LIKE 'test\_%' OR datname LIKE 'rls\_owner\_test\_%')";
        if ((await NamesAsync($"SELECT datname FROM pg_stat_activity WHERE {left}")).Count > 0) return;
        foreach (var name in await NamesAsync(
                     $@"SELECT datname FROM pg_database WHERE {left} OR (datname LIKE 'dnd\_template\_%' AND datname <> '{Template}')"))
            await ExecuteAsync($"DROP DATABASE IF EXISTS \"{name}\" WITH (FORCE)");
        foreach (var name in await NamesAsync(
                     $"SELECT rolname FROM pg_roles WHERE oid >= 16384 AND rolname NOT IN (current_user, '{PostgresFixture.AppRole}', '{PostgresFixture.BadAppRole}', '{PostgresFixture.SuperAppRole}')"))
            await ExecuteAsync($"DROP ROLE IF EXISTS \"{name}\"");
    }

    private async Task RoleAsync(string role, string rights) => await ExecuteAsync(
        $"DO $$ BEGIN CREATE ROLE {role}; EXCEPTION WHEN duplicate_object THEN NULL; END $$",
        $"ALTER ROLE {role} LOGIN PASSWORD '{role}' {rights}");

    private async Task<List<string>> NamesAsync(string sql)
    {
        await using var conn = new NpgsqlConnection(_connection);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        var names = new List<string>();
        while (await reader.ReadAsync()) names.Add(reader.GetString(0));
        return names;
    }

    private async Task ExecuteAsync(params string[] statements)
    {
        await using var conn = new NpgsqlConnection(_connection);
        await conn.OpenAsync();
        foreach (var sql in statements)
        {
            await using var cmd = new NpgsqlCommand(sql, conn);
            await cmd.ExecuteNonQueryAsync();
        }
    }

    /// <summary>Drops this run's databases; the server keeps running.</summary>
    public async ValueTask DisposeAsync()
    {
        if (!_started.IsValueCreated || !_started.Value.IsCompletedSuccessfully) return;
        await Task.WhenAll(Enumerable.Range(1, _made).Select(i => ExecuteAsync($"DROP DATABASE IF EXISTS test_{_run}_{i} WITH (FORCE)")));
    }
}
