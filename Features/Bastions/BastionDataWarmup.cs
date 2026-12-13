namespace DndMcpAICsharpFun.Features.Bastions;

/// <summary>
/// Pre-loads the Bastion facilities and tables after the host is up, so the first Bastions page is not built from a cold
/// cache. Never blocks startup, logs a failure as a warning, stops at once when the host stops, and never throws.
/// </summary>
public sealed class BastionDataWarmup(
    IServiceScopeFactory scopes, ILogger<BastionDataWarmup> log, TimeSpan? startDelay = null) : BackgroundService
{
    private static readonly TimeSpan DefaultDelay = TimeSpan.FromSeconds(20);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(startDelay ?? DefaultDelay, stoppingToken);
            await using var scope = scopes.CreateAsyncScope();
            await WarmAsync(scope.ServiceProvider.GetRequiredService<IBastionDataSource>(), stoppingToken);
        }
        catch (OperationCanceledException)
        {
            // the host is stopping
        }
        catch (Exception ex)
        {
            log.LogWarning(ex, "Bastion data warm-up stopped early");
        }
    }

    public async Task WarmAsync(IBastionDataSource data, CancellationToken ct)
    {
        try
        {
            var facilities = await data.GetFacilitiesAsync(ct);
            var rules = await data.GetRulesAsync(ct);
            log.LogInformation("Bastion data warm-up finished: {Facilities} facilities, rules empty: {Empty}",
                facilities.Count, rules.IsEmpty);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // the host is stopping
        }
        catch (Exception ex)
        {
            log.LogWarning(ex, "Bastion data warm-up failed");
        }
    }
}
