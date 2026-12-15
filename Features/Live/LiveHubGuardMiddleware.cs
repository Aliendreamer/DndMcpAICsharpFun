using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.Features.Live;

/// <summary>
/// Guards <c>/hubs</c>: 401 when not signed in, and 403 when the <c>Origin</c> is not the app's own address
/// (the cookie is SameSite=Lax; this closes cross-site connections as well).
/// </summary>
public sealed class LiveHubGuardMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext ctx)
    {
        if (!ctx.Request.Path.StartsWithSegments("/hubs"))
        {
            await next(ctx);
            return;
        }

        if (DbSessionPrincipal.From(ctx.User).UserId is null)
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        if (ctx.Request.Headers.TryGetValue("Origin", out var origin) && !IsSameOrigin(origin.ToString(), ctx.Request))
        {
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        await next(ctx);
    }

    /// <summary>
    /// The host must be equal. The port is compared only when the Host header carries one: behind a proxy the request's
    /// own scheme is not reliable, so otherwise the Origin must use the default port of its own scheme.
    /// </summary>
    private static bool IsSameOrigin(string origin, HttpRequest request)
    {
        if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri)) return false;
        if (!string.Equals(uri.Host, request.Host.Host, StringComparison.OrdinalIgnoreCase)) return false;
        return request.Host.Port is { } port ? uri.Port == port : uri.IsDefaultPort;
    }
}
