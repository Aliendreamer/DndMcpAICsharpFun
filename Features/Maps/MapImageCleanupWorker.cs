using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.Features.Maps;

/// <summary>
/// Daily job: removes stored pictures older than seven days that no map names, such as those of a deleted map. When
/// the store or the rows cannot be read, it removes nothing.
/// </summary>
public sealed partial class MapImageCleanupWorker(
    IMapImageStore store, MapLibraryRepository maps, DbSessionContext session, TimeProvider clock,
    ILogger<MapImageCleanupWorker> log, TimeSpan? startDelay = null) : BackgroundService
{
    private static readonly TimeSpan DefaultStartDelay = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan Interval = TimeSpan.FromHours(24);
    private static readonly TimeSpan KeptFor = TimeSpan.FromDays(7);

    private int _passes;

    /// <summary>How many passes have completed (a signal for tests).</summary>
    public int Passes => Volatile.Read(ref _passes);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(startDelay ?? DefaultStartDelay, clock, stoppingToken);
            using var timer = new PeriodicTimer(Interval, clock);
            do
            {
                await RunOnceAsync(stoppingToken);
                Interlocked.Increment(ref _passes);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // shutting down
        }
    }

    public async Task RunOnceAsync(CancellationToken ct)
    {
        if (!store.IsConfigured) return;
        try
        {
            // The store first: a map added after the listing has no picture in it, so it cannot look unused.
            var cutoff = clock.GetUtcNow() - KeptFor;
            var old = new List<MapImageRef>();
            await foreach (var stored in store.ListAsync(ct))
                if (stored.StoredAt < cutoff) old.Add(stored.Ref);
            if (old.Count == 0) return;

            IReadOnlySet<Guid> named;
            using (session.EnterSystemMode("map picture cleanup"))
                named = await maps.AllImageKeysAsync(ct);

            foreach (var image in old.Where(i => !named.Contains(i.ImageKey)))
                await RemoveAsync(image, ct);
        }
        catch (Exception e) when (!ct.IsCancellationRequested)
        {
            LogFailed(log, e);
        }
    }

    private async Task RemoveAsync(MapImageRef image, CancellationToken ct)
    {
        try
        {
            await store.DeleteAsync(image, ct);
        }
        catch (Exception e) when (!ct.IsCancellationRequested)
        {
            LogNotRemoved(log, e.GetType().Name);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "The cleanup of map pictures failed")]
    private static partial void LogFailed(ILogger logger, Exception error);

    [LoggerMessage(Level = LogLevel.Warning, Message = "An unused map picture was not removed ({Error})")]
    private static partial void LogNotRemoved(ILogger logger, string error);
}
