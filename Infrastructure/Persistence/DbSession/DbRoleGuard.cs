using DndMcpAICsharpFun.Infrastructure.Postgres;

using Npgsql;

namespace DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

/// <summary>Startup check: the runtime login must be a plain role, or row-level security would not apply to it.</summary>
public static class DbRoleGuard
{
    /// <summary>The settings checks that need no database; run them before migrating so bad settings fail clearly.</summary>
    public static void EnsureSettings(PostgresOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.AppPassword))
            throw new InvalidOperationException(
                "Postgres__AppPassword must be set: the app runs as its own database login (Postgres__AppUser).");
        if (string.Equals(options.AppUser, options.Username, StringComparison.Ordinal))
            throw new InvalidOperationException(
                $"Postgres__AppUser '{options.AppUser}' is the owner login; table owners bypass row-level security. " +
                "Set Postgres__AppUser to the runtime role (dnd_app).");
    }

    /// <summary>Settings checks plus the <c>pg_roles</c> checks; run after migrating.</summary>
    public static async Task EnsureSafeAsync(PostgresOptions options, CancellationToken ct)
    {
        EnsureSettings(options);

        await using var conn = new NpgsqlConnection(options.AppConnectionString());
        await conn.OpenAsync(ct);
        await using var cmd = new NpgsqlCommand(
            "SELECT rolsuper, rolbypassrls FROM pg_roles WHERE rolname = current_user", conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct))
            throw new InvalidOperationException(
                $"Postgres__AppUser '{options.AppUser}' was not found in pg_roles.");
        if (reader.GetBoolean(0) || reader.GetBoolean(1))
            throw new InvalidOperationException(
                $"Postgres__AppUser '{options.AppUser}' is a superuser or has BYPASSRLS; row-level security would not apply. " +
                "Use a plain role (NOSUPERUSER NOBYPASSRLS).");
        await reader.CloseAsync();

        // A member of the table-owner role can SET ROLE to it and step out of row-level security. MEMBER also catches
        // a NOINHERIT membership, which USAGE (privilege inheritance) misses.
        await using var member = new NpgsqlCommand(
            "SELECT t.tableowner FROM pg_tables t WHERE t.schemaname = 'public' AND t.tablename = 'Campaigns' " +
            "AND pg_has_role(current_user, t.tableowner, 'MEMBER')", conn);
        if (await member.ExecuteScalarAsync(ct) is string ownerRole)
            throw new InvalidOperationException(
                $"Postgres__AppUser '{options.AppUser}' is a member of the table-owner role '{ownerRole}'; " +
                "it could switch to the owner and bypass row-level security. Revoke that membership.");

        // Any other (non-built-in) role membership is a SET ROLE route the policies were not written for.
        await using var groups = new NpgsqlCommand(
            "SELECT r.rolname FROM pg_auth_members m JOIN pg_roles r ON r.oid = m.roleid " +
            "WHERE m.member = (SELECT oid FROM pg_roles WHERE rolname = current_user) AND r.rolname NOT LIKE 'pg\\_%' " +
            "ORDER BY r.rolname LIMIT 1", conn);
        if (await groups.ExecuteScalarAsync(ct) is string groupRole)
            throw new InvalidOperationException(
                $"Postgres__AppUser '{options.AppUser}' is a member of the role '{groupRole}'; the runtime login must belong to no role.");
    }
}