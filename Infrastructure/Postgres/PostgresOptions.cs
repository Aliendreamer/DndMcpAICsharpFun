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

    /// <summary>The runtime login (row-level security applies to it). No default password: startup fails when empty.</summary>
    public string AppUser { get; set; } = "dnd_app";
    public string AppPassword { get; set; } = "";

    public string ConnectionString() =>
        $"Host={Host};Port={Port};Database={Database};Username={Username};Password={Password}";

    public string AppConnectionString() =>
        $"Host={Host};Port={Port};Database={Database};Username={AppUser};Password={AppPassword}";
}