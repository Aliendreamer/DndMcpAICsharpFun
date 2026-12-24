using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Health;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DndMcpAICsharpFun.Tests.Persistence;

[Collection("postgres")]
public sealed class PostgresHealthCheckTests(PostgresFixture pg) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static IDbContextFactory<AppDbContext> DbFactory(string connectionString)
    {
        var services = new ServiceCollection();
        services.AddDbContextFactory<AppDbContext>(opts => opts.UseNpgsql(connectionString));
        return services.BuildServiceProvider().GetRequiredService<IDbContextFactory<AppDbContext>>();
    }

    [Fact]
    public async Task PostgresHealthCheck_DatabaseReachable_ReturnsHealthy()
    {
        var sut = new PostgresHealthCheck(DbFactory(pg.OwnerConnectionString));

        var result = await sut.CheckHealthAsync(new HealthCheckContext(), CancellationToken.None);

        result.Status.Should().Be(HealthStatus.Healthy);
    }

    [Fact]
    public async Task PostgresHealthCheck_DatabaseUnreachable_ReturnsUnhealthy()
    {
        var sut = new PostgresHealthCheck(
            DbFactory("Host=127.0.0.1;Port=1;Database=x;Username=x;Password=x;Timeout=2"));

        var result = await sut.CheckHealthAsync(new HealthCheckContext(), CancellationToken.None);

        result.Status.Should().Be(HealthStatus.Unhealthy);
        result.Description.Should().Be("Postgres is unreachable");
    }
}