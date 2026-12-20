using DndMcpAICsharpFun.Infrastructure.Langfuse;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Langfuse;

/// <summary>Daily job: deletes Langfuse traces older than <c>Langfuse:RetentionDays</c>. A failure is logged and the schedule goes on.</summary>
public sealed class LangfuseCleanupWorker(
    IServiceScopeFactory scopes,
    IOptions<LangfuseOptions> options,
    TimeProvider clock,
    ILogger<LangfuseCleanupWorker> log) : BackgroundService
{
    private static readonly TimeSpan StartDelay = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan Interval = TimeSpan.FromHours(24);

    private const int MaxRetentionDays = 36500;

    private int _passes;

    /// <summary>How many passes have finished, failed or not (a signal for tests).</summary>
    public int Passes => Volatile.Read(ref _passes);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(StartDelay, clock, stoppingToken);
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

    /// <summary>One pass: delete everything older than now minus the retention.</summary>
    public async Task RunOnceAsync(CancellationToken ct)
    {
        var days = options.Value.RetentionDays;
        if (days is < 1 or > MaxRetentionDays)
        {
            log.LogWarning("Langfuse cleanup skipped: Langfuse:RetentionDays must be between 1 and {Max}", MaxRetentionDays);
            return;
        }

        try
        {
            var cutoff = clock.GetUtcNow().AddDays(-days);
            using var scope = scopes.CreateScope();
            var api = scope.ServiceProvider.GetRequiredService<ILangfuseApi>();
            var deleted = await api.DeleteTracesOlderThanAsync(cutoff, ct);
            log.LogInformation("Langfuse cleanup deleted {Count} traces older than {Cutoff:O}", deleted, cutoff);
        }
        // A timeout is an OperationCanceledException too; only the stopping token means shutdown.
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            log.LogWarning("Langfuse cleanup failed ({Error}); will try again next run", ex.GetType().Name);
        }
    }
}
