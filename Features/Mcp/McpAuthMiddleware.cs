using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading.RateLimiting;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Auth;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;

using ModelContextProtocol.AspNetCore.Authentication;

namespace DndMcpAICsharpFun.Features.Mcp;

public sealed class McpAuthMiddleware(
    RequestDelegate next, IOptions<McpOptions> options, McpApiKeyRepository keys, TimeProvider time, UserStatusCache status,
    IConfiguration? config = null)
{
    private const string HeaderName = "X-Mcp-Api-Key";
    private readonly string _apiKey = options.Value.ApiKey;

    // Refused requests never reach the rate limiter (it runs after this, to know the caller), so failed guesses have
    // their own budget per address. An address that used it up is turned away before its key is looked at.
    private readonly PartitionedRateLimiter<string> _failures = PartitionedRateLimiter.Create<string, string>(address =>
        RateLimitPartition.GetFixedWindowLimiter(address, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = config?.GetValue<int?>("RateLimit:AdminMcpRequestsPerMinute")
                ?? RateLimitExtensions.DefaultAdminMcpPerMinute,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
        }));

    private static string Address(HttpContext ctx) => ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown";

    private void CountFailure(HttpContext ctx) => _failures.AttemptAcquire(Address(ctx)).Dispose();

    private void Refuse(HttpContext ctx)
    {
        CountFailure(ctx);
        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
    }

    private bool IsSharedKey(string presented) =>
        !string.IsNullOrEmpty(_apiKey) &&
        CryptographicOperations.FixedTimeEquals(
            System.Text.Encoding.UTF8.GetBytes(presented),
            System.Text.Encoding.UTF8.GetBytes(_apiKey));

    public async Task InvokeAsync(HttpContext ctx)
    {
        // Auth runs on every request; identity is never cached across requests, so a revoked key stops working at once.
        // A key header always decides on its own: a bad key is 401 even when a valid bearer token rides along.
        var presented = ctx.Request.Headers.TryGetValue(HeaderName, out var key) ? key.ToString() : "";

        // Checked before the failure budget: the app's own chat uses this key over loopback, and another caller's bad
        // guesses from that address must not lock it out.
        if (IsSharedKey(presented))
        {
            ctx.Items[McpCaller.ItemKey] = new McpCallerInfo(McpCallerKind.Service, null);
            ctx.User = Principal("mcp-service");
            await next(ctx);
            return;
        }

        // Asking for 0 permits takes nothing: it only says whether any are left.
        using (var left = _failures.AttemptAcquire(Address(ctx), 0))
        {
            if (!left.IsAcquired)
            {
                ctx.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                return;
            }
        }

        if (!ctx.Request.Headers.ContainsKey(HeaderName))
        {
            await AuthenticateBearerAsync(ctx);
            return;
        }

        if (presented.Length == 0)
        {
            Refuse(ctx);
            return;
        }

        var personal = await keys.FindActiveByPlaintextAsync(presented);
        if (personal is null)
        {
            Refuse(ctx);
            return;
        }

        if (!await status.IsActiveAsync(personal.UserId, ctx.RequestAborted))
        {
            Refuse(ctx);
            return;
        }

        // A key whose LastUsedAt is under a minute old needs no UPDATE: one round trip for a fresh key.
        if (personal.LastUsedAt is not { } last || time.GetUtcNow() - last >= McpApiKeyRepository.TouchInterval)
            await keys.TouchAsync(personal.Id);
        ctx.Items[McpCaller.ItemKey] = new McpCallerInfo(McpCallerKind.User, personal.UserId);
        ctx.User = Principal($"mcp-user:{personal.UserId}");
        await next(ctx);
    }

    // No key header: a Keycloak access token (audience = the MCP resource) maps to a local user by `sub`.
    // Anything else gets the SDK challenge: 401 + WWW-Authenticate: Bearer resource_metadata="...".
    private async Task AuthenticateBearerAsync(HttpContext ctx)
    {
        var result = await ctx.AuthenticateAsync(JwtBearerDefaults.AuthenticationScheme);
        var principal = result.Succeeded ? result.Principal : null;
        var sub = principal?.FindFirstValue("sub");
        if (principal is null || string.IsNullOrEmpty(sub))
        {
            CountFailure(ctx);
            await ctx.ChallengeAsync(McpAuthenticationDefaults.AuthenticationScheme);
            return;
        }

        var users = ctx.RequestServices.GetRequiredService<UserRepository>();
        var upsert = await users.UpsertByKeycloakSubjectAsync(
            sub,
            principal.FindFirstValue("preferred_username") ?? sub,
            principal.FindFirstValue("email"),
            ctx.RequestAborted);
        if (upsert.Status != UserStatus.Active)
        {
            Refuse(ctx);
            return;
        }
        var userId = upsert.UserId;
        ctx.Items[McpCaller.ItemKey] = new McpCallerInfo(McpCallerKind.User, userId);
        ctx.User = Principal($"mcp-user:{userId}");
        await next(ctx);
    }

    // The MCP SDK binds a stateful session to the NameIdentifier claim of HttpContext.User and answers a
    // different value with 403, so a session id alone is never enough to use another caller's session.
    private static ClaimsPrincipal Principal(string id) =>
        new(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, id)], "McpKey"));
}