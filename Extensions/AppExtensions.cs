using DndMcpAICsharpFun.Features.Auth;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;

namespace DndMcpAICsharpFun.Extensions;

internal static class AppExtensions
{
    internal const string EvalUsername = "eval";

    internal static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        // Schema is created by EF migrations (MigrateDatabaseAsync). Seed the `eval` user (no Keycloak subject)
        // that the chat-quality eval and admin eval endpoints run as.
        var userRepo = app.Services.GetRequiredService<UserRepository>();
        if (!await userRepo.ExistsAsync(EvalUsername))
            await userRepo.CreateAsync(EvalUsername);
    }

    internal static WebApplication UseDndMiddleware(this WebApplication app)
    {
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseAntiforgery();
        return app;
    }

    /// <summary>Only a local path is a safe post-login target: starts with a single '/', never '//' or '/\'.</summary>
    internal static string SafeReturnUrl(string? returnUrl) =>
        !string.IsNullOrEmpty(returnUrl) && returnUrl[0] == '/'
        && (returnUrl.Length == 1 || (returnUrl[1] != '/' && returnUrl[1] != '\\'))
            ? returnUrl
            : "/";

    internal static WebApplication MapDndEndpoints(this WebApplication app)
    {
        app.MapGet("/login", (string? returnUrl) =>
            Results.Challenge(new AuthenticationProperties { RedirectUri = SafeReturnUrl(returnUrl) },
                [OpenIdConnectDefaults.AuthenticationScheme])).RequireRateLimiting("global");

        app.MapGet("/logout", () =>
            Results.SignOut(new AuthenticationProperties { RedirectUri = "/" },
                [CookieAuthenticationDefaults.AuthenticationScheme, OpenIdConnectDefaults.AuthenticationScheme]))
            .RequireRateLimiting("global");

        app.MapRazorComponents<DndMcpAICsharpFun.CompanionUI.Components.App>()
            .AddInteractiveServerRenderMode()
            .RequireRateLimiting("global");

        return app;
    }
}
