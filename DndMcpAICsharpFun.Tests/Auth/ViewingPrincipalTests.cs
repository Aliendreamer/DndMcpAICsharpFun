using System.Security.Claims;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.Admin;
using DndMcpAICsharpFun.Tests.TestDoubles;
using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Tests.Admin;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.Time.Testing;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Auth;

[Collection("postgres")]
public sealed class ViewingPrincipalTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;
    private static readonly DateTimeOffset Start = new(2026, 12, 19, 10, 0, 0, TimeSpan.Zero);

    private readonly UserRepository _users = new(new TestDb(pg), TimeProvider.System);
    private readonly FakeUserStatus _status = new();
    private readonly FakeTimeProvider _clock = new(Start);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static User Target(long id = 5) => new(id, "bob") { KeycloakSubject = "sub-bob" };

    [Fact]
    public void A_viewing_principal_carries_the_target_no_roles_and_reads_back()
    {
        Create_carries_the_target_and_no_roles();
        Create_refuses_a_target_without_a_keycloak_subject();
        Read_round_trips();
        Read_is_null_for_a_normal_principal();
    }

    [Fact]
    public async Task A_view_is_ok_only_while_its_time_record_admin_and_target_hold()
    {
        foreach (var part in new Func<Task>[]
        {
            Check_ok_for_a_disabled_target,
            Check_admin_inactive,
            Check_admin_who_lost_the_role,
            Check_target_deleted,
            Check_ended_when_the_record_was_ended,
            IsOpen_false_for_a_mismatched_admin_or_target,
            // advances the clock, so it runs last
            Check_time_limit_after_30_minutes,
        })
        {
            _status.Inactive.Clear();
            await pg.ResetAsync();
            await part();
        }
    }

    private void Create_carries_the_target_and_no_roles()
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

    private void Create_refuses_a_target_without_a_keycloak_subject()
    {
        var act = () => ViewingPrincipal.Create(new User(5, "eval"), 1, 7, Start);

        act.Should().Throw<ArgumentException>();
    }

    private void Read_round_trips()
    {
        var until = Start + ViewAsLimits.Limit;
        var principal = ViewingPrincipal.Create(Target(), 1, 7, until);

        ViewingPrincipal.Read(principal).Should().Be(new ViewInfo(1, 7, until));
    }

    private void Read_is_null_for_a_normal_principal() =>
        ViewingPrincipal.Read(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "5")], "x")))
            .Should().BeNull();

    private readonly ViewAsRepository _views = new(
        new TestDb(pg), pg.Session, new FakeTimeProvider(Start), new FusionCache(new FusionCacheOptions()));

    /// <summary>An admin, a target and an open record between them (owner login), and the view the cookie would carry.</summary>
    private async Task<(ViewInfo View, long Admin, long Target)> OpenViewAsync(DateTimeOffset? until = null)
    {
        var admin = await _users.CreateLinkedAsync("s-admin", "alice", null, Ct);
        var target = await _users.CreateLinkedAsync("s1", "bob", null, Ct);
        await using var db = pg.NewContext();
        var row = new ViewAsSession { AdminUserId = admin, TargetUserId = target, StartedAt = Start };
        db.ViewAsSessions.Add(row);
        await db.SaveChangesAsync(Ct);
        return (new ViewInfo(admin, row.Id, until ?? Start + ViewAsLimits.Limit), admin, target);
    }

    private Task<ViewCheck> CheckAsync(ViewInfo view, long target) =>
        ViewingPrincipal.CheckAsync(view, target, _users, _status, _admins, _views, _clock.GetUtcNow(), Ct);

    private readonly AdminRoleMembers _admins = TestAdminRole.Members(TestAdminRole.Keycloak("s-admin"));

    private async Task Check_admin_who_lost_the_role()
    {
        var (view, _, id) = await OpenViewAsync();

        (await ViewingPrincipal.CheckAsync(
                view, id, _users, _status, TestAdminRole.Members(TestAdminRole.Keycloak()), _views, _clock.GetUtcNow(), Ct))
            .Should().Be(ViewCheck.AdminInactive);
    }

    private async Task Check_ok_for_a_disabled_target()
    {
        var (view, _, id) = await OpenViewAsync();
        await _users.SetStatusAsync(id, UserStatus.Disabled, null, null, Ct);
        _status.Inactive.Add(id);

        (await CheckAsync(view, id)).Should().Be(ViewCheck.Ok);
    }

    private async Task Check_time_limit_after_30_minutes()
    {
        var (view, _, id) = await OpenViewAsync();

        _clock.Advance(ViewAsLimits.Limit - TimeSpan.FromSeconds(1));
        (await CheckAsync(view, id)).Should().Be(ViewCheck.Ok);

        _clock.Advance(TimeSpan.FromSeconds(1));
        (await CheckAsync(view, id)).Should().Be(ViewCheck.TimeLimit);
    }

    private async Task Check_admin_inactive()
    {
        var (view, admin, id) = await OpenViewAsync();
        _status.Inactive.Add(admin);

        (await CheckAsync(view, id)).Should().Be(ViewCheck.AdminInactive);
    }

    private async Task Check_target_deleted()
    {
        var (view, _, id) = await OpenViewAsync();
        await _users.SetStatusAsync(id, UserStatus.Deleted, null, null, Ct);

        (await CheckAsync(view, id)).Should().Be(ViewCheck.TargetDeleted);
    }

    private async Task Check_ended_when_the_record_was_ended()
    {
        var (view, _, id) = await OpenViewAsync();
        await _views.EndAsync(view.ViewId, ViewEndReason.Exit, Ct);

        (await CheckAsync(view, id)).Should().Be(ViewCheck.Ended);
    }

    private async Task IsOpen_false_for_a_mismatched_admin_or_target()
    {
        var (view, admin, target) = await OpenViewAsync();

        (await _views.IsOpenAsync(view.ViewId, admin, target, Ct)).Should().BeTrue();
        (await _views.IsOpenAsync(view.ViewId, target, target, Ct)).Should().BeFalse();
        (await _views.IsOpenAsync(view.ViewId, admin, admin, Ct)).Should().BeFalse();
        (await _views.IsOpenAsync(view.ViewId + 100, admin, target, Ct)).Should().BeFalse();
    }
}
