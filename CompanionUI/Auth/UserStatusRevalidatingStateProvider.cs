using System.Security.Claims;

using DndMcpAICsharpFun.Features.Auth;

using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;

namespace DndMcpAICsharpFun.CompanionUI.Auth;

/// <summary>Re-checks every minute that an open circuit's user is still Active; a Disabled/Deleted user's circuit is signed out.</summary>
public class UserStatusRevalidatingStateProvider(ILoggerFactory loggerFactory, UserStatusCache status)
    : RevalidatingServerAuthenticationStateProvider(loggerFactory)
{
    public static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    protected override TimeSpan RevalidationInterval => Interval;

    protected override async Task<bool> ValidateAuthenticationStateAsync(AuthenticationState authenticationState, CancellationToken cancellationToken)
    {
        var user = authenticationState.User;
        if (user.Identity?.IsAuthenticated != true) return true;
        if (!long.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id)) return false;

        return await status.IsActiveAsync(id, cancellationToken);
    }
}