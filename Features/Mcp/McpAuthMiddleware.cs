using System.Security.Claims;
using System.Security.Cryptography;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Mcp;

public sealed class McpAuthMiddleware(
    RequestDelegate next, IOptions<McpOptions> options, McpApiKeyRepository keys, TimeProvider time)
{
    private const string HeaderName = "X-Mcp-Api-Key";
    private readonly string _apiKey = options.Value.ApiKey;

    public async Task InvokeAsync(HttpContext ctx)
    {
        // Auth runs on every request; identity is never cached across requests, so a revoked key stops working at once.
        var presented = ctx.Request.Headers.TryGetValue(HeaderName, out var key) ? key.ToString() : "";
        if (presented.Length == 0)
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        if (!string.IsNullOrEmpty(_apiKey) &&
            CryptographicOperations.FixedTimeEquals(
                System.Text.Encoding.UTF8.GetBytes(presented),
                System.Text.Encoding.UTF8.GetBytes(_apiKey)))
        {
            ctx.Items[McpCaller.ItemKey] = new McpCallerInfo(McpCallerKind.Service, null);
            ctx.User = Principal("mcp-service");
            await next(ctx);
            return;
        }

        var personal = await keys.FindActiveByPlaintextAsync(presented);
        if (personal is null)
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        // A key whose LastUsedAt is under a minute old needs no UPDATE: one round trip for a fresh key.
        if (personal.LastUsedAt is not { } last || time.GetUtcNow() - last >= McpApiKeyRepository.TouchInterval)
            await keys.TouchAsync(personal.Id);
        ctx.Items[McpCaller.ItemKey] = new McpCallerInfo(McpCallerKind.User, personal.UserId);
        ctx.User = Principal($"mcp-user:{personal.UserId}");
        await next(ctx);
    }

    // The MCP SDK binds a stateful session to the NameIdentifier claim of HttpContext.User and answers a
    // different value with 403, so a session id alone is never enough to use another caller's session.
    private static ClaimsPrincipal Principal(string id) =>
        new(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, id)], "McpKey"));
}