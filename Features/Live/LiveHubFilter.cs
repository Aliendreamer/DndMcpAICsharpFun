using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.AspNetCore.SignalR;

namespace DndMcpAICsharpFun.Features.Live;

/// <summary>
/// A long connection does not pass <see cref="DbSessionMiddleware"/> for each call, so every hub call runs as the
/// connection's own user here, and row-level security answers for that user.
/// </summary>
public sealed class LiveHubFilter(DbSessionContext session) : IHubFilter
{
    public async ValueTask<object?> InvokeMethodAsync(
        HubInvocationContext invocationContext, Func<HubInvocationContext, ValueTask<object?>> next)
    {
        var (userId, isAdmin, readOnly) = DbSessionPrincipal.From(invocationContext.Context.User ?? new System.Security.Claims.ClaimsPrincipal());
        if (userId is null) return await next(invocationContext);

        using (session.RunAsUser(userId.Value, isAdmin, readOnly))
            return await next(invocationContext);
    }

    public async Task OnConnectedAsync(HubLifetimeContext context, Func<HubLifetimeContext, Task> next)
    {
        var (userId, isAdmin, readOnly) = DbSessionPrincipal.From(context.Context.User ?? new System.Security.Claims.ClaimsPrincipal());
        if (userId is null)
        {
            await next(context);
            return;
        }

        using (session.RunAsUser(userId.Value, isAdmin, readOnly))
            await next(context);
    }
}
