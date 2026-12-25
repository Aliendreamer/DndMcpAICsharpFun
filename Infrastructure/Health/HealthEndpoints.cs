using System.Text.Json;

using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Infrastructure.Ollama;
using DndMcpAICsharpFun.Infrastructure.Qdrant;

using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DndMcpAICsharpFun.Infrastructure.Health;

public static class HealthEndpoints
{
    public const string ReadyTag = "ready";

    public static readonly TimeSpan CheckTimeout = TimeSpan.FromSeconds(3);

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static IHealthChecksBuilder AddDndHealthChecks(this IServiceCollection services) =>
        services.AddHealthChecks()
            .AddCheck<PostgresHealthCheck>("postgres", HealthStatus.Unhealthy, [ReadyTag], CheckTimeout)
            .AddCheck<QdrantHealthCheck>("qdrant", HealthStatus.Unhealthy, [ReadyTag], CheckTimeout)
            .AddCheck<FightSystemHealthCheck>("fights", HealthStatus.Unhealthy, [ReadyTag], CheckTimeout)
            .AddCheck<OllamaHealthCheck>("ollama", HealthStatus.Degraded, [ReadyTag], CheckTimeout);

    public static IEndpointRouteBuilder MapDndHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => false });

        var ready = new HealthCheckOptions
        {
            Predicate = r => r.Tags.Contains(ReadyTag),
            ResponseWriter = WriteReadyJsonAsync,
        };
        app.MapHealthChecks("/ready", ready);
        app.MapHealthChecks("/health/ready", ready);
        return app;
    }

    internal static Task WriteReadyJsonAsync(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "application/json";
        var body = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                durationMs = (long)e.Value.Duration.TotalMilliseconds,
                // The framework copies a thrown exception's message into Description; drop only that.
                description = e.Value.Exception is not null && e.Value.Description == e.Value.Exception.Message
                    ? null
                    : e.Value.Description,
            }),
        };
        return context.Response.WriteAsync(JsonSerializer.Serialize(body, JsonOptions), context.RequestAborted);
    }
}