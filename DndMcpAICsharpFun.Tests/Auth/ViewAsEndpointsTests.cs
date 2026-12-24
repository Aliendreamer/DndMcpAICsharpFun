using System.Security.Claims;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Auth;

[Collection("postgres")]
public sealed class ViewAsEndpointsTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long AdminId = 1;
    private const long PlayerId = 2;
    private const long DeletedId = 3;
    private const long NoKeycloakId = 4;
    private const long DisabledId = 5;
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;

    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 19, 10, 0, 0, TimeSpan.Zero));
    private UserRepository _users = null!;
    private ViewAsRepository _views = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        await using var db = pg.NewContext();
        db.Users.Add(Row(AdminId, "alice"));
        db.Users.Add(Row(PlayerId, "bob"));
        db.Users.Add(Row(DeletedId, "carol") with { Status = UserStatus.Deleted });
        db.Users.Add(Row(NoKeycloakId, "dave") with { KeycloakSubject = null });
        db.Users.Add(Row(DisabledId, "erin") with { Status = UserStatus.Disabled });
        await db.SaveChangesAsync(Ct);
        _users = new UserRepository(new TestDb(pg), _clock);
        _views = new ViewAsRepository(new TestDb(pg), pg.Session, _clock, new ZiggyCreatures.Caching.Fusion.FusionCache(new ZiggyCreatures.Caching.Fusion.FusionCacheOptions()));
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static User Row(long id, string name) => new(id, name)
    {
        KeycloakSubject = $"sub-{id}", Email = $"{name}@example.com", CreatedAt = DateTimeOffset.UtcNow,
    };

    private sealed class FakeAntiforgery(bool valid) : IAntiforgery
    {
        public AntiforgeryTokenSet GetAndStoreTokens(HttpContext httpContext) => throw new NotSupportedException();
        public AntiforgeryTokenSet GetTokens(HttpContext httpContext) => throw new NotSupportedException();
        public Task<bool> IsRequestValidAsync(HttpContext httpContext) => Task.FromResult(valid);
        public Task ValidateRequestAsync(HttpContext httpContext) =>
            valid ? Task.CompletedTask : throw new AntiforgeryValidationException("bad token");
        public void SetCookieTokenAndHeader(HttpContext httpContext) => throw new NotSupportedException();
    }

    private sealed class RecordingAuth : IAuthenticationService
    {
        public bool ThrowOnSignIn { get; init; }
        public List<(string? Scheme, ClaimsPrincipal Principal, AuthenticationProperties? Props)> SignIns { get; } = [];
        public List<string?> SignOuts { get; } = [];
        public Task<AuthenticateResult> AuthenticateAsync(HttpContext context, string? scheme) =>
            Task.FromResult(AuthenticateResult.NoResult());
        public Task ChallengeAsync(HttpContext context, string? scheme, AuthenticationProperties? properties) => Task.CompletedTask;
        public Task ForbidAsync(HttpContext context, string? scheme, AuthenticationProperties? properties) => Task.CompletedTask;
        public Task SignInAsync(HttpContext context, string? scheme, ClaimsPrincipal principal, AuthenticationProperties? properties)
        {
            if (ThrowOnSignIn) throw new InvalidOperationException("sign-in failed");
            SignIns.Add((scheme, principal, properties));
            return Task.CompletedTask;
        }
        public Task SignOutAsync(HttpContext context, string? scheme, AuthenticationProperties? properties)
        {
            SignOuts.Add(scheme);
            return Task.CompletedTask;
        }
    }

    private static (DefaultHttpContext Ctx, RecordingAuth Auth) Context(ClaimsPrincipal user, bool throwOnSignIn = false)
    {
        var auth = new RecordingAuth { ThrowOnSignIn = throwOnSignIn };
        var ctx = new DefaultHttpContext
        {
            RequestServices = new ServiceCollection().AddLogging().AddSingleton<IAuthenticationService>(auth).BuildServiceProvider(),
            User = user,
        };
        return (ctx, auth);
    }

    private static ClaimsPrincipal Admin() =>
        new(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, AdminId.ToString()), new Claim(ClaimTypes.Role, KeycloakSignIn.AdminRole)],
            "test"));

    private static async Task<(int Status, string Location)> RunAsync(IResult result, HttpContext ctx)
    {
        await result.ExecuteAsync(ctx);
        return (ctx.Response.StatusCode, ctx.Response.Headers.Location.ToString());
    }

    private async Task<IResult> StartAs(long target, DefaultHttpContext ctx, bool validToken = true)
    {
        using var scope = pg.Session.RunAsUser(AdminId, isAdmin: true);
        return await ViewAsEndpoints.StartAsync(target, ctx, new FakeAntiforgery(validToken), _users, _views, _clock, NullLogger<ViewAsEndpoints>.Instance);
    }

    private async Task EachOnItsOwnAsync(params Func<Task>[] parts)
    {
        foreach (var part in parts)
        {
            await InitializeAsync();
            await part();
        }
    }

    [Fact]
    public Task Start_signs_in_and_records_a_view_of_a_user_who_may_be_viewed() => EachOnItsOwnAsync(
        Start_signs_in_a_viewing_principal_and_records_it,
        Start_allows_a_disabled_user);

    [Fact]
    public Task A_refused_or_failed_start_leaves_no_open_view() => EachOnItsOwnAsync(
        () => Start_refuses_self_deleted_missing_keycloak_and_unknown(AdminId),
        () => Start_refuses_self_deleted_missing_keycloak_and_unknown(DeletedId),
        () => Start_refuses_self_deleted_missing_keycloak_and_unknown(NoKeycloakId),
        () => Start_refuses_self_deleted_missing_keycloak_and_unknown(999L),
        Start_refuses_when_already_viewing,
        Start_without_a_valid_antiforgery_token_does_nothing,
        Start_ends_the_record_when_signing_in_fails);

    [Fact]
    public Task Exit_and_logout_end_only_the_callers_own_view() => EachOnItsOwnAsync(
        Exit_ends_the_record_and_signs_out_the_cookie_only,
        Logout_during_a_view_ends_the_record,
        Logout_without_a_view_changes_nothing,
        Exit_without_a_valid_antiforgery_token_does_nothing,
        Exit_without_a_view_just_redirects,
        Exit_by_get_changes_nothing_and_goes_to_the_users_page);

    private async Task Start_signs_in_a_viewing_principal_and_records_it()
    {
        var (ctx, auth) = Context(Admin());

        var (status, location) = await RunAsync(await StartAs(PlayerId, ctx), ctx);

        status.Should().Be(303);
        location.Should().Be(ViewAsEndpoints.StartedPath);
        var signIn = auth.SignIns.Should().ContainSingle().Subject;
        signIn.Scheme.Should().Be(CookieAuthenticationDefaults.AuthenticationScheme);
        signIn.Props!.IsPersistent.Should().BeFalse();
        signIn.Props.ExpiresUtc.Should().Be(_clock.GetUtcNow() + ViewAsLimits.Limit);
        signIn.Principal.FindFirst(ClaimTypes.NameIdentifier)!.Value.Should().Be(PlayerId.ToString());
        var view = ViewingPrincipal.Read(signIn.Principal)!;
        view.AdminId.Should().Be(AdminId);
        using var scope = pg.Session.RunAsUser(AdminId, isAdmin: true);
        (await _views.RecentAsync(20, Ct)).Should().ContainSingle().Which.Id.Should().Be(view.ViewId);
    }

    private async Task Start_allows_a_disabled_user()
    {
        var (ctx, auth) = Context(Admin());
        var (status, location) = await RunAsync(await StartAs(DisabledId, ctx), ctx);
        status.Should().Be(303);
        location.Should().Be(ViewAsEndpoints.StartedPath);
        auth.SignIns.Should().ContainSingle();
    }

    private async Task Start_refuses_self_deleted_missing_keycloak_and_unknown(long target)
    {
        var (ctx, auth) = Context(Admin());
        var (status, location) = await RunAsync(await StartAs(target, ctx), ctx);
        status.Should().Be(303);
        location.Should().Be(ViewAsEndpoints.StartRefusedPath);
        auth.SignIns.Should().BeEmpty();
        using var scope = pg.Session.RunAsUser(AdminId, isAdmin: true);
        (await _views.RecentAsync(20, Ct)).Should().BeEmpty();
    }

    private async Task Start_refuses_when_already_viewing()
    {
        var viewing = ViewingPrincipal.Create(Row(PlayerId, "bob"), AdminId, 7, _clock.GetUtcNow().AddMinutes(5));
        var (ctx, auth) = Context(viewing);
        var (status, location) = await RunAsync(await StartAs(DisabledId, ctx), ctx);
        status.Should().Be(303);
        location.Should().Be(ViewAsEndpoints.StartRefusedPath);
        auth.SignIns.Should().BeEmpty();
    }

    private async Task Exit_ends_the_record_and_signs_out_the_cookie_only()
    {
        long viewId;
        using (pg.Session.RunAsUser(AdminId, isAdmin: true))
            viewId = await _views.StartAsync(AdminId, PlayerId, Ct);
        var viewing = ViewingPrincipal.Create(Row(PlayerId, "bob"), AdminId, viewId, _clock.GetUtcNow().AddMinutes(5));
        var (ctx, auth) = Context(viewing);

        IResult result;
        using (pg.Session.RunAsUser(PlayerId, readOnly: true))
            result = await ViewAsEndpoints.ExitAsync(ctx, new FakeAntiforgery(true), _views, NullLogger<ViewAsEndpoints>.Instance);
        var (status, location) = await RunAsync(result, ctx);

        status.Should().Be(303);
        location.Should().Be(ViewAsEndpoints.ExitedPath);
        auth.SignOuts.Should().Equal(CookieAuthenticationDefaults.AuthenticationScheme);
        using var scope = pg.Session.RunAsUser(AdminId, isAdmin: true);
        var item = (await _views.RecentAsync(20, Ct)).Should().ContainSingle().Subject;
        item.Reason.Should().Be(ViewEndReason.Exit);
        item.EndedAt.Should().NotBeNull();
    }

    private async Task Logout_during_a_view_ends_the_record()
    {
        long viewId;
        using (pg.Session.RunAsUser(AdminId, isAdmin: true))
            viewId = await _views.StartAsync(AdminId, PlayerId, Ct);
        var viewing = ViewingPrincipal.Create(Row(PlayerId, "bob"), AdminId, viewId, _clock.GetUtcNow().AddMinutes(5));

        using (pg.Session.RunAsUser(PlayerId, readOnly: true))
            await ViewAsEndpoints.EndViewOnLogoutAsync(viewing, _views, NullLogger<ViewAsEndpoints>.Instance);

        using var scope = pg.Session.RunAsUser(AdminId, isAdmin: true);
        var item = (await _views.RecentAsync(20, Ct)).Should().ContainSingle().Subject;
        item.Reason.Should().Be(ViewEndReason.Exit);
        item.EndedAt.Should().NotBeNull();
    }

    private async Task Logout_without_a_view_changes_nothing()
    {
        using (pg.Session.RunAsUser(AdminId, isAdmin: true))
            await _views.StartAsync(AdminId, PlayerId, Ct);

        using (pg.Session.RunAsUser(AdminId, isAdmin: true))
            await ViewAsEndpoints.EndViewOnLogoutAsync(Admin(), _views, NullLogger<ViewAsEndpoints>.Instance);

        using var scope = pg.Session.RunAsUser(AdminId, isAdmin: true);
        (await _views.RecentAsync(20, Ct)).Should().ContainSingle().Which.EndedAt.Should().BeNull();
    }

    private async Task Start_without_a_valid_antiforgery_token_does_nothing()
    {
        var (ctx, auth) = Context(Admin());

        var (status, _) = await RunAsync(await StartAs(PlayerId, ctx, validToken: false), ctx);

        status.Should().Be(400);
        auth.SignIns.Should().BeEmpty();
        using var scope = pg.Session.RunAsUser(AdminId, isAdmin: true);
        (await _views.RecentAsync(20, Ct)).Should().BeEmpty();
    }

    private async Task Exit_without_a_valid_antiforgery_token_does_nothing()
    {
        long viewId;
        using (pg.Session.RunAsUser(AdminId, isAdmin: true))
            viewId = await _views.StartAsync(AdminId, PlayerId, Ct);
        var viewing = ViewingPrincipal.Create(Row(PlayerId, "bob"), AdminId, viewId, _clock.GetUtcNow().AddMinutes(5));
        var (ctx, auth) = Context(viewing);

        var result = await ViewAsEndpoints.ExitAsync(ctx, new FakeAntiforgery(false), _views, NullLogger<ViewAsEndpoints>.Instance);
        var (status, _) = await RunAsync(result, ctx);

        status.Should().Be(400);
        auth.SignOuts.Should().BeEmpty();
        using var scope = pg.Session.RunAsUser(AdminId, isAdmin: true);
        (await _views.RecentAsync(20, Ct)).Should().ContainSingle().Which.EndedAt.Should().BeNull();
    }

    private async Task Start_ends_the_record_when_signing_in_fails()
    {
        var (ctx, auth) = Context(Admin(), throwOnSignIn: true);

        var act = async () => await StartAs(PlayerId, ctx);

        await act.Should().ThrowAsync<InvalidOperationException>();
        auth.SignIns.Should().BeEmpty();
        using var scope = pg.Session.RunAsUser(AdminId, isAdmin: true);
        (await _views.RecentAsync(20, Ct)).Should().ContainSingle().Which.Reason.Should().Be(ViewEndReason.Ended);
    }

    private async Task Exit_without_a_view_just_redirects()
    {
        var (ctx, auth) = Context(Admin());
        var result = await ViewAsEndpoints.ExitAsync(ctx, new FakeAntiforgery(true), _views, NullLogger<ViewAsEndpoints>.Instance);
        var (status, location) = await RunAsync(result, ctx);
        status.Should().Be(303);
        location.Should().Be(ViewAsEndpoints.ExitedPath);
        auth.SignOuts.Should().BeEmpty();
    }

    private async Task Exit_by_get_changes_nothing_and_goes_to_the_users_page()
    {
        var (ctx, auth) = Context(Admin());
        var (status, location) = await RunAsync(ViewAsEndpoints.ExitAfterViewEnded(), ctx);
        status.Should().Be(303);
        location.Should().Be(ViewAsEndpoints.ExitedByGetPath);
        auth.SignOuts.Should().BeEmpty();
        (await _views.RecentAsync(20, Ct)).Should().BeEmpty();
    }

}

