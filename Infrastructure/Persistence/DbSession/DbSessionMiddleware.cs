using System.Security.Claims;

using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Mcp;

namespace DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

public static class DbSessionPrincipal
{
    /// <summary>The signed-in user's id (NameIdentifier) and whether they hold the admin realm role.</summary>
    public static (long? UserId, bool IsAdmin) From(ClaimsPrincipal user)
    {
        if (user.Identity?.IsAuthenticated != true ||
            !long.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
            return (null, false);
        return (id, user.IsInRole(KeycloakSignIn.AdminRole));
    }
}

/// <summary>Runs the rest of the request as the caller: a personal-key MCP user, or the signed-in cookie user.</summary>
public sealed class DbSessionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext ctx, DbSessionContext session, IMcpCaller caller)
    {
        var mcp = caller.Current;
        long? userId;
        var isAdmin = false;
        if (mcp is not null)
            userId = mcp.Kind == McpCallerKind.User ? mcp.UserId : null;
        else
            (userId, isAdmin) = DbSessionPrincipal.From(ctx.User);

        if (userId is null)
        {
            await next(ctx);
            return;
        }

        using (session.RunAsUser(userId.Value, isAdmin))
            await next(ctx);
    }
}