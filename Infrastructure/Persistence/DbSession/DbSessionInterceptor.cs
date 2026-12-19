using System.Data.Common;
using System.Globalization;

using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

/// <summary>
/// Sets the four session settings on every connection EF opens (also on retries), always all four, so a pooled
/// connection never keeps the previous caller's identity.
/// </summary>
public sealed class DbSessionInterceptor(DbSessionContext session) : DbConnectionInterceptor
{
    private const string Sql =
        "SELECT set_config(@k1,@v1,false), set_config(@k2,@v2,false), set_config(@k3,@v3,false), set_config(@k4,@v4,false)";

    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        using var cmd = Build(connection);
        cmd.ExecuteNonQuery();
    }

    public override async Task ConnectionOpenedAsync(
        DbConnection connection, ConnectionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        await using var cmd = Build(connection);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    private DbCommand Build(DbConnection connection)
    {
        var state = session.Current;
        var cmd = connection.CreateCommand();
        cmd.CommandText = Sql;
        Add(cmd, "k1", DbSessionSettings.UserId);
        Add(cmd, "v1", state?.UserId?.ToString(CultureInfo.InvariantCulture) ?? "");
        Add(cmd, "k2", DbSessionSettings.IsAdmin);
        Add(cmd, "v2", state?.IsAdmin == true ? "true" : "false");
        Add(cmd, "k3", DbSessionSettings.Mode);
        Add(cmd, "v3", DbSessionSettings.ModeValue(state?.Mode ?? DbSessionMode.User));
        Add(cmd, "k4", DbSessionSettings.DefaultReadOnly);
        Add(cmd, "v4", DbSessionSettings.OnOff(state?.ReadOnly == true));
        return cmd;
    }

    private static void Add(DbCommand cmd, string name, string value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.Value = value;
        cmd.Parameters.Add(p);
    }
}