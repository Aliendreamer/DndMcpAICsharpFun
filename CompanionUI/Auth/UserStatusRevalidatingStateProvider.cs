using System.Security.Claims;

using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.Admin;
using DndMcpAICsharpFun.Features.Auth.ViewAs;

using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;

namespace DndMcpAICsharpFun.CompanionUI.Auth;

/// <summary>
/// Re-checks every minute that an open circuit's user is still Active and still has the admin role it signed in with; a
/// Disabled or Deleted user's circuit, or a former admin's, is signed out.
/// </summary>
public class UserStatusRevalidatingStateProvider(
    ILoggerFactory loggerFactory, UserStatusCache status, AdminRoleMembers admins, UserRepository users, ViewAsRepository views,
    TimeProvider clock)
    : RevalidatingServerAuthenticationStateProvider(loggerFactory)
{
    public static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    protected override TimeSpan RevalidationInterval => Interval;

    protected override async Task<bool> ValidateAuthenticationStateAsync(AuthenticationState authenticationState, CancellationToken cancellationToken)
    {
        var user = authenticationState.User;
        if (user.Identity?.IsAuthenticated != true) return true;
        if (!long.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id)) return false;

        // A look-only view is checked as a view: the target may be Disabled, the admin may not.
        if (ViewingPrincipal.IsView(user))
        {
            // A view whose claims do not parse has no record to end; it fails closed.
            if (ViewingPrincipal.Read(user) is not { } view) return false;
            return await ViewingPrincipal.ValidateAsync(view, id, users, status, admins, views, clock.GetUtcNow(), cancellationToken);
        }

        return await status.IsActiveAsync(id, cancellationToken) &&
               await KeycloakSignIn.KeepsItsRolesAsync(user, admins, cancellationToken);
    }
}