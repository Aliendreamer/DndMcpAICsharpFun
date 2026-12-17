using Npgsql;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>
/// Removes what Akka's own delete leaves behind: the journal keeps the last deleted event (marked, with its payload) so
/// sequence numbers are never reused. A fight that is over has no use for that, and the payload holds its secrets.
/// </summary>
public static class FightJournal
{
    // The tables Akka.Persistence.Sql creates in the akka schema.
    private const string Journal = "akka.journal";
    private const string Snapshots = "akka.snapshot";

    public static async Task PurgeAsync(string connectionString, string persistenceId, CancellationToken ct)
    {
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync(ct);
        foreach (var table in new[] { Journal, Snapshots })
        {
            await using var cmd = new NpgsqlCommand($"DELETE FROM {table} WHERE persistence_id = @id", conn);
            cmd.Parameters.AddWithValue("id", persistenceId);
            await cmd.ExecuteNonQueryAsync(ct);
        }
    }
}