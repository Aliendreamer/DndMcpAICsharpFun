using System.Security.Claims;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Tests.Admin;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Auth;

[Collection("postgres")]
public sealed class ViewingPrincipalTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;
    private static readonly DateTimeOffset Start = new(2026, 12, 19, 10, 0, 0, TimeSpan.Zero);

    private readonly UserRepository _users = new(new TestDb(pg), TimeProvider.System);
    private readonly FakeUserStatus _status = new();
    private readonly FakeTimeProvider _clock = new(Start);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static User Target(long id = 5) => new(id, "bob") { KeycloakSubject = "sub-bob" };

    [Fact]
    public void Create_carries_the_target_and_no_roles()
    {
        var principal = ViewingPrincipal.Create(Target(), adminId: 1, viewId: 7, Start + ViewAsLimits.Limit);

        principal.FindFirstValue(ClaimTypes.NameIdentifier).Should().Be("5");
        principal.FindFirstValue(ClaimTypes.Name).Should().Be("bob");
        principal.FindFirstValue(KeycloakSignIn.SubjectMarkerClaim).Should().Be("sub-bob");
        principal.FindAll(ClaimTypes.Role).Should().BeEmpty();
        principal.FindAll(KeycloakSignIn.RolesClaim).Should().BeEmpty();
        principal.IsInRole(KeycloakSignIn.AdminRole).Should().BeFalse("even when the target is a realm admin");
        principal.FindFirstValue(ViewingPrincipal.ViewBy).Should().Be("1");
        principal.FindFirstValue(ViewingPrincipal.ViewId).Should().Be("7");
        principal.FindFirstValue(ViewingPrincipal.ViewUntil).Should().Be("2026-12-19T10:30:00.0000000+00:00");
    }

    [Fact]
    public void Create_refuses_a_target_without_a_keycloak_subject()
    {
        var act = () => ViewingPrincipal.Create(new User(5, "eval"), 1, 7, Start);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Read_round_trips()
    {
        var until = Start + ViewAsLimits.Limit;
        var principal = ViewingPrincipal.Create(Target(), 1, 7, until);

        ViewingPrincipal.Read(principal).Should().Be(new ViewInfo(1, 7, until));
    }

    [Fact]
    public void Read_is_null_for_a_normal_principal() =>
        ViewingPrincipal.Read(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "5")], "x")))
            .Should().BeNull();

    private ViewInfo View(DateTimeOffset until) => new(1, 7, until);

    [Fact]
    public async Task Check_ok_for_a_disabled_target()
    {
        var id = await _users.CreateLinkedAsync("s1", "bob", null, Ct);
        await _users.SetStatusAsync(id, UserStatus.Disabled, null, null, Ct);
        _status.Inactive.Add(id);

        (await ViewingPrincipal.CheckAsync(View(Start + ViewAsLimits.Limit), id, _users, _status, _clock.GetUtcNow(), Ct))
            .Should().Be(ViewCheck.Ok);
    }

    [Fact]
    public async Task Check_time_limit_after_30_minutes()
    {
        var id = await _users.CreateLinkedAsync("s1", "bob", null, Ct);
        var view = View(Start + ViewAsLimits.Limit);

        _clock.Advance(ViewAsLimits.Limit - TimeSpan.FromSeconds(1));
        (await ViewingPrincipal.CheckAsync(view, id, _users, _status, _clock.GetUtcNow(), Ct)).Should().Be(ViewCheck.Ok);

        _clock.Advance(TimeSpan.FromSeconds(1));
        (await ViewingPrincipal.CheckAsync(view, id, _users, _status, _clock.GetUtcNow(), Ct)).Should().Be(ViewCheck.TimeLimit);
    }

    [Fact]
    public async Task Check_admin_inactive()
    {
        var id = await _users.CreateLinkedAsync("s1", "bob", null, Ct);
        _status.Inactive.Add(1);

        (await ViewingPrincipal.CheckAsync(View(Start + ViewAsLimits.Limit), id, _users, _status, _clock.GetUtcNow(), Ct))
            .Should().Be(ViewCheck.AdminInactive);
    }

    [Fact]
    public async Task Check_target_deleted()
    {
        var id = await _users.CreateLinkedAsync("s1", "bob", null, Ct);
        await _users.SetStatusAsync(id, UserStatus.Deleted, null, null, Ct);

        (await ViewingPrincipal.CheckAsync(View(Start + ViewAsLimits.Limit), id, _users, _status, _clock.GetUtcNow(), Ct))
            .Should().Be(ViewCheck.TargetDeleted);
    }
}
