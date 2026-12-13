using System.Security.Claims;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace DndMcpAICsharpFun.Features.Auth;

/// <summary>Turns a validated Keycloak principal into the local cookie principal (local user id + role claims).</summary>
public static class KeycloakSignIn
{
    public const string RolesClaim = "roles";
    public const string AdminRole = "dnd-admin";

    /// <summary>Marker claim (the Keycloak <c>sub</c>) proving the cookie came from the Keycloak sign-in, not the retired password login.</summary>
    public const string SubjectMarkerClaim = "kc_sub";

    /// <summary>Cookie validation: rejects (and signs out) any principal lacking the <see cref="SubjectMarkerClaim"/>.</summary>
    public static async Task RejectLegacyCookieAsync(CookieValidatePrincipalContext context)
    {
        if (!string.IsNullOrWhiteSpace(context.Principal?.FindFirstValue(SubjectMarkerClaim))) return;
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }

    public static async Task<ClaimsPrincipal> ToLocalPrincipalAsync(ClaimsPrincipal keycloak, UserRepository users, CancellationToken ct)
    {
        var sub = keycloak.FindFirstValue("sub") ?? keycloak.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(sub))
            throw new InvalidOperationException("Keycloak sign-in rejected: the token has no 'sub' claim.");

        var username = keycloak.FindFirstValue("preferred_username");
        if (string.IsNullOrWhiteSpace(username)) username = sub;
        var email = keycloak.FindFirstValue("email");

        var id = (await users.UpsertByKeycloakSubjectAsync(sub, username, email, ct)).UserId;

        var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);
        identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, id.ToString()));
        identity.AddClaim(new Claim(ClaimTypes.Name, username));
        identity.AddClaim(new Claim(SubjectMarkerClaim, sub));
        foreach (var role in keycloak.FindAll(RolesClaim).Select(c => c.Value).Where(v => !string.IsNullOrWhiteSpace(v)).Distinct())
            identity.AddClaim(new Claim(ClaimTypes.Role, role));
        return new ClaimsPrincipal(identity);
    }
}