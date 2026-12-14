using Microsoft.AspNetCore.Components.Authorization;

namespace DndMcpAICsharpFun.CompanionUI.Auth;

/// <summary>The decision behind <c>SignedOutGuard</c>: leave the page when the auth state is no longer authenticated.</summary>
public static class SignedOutGuardLogic
{
    public const string LoginPath = "/login";

    public static bool ShouldRedirect(AuthenticationState state) =>
        state.User.Identity?.IsAuthenticated != true;
}