using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Features.Mcp;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http.HttpResults;

namespace DndMcpAICsharpFun.Extensions;

internal static class AppExtensions
{
    internal const string EvalUsername = "eval";

    internal static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        // Schema is created by EF migrations (MigrateDatabaseAsync). Seed the `eval` user (no Keycloak subject)
        // that the chat-quality eval and admin eval endpoints run as.
        var userRepo = app.Services.GetRequiredService<UserRepository>();
        await userRepo.EnsureServiceUserAsync(EvalUsername, CancellationToken.None);
    }

    internal static WebApplication UseDndMiddleware(this WebApplication app)
    {
        // First, so every response — auth challenges, /mcp, images and all — carries the headers.
        app.UseDndSecurityHeaders();
        app.UseAuthentication();
        // MCP callers: guard /mcp with a key or token check.
        app.UseWhen(
            static ctx => ctx.Request.Path.StartsWithSegments("/mcp"),
            static branch => branch.UseMiddleware<McpAuthMiddleware>());
        // After both sign-ins, so a known caller gets their own budget; before authorization, so refused requests count.
        app.UseRateLimiter();
        app.UseAuthorization();
        app.UseAntiforgery();
        return app;
    }

    /// <summary>Only a local path is a safe post-login target: starts with a single '/', never '//' or '/\'.</summary>
    internal static string SafeReturnUrl(string? returnUrl) =>
        RedirectHttpResult.IsLocalUrl(returnUrl) ? returnUrl! : "/";

    internal static WebApplication MapDndEndpoints(this WebApplication app)
    {
        app.MapGet("/login", (string? returnUrl) =>
            Results.Challenge(new AuthenticationProperties { RedirectUri = SafeReturnUrl(returnUrl) },
                [OpenIdConnectDefaults.AuthenticationScheme])).RequireRateLimiting("global");

        PasswordChange.MapPasswordChange(app);

        app.MapGet("/logout", async (HttpContext ctx, ViewAsRepository views, ILogger<ViewAsEndpoints> log) =>
        {
            await ViewAsEndpoints.EndViewOnLogoutAsync(ctx.User, views, log);
            return Results.SignOut(new AuthenticationProperties { RedirectUri = "/" },
                [CookieAuthenticationDefaults.AuthenticationScheme, OpenIdConnectDefaults.AuthenticationScheme]);
        })
            .RequireRateLimiting("global");

        ViewAsEndpoints.MapViewAsEndpoints(app);

        app.MapRazorComponents<DndMcpAICsharpFun.CompanionUI.Components.App>()
            .AddInteractiveServerRenderMode()
            .RequireRateLimiting("global");

        return app;
    }
}