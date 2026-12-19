using System.Globalization;
using System.Security.Claims;

using DndMcpAICsharpFun.Domain;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace DndMcpAICsharpFun.Features.Auth.ViewAs;

/// <summary>The HTTP endpoints that start and exit a look-only view.</summary>
public sealed partial class ViewAsEndpoints
{
    // Not under /admin/*: those paths sit behind the admin API key, which a browser form does not send.
    public const string StartRoute = "/view-as/{userId:long}";
    public const string ExitRoute = "/view-as/exit";
    public const string StartRefusedPath = "/admin/users?viewError=1";
    public const string StartedPath = "/campaigns";
    public const string ExitedPath = "/login?returnUrl=/admin/users";
    public const string ExitedByGetPath = "/admin/users";
    private const string RateLimitPolicy = "global";

    /// <summary>Whether an admin may start a view of this user: not themselves, not Deleted, and with a Keycloak account.</summary>
    public static bool CanView(User target, long adminId) => CanView(target.Id, target.Status, target.KeycloakSubject, adminId);

    /// <inheritdoc cref="CanView(User, long)"/>
    public static bool CanView(long targetId, UserStatus status, string? keycloakSubject, long adminId) =>
        targetId != adminId && status != UserStatus.Deleted && !string.IsNullOrWhiteSpace(keycloakSubject);

    public static async Task<IResult> StartAsync(
        long userId, HttpContext ctx, IAntiforgery antiforgery, UserRepository users, ViewAsRepository views, TimeProvider clock,
        ILogger<ViewAsEndpoints> log)
    {
        if (!await TokenIsValidAsync(antiforgery, ctx)) return Results.BadRequest();
        if (!long.TryParse(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier), NumberStyles.None, CultureInfo.InvariantCulture, out var adminId))
        {
            LogNoAdminId(log, userId);
            return SeeOther(StartRefusedPath);
        }
        if (ViewingPrincipal.IsView(ctx.User))
        {
            LogAlreadyViewing(log, adminId, userId);
            return SeeOther(StartRefusedPath);
        }

        var target = await users.GetAsync(userId, ctx.RequestAborted);
        if (target is null || !CanView(target, adminId))
        {
            LogRefused(log, adminId, userId);
            return SeeOther(StartRefusedPath);
        }

        var viewId = await views.StartAsync(adminId, target.Id, ctx.RequestAborted);
        var until = clock.GetUtcNow() + ViewAsLimits.Limit;
        try
        {
            await ctx.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                ViewingPrincipal.Create(target, adminId, viewId, until),
                new AuthenticationProperties { ExpiresUtc = until, IsPersistent = false });
        }
        catch
        {
            // No cookie was issued, so do not leave an open record behind.
            await views.EndAsync(viewId, ViewEndReason.Ended, CancellationToken.None);
            throw;
        }
        LogStarted(log, adminId, target.Id, viewId);
        return SeeOther(StartedPath);
    }

    public static async Task<IResult> ExitAsync(HttpContext ctx, IAntiforgery antiforgery, ViewAsRepository views, ILogger<ViewAsEndpoints> log)
    {
        if (!await TokenIsValidAsync(antiforgery, ctx)) return Results.BadRequest();
        if (ViewingPrincipal.IsView(ctx.User))
        {
            var view = ViewingPrincipal.Read(ctx.User);
            if (view is not null)
            {
                await views.EndAsync(view.ViewId, ViewEndReason.Exit, ctx.RequestAborted);
                LogEnded(log, view.AdminId, view.ViewId, ViewEndReason.Exit);
            }
            // Only the cookie: the admin's own Keycloak session stays, so signing back in is one step.
            await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
        return SeeOther(ExitedPath);
    }

    /// <summary>Signing out during a view ends its record (reason Exit) first, so it does not stay open until the time limit.</summary>
    public static async Task EndViewOnLogoutAsync(ClaimsPrincipal user, ViewAsRepository views, ILogger<ViewAsEndpoints> log)
    {
        if (!ViewingPrincipal.IsView(user)) return;
        var view = ViewingPrincipal.Read(user);
        if (view is null) return;
        await views.EndAsync(view.ViewId, ViewEndReason.Exit, CancellationToken.None);
        LogEnded(log, view.AdminId, view.ViewId, ViewEndReason.Exit);
    }

    /// <summary>
    /// The GET form of Exit. The banner's form can post after the view cookie has expired; the sign-in challenge then
    /// signs the admin back in and the browser comes back here with a GET. The view is already over, so this changes nothing.
    /// </summary>
    public static IResult ExitAfterViewEnded() => SeeOther(ExitedByGetPath);

    public static WebApplication MapViewAsEndpoints(WebApplication app)
    {
        app.MapGet(ExitRoute, ExitAfterViewEnded)
            .RequireAuthorization()
            .RequireRateLimiting(RateLimitPolicy);
        // "/view-as/exit" is a literal, so it wins over the {userId:long} template, which "exit" cannot satisfy anyway.
        app.MapPost(ExitRoute, ExitAsync)
            .RequireAuthorization()
            .WithMetadata(new RequireAntiforgeryTokenAttribute())
            .RequireRateLimiting(RateLimitPolicy);
        app.MapPost(StartRoute, StartAsync)
            .RequireAuthorization(AuthPolicies.Admin)
            .WithMetadata(new RequireAntiforgeryTokenAttribute())
            .RequireRateLimiting(RateLimitPolicy);
        return app;
    }

    /// <summary>
    /// <c>UseAntiforgery</c> only records the result for form-bound endpoints, so these handlers check the token themselves
    /// before doing anything else.
    /// </summary>
    private static async Task<bool> TokenIsValidAsync(IAntiforgery antiforgery, HttpContext ctx)
    {
        try
        {
            await antiforgery.ValidateRequestAsync(ctx);
            return true;
        }
        catch (AntiforgeryValidationException)
        {
            return false;
        }
    }

    private static SeeOtherResult SeeOther(string location) => new(location);

    private sealed record SeeOtherResult(string Location) : IResult
    {
        public Task ExecuteAsync(HttpContext httpContext)
        {
            httpContext.Response.StatusCode = StatusCodes.Status303SeeOther;
            httpContext.Response.Headers.Location = Location;
            return Task.CompletedTask;
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Admin {AdminId} started a look-only view {ViewId} of user {TargetId}")]
    private static partial void LogStarted(ILogger logger, long adminId, long targetId, long viewId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Admin {AdminId} was refused a view of user {TargetId}")]
    private static partial void LogRefused(ILogger logger, long adminId, long targetId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "A view of user {TargetId} was refused: the signed-in user has no usable id")]
    private static partial void LogNoAdminId(ILogger logger, long targetId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "User {AdminId} is already in a look-only view and was refused a view of user {TargetId}")]
    private static partial void LogAlreadyViewing(ILogger logger, long adminId, long targetId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Admin {AdminId} ended look-only view {ViewId}: {Reason}")]
    private static partial void LogEnded(ILogger logger, long adminId, long viewId, ViewEndReason reason);
}
