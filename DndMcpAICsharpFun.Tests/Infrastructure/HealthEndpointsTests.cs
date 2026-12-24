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
    public async Task Ready_reports_each_check_fails_only_when_unhealthy_and_tells_no_secrets()
    {
        await Ready_OneDegraded_Returns200Degraded();
        await Ready_Unhealthy_Returns503Json();
        await Ready_CheckThrows_BodyHasNoExceptionMessage();
        await Ready_HandWrittenDescriptionWithException_KeepsDescriptionOnly();
        await Health_IgnoresReadyChecks();
    }

    private static async Task Ready_OneDegraded_Returns200Degraded()
    {
        await using var app = await StartAsync(
            ("a", () => HealthCheckResult.Healthy()),
            ("b", () => HealthCheckResult.Degraded("Ollama is unreachable")));
        var response = await app.GetTestClient().GetAsync("/ready", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        doc.RootElement.GetProperty("status").GetString().Should().Be("Degraded");
    }

    private static async Task Ready_Unhealthy_Returns503Json()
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

    private static async Task Ready_CheckThrows_BodyHasNoExceptionMessage()
    {
        await using var app = await StartAsync(
            ("db", () => throw new InvalidOperationException("Host=secret-db;Password=pw")));
        var response = await app.GetTestClient().GetAsync("/ready", TestContext.Current.CancellationToken);

        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        response.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
        body.Should().NotContain("secret-db").And.NotContain("pw");
    }

    private static async Task Ready_HandWrittenDescriptionWithException_KeepsDescriptionOnly()
    {
        await using var app = await StartAsync(
            ("db", () => HealthCheckResult.Unhealthy("Postgres is unreachable", new Exception("Host=secret-db;Password=pw"))));
        var response = await app.GetTestClient().GetAsync("/ready", TestContext.Current.CancellationToken);

        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        body.Should().Contain("Postgres is unreachable").And.NotContain("secret-db").And.NotContain("pw");
    }

    private static async Task Health_IgnoresReadyChecks()
    {
        await using var app = await StartAsync(("db", () => HealthCheckResult.Unhealthy("down")));
        var response = await app.GetTestClient().GetAsync("/health", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Be("Healthy");
    }

}