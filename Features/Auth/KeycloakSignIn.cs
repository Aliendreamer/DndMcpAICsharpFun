using System.Security.Claims;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth.Admin;
using DndMcpAICsharpFun.Features.Auth.ViewAs;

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

    /// <summary>
    /// False only for a principal that carries the admin role while Keycloak says its subject no longer has it. Others
    /// never cause a Keycloak call.
    /// </summary>
    public static async Task<bool> KeepsItsRolesAsync(ClaimsPrincipal principal, AdminRoleMembers admins, CancellationToken ct) =>
        !principal.IsInRole(AdminRole) ||
        (principal.FindFirstValue(SubjectMarkerClaim) is { } subject && await admins.MayStillBeAdminAsync(subject, ct));

    /// <summary>
    /// Cookie validation: the legacy-marker check first, then rejects (and signs out) a user who is no longer Active or who
    /// lost the admin role the cookie carries.
    /// </summary>
    public static async Task ValidateCookieAsync(CookieValidatePrincipalContext context)
    {
        await RejectLegacyCookieAsync(context);
        if (context.Principal is null) return;
        var services = context.HttpContext.RequestServices;
        var ct = context.HttpContext.RequestAborted;
        var valid = long.TryParse(context.Principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id);
        if (valid && ViewingPrincipal.IsView(context.Principal))
            // A look-only view: the target may be Disabled, the admin may not (see ViewingPrincipal.CheckAsync). Claims
            // that do not parse fail closed; there is no record to end.
            valid = ViewingPrincipal.Read(context.Principal) is { } view && await ViewingPrincipal.ValidateAsync(
                view, id, services.GetRequiredService<UserRepository>(), services.GetRequiredService<UserStatusCache>(),
                services.GetRequiredService<AdminRoleMembers>(), services.GetRequiredService<ViewAsRepository>(),
                services.GetRequiredService<TimeProvider>().GetUtcNow(), ct);
        else if (valid)
            valid = await services.GetRequiredService<UserStatusCache>().IsActiveAsync(id, ct) &&
                    await KeepsItsRolesAsync(context.Principal, services.GetRequiredService<AdminRoleMembers>(), ct);

        if (!valid)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }

    /// <summary>
    /// The token's email only when it says the address is confirmed (<c>email_verified</c>), else null: invites find a
    /// person by exact email, so an address somebody merely typed must never be stored.
    /// </summary>
    public static string? ConfirmedEmail(ClaimsPrincipal keycloak) =>
        bool.TryParse(keycloak.FindFirstValue("email_verified"), out var verified) && verified
            ? keycloak.FindFirstValue("email")
            : null;

    /// <summary>Maps a Keycloak principal to the local one; throws <see cref="AccountInactiveException"/> when the account is Disabled or Deleted.</summary>
    public static async Task<ClaimsPrincipal> ToLocalPrincipalAsync(ClaimsPrincipal keycloak, UserRepository users, CancellationToken ct)
    {
        var sub = keycloak.FindFirstValue("sub") ?? keycloak.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(sub))
            throw new InvalidOperationException("Keycloak sign-in rejected: the token has no 'sub' claim.");

        var username = keycloak.FindFirstValue("preferred_username");
        if (string.IsNullOrWhiteSpace(username)) username = sub;
        var email = ConfirmedEmail(keycloak);

        var upsert = await users.UpsertByKeycloakSubjectAsync(sub, username, email, ct);
        if (upsert.Status != UserStatus.Active)
            throw new AccountInactiveException(upsert.Status);
        var id = upsert.UserId;

        var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);
        identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, id.ToString()));
        identity.AddClaim(new Claim(ClaimTypes.Name, username));
        identity.AddClaim(new Claim(SubjectMarkerClaim, sub));
        foreach (var role in keycloak.FindAll(RolesClaim).Select(c => c.Value).Where(v => !string.IsNullOrWhiteSpace(v)).Distinct())
            identity.AddClaim(new Claim(ClaimTypes.Role, role));
        return new ClaimsPrincipal(identity);
    }
}