using System.Threading.RateLimiting;

using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Features.Mcp;

using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Caching.Memory;

namespace DndMcpAICsharpFun.Extensions;

internal static class RateLimitExtensions
{
    internal const int DefaultAdminMcpPerMinute = 120;

    internal static IServiceCollection AddDndRateLimiting(this IServiceCollection services, IConfiguration config)
    {
        services.AddMemoryCache();
        var requestsPerMinute = config.GetValue("RateLimit:RequestsPerMinute", 60);
        services.AddRateLimiter(options =>
        {
            // Per-client partitioned window: each authenticated user (or client IP when anonymous)
            // gets its own bucket, so one caller cannot exhaust the limit for everyone.
            options.AddPolicy("global", context => IsSignedInCircuitRequest(context)
                ? RateLimitPartition.GetNoLimiter("circuit")
                : RateLimitPartition.GetSlidingWindowLimiter(
                    PartitionKey(context),
                    _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = requestsPerMinute,
                        Window = TimeSpan.FromMinutes(1),
                        SegmentsPerWindow = 6,
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0,
                    }));

            // Reader page images: a spread of pages loads many images at once, so it gets its own per-user budget.
            var bookPagesPerMinute = config.GetValue("RateLimit:BookPagesPerMinute", 240);
            options.AddPolicy("bookPages", context => RateLimitPartition.GetSlidingWindowLimiter(
                PartitionKey(context),
                _ => new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = bookPagesPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                    SegmentsPerWindow = 6,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0,
                }));

            // Map pictures: a page of the list loads many at once, each asking again on every visit.
            var mapImagesPerMinute = config.GetValue("RateLimit:MapImagesPerMinute", 240);
            options.AddPolicy("mapImages", context => RateLimitPartition.GetSlidingWindowLimiter(
                PartitionKey(context),
                _ => new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = mapImagesPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                    SegmentsPerWindow = 6,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0,
                }));

            // Public retrieval surface: tighter per-client budget for anonymous, unauthenticated calls.
            var retrievalPerMinute = config.GetValue("RateLimit:RetrievalRequestsPerMinute", 30);
            options.AddPolicy("retrieval", context => RateLimitPartition.GetSlidingWindowLimiter(
                PartitionKey(context),
                _ => new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = retrievalPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                    SegmentsPerWindow = 6,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0,
                }));

            // Admin + MCP surface: key-gated already (AdminApiKeyMiddleware / McpAuthMiddleware), so
            // this is a generous secondary throttle against a leaked key driving runaway automated
            // calls to expensive endpoints (ingestion, programmatic extraction) — not a primary control.
            var adminMcpPerMinute = config.GetValue("RateLimit:AdminMcpRequestsPerMinute", DefaultAdminMcpPerMinute);
            // The shared MCP key is what the app's own chat calls /mcp with, for every user at once (the chat limits each
            // user's messages itself), so it gets a larger budget.
            var mcpServicePerMinute = config.GetValue("RateLimit:McpServiceRequestsPerMinute", 1200);
            options.AddPolicy("adminMcp", context =>
            {
                var service = context.Items[McpCaller.ItemKey] is McpCallerInfo { Kind: McpCallerKind.Service };
                return RateLimitPartition.GetFixedWindowLimiter(
                    PartitionKey(context),
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = service ? mcpServicePerMinute : adminMcpPerMinute,
                        Window = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0,
                    });
            });

            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        });
        return services;
    }

    // One page load asks several circuit endpoints (initializers, negotiate, the socket, disconnect); only the page itself
    // counts for a signed-in user. Anonymous callers are counted on all of them.
    private static bool IsSignedInCircuitRequest(HttpContext context) =>
        context.User.Identity?.IsAuthenticated == true && context.Request.Path.StartsWithSegments("/_blazor");

    // Partition key: the signed-in or MCP caller when known, else the (forwarded-header-aware) client IP. Only identities
    // set by authentication count, never a header. An admin's look-only view spends the admin's budget.
    private static string PartitionKey(HttpContext context)
    {
        var userId = context.User.FindFirst(ViewingPrincipal.ViewBy)?.Value
            ?? context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(userId))
            return $"user:{userId}";
        return $"ip:{context.Connection.RemoteIpAddress?.ToString() ?? "unknown"}";
    }
}