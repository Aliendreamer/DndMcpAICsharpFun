using System.Security.Claims;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace DndMcpAICsharpFun.Features.Auth;

/// <summary>
/// "Change password" through Keycloak: the app sends the user to the realm's own update-password page with
/// <c>kc_action=UPDATE_PASSWORD</c>. The app never sees a password.
/// </summary>
public static class PasswordChange
{
    public const string Route = "/account/password";
    public const string KcActionParameter = "kc_action";
    public const string UpdatePasswordAction = "UPDATE_PASSWORD";

    /// <summary>The <see cref="AuthenticationProperties.Items"/> key that marks a challenge as a password change.</summary>
    public const string ItemKey = ".dnd.kc_action";

    internal static void MapPasswordChange(IEndpointRouteBuilder app) =>
        app.MapGet(Route, Start).RequireAuthorization().RequireRateLimiting("global");

    public static IResult Start(HttpContext ctx, string? returnUrl)
    {
        // A look-only view must never reach a real account's password page.
        if (ViewingPrincipal.IsView(ctx.User))
            return Results.Content(LookOnlyException.Text, "text/plain; charset=utf-8", statusCode: StatusCodes.Status403Forbidden);

        var props = new AuthenticationProperties { RedirectUri = AppExtensions.SafeReturnUrl(returnUrl) };
        props.Items[ItemKey] = UpdatePasswordAction;
        return Results.Challenge(props, [OpenIdConnectDefaults.AuthenticationScheme]);
    }

    public static bool IsPasswordChange(AuthenticationProperties? props) =>
        props is not null && props.Items.ContainsKey(ItemKey);

    public static void AddActionParameter(AuthenticationProperties? props, OpenIdConnectMessage message)
    {
        if (props is not null && props.Items.TryGetValue(ItemKey, out var action) && !string.IsNullOrEmpty(action))
            message.SetParameter(KcActionParameter, action);
    }

    public static bool LinkVisible(ClaimsPrincipal user) =>
        user.Identity?.IsAuthenticated == true && !ViewingPrincipal.IsView(user);

    /// <summary>
    /// OIDC remote-failure handling. A refused (inactive) account always wins and answers 403. Otherwise a failed or
    /// cancelled password change goes back to the safe return URL. True when the response was written.
    /// </summary>
    internal static async Task<bool> HandleRemoteFailureAsync(HttpContext ctx, Exception? failure, AuthenticationProperties? props)
    {
        if (failure is AccountInactiveException inactive)
        {
            // The page never says why; the status stays in the log.
            ctx.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("DndMcpAICsharpFun.Auth")
                .LogWarning("OIDC sign-in refused: account status {Status}", inactive.Status);
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            ctx.Response.ContentType = "text/html; charset=utf-8";
            await ctx.Response.WriteAsync(
                "<!doctype html><title>Account unavailable</title><h1>Account unavailable</h1>" +
                "<p>This account is unavailable. Contact an administrator.</p>", ctx.RequestAborted);
            return true;
        }

        if (!IsPasswordChange(props)) return false;
        ctx.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("DndMcpAICsharpFun.Auth")
            .LogWarning("Password change round trip failed: {Failure}", failure?.Message);
        ctx.Response.Redirect(AppExtensions.SafeReturnUrl(props!.RedirectUri));
        return true;
    }
}
