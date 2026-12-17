using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Extensions;

using Npgsql;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>
/// Where a fight's journal lives, and the removal of what Akka's own delete leaves behind: the journal keeps the last
/// deleted event (marked, with its payload) so sequence numbers are never reused. A fight that is over has no use for
/// that, and the payload holds its secrets.
/// </summary>
public static partial class FightJournal
{
    /// <summary>The tables Akka.Persistence.Sql creates in <see cref="AkkaExtensions.PersistenceSchema"/>.</summary>
    public const string JournalTable = "journal";

    public const string SnapshotTable = "snapshot";

    private const string Prefix = "fight-";

    /// <summary>How long the journal calls may take unless a caller says otherwise.</summary>
    public static readonly TimeSpan DefaultLimit = TimeSpan.FromSeconds(10);

    private static string[] Tables => [JournalTable, SnapshotTable];

    public static string PersistenceIdOf(long combatId) => $"{Prefix}{combatId}";

    [GeneratedRegex(@"^fight-(\d+)$")]
    private static partial Regex FightId();

    /// <summary>The fight id of a persistence id of ours, or null for anyone else's (they are never touched).</summary>
    public static long? CombatIdOf(string persistenceId) =>
        FightId().Match(persistenceId) is { Success: true } m && long.TryParse(m.Groups[1].Value, out var id) ? id : null;

    /// <summary>Removes every journal and snapshot row of the given persistence ids. Fails after <paramref name="within"/> (<see cref="DefaultLimit"/>).</summary>
    public static async Task PurgeAsync(
        string connectionString, IReadOnlyCollection<string> persistenceIds, CancellationToken ct, TimeSpan? within = null)
    {
        if (persistenceIds.Count == 0) return;
        var max = within ?? DefaultLimit;
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct);
        limit.CancelAfter(max);
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync(limit.Token);
        foreach (var table in Tables)
        {
            await using var cmd = new NpgsqlCommand(
                $"DELETE FROM {AkkaExtensions.PersistenceSchema}.{table} WHERE persistence_id = ANY(@ids)", conn)
            {
                CommandTimeout = (int)Math.Ceiling(max.TotalSeconds),
            };
            cmd.Parameters.AddWithValue("ids", persistenceIds.ToArray());
            await cmd.ExecuteNonQueryAsync(limit.Token);
        }
    }

    /// <summary>The fight ids that have journal or snapshot rows. Empty while Akka has not made its tables yet.</summary>
    public static async Task<IReadOnlyList<long>> FightIdsAsync(string connectionString, CancellationToken ct, TimeSpan? within = null)
    {
        var max = within ?? DefaultLimit;
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct);
        limit.CancelAfter(max);
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync(limit.Token);
        var ids = new HashSet<long>();
        foreach (var table in Tables)
        {
            var name = $"{AkkaExtensions.PersistenceSchema}.{table}";
            await using var exists = new NpgsqlCommand("SELECT to_regclass(@name) IS NOT NULL", conn);
            exists.Parameters.AddWithValue("name", name);
            if (!(bool)(await exists.ExecuteScalarAsync(limit.Token))!) continue;

            await using var cmd = new NpgsqlCommand(
                $"SELECT DISTINCT persistence_id FROM {name} WHERE persistence_id LIKE '{Prefix}%'", conn)
            {
                CommandTimeout = (int)Math.Ceiling(max.TotalSeconds),
            };
            await using var reader = await cmd.ExecuteReaderAsync(limit.Token);
            while (await reader.ReadAsync(limit.Token))
                if (CombatIdOf(reader.GetString(0)) is { } id) ids.Add(id);
        }
        return ids.ToList();
    }
}