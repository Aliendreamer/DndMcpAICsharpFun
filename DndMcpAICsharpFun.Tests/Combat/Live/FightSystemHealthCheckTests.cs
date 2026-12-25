using Akka.Hosting;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

[Collection("postgres")]
public sealed class FightSystemHealthCheckTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static Task<HealthCheckResult> CheckAsync(IRequiredActor<TablesActor> tables)
    {
        var check = new FightSystemHealthCheck(tables, FightHarness.Quick with { RequestTimeout = TimeSpan.FromSeconds(1) });
        return check.CheckHealthAsync(
            new() { Registration = new HealthCheckRegistration("fights", check, HealthStatus.Unhealthy, []) }, Ct);
    }

    [Fact]
    public async Task The_app_is_not_ready_when_the_fight_system_has_stopped()
    {
        var campaign = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        await using var fight = await FightHarness.StartAsync(pg, campaign, FightHarness.Quick);

        (await CheckAsync(fight.Tables)).Status.Should().Be(HealthStatus.Healthy);

        await fight.StopActorsAsync();

        (await CheckAsync(fight.Tables)).Status.Should().Be(HealthStatus.Unhealthy);
    }
}