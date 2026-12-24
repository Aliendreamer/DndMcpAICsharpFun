using System.Collections.Concurrent;

using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using Testcontainers.PostgreSql;

using Xunit;

[assembly: AssemblyFixture(typeof(DndMcpAICsharpFun.Tests.Persistence.PostgresServer))]

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// The one PostgreSQL container of a test run, started when the first test needs it. The migrations run once, on a template;
/// each <see cref="PostgresFixture"/> borrows a copy of it, so test classes run side by side without seeing each other's rows.
/// Logins belong to the whole server: a test that changes what <c>dnd_app</c> may do goes in the collection "postgres-roles".
/// </summary>
public sealed class PostgresServer : IAsyncDisposable
{
    private const string Template = "dnd_template";

    private readonly Lazy<PostgreSqlContainer> _container = new(() =>
        // Every borrowed database has its own connection pools; the default of 100 connections is too few for them all.
        new PostgreSqlBuilder("postgres:18-alpine").WithCommand("-c", "max_connections=500").Build());
    private readonly Lazy<Task> _started;
    private readonly ConcurrentBag<string> _free = [];
    private int _made;

    public PostgresServer() => _started = new(StartAsync);

    public PostgreSqlContainer Container => _container.Value;

    /// <summary>A migrated database nobody else uses now. It may hold rows of an earlier class.</summary>
    public async Task<string> RentAsync()
    {
        await _started.Value;
        if (_free.TryTake(out var returned)) return returned;

        var database = $"test_{Interlocked.Increment(ref _made)}";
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
        new NpgsqlConnectionStringBuilder(Container.GetConnectionString()) { Database = database }.ConnectionString;

    private async Task StartAsync()
    {
        await Container.StartAsync();
        // The roles live outside the migrations (created by a script in production); password = role name.
        await ExecuteAsync(
            $"CREATE ROLE {PostgresFixture.AppRole} LOGIN PASSWORD '{PostgresFixture.AppRole}' NOSUPERUSER NOBYPASSRLS NOCREATEDB NOCREATEROLE",
            $"CREATE ROLE {PostgresFixture.BadAppRole} LOGIN PASSWORD '{PostgresFixture.BadAppRole}' NOSUPERUSER BYPASSRLS NOCREATEDB NOCREATEROLE",
            $"CREATE ROLE {PostgresFixture.SuperAppRole} LOGIN PASSWORD '{PostgresFixture.SuperAppRole}' SUPERUSER",
            $"CREATE DATABASE {Template}");
        // Not pooled: a database can only be copied while nobody is connected to it.
        var connection = new NpgsqlConnectionStringBuilder(OwnerConnectionString(Template)) { Pooling = false }.ConnectionString;
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(connection).Options);
        await db.Database.MigrateAsync();
    }

    private async Task ExecuteAsync(params string[] statements)
    {
        await using var conn = new NpgsqlConnection(Container.GetConnectionString());
        await conn.OpenAsync();
        foreach (var sql in statements)
        {
            await using var cmd = new NpgsqlCommand(sql, conn);
            await cmd.ExecuteNonQueryAsync();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_container.IsValueCreated) await Container.DisposeAsync();
    }
}
