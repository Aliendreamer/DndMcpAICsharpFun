using Npgsql;

namespace DndMcpAICsharpFun.Infrastructure.Postgres;

/// <summary>PostgreSQL connection settings, bound from the "Postgres" configuration section.</summary>
public sealed class PostgresOptions
{
    public string Host { get; set; } = "postgres";
    public int Port { get; set; } = 5432;
    public string Database { get; set; } = "dnd";

    /// <summary>The owner login: migrations only.</summary>
    public string Username { get; set; } = "dnd";
    public string Password { get; set; } = "dnd";

    /// <summary>The runtime login (row-level security applies to it). Uses the same password as the owner login
    /// unless <see cref="AppPassword"/> is set.</summary>
    public string AppUser { get; set; } = "dnd_app";
    public string AppPassword { get; set; } = "";

    public string EffectiveAppPassword => string.IsNullOrWhiteSpace(AppPassword) ? Password : AppPassword;

    public string ConnectionString() => Build(Username, Password);

    public string AppConnectionString() => Build(AppUser, EffectiveAppPassword);

    // The builder quotes values, so a password containing ';' or '=' cannot break the string.
    private string Build(string user, string password) =>
        new NpgsqlConnectionStringBuilder
        {
            Host = Host, Port = Port, Database = Database, Username = user, Password = password,
        }.ConnectionString;
}