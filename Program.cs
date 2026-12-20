using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.BookPages;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Library;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Mcp;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using DndMcpAICsharpFun.Infrastructure.Health;
using DndMcpAICsharpFun.Infrastructure.Logging;
using DndMcpAICsharpFun.Infrastructure.Ollama;
using DndMcpAICsharpFun.Infrastructure.Qdrant;

using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

// UseSerilog replaces the MEL logger factory, so MEL filters are ignored: the override has to be a Serilog one.
// Polly's own telemetry logs several Warnings per retry; DndResilience logs the one line we want.
builder.Host.UseSerilog((ctx, cfg) =>
    cfg.ReadFrom.Configuration(ctx.Configuration)
        // Masks keys, emails and connection-string passwords in every event; exception text is not masked.
        .Enrich.WithDndMasking()
        .MinimumLevel.Override("Polly", LogEventLevel.Error)
        // Makes gRPC's per-retry line ("Evaluated retry for failed gRPC call ... Attempt, Retry") visible for Qdrant retries.
        .MinimumLevel.Override("Grpc.Net.Client.Internal.RetryCall", LogEventLevel.Debug));

builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 500 * 1024 * 1024);

builder.Configuration
    .AddJsonFile("Config/appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"Config/appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Options
// Cross-cutting host options (no owning feature extension): admin-api-key + MCP-server auth.
builder.Services.AddOptions<AdminOptions>()
    .BindConfiguration("Admin")
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddOptions<McpOptions>()
    .BindConfiguration("Mcp")
    .ValidateDataAnnotations()
    .ValidateOnStart();

// builder.Services.AddAntiforgery();
// Global exception handler (see app.UseExceptionHandler below): unhandled endpoint exceptions get
// a generic ProblemDetails 500 with no exception detail, instead of the ASP.NET Core default bare
// response falling through past all middleware.
builder.Services.AddProblemDetails();
builder.Services.AddInfrastructureClients(builder.Configuration);
builder.Services.AddIngestionPipeline();
builder.Services.AddRetrieval();
builder.Services.AddWebSearch(builder.Configuration);
builder.Services.AddEntityExtraction(builder.Configuration);
builder.Services.AddObservability(builder.Configuration);
builder.Services.AddDice();
builder.Services.AddBookLibrary();
builder.Services.AddNews(builder.Configuration);
builder.Services.AddLangfuseApi(builder.Configuration);
builder.Services.AddLevelUp();

// Companion UI: persistence, chat, auth, rate limiting, Blazor, and the loopback MCP client.
builder.Services.AddAntiforgery();
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddCombat();
builder.Services.AddDndAkka();
builder.Services.AddBastions();
builder.Services.AddUserAdministration();
builder.Services.AddBookAdministration();
builder.Services.AddEvalRuns();
builder.Services.AddDndChat(builder.Configuration);
builder.Services.AddDndAuthentication(builder.Configuration);
builder.Services.AddDndRateLimiting(builder.Configuration);
// Behind a TLS-terminating reverse proxy: honour forwarded headers so the real client IP and the
// HTTPS scheme are used by rate limiting, auth cookies, and logging. Trusted proxies come from
// ForwardedHeaders:KnownProxies (empty by default → the platform's loopback proxy).
builder.Services.Configure<Microsoft.AspNetCore.Builder.ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedFor
        | Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto;
    o.KnownIPNetworks.Clear();
    o.KnownProxies.Clear();
    foreach (var proxy in builder.Configuration.GetSection("ForwardedHeaders:KnownProxies").Get<string[]>() ?? [])
        if (System.Net.IPAddress.TryParse(proxy, out var ip))
            o.KnownProxies.Add(ip);
});
builder.Services.AddDndBlazor();
builder.Services.AddLiveUpdates();

builder.Services.AddMcpServer()
    // The transport is stateless (SDK 2.x default), so every request carries its own X-Mcp-Api-Key.
    .WithHttpTransport()
    .WithToolsFromAssembly()
    .AddCallerSurface();

// Health checks
builder.Services.AddDndHealthChecks();

var app = builder.Build();

await app.Services.GetRequiredService<CrossEncoderReranker>().InitializeAsync();

await app.MigrateDatabaseAsync();
await app.InitializeDatabaseAsync();
app.ValidateStartupConfiguration();
// Front of the pipeline so it catches exceptions thrown by any downstream middleware/endpoint.
// AddProblemDetails() above makes the parameterless overload write a generic ProblemDetails body
// (status + generic title only — no exception message/stack trace) instead of leaking detail.
app.UseExceptionHandler();
app.UseSerilogRequestLogging(o =>
    o.GetLevel = (ctx, _, ex) =>
        ex is not null ? LogEventLevel.Error :
        ctx.Request.Path.StartsWithSegments("/metrics") ? LogEventLevel.Verbose :
        LogEventLevel.Information);

// Forwarded headers must run first so downstream middleware sees the real client IP/scheme.
app.UseForwardedHeaders();
// Companion UI middleware: static files, rate limiter, cookie auth, antiforgery.
app.UseDndMiddleware();
// MCP — guard /mcp with key check, then map the MCP endpoint
app.UseWhen(
    ctx => ctx.Request.Path.StartsWithSegments("/mcp"),
    branch => branch.UseMiddleware<McpAuthMiddleware>());
// After auth: every request below runs its database work as the caller (personal MCP key or signed-in user).
app.UseMiddleware<DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionMiddleware>();
// The live-update hub (/hubs): signed-in users from the app's own address only.
app.UseLiveHubGuard();

app.MapAdminMiddleware();
app.MapObservabilityEndpoints();

// Health endpoints
app.MapDndHealthEndpoints();

// Admin routes — generous secondary throttle behind the admin-key gate (see RateLimitExtensions).
var admin = app.MapGroup("/admin").RequireRateLimiting("adminMcp");
admin.MapBooksAdmin();
admin.MapFivetoolsAdmin();
admin.MapNeedsReview();
admin.MapCanonicalValidation();
admin.MapRetrievalAdmin();
admin.MapEvalAdmin();

// Retrieval endpoints — anonymous but rate-limited per client (SEC-10).
app.MapRetrievalEndpoints();
app.MapEntityRetrievalEndpoints();
app.MapMcp("/mcp").RequireRateLimiting("adminMcp");
// Live campaign updates: no page rate limit (joins are capped per connection instead).
app.MapLiveUpdates();

// Static web assets (app.css, app.js, _framework/blazor.web.js) served from the publish
// endpoints manifest — required because the .NET SDK no longer copies them into a physical
// wwwroot on publish. Must precede the Razor component endpoints.
app.MapStaticAssets();

// Signed-in book page image / PDF routes (chat source links).
app.MapBookPagesEndpoints();

// Blazor UI endpoints (Razor components + logout).
app.MapDndEndpoints();

app.Run();