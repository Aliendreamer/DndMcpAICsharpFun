using System.Security.Claims;

using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Auth;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.Admin;
using DndMcpAICsharpFun.Tests.TestDoubles;
using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Auth;

[Collection("postgres")]
public sealed class UserStatusAccessTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly UserRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 19, 10, 0, 0, TimeSpan.Zero));
    private UserStatusCache _cache = null!;
    private ViewAsRepository _views = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _cache = new UserStatusCache(_repo, new FusionCache(new FusionCacheOptions()));
        _views = new ViewAsRepository(new TestDb(pg), pg.Session, _clock, new ZiggyCreatures.Caching.Fusion.FusionCache(new ZiggyCreatures.Caching.Fusion.FusionCacheOptions()));
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task An_inactive_user_or_an_expired_view_is_signed_out_of_an_open_page()
    {
        foreach (var part in new Func<Task>[]
        {
            IsActive_TrueForActive_FalseForDisabledDeletedAndMissing,
            Evict_MakesStatusChangeVisibleAtOnce,
            () => Revalidation_FollowsStatus(UserStatus.Active, true),
            () => Revalidation_FollowsStatus(UserStatus.Disabled, false),
            () => Revalidation_FollowsStatus(UserStatus.Deleted, false),
            Revalidation_AnonymousStaysValid_AndBadIdIsInvalid,
            Revalidation_signs_out_an_admin_who_lost_the_role,
            Revalidation_rejects_a_view_with_a_malformed_claim,
            // advances the clock, so it runs last
            Revalidation_signs_out_an_expired_view,
        })
        {
            await InitializeAsync();
            await part();
        }

        AddDndBlazor_RegistersRevalidatingProvider_WithOneMinuteInterval();
    }

    private async Task IsActive_TrueForActive_FalseForDisabledDeletedAndMissing()
    {
        var active = await _repo.CreateLinkedAsync("s1", "a", null, Ct);
        var disabled = await _repo.CreateLinkedAsync("s2", "b", null, Ct);
        var deleted = await _repo.CreateLinkedAsync("s3", "c", null, Ct);
        await _repo.SetStatusAsync(disabled, UserStatus.Disabled, null, null, Ct);
        await _repo.SetStatusAsync(deleted, UserStatus.Deleted, null, null, Ct);

        (await _cache.IsActiveAsync(active, Ct)).Should().BeTrue();
        (await _cache.IsActiveAsync(disabled, Ct)).Should().BeFalse();
        (await _cache.IsActiveAsync(deleted, Ct)).Should().BeFalse();
        (await _cache.IsActiveAsync(424242, Ct)).Should().BeFalse();
    }

    private async Task Evict_MakesStatusChangeVisibleAtOnce()
    {
        var id = await _repo.CreateLinkedAsync("s1", "a", null, Ct);
        (await _cache.IsActiveAsync(id, Ct)).Should().BeTrue();

        await _repo.SetStatusAsync(id, UserStatus.Disabled, null, null, Ct);
        (await _cache.IsActiveAsync(id, Ct)).Should().BeTrue("the answer is cached for a minute");

        _cache.Evict(id);

        (await _cache.IsActiveAsync(id, Ct)).Should().BeFalse();
    }

    private async Task Revalidation_FollowsStatus(UserStatus status, bool expected)
    {
        var id = await _repo.CreateLinkedAsync("s1", "a", null, Ct);
        await _repo.SetStatusAsync(id, status, null, null, Ct);
        var provider = Provider();

        var state = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, id.ToString())], "Cookies")));

        (await provider.Validate(state, Ct)).Should().Be(expected);
    }

    private async Task Revalidation_AnonymousStaysValid_AndBadIdIsInvalid()
    {
        var provider = Provider();

        (await provider.Validate(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())), Ct)).Should().BeTrue();
        (await provider.Validate(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "not-a-number")], "Cookies"))), Ct)).Should().BeFalse();
    }

    private async Task Revalidation_signs_out_an_admin_who_lost_the_role()
    {
        var id = await _repo.CreateLinkedAsync("s1", "a", null, Ct);
        var state = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, id.ToString()), new Claim(KeycloakSignIn.SubjectMarkerClaim, "s1"),
             new Claim(ClaimTypes.Role, KeycloakSignIn.AdminRole)], "Cookies")));

        (await Provider("s1").Validate(state, Ct)).Should().BeTrue();
        (await Provider().Validate(state, Ct)).Should().BeFalse();
    }

    private void AddDndBlazor_RegistersRevalidatingProvider_WithOneMinuteInterval()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(TestAdminRole.Members(TestAdminRole.Keycloak()));
        services.AddSingleton(_cache);
        services.AddSingleton(_repo);
        services.AddSingleton(_views);
        services.AddSingleton<TimeProvider>(_clock);
        services.AddDndBlazor();
        using var sp = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var scope = sp.CreateScope();

        scope.ServiceProvider.GetRequiredService<AuthenticationStateProvider>()
            .Should().BeOfType<UserStatusRevalidatingStateProvider>();
        UserStatusRevalidatingStateProvider.Interval.Should().Be(TimeSpan.FromMinutes(1));
    }

    private ExposedProvider Provider(params string[] admins) =>
        new(_cache, TestAdminRole.Members(TestAdminRole.Keycloak(admins)), _repo, _views, _clock);

    private async Task Revalidation_signs_out_an_expired_view()
    {
        var admin = await _repo.CreateLinkedAsync("s-admin", "alice", null, Ct);
        var target = await _repo.CreateLinkedAsync("s-bob", "bob", null, Ct);
        await using var db = pg.NewContext();
        var row = new ViewAsSession { AdminUserId = admin, TargetUserId = target, StartedAt = _clock.GetUtcNow() };
        db.ViewAsSessions.Add(row);
        await db.SaveChangesAsync(Ct);
        var state = new AuthenticationState(ViewingPrincipal.Create(
            new User(target, "bob") { KeycloakSubject = "s-bob" }, admin, row.Id, _clock.GetUtcNow() + ViewAsLimits.Limit));
        var provider = Provider("s-admin");

        (await provider.Validate(state, Ct)).Should().BeTrue();

        _clock.Advance(ViewAsLimits.Limit);
        (await provider.Validate(state, Ct)).Should().BeFalse();
        await using var check = pg.NewContext();
        (await check.ViewAsSessions.AsNoTracking().SingleAsync(v => v.Id == row.Id, Ct)).EndReason
            .Should().Be(ViewEndReason.TimeLimit);
    }

    private async Task Revalidation_rejects_a_view_with_a_malformed_claim()
    {
        var id = await _repo.CreateLinkedAsync("s-bob", "bob", null, Ct);
        var cookie = ViewingPrincipal.Create(
            new User(id, "bob") { KeycloakSubject = "s-bob" }, 1, 7, _clock.GetUtcNow() + ViewAsLimits.Limit);
        var identity = (ClaimsIdentity)cookie.Identity!;
        identity.RemoveClaim(identity.FindFirst(ViewingPrincipal.ViewUntil));
        identity.AddClaim(new Claim(ViewingPrincipal.ViewUntil, "garbage"));

        (await Provider().Validate(new AuthenticationState(cookie), Ct)).Should().BeFalse();
    }

    private sealed class ExposedProvider(
        UserStatusCache status, AdminRoleMembers admins, UserRepository users, ViewAsRepository views, TimeProvider clock)
        : UserStatusRevalidatingStateProvider(NullLoggerFactory.Instance, status, admins, users, views, clock)
    {
        public Task<bool> Validate(AuthenticationState state, CancellationToken ct) => ValidateAuthenticationStateAsync(state, ct);
    }
}