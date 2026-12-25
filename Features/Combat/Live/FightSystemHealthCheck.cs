using Akka.Actor;
using Akka.Hosting;

using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>Asks the table actors for a sign of life. No fight is started, read or changed by it.</summary>
public sealed class FightSystemHealthCheck(IRequiredActor<TablesActor> tables, FightTimings? timings = null) : IHealthCheck
{
    internal const string NoAnswerText = "The fight system does not answer";

    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(2);

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var actor = await tables.GetAsync(cancellationToken);
            await actor.Ask<TablesAlive>(new AreTablesAlive(), timings?.RequestTimeout ?? Wait, cancellationToken);
            return HealthCheckResult.Healthy();
        }
        catch (Exception ex)
        {
            return new HealthCheckResult(context.Registration.FailureStatus, NoAnswerText, ex);
        }
    }
}