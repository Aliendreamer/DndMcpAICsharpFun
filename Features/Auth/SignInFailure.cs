using DndMcpAICsharpFun.Extensions;

using Microsoft.AspNetCore.Authentication;

namespace DndMcpAICsharpFun.Features.Auth;

/// <summary>
/// The answer when a sign-in comes back from Keycloak but can't be finished, most often because the sign-in page
/// was open longer than the 15 minutes its cookie lives.
/// </summary>
internal static class SignInFailure
{
    /// <summary>
    /// Writes a page with a "Sign in again" link. A link, never a redirect: with a live Keycloak session a sign-in
    /// that always fails (cookies blocked) would loop.
    /// </summary>
    internal static async Task AnswerAsync(HttpContext ctx, Exception? failure, AuthenticationProperties? props)
    {
        ctx.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("DndMcpAICsharpFun.Auth")
            .LogWarning(failure, "OIDC sign-in did not finish");

        var back = Uri.EscapeDataString(AppExtensions.SafeReturnUrl(props?.RedirectUri));
        ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
        ctx.Response.ContentType = "text/html; charset=utf-8";
        await ctx.Response.WriteAsync(
            "<!doctype html><title>Sign-in didn't finish</title><h1>Sign-in didn't finish</h1>" +
            "<p>The sign-in page may have been open too long.</p>" +
            $"<p><a href=\"/login?returnUrl={back}\">Sign in again</a></p>", ctx.RequestAborted);
    }
}
