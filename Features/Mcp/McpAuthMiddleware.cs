using System.Security.Cryptography;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Mcp;

public sealed class McpAuthMiddleware(
    RequestDelegate next, IOptions<McpOptions> options, McpApiKeyRepository keys)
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
            await next(ctx);
            return;
        }

        var personal = await keys.FindActiveByPlaintextAsync(presented);
        if (personal is null)
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        await keys.TouchAsync(personal.Id);
        ctx.Items[McpCaller.ItemKey] = new McpCallerInfo(McpCallerKind.User, personal.UserId);
        await next(ctx);
    }
}
