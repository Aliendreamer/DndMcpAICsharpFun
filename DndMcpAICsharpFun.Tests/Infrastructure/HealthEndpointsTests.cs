using System.Net;
using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Health;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Infrastructure;

public sealed class HealthEndpointsTests
{
    private static async Task<WebApplication> StartAsync(params (string Name, Func<HealthCheckResult> Result)[] checks)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        var hc = builder.Services.AddHealthChecks();
        foreach (var (name, result) in checks)
            hc.AddCheck(name, result, tags: [HealthEndpoints.ReadyTag]);

        var app = builder.Build();
        app.MapDndHealthEndpoints();
        await app.StartAsync(TestContext.Current.CancellationToken);
        return app;
    }

    [Fact]
    public async Task Ready_AllHealthy_Returns200Json()
    {
        await using var app = await StartAsync(("a", () => HealthCheckResult.Healthy()), ("b", () => HealthCheckResult.Healthy()));
        var response = await app.GetTestClient().GetAsync("/ready", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/json");
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        doc.RootElement.GetProperty("status").GetString().Should().Be("Healthy");
        var checks = doc.RootElement.GetProperty("checks");
        checks.GetArrayLength().Should().Be(2);
        foreach (var c in checks.EnumerateArray())
        {
            c.GetProperty("name").GetString().Should().NotBeNullOrEmpty();
            c.GetProperty("status").GetString().Should().Be("Healthy");
            c.GetProperty("durationMs").GetInt64().Should().BeGreaterThanOrEqualTo(0);
        }
    }

    [Fact]
    public async Task Ready_OneDegraded_Returns200Degraded()
    {
        await using var app = await StartAsync(
            ("a", () => HealthCheckResult.Healthy()),
            ("b", () => HealthCheckResult.Degraded("Ollama is unreachable")));
        var response = await app.GetTestClient().GetAsync("/ready", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        doc.RootElement.GetProperty("status").GetString().Should().Be("Degraded");
    }

    [Fact]
    public async Task Ready_Unhealthy_Returns503Json()
    {
        await using var app = await StartAsync(
            ("a", () => HealthCheckResult.Healthy()),
            ("db", () => HealthCheckResult.Unhealthy("Postgres is unreachable")));
        var response = await app.GetTestClient().GetAsync("/ready", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/json");
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        doc.RootElement.GetProperty("status").GetString().Should().Be("Unhealthy");
        doc.RootElement.GetProperty("checks").EnumerateArray()
            .Should().Contain(c => c.GetProperty("name").GetString() == "db"
                                   && c.GetProperty("status").GetString() == "Unhealthy");
    }

    [Fact]
    public async Task Ready_CheckThrows_BodyHasNoExceptionMessage()
    {
        await using var app = await StartAsync(
            ("db", () => throw new InvalidOperationException("Host=secret-db;Password=pw")));
        var response = await app.GetTestClient().GetAsync("/ready", TestContext.Current.CancellationToken);

        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        response.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
        body.Should().NotContain("secret-db").And.NotContain("pw");
    }

    [Fact]
    public async Task Ready_HandWrittenDescriptionWithException_KeepsDescriptionOnly()
    {
        await using var app = await StartAsync(
            ("db", () => HealthCheckResult.Unhealthy("Postgres is unreachable", new Exception("Host=secret-db;Password=pw"))));
        var response = await app.GetTestClient().GetAsync("/ready", TestContext.Current.CancellationToken);

        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        body.Should().Contain("Postgres is unreachable").And.NotContain("secret-db").And.NotContain("pw");
    }

    [Fact]
    public async Task HealthReady_Alias_MatchesReady()
    {
        await using var app = await StartAsync(
            ("a", () => HealthCheckResult.Healthy()),
            ("b", () => HealthCheckResult.Degraded("x")));
        var client = app.GetTestClient();
        var ready = await client.GetAsync("/ready", TestContext.Current.CancellationToken);
        var alias = await client.GetAsync("/health/ready", TestContext.Current.CancellationToken);

        alias.StatusCode.Should().Be(ready.StatusCode);
        using var a = JsonDocument.Parse(await alias.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        using var r = JsonDocument.Parse(await ready.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        a.RootElement.GetProperty("status").GetString().Should().Be(r.RootElement.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Health_IgnoresReadyChecks()
    {
        await using var app = await StartAsync(("db", () => HealthCheckResult.Unhealthy("down")));
        var response = await app.GetTestClient().GetAsync("/health", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Be("Healthy");
    }

    [Fact]
    public void AddDndHealthChecks_RegistersReadyChecks()
    {
        using var provider = new ServiceCollection().AddDndHealthChecks().Services.BuildServiceProvider();
        var regs = provider.GetRequiredService<IOptions<HealthCheckServiceOptions>>().Value.Registrations
            .ToDictionary(r => r.Name);

        regs.Keys.Should().BeEquivalentTo(["postgres", "qdrant", "ollama"]);
        foreach (var reg in regs.Values)
        {
            reg.Tags.Should().Contain(HealthEndpoints.ReadyTag);
            reg.Timeout.Should().Be(HealthEndpoints.CheckTimeout);
        }
        regs["postgres"].FailureStatus.Should().Be(HealthStatus.Unhealthy);
        regs["qdrant"].FailureStatus.Should().Be(HealthStatus.Unhealthy);
        regs["ollama"].FailureStatus.Should().Be(HealthStatus.Degraded);
    }
}