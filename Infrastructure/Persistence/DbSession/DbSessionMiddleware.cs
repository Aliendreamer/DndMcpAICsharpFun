using System.Security.Claims;

using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Features.Mcp;

namespace DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

public static class DbSessionPrincipal
{
    /// <summary>
    /// The signed-in user's id (NameIdentifier), whether they hold the admin realm role, and whether it is a look-only
    /// view (then the id is the viewed user, never admin, and the session is read-only).
    /// </summary>
    public static (long? UserId, bool IsAdmin, bool ReadOnly) From(ClaimsPrincipal user)
    {
        if (user.Identity?.IsAuthenticated != true ||
            !long.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
            return (null, false, false);
        if (ViewingPrincipal.Read(user) is not null) return (id, false, true);
        return (id, user.IsInRole(KeycloakSignIn.AdminRole), false);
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
        var readOnly = false;
        if (mcp is not null)
            userId = mcp.Kind == McpCallerKind.User ? mcp.UserId : null;
        else
            (userId, isAdmin, readOnly) = DbSessionPrincipal.From(ctx.User);

        if (userId is null)
        {
            await next(ctx);
            return;
        }

        using (session.RunAsUser(userId.Value, isAdmin, readOnly))
            await next(ctx);
    }
}