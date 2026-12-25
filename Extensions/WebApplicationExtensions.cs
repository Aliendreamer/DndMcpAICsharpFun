using System.Diagnostics.CodeAnalysis;

using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Mcp;
using DndMcpAICsharpFun.Infrastructure;
using DndMcpAICsharpFun.Infrastructure.Ingestion;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Infrastructure.Postgres;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Extensions;

[ExcludeFromCodeCoverage]
internal static class WebApplicationExtensions
{
    internal static async Task MigrateDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var pg = scope.ServiceProvider.GetRequiredService<IOptions<PostgresOptions>>().Value;
        DbRoleGuard.EnsureSettings(pg);
        // Migrations run as the owner login; everything else runs as the runtime login (dnd_app). A migration that waits
        // for a table's lock makes everybody else wait behind it, so it gives up after 5 seconds and the start fails.
        var ownerLogin = new Npgsql.NpgsqlConnectionStringBuilder(pg.ConnectionString()) { Options = "-c lock_timeout=5s" };
        await using (var owner = new AppDbContext(
            new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(ownerLogin.ConnectionString).Options))
            await owner.Database.MigrateAsync();
        await DbRoleGuard.EnsureSafeAsync(pg, CancellationToken.None);

        // Nothing is running yet (one copy of the app), so a book left Processing would stay refused for good.
        await scope.ServiceProvider
            .GetRequiredService<DndMcpAICsharpFun.Features.Ingestion.Tracking.IIngestionTracker>()
            .FailInterruptedAsync(CancellationToken.None);
        // The queues live in memory, so work still marked as waiting is lost. Nothing starts by itself (GPU).
        await scope.ServiceProvider
            .GetRequiredService<DndMcpAICsharpFun.Features.Ingestion.Tracking.IIngestionTracker>()
            .FailWaitingAsync(CancellationToken.None);

        var seeder = scope.ServiceProvider
            .GetRequiredService<DndMcpAICsharpFun.Features.Resolution.MulticlassSlotTableSeeder>();
        await seeder.SeedAsync(CancellationToken.None);

        // Starting list of popular builds, copied next to the binaries (see the csproj Data/** item).
        var buildSeeder = scope.ServiceProvider
            .GetRequiredService<DndMcpAICsharpFun.Features.PopularBuilds.PopularBuildSeeder>();
        await buildSeeder.SeedAsync(
            Path.Combine(AppContext.BaseDirectory, "Data", "popular-builds.json"), CancellationToken.None);
    }

    internal static void ValidateStartupConfiguration(this WebApplication app)
    {
        var adminOpts = app.Services.GetRequiredService<IOptions<AdminOptions>>().Value;
        if (string.IsNullOrWhiteSpace(adminOpts.ApiKey))
            throw new InvalidOperationException("Admin:ApiKey must be configured. Set the Admin__ApiKey environment variable.");

        var mcpOpts = app.Services.GetRequiredService<IOptions<McpOptions>>().Value;
        if (string.IsNullOrWhiteSpace(mcpOpts.ApiKey))
            app.Logger.LogWarning("Mcp:ApiKey is not configured — the shared MCP key (used by the chat loopback) is disabled; only personal keys can reach /mcp. Set Mcp__ApiKey to enable the shared key.");
    }

    internal static void MapAdminMiddleware(this WebApplication app)
    {
        // Guard both the admin surface and the Prometheus /metrics endpoint with the admin key,
        // so metrics are never reachable by anonymous internet clients (SEC-09).
        app.UseWhen(
            static ctx => (ctx.Request.Path.StartsWithSegments("/admin") && !IsAdminUiPage(ctx.Request))
                || ctx.Request.Path.StartsWithSegments("/metrics"),
            static adminApp => adminApp.UseMiddleware<AdminApiKeyMiddleware>()
        );
    }

    internal static readonly string[] AdminUiPaths = ["/admin", "/admin/users", "/admin/library", "/admin/review", "/admin/maintenance", "/admin/eval"];

    /// <summary>
    /// A browser navigation to one of the Blazor admin pages. Those are guarded by the
    /// <c>dnd-admin</c> role policy, not the API key; every other <c>/admin</c> request still needs the key.
    /// </summary>
    internal static bool IsAdminUiPage(HttpRequest request) =>
        HttpMethods.IsGet(request.Method)
        && request.Headers.Accept.ToString().Contains("text/html", StringComparison.OrdinalIgnoreCase)
        && AdminUiPaths.Any(p => request.Path.Equals(p, StringComparison.OrdinalIgnoreCase)
            || request.Path.Equals(p + "/", StringComparison.OrdinalIgnoreCase));

    internal static void MapObservabilityEndpoints(this WebApplication app)
    {
        var otelOptions = app.Configuration.GetSection("OpenTelemetry").Get<OpenTelemetryOptions>() ?? new OpenTelemetryOptions();
        if (otelOptions.Enabled)
            app.MapPrometheusScrapingEndpoint();
    }
}