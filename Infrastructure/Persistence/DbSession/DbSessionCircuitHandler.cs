using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.Circuits;

namespace DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

/// <summary>
/// Blazor circuit events do not pass through the HTTP middleware, so each inbound activity runs as the circuit's
/// signed-in user (read from the circuit's own authentication state).
/// </summary>
public sealed class DbSessionCircuitHandler(AuthenticationStateProvider auth, DbSessionContext session) : CircuitHandler
{
    public override Func<CircuitInboundActivityContext, Task> CreateInboundActivityHandler(
        Func<CircuitInboundActivityContext, Task> next) =>
        async context =>
        {
#pragma warning disable BL0013 // read fresh on every activity, so nothing is held that could go stale
            var state = await auth.GetAuthenticationStateAsync();
#pragma warning restore BL0013
            var (userId, isAdmin, readOnly) = DbSessionPrincipal.From(state.User);
            if (userId is null)
            {
                await next(context);
                return;
            }

            using (session.RunAsUser(userId.Value, isAdmin, readOnly))
                await next(context);
        };
}