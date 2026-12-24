using System.Globalization;
using System.Security.Claims;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth.Admin;

using Microsoft.AspNetCore.Authentication.Cookies;

namespace DndMcpAICsharpFun.Features.Auth.ViewAs;

/// <summary>Who and which record a look-only view belongs to, read from the viewing cookie.</summary>
public sealed record ViewInfo(long AdminId, long ViewId, DateTimeOffset Until);

/// <summary>The answer of <see cref="ViewingPrincipal.CheckAsync"/>: whether a view may go on.</summary>
public enum ViewCheck { Ok, TimeLimit, AdminInactive, TargetDeleted, Ended }

/// <summary>
/// The cookie principal of a look-only view: the target user's id, name and Keycloak subject, no roles, and the
/// <c>view_by</c>, <c>view_id</c> and <c>view_until</c> claims that mark it.
/// </summary>
public static class ViewingPrincipal
{
    public const string ViewBy = "view_by";
    public const string ViewId = "view_id";
    public const string ViewUntil = "view_until";

    public static ClaimsPrincipal Create(User target, long adminId, long viewId, DateTimeOffset until)
    {
        if (string.IsNullOrWhiteSpace(target.KeycloakSubject))
            throw new ArgumentException("A user without a Keycloak subject cannot be viewed.", nameof(target));

        var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);
        identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, target.Id.ToString(CultureInfo.InvariantCulture)));
        identity.AddClaim(new Claim(ClaimTypes.Name, target.Username));
        identity.AddClaim(new Claim(KeycloakSignIn.SubjectMarkerClaim, target.KeycloakSubject));
        identity.AddClaim(new Claim(ViewBy, adminId.ToString(CultureInfo.InvariantCulture)));
        identity.AddClaim(new Claim(ViewId, viewId.ToString(CultureInfo.InvariantCulture)));
        identity.AddClaim(new Claim(ViewUntil, until.ToString("O", CultureInfo.InvariantCulture)));
        return new ClaimsPrincipal(identity);
    }

    /// <summary>
    /// True when the principal carries any view claim, parsed or not. A view that does not parse must fail closed:
    /// never be treated as a normal (writable) session.
    /// </summary>
    public static bool IsView(ClaimsPrincipal principal) =>
        principal.FindFirst(ViewBy) is not null || principal.FindFirst(ViewId) is not null ||
        principal.FindFirst(ViewUntil) is not null;

    /// <summary>The view the principal carries, or null when it has none or its claims do not parse.</summary>
    public static ViewInfo? Read(ClaimsPrincipal principal)
    {
        if (!long.TryParse(principal.FindFirstValue(ViewBy), NumberStyles.None, CultureInfo.InvariantCulture, out var admin) ||
            !long.TryParse(principal.FindFirstValue(ViewId), NumberStyles.None, CultureInfo.InvariantCulture, out var view) ||
            !DateTimeOffset.TryParseExact(principal.FindFirstValue(ViewUntil), "O", CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out var until))
            return null;
        return new ViewInfo(admin, view, until);
    }

    /// <summary>
    /// Whether a view may go on. A Disabled target stays viewable; the time limit, an admin who is no longer Active or has
    /// lost the admin role, and a Deleted (or missing) target end it, and so does a record that was ended or does not match
    /// the cookie.
    /// </summary>
    public static async Task<ViewCheck> CheckAsync(
        ViewInfo view, long targetId, UserRepository users, UserStatusCache status, AdminRoleMembers admins,
        ViewAsRepository views, DateTimeOffset now, CancellationToken ct)
    {
        if (now >= view.Until) return ViewCheck.TimeLimit;
        if (!await status.IsActiveAsync(view.AdminId, ct)) return ViewCheck.AdminInactive;
        // The cookie holds the target's subject; the admin's comes from the admin's own row.
        if ((await users.GetAsync(view.AdminId, ct))?.KeycloakSubject is not { } subject ||
            !await admins.MayStillBeAdminAsync(subject, ct))
            return ViewCheck.AdminInactive;
        if (!await views.IsOpenAsync(view.ViewId, view.AdminId, targetId, ct)) return ViewCheck.Ended;
        var targetStatus = await users.GetStatusAsync(targetId, ct);
        return targetStatus is null or UserStatus.Deleted ? ViewCheck.TargetDeleted : ViewCheck.Ok;
    }

    public static ViewEndReason ToEndReason(ViewCheck check) => check switch
    {
        ViewCheck.TimeLimit => ViewEndReason.TimeLimit,
        ViewCheck.AdminInactive => ViewEndReason.AdminInactive,
        ViewCheck.TargetDeleted or ViewCheck.Ended => ViewEndReason.Ended,
        _ => throw new ArgumentOutOfRangeException(nameof(check), check, "An Ok check ends nothing."),
    };

    /// <summary>
    /// Runs <see cref="CheckAsync"/> and, when the view must stop, ends its record with the mapped reason. True when the
    /// view may go on.
    /// </summary>
    public static async Task<bool> ValidateAsync(
        ViewInfo view, long targetId, UserRepository users, UserStatusCache status, AdminRoleMembers admins,
        ViewAsRepository views, DateTimeOffset now, CancellationToken ct)
    {
        var check = await CheckAsync(view, targetId, users, status, admins, views, now, ct);
        if (check == ViewCheck.Ok) return true;
        await views.EndAsync(view.ViewId, ToEndReason(check), ct);
        return false;
    }
}
