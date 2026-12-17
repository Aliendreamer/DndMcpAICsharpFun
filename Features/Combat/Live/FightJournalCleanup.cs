using DndMcpAICsharpFun.Infrastructure.Postgres;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>
/// Once, after the actor system is up and without holding the start: removes the journal and snapshots of fights that are
/// over (their row is missing or not Active), left behind when the app died before an ended fight was purged or a
/// campaign was deleted while no actor ran. Only <c>fight-{id}</c> ids are looked at, and a fight with an Active row is
/// never touched. A failure is logged and the next start tries again.
/// </summary>
public sealed partial class FightJournalCleanup(IServiceProvider sp, ILogger<FightJournalCleanup> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Yield(); // the host does not wait for the rest
        try
        {
            var connection = sp.GetRequiredService<IOptions<PostgresOptions>>().Value.AppConnectionString();
            var combats = sp.GetRequiredService<CombatRepository>();

            // Listed first, checked second: a fight that starts meanwhile has its Active row before its first event.
            var journaled = await FightJournal.FightIdsAsync(connection, stoppingToken);
            if (journaled.Count == 0) return;
            var running = (await combats.ActiveIdsAsync(journaled, stoppingToken)).ToHashSet();
            var over = journaled.Where(id => !running.Contains(id)).Select(FightJournal.PersistenceIdOf).ToArray();
            await FightJournal.PurgeAsync(connection, over, stoppingToken);
            if (over.Length > 0) LogCleaned(log, over.Length);
        }
        catch (Exception ex) when (ex is not OperationCanceledException) // never stops the host, even while it shuts down
        {
            LogFailed(log, ex);
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Removed the journal of {Count} fights that were over")]
    private static partial void LogCleaned(ILogger logger, int count);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Removing the journals of fights that are over failed; the next start tries again")]
    private static partial void LogFailed(ILogger logger, Exception ex);
}