public sealed class ViewAsRoutesTests
{
    private static List<RouteEndpoint> Endpoints()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddAuthorization(o => o.AddPolicy(AuthPolicies.Admin, p => p.RequireRole(KeycloakSignIn.AdminRole)));
        builder.Services.AddAntiforgery();
        // Only so parameter inference sees them as services; the handlers are never run here.
        builder.Services.AddSingleton<UserRepository>(_ => null!);
        builder.Services.AddSingleton<ViewAsRepository>(_ => null!);
        builder.Services.AddRateLimiter(_ => { });
        var app = builder.Build();
        ViewAsEndpoints.MapViewAsEndpoints(app);
        return ((IEndpointRouteBuilder)app).DataSources.SelectMany(d => d.Endpoints).OfType<RouteEndpoint>().ToList();
    }

    private static RouteEndpoint Find(string pattern, string? method = null) =>
        Endpoints().Single(e => e.RoutePattern.RawText == pattern
            && e.Metadata.GetMetadata<IHttpMethodMetadata>()!.HttpMethods.Contains(method ?? HttpMethods.Post));

    [Fact]
    public void Both_routes_are_post_only_with_antiforgery_start_for_admins_exit_for_the_signed_in()
    {
        Find(ViewAsEndpoints.StartRoute).Metadata.GetOrderedMetadata<IAuthorizeData>()
            .Should().Contain(a => a.Policy == AuthPolicies.Admin);
        Find(ViewAsEndpoints.ExitRoute).Metadata.GetOrderedMetadata<IAuthorizeData>().Should().NotBeEmpty();
        foreach (var route in new[] { ViewAsEndpoints.StartRoute, ViewAsEndpoints.ExitRoute })
        {
            var endpoint = Find(route);
            endpoint.Metadata.GetMetadata<IAntiforgeryMetadata>()!.RequiresValidation.Should().BeTrue(route);
            endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()!.HttpMethods.Should().Equal(HttpMethods.Post);
        }
    }
}
