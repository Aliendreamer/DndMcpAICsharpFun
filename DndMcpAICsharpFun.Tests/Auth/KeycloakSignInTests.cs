using System.Security.Claims;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Features.Campaigns.Members;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace DndMcpAICsharpFun.Tests.Auth;

[Collection("postgres")]
public sealed class KeycloakSignInTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly UserRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 19, 10, 0, 0, TimeSpan.Zero));
    private ViewAsRepository? _viewsRepo;
    private ViewAsRepository _views => _viewsRepo ??= new(
        new TestDb(pg), pg.Session, _clock, new ZiggyCreatures.Caching.Fusion.FusionCache(new ZiggyCreatures.Caching.Fusion.FusionCacheOptions()));

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static ClaimsPrincipal Keycloak(string? sub, string? username, string? email, params string[] roles)
    {
        var claims = new List<Claim>();
        if (sub is not null) claims.Add(new Claim("sub", sub));
        if (username is not null) claims.Add(new Claim("preferred_username", username));
        if (email is not null) claims.AddRange([new Claim("email", email), new Claim("email_verified", "true")]);
        claims.AddRange(roles.Select(r => new Claim(KeycloakSignIn.RolesClaim, r)));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "oidc"));
    }

    private static ClaimsPrincipal WithAddress(string sub, string email, string? verified)
    {
        var principal = Keycloak(sub, sub, null);
        var identity = (ClaimsIdentity)principal.Identity!;
        identity.AddClaim(new Claim("email", email));
        if (verified is not null) identity.AddClaim(new Claim("email_verified", verified));
        return principal;
    }

    [Fact]
    public async Task An_invite_reaches_only_an_address_its_token_calls_confirmed()
    {
        var ct = TestContext.Current.CancellationToken;
        var owner = await _repo.CreateLinkedAsync("s-owner", "olga", null, ct);
        var campaign = await pg.CampaignAsync(owner);
        var members = new CampaignMemberService(new TestDb(pg), pg.Gate);
        async Task<InviteResult> SignInAndInviteAsync(string? verified)
        {
            await KeycloakSignIn.ToLocalPrincipalAsync(WithAddress("s-new", "new@example.test", verified), _repo, ct);
            using var asOwner = pg.Session.RunAsUser(owner);
            return await members.InviteAsync(campaign, owner, "new@example.test", CampaignRole.Player, ct);
        }

        foreach (var unconfirmed in new[] { null, "false" })
            (await SignInAndInviteAsync(unconfirmed)).Should().Be(InviteResult.NoSuchAccount, $"email_verified is {unconfirmed ?? "missing"}");

        (await SignInAndInviteAsync("true")).Should().Be(InviteResult.Invited);
    }

    [Fact]
    public async Task A_sign_in_without_a_confirmed_address_keeps_the_stored_one()
    {
        var ct = TestContext.Current.CancellationToken;
        var id = await _repo.CreateLinkedAsync("s-old", "alice", "made-by-admin@example.test", ct);

        await KeycloakSignIn.ToLocalPrincipalAsync(WithAddress("s-old", "typed-later@example.test", "false"), _repo, ct);

        (await _repo.GetAsync(id, ct))!.Email.Should().Be("made-by-admin@example.test");
    }

    private async Task EachOnItsOwnAsync(params Func<Task>[] parts)
    {
        foreach (var part in parts)
        {
            _viewsRepo = null;
            await pg.ResetAsync();
            await part();
        }
    }

    [Fact]
    public Task A_sign_in_links_one_local_user_per_subject_and_refuses_an_inactive_one() => EachOnItsOwnAsync(
        Principal_FirstSignIn_CreatesUserAndSetsLocalId,
        Principal_SecondSignIn_ReusesRowAndUpdatesEmail,
        Upsert_DifferentSubjectSameUsername_CreatesSeparateRow,
        Principal_NoRolesClaim_NoRoleClaims,
        Principal_MissingSub_Throws,
        Principal_CarriesKeycloakSubjectMarker,
        EvalSeedAndResolver_IgnoreKeycloakAccountNamedEval,
        () => SignIn_OfInactiveUser_IsRefused(UserStatus.Disabled),
        () => SignIn_OfInactiveUser_IsRefused(UserStatus.Deleted));

    [Fact]
    public Task A_cookie_is_kept_only_for_an_active_user_signed_in_through_keycloak() => EachOnItsOwnAsync(
        Cookie_WithoutKeycloakMarker_IsRejected,
        Cookie_WithKeycloakMarker_ActiveUser_IsKept,
        Cookie_OfUnknownUser_IsRejected,
        Cookie_OfAnAdminWhoLostTheRole_IsRejected,
        () => Cookie_OfInactiveUser_IsRejected(UserStatus.Disabled),
        () => Cookie_OfInactiveUser_IsRejected(UserStatus.Deleted));

    [Fact]
    public Task A_viewing_cookie_lasts_only_while_its_record_its_admin_and_its_target_do() => EachOnItsOwnAsync(
        ValidateCookie_rejects_a_view_whose_record_ended,
        ValidateCookie_rejects_a_view_with_a_malformed_claim,
        ValidateCookie_keeps_a_view_of_a_disabled_target,
        ValidateCookie_ends_the_view_when_the_admin_became_inactive,
        ValidateCookie_ends_the_view_when_the_target_was_deleted,
        // advances the clock, so it runs last
        ValidateCookie_rejects_and_ends_the_record_on_time_limit);

    private async Task Principal_FirstSignIn_CreatesUserAndSetsLocalId()
    {
        var ct = TestContext.Current.CancellationToken;

        var principal = await KeycloakSignIn.ToLocalPrincipalAsync(Keycloak("s1", "alice", "a@x", "dnd-admin"), _repo, ct);

        var id = long.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await using var db = pg.NewContext();
        var row = await db.Users.SingleAsync(u => u.Id == id, ct);
        row.KeycloakSubject.Should().Be("s1");
        row.Username.Should().Be("alice");
        row.Email.Should().Be("a@x");
        principal.Identity!.Name.Should().Be("alice");
        principal.IsInRole("dnd-admin").Should().BeTrue();
    }

    private async Task Principal_CarriesKeycloakSubjectMarker()
    {
        var principal = await KeycloakSignIn.ToLocalPrincipalAsync(
            Keycloak("s-marker", "alice", null), _repo, TestContext.Current.CancellationToken);

        principal.FindFirstValue(KeycloakSignIn.SubjectMarkerClaim).Should().Be("s-marker");
    }

    private async Task Principal_SecondSignIn_ReusesRowAndUpdatesEmail()
    {
        var ct = TestContext.Current.CancellationToken;
        var first = await KeycloakSignIn.ToLocalPrincipalAsync(Keycloak("s1", "alice", "a@x"), _repo, ct);

        var second = await KeycloakSignIn.ToLocalPrincipalAsync(Keycloak("s1", "alice", "b@x"), _repo, ct);

        second.FindFirstValue(ClaimTypes.NameIdentifier).Should().Be(first.FindFirstValue(ClaimTypes.NameIdentifier));
        await using var db = pg.NewContext();
        var rows = await db.Users.ToListAsync(ct);
        rows.Should().ContainSingle().Which.Email.Should().Be("b@x");
    }

    private async Task Upsert_DifferentSubjectSameUsername_CreatesSeparateRow()
    {
        var ct = TestContext.Current.CancellationToken;
        var evalId = await _repo.CreateAsync("eval", ct);

        var principal = await KeycloakSignIn.ToLocalPrincipalAsync(Keycloak("s2", "eval", null), _repo, ct);

        long.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!).Should().NotBe(evalId);
        await using var db = pg.NewContext();
        (await db.Users.SingleAsync(u => u.Id == evalId, ct)).KeycloakSubject.Should().BeNull();
        (await db.Users.CountAsync(ct)).Should().Be(2);
    }

    private async Task Principal_NoRolesClaim_NoRoleClaims()
    {
        var ct = TestContext.Current.CancellationToken;

        var principal = await KeycloakSignIn.ToLocalPrincipalAsync(Keycloak("s3", "bob", null), _repo, ct);

        principal.FindAll(ClaimTypes.Role).Should().BeEmpty();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthorization(AuthExtensions.AddAdminPolicy);
        await using var sp = services.BuildServiceProvider();
        (await sp.GetRequiredService<IAuthorizationService>().AuthorizeAsync(principal, AuthPolicies.Admin))
            .Succeeded.Should().BeFalse();
    }

    private async Task Principal_MissingSub_Throws()
    {
        var act = () => KeycloakSignIn.ToLocalPrincipalAsync(Keycloak(null, "alice", null), _repo, TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    private async Task EvalSeedAndResolver_IgnoreKeycloakAccountNamedEval()
    {
        var ct = TestContext.Current.CancellationToken;
        var keycloakEval = (await _repo.UpsertByKeycloakSubjectAsync("s9", "eval", null, ct)).UserId;

        var serviceId = await _repo.EnsureServiceUserAsync("eval", ct);

        serviceId.Should().NotBe(keycloakEval);
        (await new RepositoryEvalUserResolver(_repo).ResolveTestUserAsync(ct)).Should().Be(serviceId);
        await using var db = pg.NewContext();
        (await db.Users.SingleAsync(u => u.Id == serviceId, ct)).KeycloakSubject.Should().BeNull();
    }

    [Fact]
    public void SafeReturnUrl_AcceptsOnlyLocalPaths()
    {
        using var _ = new AssertionScope();
        foreach (var (input, expected) in new (string?, string)[]
        {
            (null, "/"), ("", "/"), ("/campaigns", "/campaigns"), ("/campaigns/3", "/campaigns/3"),
            ("/heroes?x=1", "/heroes?x=1"), ("//evil.com", "/"), ("/\\evil.com", "/"), ("https://evil.com", "/"),
            ("campaigns", "/"), ("/\t/evil.com", "/"), ("/\r\n/evil.com", "/"),
        })
            AppExtensions.SafeReturnUrl(input).Should().Be(expected, $"input '{input}'");
    }

    private ServiceProvider AuthContainer(string? secret, string? backchannelUrl = null)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Keycloak:ClientSecret"] = secret,
                ["Keycloak:BackchannelUrl"] = backchannelUrl,
            })
            .Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(_repo);
        services.AddSingleton<TimeProvider>(_clock);
        services.AddSingleton(_views);
        services.AddDndAuthentication(config);
        // never the realm on this machine: "s-admin" is the only admin Keycloak knows
        services.AddSingleton(TestAdminRole.Keycloak("s-admin"));
        return services.BuildServiceProvider();
    }

    [Fact]
    public void An_empty_client_secret_or_a_bad_backchannel_url_fails_and_a_good_one_is_wired()
    {
        using (var sp = AuthContainer(""))
        {
            var act = () => sp.GetRequiredService<IOptions<KeycloakOptions>>().Value;
            act.Should().Throw<OptionsValidationException>();
        }

        using (var sp = AuthContainer("test-secret", "keycloak.pcc.localhost"))
        {
            var act = () => sp.GetRequiredService<IOptions<KeycloakOptions>>().Value;
            act.Should().Throw<OptionsValidationException>().WithMessage("*Keycloak:BackchannelUrl*");
        }

        using var wired = AuthContainer("test-secret", "http://keycloak.pcc.localhost");
        wired.GetRequiredService<IOptionsMonitor<OpenIdConnectOptions>>().Get(OpenIdConnectDefaults.AuthenticationScheme)
            .BackchannelHttpHandler.Should().BeOfType<KeycloakBackchannelHandler>();
        wired.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>().Get(JwtBearerDefaults.AuthenticationScheme)
            .BackchannelHttpHandler.Should().BeOfType<KeycloakBackchannelHandler>();
    }

    [Fact]
    public async Task OidcAndCookieOptions_AreWiredAsDesigned()
    {
        using var sp = AuthContainer("test-secret");
        var monitor = sp.GetRequiredService<IOptionsMonitor<OpenIdConnectOptions>>();

        var oidc = monitor.Get(OpenIdConnectDefaults.AuthenticationScheme);
        var cookie = sp.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(CookieAuthenticationDefaults.AuthenticationScheme);

        oidc.ResponseType.Should().Be("code");
        oidc.UsePkce.Should().BeTrue();
        oidc.SaveTokens.Should().BeFalse();
        oidc.GetClaimsFromUserInfoEndpoint.Should().BeFalse();
        oidc.MapInboundClaims.Should().BeFalse();
        oidc.Scope.Should().Contain(["openid", "profile", "email"]);
        oidc.SignInScheme.Should().Be(CookieAuthenticationDefaults.AuthenticationScheme);
        oidc.Authority.Should().Be("http://localhost:8180/realms/Dnd");
        oidc.ClientId.Should().Be("dnd-web");
        oidc.ClientSecret.Should().Be("test-secret");
        oidc.Events.OnTokenValidated.Should().NotBeNull();
        cookie.ExpireTimeSpan.Should().Be(TimeSpan.FromHours(12));
        cookie.SlidingExpiration.Should().BeFalse();
        cookie.Cookie.Name.Should().Be(".Dnd.Auth.Kc");
        cookie.AccessDeniedPath.Should().Be(new PathString("/"));

        oidc.BackchannelHttpHandler.Should().BeNull("no backchannel URL is set");
        sp.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>().Get(JwtBearerDefaults.AuthenticationScheme)
            .BackchannelHttpHandler.Should().BeNull();

        var scheme = new AuthenticationScheme(OpenIdConnectDefaults.AuthenticationScheme, null, typeof(OpenIdConnectHandler));
        var message = new OpenIdConnectMessage { PostLogoutRedirectUri = "http://localhost/signout-callback-oidc" };
        var signOut = new RedirectContext(new DefaultHttpContext(), scheme, oidc, new AuthenticationProperties()) { ProtocolMessage = message };
        await oidc.Events.OnRedirectToIdentityProviderForSignOut(signOut);
        message.ClientId.Should().Be("dnd-web");
        message.PostLogoutRedirectUri.Should().NotBeNullOrEmpty();
    }

    private async Task<CookieValidatePrincipalContext> ValidateAsync(ClaimsPrincipal principal)
    {
        using var sp = AuthContainer("test-secret");
        var cookie = sp.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(CookieAuthenticationDefaults.AuthenticationScheme);
        var http = new DefaultHttpContext { RequestServices = sp };
        var scheme = new AuthenticationScheme(CookieAuthenticationDefaults.AuthenticationScheme, null, typeof(CookieAuthenticationHandler));
        var ticket = new AuthenticationTicket(principal, CookieAuthenticationDefaults.AuthenticationScheme);
        var context = new CookieValidatePrincipalContext(http, scheme, cookie, ticket);
        await cookie.Events.OnValidatePrincipal(context);
        return context;
    }

    private async Task Cookie_WithoutKeycloakMarker_IsRejected()
    {
        var legacy = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "1"), new Claim(ClaimTypes.Name, "old")], "Cookies"));

        var context = await ValidateAsync(legacy);

        context.Principal.Should().BeNull();
    }

    private async Task Cookie_WithKeycloakMarker_ActiveUser_IsKept()
    {
        var id = await _repo.CreateLinkedAsync("s1", "alice", null, TestContext.Current.CancellationToken);

        var context = await ValidateAsync(CookieFor(id));

        context.Principal.Should().NotBeNull();
    }

    private async Task Cookie_OfAnAdminWhoLostTheRole_IsRejected()
    {
        var id = await _repo.CreateLinkedAsync("s1", "alice", null, TestContext.Current.CancellationToken);
        var cookie = CookieFor(id);
        ((ClaimsIdentity)cookie.Identity!).AddClaim(new Claim(ClaimTypes.Role, KeycloakSignIn.AdminRole));

        var context = await ValidateAsync(cookie);

        context.Principal.Should().BeNull();
    }

    private async Task Cookie_OfInactiveUser_IsRejected(UserStatus status)
    {
        var ct = TestContext.Current.CancellationToken;
        var id = await _repo.CreateLinkedAsync("s1", "alice", null, ct);
        await _repo.SetStatusAsync(id, status, null, null, ct);

        var context = await ValidateAsync(CookieFor(id));

        context.Principal.Should().BeNull();
    }

    private async Task<(long Admin, long Target, long ViewId, ClaimsPrincipal Cookie)> StartViewAsync()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await _repo.CreateLinkedAsync("s-admin", "alice", null, ct);
        var target = await _repo.CreateLinkedAsync("s-bob", "bob", null, ct);
        await using var db = pg.NewContext();
        var row = new ViewAsSession { AdminUserId = admin, TargetUserId = target, StartedAt = _clock.GetUtcNow() };
        db.ViewAsSessions.Add(row);
        await db.SaveChangesAsync(ct);
        var cookie = ViewingPrincipal.Create(
            new User(target, "bob") { KeycloakSubject = "s-bob" }, admin, row.Id, _clock.GetUtcNow() + ViewAsLimits.Limit);
        return (admin, target, row.Id, cookie);
    }

    private async Task<ViewAsSession> ViewRowAsync(long id)
    {
        await using var db = pg.NewContext();
        return await db.ViewAsSessions.AsNoTracking().SingleAsync(v => v.Id == id, TestContext.Current.CancellationToken);
    }

    private async Task ValidateCookie_rejects_and_ends_the_record_on_time_limit()
    {
        var (_, _, viewId, cookie) = await StartViewAsync();
        _clock.Advance(ViewAsLimits.Limit);

        var context = await ValidateAsync(cookie);

        context.Principal.Should().BeNull();
        var row = await ViewRowAsync(viewId);
        row.EndReason.Should().Be(ViewEndReason.TimeLimit);
        row.EndedAt.Should().NotBeNull();
    }

    private async Task ValidateCookie_rejects_a_view_whose_record_ended()
    {
        var (_, _, viewId, cookie) = await StartViewAsync();
        await _views.EndAsync(viewId, ViewEndReason.Exit, TestContext.Current.CancellationToken);

        var context = await ValidateAsync(cookie);

        context.Principal.Should().BeNull();
    }

    private static ClaimsPrincipal WithMalformedUntil(ClaimsPrincipal cookie)
    {
        var identity = (ClaimsIdentity)cookie.Identity!;
        identity.RemoveClaim(identity.FindFirst(ViewingPrincipal.ViewUntil));
        identity.AddClaim(new Claim(ViewingPrincipal.ViewUntil, "garbage"));
        return cookie;
    }

    private async Task ValidateCookie_rejects_a_view_with_a_malformed_claim()
    {
        var (_, _, _, cookie) = await StartViewAsync();

        var context = await ValidateAsync(WithMalformedUntil(cookie));

        context.Principal.Should().BeNull();
    }

    private async Task ValidateCookie_keeps_a_view_of_a_disabled_target()
    {
        var (_, target, viewId, cookie) = await StartViewAsync();
        await _repo.SetStatusAsync(target, UserStatus.Disabled, null, null, TestContext.Current.CancellationToken);

        var context = await ValidateAsync(cookie);

        context.Principal.Should().NotBeNull();
        (await ViewRowAsync(viewId)).EndedAt.Should().BeNull();
    }

    private async Task ValidateCookie_ends_the_view_when_the_admin_became_inactive()
    {
        var (admin, _, viewId, cookie) = await StartViewAsync();
        await _repo.SetStatusAsync(admin, UserStatus.Disabled, null, null, TestContext.Current.CancellationToken);

        var context = await ValidateAsync(cookie);

        context.Principal.Should().BeNull();
        (await ViewRowAsync(viewId)).EndReason.Should().Be(ViewEndReason.AdminInactive);
    }

    private async Task ValidateCookie_ends_the_view_when_the_target_was_deleted()
    {
        var (_, target, viewId, cookie) = await StartViewAsync();
        await _repo.SetStatusAsync(target, UserStatus.Deleted, null, null, TestContext.Current.CancellationToken);

        var context = await ValidateAsync(cookie);

        context.Principal.Should().BeNull();
        (await ViewRowAsync(viewId)).EndReason.Should().Be(ViewEndReason.Ended);
    }

    private async Task Cookie_OfUnknownUser_IsRejected()
    {
        var context = await ValidateAsync(CookieFor(987654));

        context.Principal.Should().BeNull();
    }

    private async Task SignIn_OfInactiveUser_IsRefused(UserStatus status)
    {
        var ct = TestContext.Current.CancellationToken;
        var id = await _repo.CreateLinkedAsync("s-off", "alice", null, ct);
        await _repo.SetStatusAsync(id, status, null, null, ct);

        var act = () => KeycloakSignIn.ToLocalPrincipalAsync(Keycloak("s-off", "alice", null), _repo, ct);

        (await act.Should().ThrowAsync<AccountInactiveException>()).Which.Status.Should().Be(status);
    }

    [Fact]
    public async Task RemoteFailure_OfInactiveAccount_Answers403_AndOtherFailuresGetThePageToTryAgain()
    {
        using var sp = AuthContainer("test-secret");
        var oidc = sp.GetRequiredService<IOptionsMonitor<OpenIdConnectOptions>>().Get(OpenIdConnectDefaults.AuthenticationScheme);
        var scheme = new AuthenticationScheme(OpenIdConnectDefaults.AuthenticationScheme, null, typeof(OpenIdConnectHandler));
        var http = new DefaultHttpContext { RequestServices = sp };
        http.Response.Body = new MemoryStream();

        var inactive = new RemoteFailureContext(http, scheme, oidc, new AccountInactiveException(UserStatus.Disabled));
        await oidc.Events.OnRemoteFailure(inactive);
        var otherHttp = new DefaultHttpContext { RequestServices = sp };
        var other = new RemoteFailureContext(otherHttp, scheme, oidc, new InvalidOperationException());
        await oidc.Events.OnRemoteFailure(other);

        http.Response.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        http.Response.Body.Position = 0;
        var body = await new StreamReader(http.Response.Body).ReadToEndAsync(TestContext.Current.CancellationToken);
        body.Should().Contain("This account is unavailable. Contact an administrator.")
            .And.NotContain("disabled").And.NotContain("deleted").And.NotContain("Disabled");
        inactive.Result?.Handled.Should().BeTrue();
        inactive.Result.Should().NotBeNull();
        other.Result?.Handled.Should().BeTrue();
        other.Result.Should().NotBeNull();
        otherHttp.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }

    private static ClaimsPrincipal CookieFor(long userId) => new(new ClaimsIdentity(
        [new Claim(ClaimTypes.NameIdentifier, userId.ToString()), new Claim(KeycloakSignIn.SubjectMarkerClaim, "s1")], "Cookies"));
}
