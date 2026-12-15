using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.Admin;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

using NSubstitute;
using NSubstitute.ExceptionExtensions;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Auth;

[Collection("postgres")]
public sealed class UserAdminServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 14, 9, 0, 0, TimeSpan.Zero));
    private readonly IKeycloakAdminClient _kc = Substitute.For<IKeycloakAdminClient>();
    private UserRepository _repo = null!;
    private FakeActorStatus _status = null!;
    private UserAdminService _svc = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _repo = new UserRepository(new TestDb(pg), _clock);
        _status = new FakeActorStatus(_repo);
        _svc = new UserAdminService(_repo, _kc, _status, new FusionCache(new FusionCacheOptions()), _clock, NullLogger<UserAdminService>.Instance);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    /// <summary>Acting admin 999 counts as active; ids in <see cref="Inactive"/> do not.</summary>
    private sealed class FakeActorStatus(UserRepository repo)
        : UserStatusCache(repo, new FusionCache(new FusionCacheOptions()))
    {
        public HashSet<long> Inactive { get; } = [];

        // The tests' acting admins (999, 777) have no row; real users go through the real cache.
        public override Task<bool> IsActiveAsync(long userId, CancellationToken ct) =>
            Inactive.Contains(userId) ? Task.FromResult(false)
            : userId == 999 ? Task.FromResult(true)
            : base.IsActiveAsync(userId, ct);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private Task<long> Seed(string subject, string name) => _repo.CreateLinkedAsync(subject, name, null, Ct);

    [Fact]
    public async Task List_flags_admins_from_one_role_call_and_hides_service_users()
    {
        var a = await Seed("s1", "alice");
        await Seed("s2", "bob");
        await _repo.CreateAsync("eval", Ct);
        _kc.GetRealmRoleMemberIdsAsync(KeycloakSignIn.AdminRole, Arg.Any<CancellationToken>()).Returns(new HashSet<string> { "s1" });

        var page = await _svc.ListPageAsync(null, UserStatusFilter.ActiveAndDisabled, false, 1, Ct);
        var list = page.Items;

        list.Select(x => x.Username).Should().Equal("alice", "bob");
        list.Single(x => x.Id == a).IsAdmin.Should().BeTrue();
        list.Single(x => x.Username == "bob").IsAdmin.Should().BeFalse();
        page.Total.Should().Be(2);
        await _kc.Received(1).GetRealmRoleMemberIdsAsync(KeycloakSignIn.AdminRole, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task The_admin_set_is_fetched_once_across_pages_and_evicted_by_SetAdmin()
    {
        var a = await Seed("s1", "alice");
        await Seed("s2", "bob");
        _kc.GetRealmRoleMemberIdsAsync(KeycloakSignIn.AdminRole, Arg.Any<CancellationToken>()).Returns(new HashSet<string> { "s1" });

        await _svc.ListPageAsync(null, UserStatusFilter.ActiveAndDisabled, false, 1, Ct);
        await _svc.ListPageAsync("bob", UserStatusFilter.All, false, 1, Ct);
        await _kc.Received(1).GetRealmRoleMemberIdsAsync(KeycloakSignIn.AdminRole, Arg.Any<CancellationToken>());

        (await _svc.SetAdminAsync(a, false, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Ok);
        await _svc.ListPageAsync(null, UserStatusFilter.ActiveAndDisabled, false, 1, Ct);

        await _kc.Received(2).GetRealmRoleMemberIdsAsync(KeycloakSignIn.AdminRole, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Admins_only_lists_just_the_role_members_and_a_page_past_the_end_falls_back()
    {
        await Seed("s1", "alice");
        await Seed("s2", "bob");
        _kc.GetRealmRoleMemberIdsAsync(KeycloakSignIn.AdminRole, Arg.Any<CancellationToken>()).Returns(new HashSet<string> { "s2" });

        var page = await _svc.ListPageAsync(null, UserStatusFilter.ActiveAndDisabled, true, 7, Ct);

        page.Items.Select(x => x.Username).Should().Equal("bob");
        page.Items[0].IsAdmin.Should().BeTrue();
        page.Total.Should().Be(1);
        page.Page.Should().Be(1);
    }

    [Fact]
    public async Task Create_makes_keycloak_and_local_rows_and_sends_email()
    {
        _kc.CreateUserAsync("alice", "a@x.test", Ct).Returns("kc-1");

        var r = await _svc.CreateAsync("alice", "a@x.test", 999, Ct);

        r.Outcome.Should().Be(UserAdminOutcome.Created);
        var u = await _repo.FindBySubjectAsync("kc-1", Ct);
        u!.Username.Should().Be("alice");
        u.Status.Should().Be(UserStatus.Active);
        await _kc.Received(1).SendUpdatePasswordEmailAsync("kc-1", Ct);
    }

    [Fact]
    public async Task Create_email_failure_still_creates()
    {
        _kc.CreateUserAsync("alice", "a@x.test", Ct).Returns("kc-1");
        _kc.SendUpdatePasswordEmailAsync("kc-1", Ct).ThrowsAsync(new KeycloakAdminException("smtp down"));

        var r = await _svc.CreateAsync("alice", "a@x.test", 999, Ct);

        r.Outcome.Should().Be(UserAdminOutcome.CreatedEmailFailed);
        (await _repo.FindBySubjectAsync("kc-1", Ct)).Should().NotBeNull();
    }

    [Fact]
    public async Task Create_conflict_is_reported_and_nothing_is_linked()
    {
        _kc.CreateUserAsync("alice", "a@x.test", Ct).ThrowsAsync(new KeycloakConflictException("exists"));

        var r = await _svc.CreateAsync("alice", "a@x.test", 999, Ct);

        r.Outcome.Should().Be(UserAdminOutcome.Conflict);
        (await _repo.ListAccountsPageAsync(new UserListQuery(null, UserStatusFilter.All, null, 1, 100), Ct)).Items.Should().BeEmpty();
    }

    [Fact]
    public async Task Create_keycloak_failure_returns_failed_and_creates_nothing()
    {
        _kc.CreateUserAsync("alice", "a@x.test", Ct).ThrowsAsync(new KeycloakAdminException("unreachable"));

        var r = await _svc.CreateAsync("alice", "a@x.test", 999, Ct);

        r.Outcome.Should().Be(UserAdminOutcome.Failed);
        r.Message.Should().Contain("unreachable");
        (await _repo.ListAccountsPageAsync(new UserListQuery(null, UserStatusFilter.All, null, 1, 100), Ct)).Items.Should().BeEmpty();
    }

    [Fact]
    public async Task Disable_then_enable_round_trips_and_evicts_cache()
    {
        var id = await Seed("s1", "alice");
        (await _status.IsActiveAsync(id, Ct)).Should().BeTrue();

        var r = await _svc.DisableAsync(id, actingUserId: 999, Ct);

        r.Outcome.Should().Be(UserAdminOutcome.Ok);
        (await _repo.GetStatusAsync(id, Ct)).Should().Be(UserStatus.Disabled);
        (await _status.IsActiveAsync(id, Ct)).Should().BeFalse();
        Received.InOrder(() =>
        {
            _kc.SetEnabledAsync("s1", false, Arg.Any<CancellationToken>());
            _kc.LogoutAsync("s1", Arg.Any<CancellationToken>());
        });

        (await _svc.EnableAsync(id, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Ok);
        (await _repo.GetStatusAsync(id, Ct)).Should().Be(UserStatus.Active);
        (await _status.IsActiveAsync(id, Ct)).Should().BeTrue();
        await _kc.Received(1).SetEnabledAsync("s1", true, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Admin_cannot_disable_self()
    {
        var id = await Seed("s1", "alice");

        var r = await _svc.DisableAsync(id, actingUserId: id, Ct);

        r.Outcome.Should().Be(UserAdminOutcome.Refused);
        (await _repo.GetStatusAsync(id, Ct)).Should().Be(UserStatus.Active);
        await _kc.DidNotReceiveWithAnyArgs().SetEnabledAsync(default!, default, Ct);
    }

    [Fact]
    public async Task Admin_cannot_delete_self_or_remove_own_admin()
    {
        var id = await Seed("s1", "alice");

        (await _svc.DeleteAsync(id, id, Ct)).Outcome.Should().Be(UserAdminOutcome.Refused);
        (await _svc.SetAdminAsync(id, false, id, Ct)).Outcome.Should().Be(UserAdminOutcome.Refused);
        (await _repo.GetStatusAsync(id, Ct)).Should().Be(UserStatus.Active);
        await _kc.DidNotReceiveWithAnyArgs().RemoveRealmRoleAsync(default!, default!, Ct);
    }

    [Fact]
    public async Task Keycloak_failure_on_enable_leaves_status_unchanged()
    {
        var id = await Seed("s1", "alice");
        await _repo.SetStatusAsync(id, UserStatus.Disabled, null, null, Ct);
        _kc.SetEnabledAsync("s1", true, Arg.Any<CancellationToken>()).ThrowsAsync(new KeycloakAdminException("down"));

        var r = await _svc.EnableAsync(id, 999, Ct);

        r.Outcome.Should().Be(UserAdminOutcome.Failed);
        r.Message.Should().Contain("down");
        (await _repo.GetStatusAsync(id, Ct)).Should().Be(UserStatus.Disabled);
    }

    [Fact]
    public async Task Keycloak_failure_on_restore_leaves_status_unchanged()
    {
        var id = await Seed("s1", "bob");
        await _repo.SetStatusAsync(id, UserStatus.Deleted, _clock.GetUtcNow(), _clock.GetUtcNow().AddMonths(6), Ct);
        _kc.SetEnabledAsync("s1", true, Arg.Any<CancellationToken>()).ThrowsAsync(new KeycloakAdminException("down"));

        (await _svc.RestoreAsync(id, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Failed);
        (await _repo.GetStatusAsync(id, Ct)).Should().Be(UserStatus.Deleted);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task Revoking_keeps_local_block_when_keycloak_fails(bool delete, bool logoutFails)
    {
        var id = await Seed("s1", "alice");
        (await _status.IsActiveAsync(id, Ct)).Should().BeTrue();
        if (logoutFails)
            _kc.LogoutAsync("s1", Arg.Any<CancellationToken>()).ThrowsAsync(new KeycloakAdminException("down"));
        else
            _kc.SetEnabledAsync("s1", false, Arg.Any<CancellationToken>()).ThrowsAsync(new KeycloakAdminException("down"));

        var r = delete ? await _svc.DeleteAsync(id, 999, Ct) : await _svc.DisableAsync(id, 999, Ct);

        r.Outcome.Should().Be(UserAdminOutcome.BlockedKeycloakNotUpdated);
        r.Succeeded.Should().BeFalse();
        r.Message.Should().Be("Blocked in the app, but Keycloak was not updated: down. Try again.");
        (await _repo.GetStatusAsync(id, Ct)).Should().Be(delete ? UserStatus.Deleted : UserStatus.Disabled);
        (await _status.IsActiveAsync(id, Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task Transition_guards_refuse_wrong_states_without_side_effects()
    {
        var active = await Seed("s1", "a");
        var deleted = await Seed("s2", "b");
        await _repo.SetStatusAsync(deleted, UserStatus.Deleted, _clock.GetUtcNow(), _clock.GetUtcNow().AddMonths(6), Ct);
        var disabled = await Seed("s3", "c");
        await _repo.SetStatusAsync(disabled, UserStatus.Disabled, null, null, Ct);

        (await _svc.EnableAsync(active, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Refused);
        (await _svc.EnableAsync(deleted, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Refused);
        (await _svc.DisableAsync(deleted, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Refused);
        (await _svc.RestoreAsync(active, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Refused);

        await _kc.DidNotReceiveWithAnyArgs().SetEnabledAsync(default!, default, Ct);
        (await _repo.GetStatusAsync(active, Ct)).Should().Be(UserStatus.Active);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Retry_after_partial_failure_completes_revoke(bool delete)
    {
        var id = await Seed("s1", "alice");
        _kc.SetEnabledAsync("s1", false, Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new KeycloakAdminException("down")), Task.CompletedTask);

        var first = delete ? await _svc.DeleteAsync(id, 999, Ct) : await _svc.DisableAsync(id, 999, Ct);
        first.Outcome.Should().Be(UserAdminOutcome.BlockedKeycloakNotUpdated);
        var afterFirst = await _repo.GetAsync(id, Ct);
        _clock.Advance(TimeSpan.FromDays(3));

        var second = delete ? await _svc.DeleteAsync(id, 999, Ct) : await _svc.DisableAsync(id, 999, Ct);

        second.Outcome.Should().Be(UserAdminOutcome.Ok);
        second.Succeeded.Should().BeTrue();
        var afterSecond = await _repo.GetAsync(id, Ct);
        afterSecond!.Status.Should().Be(delete ? UserStatus.Deleted : UserStatus.Disabled);
        afterSecond.DeletedAt.Should().Be(afterFirst!.DeletedAt);
        afterSecond.PurgeAfter.Should().Be(afterFirst.PurgeAfter);
        await _kc.Received(2).SetEnabledAsync("s1", false, Arg.Any<CancellationToken>());
        await _kc.Received(1).LogoutAsync("s1", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Delete_of_deleted_keeps_purge_date()
    {
        var id = await Seed("s1", "bob");
        await _svc.DeleteAsync(id, 999, Ct);
        var first = await _repo.GetAsync(id, Ct);
        _clock.Advance(TimeSpan.FromDays(30));

        (await _svc.DeleteAsync(id, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Ok);

        var second = await _repo.GetAsync(id, Ct);
        second!.DeletedAt.Should().Be(first!.DeletedAt);
        second.PurgeAfter.Should().Be(first.PurgeAfter);
    }

    [Fact]
    public async Task Delete_of_disabled_account_is_allowed()
    {
        var id = await Seed("s1", "alice");
        await _repo.SetStatusAsync(id, UserStatus.Disabled, null, null, Ct);

        (await _svc.DeleteAsync(id, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Ok);
        (await _repo.GetStatusAsync(id, Ct)).Should().Be(UserStatus.Deleted);
    }

    [Fact]
    public async Task Create_local_link_failure_reports_orphan()
    {
        await Seed("kc-1", "someone");
        _kc.CreateUserAsync("alice", "a@x.test", Ct).Returns("kc-1");

        var r = await _svc.CreateAsync("alice", "a@x.test", 999, Ct);

        r.Outcome.Should().Be(UserAdminOutcome.Failed);
        r.Message.Should().Be("Account created in Keycloak but not linked locally; it links on first sign-in.");
        await _kc.DidNotReceiveWithAnyArgs().SendUpdatePasswordEmailAsync(default!, Ct);
    }

    [Fact]
    public async Task Delete_sets_purge_date_six_months_later()
    {
        var id = await Seed("s1", "bob");

        var r = await _svc.DeleteAsync(id, 999, Ct);

        r.Outcome.Should().Be(UserAdminOutcome.Ok);
        (await _status.IsActiveAsync(id, Ct)).Should().BeFalse();
        var u = await _repo.GetAsync(id, Ct);
        u!.Status.Should().Be(UserStatus.Deleted);
        u.DeletedAt.Should().Be(_clock.GetUtcNow());
        u.PurgeAfter.Should().Be(new DateTimeOffset(2027, 6, 14, 9, 0, 0, TimeSpan.Zero));
        await _kc.Received(1).LogoutAsync("s1", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Restore_returns_deleted_to_active_and_clears_dates()
    {
        var id = await Seed("s1", "bob");
        await _svc.DeleteAsync(id, 999, Ct);

        var r = await _svc.RestoreAsync(id, 999, Ct);

        r.Outcome.Should().Be(UserAdminOutcome.Ok);
        var u = await _repo.GetAsync(id, Ct);
        u!.Status.Should().Be(UserStatus.Active);
        u.DeletedAt.Should().BeNull();
        u.PurgeAfter.Should().BeNull();
        await _kc.Received(1).SetEnabledAsync("s1", true, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Inactive_acting_admin_is_refused_for_every_change_and_nothing_is_called()
    {
        var id = await Seed("s1", "alice");
        _status.Inactive.Add(777);

        var results = new[]
        {
            await _svc.CreateAsync("bob", "b@x.test", 777, Ct),
            await _svc.DisableAsync(id, 777, Ct),
            await _svc.EnableAsync(id, 777, Ct),
            await _svc.RestoreAsync(id, 777, Ct),
            await _svc.DeleteAsync(id, 777, Ct),
            await _svc.SendPasswordResetAsync(id, 777, Ct),
            await _svc.SetTemporaryPasswordAsync(id, "Tmp-pass-1", 777, Ct),
            await _svc.SetAdminAsync(id, true, 777, Ct),
        };

        results.Should().OnlyContain(r => r.Outcome == UserAdminOutcome.Refused);
        (await _repo.GetStatusAsync(id, Ct)).Should().Be(UserStatus.Active);
        _kc.ReceivedCalls().Should().BeEmpty();
    }

    [Fact]
    public async Task Restore_past_the_purge_date_is_refused()
    {
        var id = await Seed("s1", "bob");
        await _repo.SetStatusAsync(id, UserStatus.Deleted, _clock.GetUtcNow().AddMonths(-6), _clock.GetUtcNow().AddMinutes(-1), Ct);

        var r = await _svc.RestoreAsync(id, 999, Ct);

        r.Outcome.Should().Be(UserAdminOutcome.Refused);
        r.Message.Should().Contain("purge date");
        (await _repo.GetStatusAsync(id, Ct)).Should().Be(UserStatus.Deleted);
    }

    [Fact]
    public async Task SetStatus_reports_zero_rows_for_a_missing_user()
    {
        (await _repo.SetStatusAsync(123456, UserStatus.Active, null, null, Ct)).Should().Be(0);
        var id = await Seed("s1", "bob");
        (await _repo.SetStatusAsync(id, UserStatus.Disabled, null, null, Ct)).Should().Be(1);
    }

    [Fact]
    public async Task Restore_of_non_deleted_is_refused()
    {
        var id = await Seed("s1", "bob");

        (await _svc.RestoreAsync(id, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Refused);
    }

    [Fact]
    public async Task Row_without_subject_is_refused()
    {
        var id = await _repo.CreateAsync("eval", Ct);

        (await _svc.DisableAsync(id, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Refused);
        (await _svc.SendPasswordResetAsync(id, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Refused);
    }

    [Fact]
    public async Task Password_reset_and_temporary_password_call_keycloak()
    {
        var id = await Seed("s1", "alice");

        (await _svc.SendPasswordResetAsync(id, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Ok);
        (await _svc.SetTemporaryPasswordAsync(id, "Tmp-pass-1", 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Ok);

        await _kc.Received(1).SendUpdatePasswordEmailAsync("s1", Arg.Any<CancellationToken>());
        await _kc.Received(1).SetTemporaryPasswordAsync("s1", "Tmp-pass-1", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetAdmin_adds_and_removes_the_realm_role()
    {
        var id = await Seed("s1", "alice");

        (await _svc.SetAdminAsync(id, true, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Ok);
        (await _svc.SetAdminAsync(id, false, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Ok);

        await _kc.Received(1).AddRealmRoleAsync("s1", KeycloakSignIn.AdminRole, Arg.Any<CancellationToken>());
        await _kc.Received(1).RemoveRealmRoleAsync("s1", KeycloakSignIn.AdminRole, Arg.Any<CancellationToken>());
    }

    private (UserAdminService Service, RecordingAnnouncer Live) ServiceWithLive()
    {
        var live = new RecordingAnnouncer();
        var service = new UserAdminService(
            _repo, _kc, _status, new FusionCache(new FusionCacheOptions()), _clock, NullLogger<UserAdminService>.Instance,
            new UserCampaignLookup(new TestDb(pg), pg.Session), live);
        return (service, live);
    }

    /// <summary>A user who owns one campaign and plays in another (and is invited to a third): three member rows.</summary>
    private async Task<(long User, long[] Campaigns)> UserInCampaignsAsync()
    {
        var alice = await Seed("s1", "alice");
        var bob = await Seed("s2", "bob");
        var owned = await pg.CampaignAsync(alice, "Mine");
        var played = await pg.CampaignAsync(bob, "Theirs");
        await pg.MemberAsync(played, alice, CampaignRole.Player);
        var invited = await pg.CampaignAsync(bob, "Pending");
        await pg.MemberAsync(invited, alice, CampaignRole.Viewer, MembershipStatus.Invited);
        return (alice, [owned, played, invited]);
    }

    [Fact]
    public async Task Delete_announces_Members_for_each_campaign_the_user_belongs_to()
    {
        var (service, live) = ServiceWithLive();
        var (alice, campaigns) = await UserInCampaignsAsync();

        (await service.DeleteAsync(alice, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Ok);

        live.Campaigns.Should().BeEquivalentTo(campaigns.Select(c => (c, CampaignPart.Members, (long?)null)));
        live.Invites.Should().BeEmpty();
    }

    [Fact]
    public async Task Restore_announces_Members_for_each_campaign_the_user_belongs_to()
    {
        var (service, live) = ServiceWithLive();
        var (alice, campaigns) = await UserInCampaignsAsync();
        await service.DeleteAsync(alice, 999, Ct);
        live.Campaigns.Clear();

        (await service.RestoreAsync(alice, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Ok);

        live.Campaigns.Should().BeEquivalentTo(campaigns.Select(c => (c, CampaignPart.Members, (long?)null)));
    }

    [Fact]
    public async Task Refused_failed_and_unrelated_changes_announce_nothing()
    {
        var (service, live) = ServiceWithLive();
        var (alice, _) = await UserInCampaignsAsync();

        (await service.DeleteAsync(alice, alice, Ct)).Outcome.Should().Be(UserAdminOutcome.Refused);
        (await service.RestoreAsync(alice, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Refused, "not deleted");
        (await service.DisableAsync(alice, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Ok);
        (await service.EnableAsync(alice, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Ok);
        _status.Inactive.Add(777);
        (await service.DeleteAsync(alice, 777, Ct)).Outcome.Should().Be(UserAdminOutcome.Refused, "the acting admin is inactive");

        live.Campaigns.Should().BeEmpty();
        live.Invites.Should().BeEmpty();
    }

    [Fact]
    public async Task Deleting_a_user_who_is_in_no_campaign_announces_nothing()
    {
        var (service, live) = ServiceWithLive();
        var carol = await Seed("s3", "carol");

        (await service.DeleteAsync(carol, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Ok);

        live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Delete_whose_token_is_cancelled_right_after_the_status_change_still_blocks_the_account_in_Keycloak()
    {
        var live = new RecordingAnnouncer();
        using var cts = new CancellationTokenSource();
        // The campaign lookup opens the only context of the lookup factory, right after the local status change.
        var factory = new HookedDbFactory(new TestDb(pg), _ => cts.Cancel());
        var service = new UserAdminService(
            _repo, _kc, _status, new FusionCache(new FusionCacheOptions()), _clock, NullLogger<UserAdminService>.Instance,
            new UserCampaignLookup(factory, pg.Session), live);
        var (alice, campaigns) = await UserInCampaignsAsync();

        var result = await service.DeleteAsync(alice, 999, cts.Token);

        result.Outcome.Should().Be(UserAdminOutcome.Ok);
        (await _repo.GetStatusAsync(alice, Ct)).Should().Be(UserStatus.Deleted);
        Received.InOrder(() =>
        {
            _kc.SetEnabledAsync("s1", false, Arg.Any<CancellationToken>());
            _kc.LogoutAsync("s1", Arg.Any<CancellationToken>());
        });
        live.Campaigns.Should().BeEquivalentTo(campaigns.Select(c => (c, CampaignPart.Members, (long?)null)));
    }

    [Fact]
    public async Task A_failed_campaign_lookup_is_logged_and_the_delete_still_goes_on_to_Keycloak()
    {
        var live = new RecordingAnnouncer();
        var factory = new HookedDbFactory(new TestDb(pg), _ => throw new InvalidOperationException("boom"));
        var service = new UserAdminService(
            _repo, _kc, _status, new FusionCache(new FusionCacheOptions()), _clock, NullLogger<UserAdminService>.Instance,
            new UserCampaignLookup(factory, pg.Session), live);
        var (alice, _) = await UserInCampaignsAsync();

        (await service.DeleteAsync(alice, 999, Ct)).Outcome.Should().Be(UserAdminOutcome.Ok);

        await _kc.Received(1).SetEnabledAsync("s1", false, Arg.Any<CancellationToken>());
        live.Campaigns.Should().BeEmpty();
        live.LookupFailures.Should().ContainSingle();
    }
}