using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Live;

[Collection("postgres")]
public sealed class LiveHubTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long Marker = 999;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private LiveTestHost _host = null!;
    private readonly List<HubConnection> _open = [];
    private long _owner, _member, _stranger;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        var users = new UserRepository(new TestDb(pg), TimeProvider.System);
        _owner = await users.CreateAsync("owner", Ct);
        _member = await users.CreateAsync("member", Ct);
        _stranger = await users.CreateAsync("stranger", Ct);
        _host = await LiveTestHost.StartAsync(pg, Ct);
    }

    public async ValueTask DisposeAsync()
    {
        foreach (var c in _open) await c.DisposeAsync();
        await _host.DisposeAsync();
    }

    private async Task<(HubConnection Conn, Inbox Inbox)> ConnectAsync(long user, bool admin = false)
    {
        var (conn, inbox) = _host.Client(user, admin);
        _open.Add(conn);
        await conn.StartAsync(Ct);
        return (conn, inbox);
    }

    private static Task<bool> JoinAsync(HubConnection c, long campaign) => c.InvokeAsync<bool>("JoinCampaign", campaign, Ct);

    /// <summary>The queue is in order: once the owner sees the marker, everything announced before it was delivered.</summary>
    private async Task FlushAsync(long campaign, Inbox owner)
    {
        _host.Announcer.CampaignChanged(campaign, CampaignPart.Combat, Marker);
        while ((await owner.NextAsync(Ct)) is not (_, "Combat", Marker)) { }
        await Task.Delay(300, Ct); // let the other long-poll clients receive theirs
    }

    // Every join announces who came (Attendance); the tests of what else is delivered leave that out.
    private static List<(long CampaignId, string Part, long? ItemId)> Drain(Inbox inbox)
    {
        var all = new List<(long, string, long?)>();
        while (inbox.TryNext(out var m))
            if (m.ItemId != Marker && m.Part != nameof(CampaignPart.Attendance)) all.Add(m);
        return all;
    }

    private static async Task<(long CampaignId, string Part, long? ItemId)> NextChangeAsync(Inbox inbox)
    {
        var next = await inbox.NextAsync(Ct);
        while (next.Part == nameof(CampaignPart.Attendance)) next = await inbox.NextAsync(Ct);
        return next;
    }

    private async Task<long> CampaignWithMemberAsync(bool isPublic = false)
    {
        var campaign = await pg.CampaignAsync(_owner, "Table", isPublic: isPublic);
        await pg.MemberAsync(campaign, _member, CampaignRole.Player);
        return campaign;
    }

    [Fact]
    public async Task The_pages_hear_when_someone_comes_and_when_their_last_connection_is_gone()
    {
        var campaign = await CampaignWithMemberAsync();
        var (ownerConn, ownerInbox) = await ConnectAsync(_owner);
        await JoinAsync(ownerConn, campaign);
        await ownerInbox.NextAsync(Ct); // the owner's own arrival

        var (conn, _) = await ConnectAsync(_member);
        await JoinAsync(conn, campaign);
        (await ownerInbox.NextAsync(Ct)).Part.Should().Be(nameof(CampaignPart.Attendance));

        await conn.StopAsync(Ct);

        // The hub notices a closed connection in its own time; the wait starts only then.
        await Wait.UntilAsync(() =>
        {
            _host.Time.Advance(CampaignPresence.Grace);
            return Task.FromResult(ownerInbox.TryNext(out var told) && told.Part == nameof(CampaignPart.Attendance));
        }, "the owner is told that the member went");
    }

    [Fact]
    public async Task Stranger_CannotJoinPrivateCampaign_AndReceivesNothing()
    {
        var campaign = await CampaignWithMemberAsync();
        var (ownerConn, ownerInbox) = await ConnectAsync(_owner);
        await JoinAsync(ownerConn, campaign);
        var (conn, inbox) = await ConnectAsync(_stranger);

        (await JoinAsync(conn, campaign)).Should().BeFalse();
        _host.Announcer.CampaignChanged(campaign, CampaignPart.Notes);
        await FlushAsync(campaign, ownerInbox);

        Drain(inbox).Should().BeEmpty();
    }

    [Fact]
    public async Task RemovedMember_GetsTheMembersMessage_ThenNothing()
    {
        var campaign = await CampaignWithMemberAsync();
        var (ownerConn, ownerInbox) = await ConnectAsync(_owner);
        await JoinAsync(ownerConn, campaign);
        var (conn, inbox) = await ConnectAsync(_member);
        await JoinAsync(conn, campaign);

        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == campaign && m.UserId == _member).ExecuteDeleteAsync(Ct);
        _host.Announcer.CampaignChanged(campaign, CampaignPart.Members);
        _host.Announcer.CampaignChanged(campaign, CampaignPart.Notes);
        await FlushAsync(campaign, ownerInbox);

        Drain(inbox).Should().Equal([(campaign, "Members", (long?)null)]);
    }

    [Fact]
    public async Task APrivateChange_ReachesItsWriterAndNobodyElse()
    {
        var campaign = await CampaignWithMemberAsync();
        var (ownerConn, ownerInbox) = await ConnectAsync(_owner);
        await JoinAsync(ownerConn, campaign);
        var (conn, inbox) = await ConnectAsync(_member);
        await JoinAsync(conn, campaign);

        _host.Announcer.CampaignChangedFor(_member, campaign, CampaignPart.Notes);
        (await NextChangeAsync(inbox)).Should().Be((campaign, "Notes", (long?)null));
        _host.Announcer.CampaignChanged(campaign, CampaignPart.Combat, Marker);

        // the queue is in order, so the note's message would have reached the owner before the marker
        (await NextChangeAsync(ownerInbox)).ItemId.Should().Be(Marker);
    }

    [Fact]
    public async Task Sweep_ClosesAnAdminWhoLostTheRole()
    {
        var (conn, _) = await ConnectAsync(_member, admin: true);
        var closed = new TaskCompletionSource();
        conn.Closed += _ =>
        {
            closed.TrySetResult();
            return Task.CompletedTask;
        };

        _host.Time.Advance(LiveWorker.SweepInterval);

        await closed.Task.WaitAsync(TimeSpan.FromSeconds(10), Ct);
    }

    [Fact]
    public async Task JoiningAgainAfterLosingAccess_LeavesTheGroupToo()
    {
        var campaign = await CampaignWithMemberAsync();
        var (ownerConn, ownerInbox) = await ConnectAsync(_owner);
        await JoinAsync(ownerConn, campaign);
        var (conn, inbox) = await ConnectAsync(_member);
        (await JoinAsync(conn, campaign)).Should().BeTrue();

        // Nothing announces this removal, so only the refused second join can take the connection out.
        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == campaign && m.UserId == _member).ExecuteDeleteAsync(Ct);
        (await JoinAsync(conn, campaign)).Should().BeFalse();

        _host.Announcer.CampaignChanged(campaign, CampaignPart.Notes);
        await FlushAsync(campaign, ownerInbox);

        Drain(inbox).Should().BeEmpty();
    }

    [Fact]
    public async Task CampaignMadePrivate_DropsWatchersAndKeepsMembers()
    {
        var campaign = await CampaignWithMemberAsync(isPublic: true);
        var (memberConn, memberInbox) = await ConnectAsync(_member);
        var (watcherConn, watcherInbox) = await ConnectAsync(_stranger);
        await JoinAsync(memberConn, campaign);
        await JoinAsync(watcherConn, campaign);

        await using (var db = pg.NewContext())
            await db.Campaigns.Where(c => c.Id == campaign).ExecuteUpdateAsync(s => s.SetProperty(c => c.IsPublic, false), Ct);
        _host.Announcer.CampaignChanged(campaign, CampaignPart.Settings);
        _host.Announcer.CampaignChanged(campaign, CampaignPart.Notes);
        _host.Announcer.CampaignChanged(campaign, CampaignPart.Combat, Marker);
        while ((await memberInbox.NextAsync(Ct)) is not (_, "Combat", Marker)) { }
        await Task.Delay(300, Ct);

        Drain(watcherInbox).Select(m => m.Part).Should().Equal("Settings");
    }

    [Fact]
    public async Task RemovalDuringJoin_LeavesNoConnectionInTheGroup()
    {
        var campaign = await CampaignWithMemberAsync();
        var (ownerConn, ownerInbox) = await ConnectAsync(_owner);
        await JoinAsync(ownerConn, campaign);
        var (conn, inbox) = await ConnectAsync(_member);

        // The removal and its announcement finish after the join's first check and before its group add.
        _host.Access.AfterFirstTrue = (_member, async () =>
        {
            await using var db = pg.NewContext();
            await db.CampaignMembers.Where(m => m.CampaignId == campaign && m.UserId == _member).ExecuteDeleteAsync(Ct);
            _host.Announcer.CampaignChanged(campaign, CampaignPart.Members);
            await FlushAsync(campaign, ownerInbox);
        }
        );

        (await JoinAsync(conn, campaign)).Should().BeFalse();
        _host.Announcer.CampaignChanged(campaign, CampaignPart.Notes);
        await FlushAsync(campaign, ownerInbox);

        Drain(inbox).Should().BeEmpty("the removed member must not stay in the group");
        _host.Connections.In(campaign).Select(c => c.UserId).Should().Equal(_owner);
    }

    [Fact]
    public async Task LostAccessCheckFailing_FailsClosed_AndTheBrowserIsTold()
    {
        var campaign = await CampaignWithMemberAsync();
        var (ownerConn, ownerInbox) = await ConnectAsync(_owner);
        await JoinAsync(ownerConn, campaign);
        var (conn, inbox) = await ConnectAsync(_member);
        await JoinAsync(conn, campaign);

        _host.Access.FailFor(_member);
        _host.Announcer.CampaignChanged(campaign, CampaignPart.Settings);
        (await NextChangeAsync(inbox)).Part.Should().Be("Settings");
        (await NextChangeAsync(inbox)).Should().Be((campaign, "Members", (long?)null));

        _host.Access.StopFailing();
        _host.Announcer.CampaignChanged(campaign, CampaignPart.Notes);
        await FlushAsync(campaign, ownerInbox);

        Drain(inbox).Should().BeEmpty();
        _host.Connections.In(campaign).Select(c => c.UserId).Should().Equal(_owner);
        (await JoinAsync(conn, campaign)).Should().BeTrue();
    }

    [Fact]
    public async Task Join_WhenTheCheckFails_IsRefusedAndLeavesNothingBehind()
    {
        var campaign = await CampaignWithMemberAsync();
        var (conn, _) = await ConnectAsync(_member);

        _host.Access.FailFor(_member);
        (await JoinAsync(conn, campaign)).Should().BeFalse();
        _host.Connections.In(campaign).Should().BeEmpty();

        _host.Access.StopFailing();
        (await JoinAsync(conn, campaign)).Should().BeTrue();
    }

    [Fact]
    public async Task Sweep_ChecksAccessAgain_ForEveryJoinedCampaign()
    {
        var campaign = await CampaignWithMemberAsync();
        var (ownerConn, ownerInbox) = await ConnectAsync(_owner);
        await JoinAsync(ownerConn, campaign);
        var (conn, inbox) = await ConnectAsync(_member);
        await JoinAsync(conn, campaign);

        // Removed without any announcement: only the sweep can notice.
        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == campaign && m.UserId == _member).ExecuteDeleteAsync(Ct);
        _host.Time.Advance(LiveWorker.SweepInterval);
        for (var i = 0; i < 100 && _host.Connections.In(campaign).Count > 1; i++) await Task.Delay(100, Ct);

        _host.Connections.In(campaign).Select(c => c.UserId).Should().Equal(_owner);
        _host.Announcer.CampaignChanged(campaign, CampaignPart.Notes);
        await FlushAsync(campaign, ownerInbox);
        Drain(inbox).Should().BeEmpty();
    }

    [Fact]
    public async Task Sweep_SurvivesAStatusReadFailure_AndKeepsTheConnectionOpen()
    {
        var (conn, _) = await ConnectAsync(_member);
        var closed = new TaskCompletionSource();
        conn.Closed += _ =>
        {
            closed.TrySetResult();
            return Task.CompletedTask;
        };

        var firstCall = new TaskCompletionSource();
        _host.Status.Override = (_, _) =>
        {
            firstCall.TrySetResult();
            throw new OperationCanceledException("a command timed out");
        };
        _host.Time.Advance(LiveWorker.SweepInterval);
        await firstCall.Task.WaitAsync(TimeSpan.FromSeconds(10), Ct);
        await Task.Delay(300, Ct);
        conn.State.Should().Be(HubConnectionState.Connected);

        _host.Status.Override = null;
        await new UserRepository(new TestDb(pg), TimeProvider.System)
            .SetStatusAsync(_member, UserStatus.Disabled, null, null, Ct);
        _host.Time.Advance(LiveWorker.SweepInterval);

        await closed.Task.WaitAsync(TimeSpan.FromSeconds(10), Ct);
    }

    [Fact]
    public async Task InvitesChanged_ReachesOnlyThatUser_OnAllTheirConnections()
    {
        var (_, inbox1) = await ConnectAsync(_member);
        var (_, inbox2) = await ConnectAsync(_member);
        var (_, inboxB) = await ConnectAsync(_stranger);

        _host.Announcer.InvitesChanged(_member);
        var got1 = false;
        var got2 = false;
        for (var i = 0; i < 100 && !(got1 && got2); i++)
        {
            got1 |= inbox1.TryNextInvites();
            got2 |= inbox2.TryNextInvites();
            await Task.Delay(100, Ct);
        }

        got1.Should().BeTrue();
        got2.Should().BeTrue();
        await Task.Delay(300, Ct);
        inboxB.TryNextInvites().Should().BeFalse();
    }

    [Theory]
    [InlineData(ViewChange.TargetDisabled, true)]
    [InlineData(ViewChange.AdminDisabled, false)]
    [InlineData(ViewChange.TargetDeleted, false)]
    [InlineData(ViewChange.TimeLimit, false)]
    [InlineData(ViewChange.RecordEnded, false)]
    public async Task The_sweep_closes_a_view_connection_exactly_when_the_view_may_not_go_on(ViewChange change, bool stays)
    {
        var row = new ViewAsSession { AdminUserId = _owner, TargetUserId = _member, StartedAt = _host.Time.GetUtcNow() };
        await using (var db = pg.NewContext())
        {
            db.ViewAsSessions.Add(row);
            await db.SaveChangesAsync(Ct);
            // the viewing admin is one Keycloak still knows as an admin
            await db.Users.Where(u => u.Id == _owner)
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.KeycloakSubject, LiveTestHost.AdminSubject), Ct);
        }

        // The sweep advances the clock by a minute: only the time-limit case runs out before that.
        var until = _host.Time.GetUtcNow() + (change == ViewChange.TimeLimit ? TimeSpan.FromSeconds(30) : TimeSpan.FromMinutes(30));
        var (view, _) = _host.Client(_member, view: new ViewInfo(_owner, row.Id, until));
        await using var viewing = view;
        await view.StartAsync(Ct);
        // A plain connection of a disabled user: when it closes, the sweep has run.
        var (control, _) = await ConnectAsync(_stranger);
        var controlClosed = new TaskCompletionSource();
        control.Closed += _ =>
        {
            controlClosed.TrySetResult();
            return Task.CompletedTask;
        };

        var users = new UserRepository(new TestDb(pg), TimeProvider.System);
        await users.SetStatusAsync(_stranger, UserStatus.Disabled, null, null, Ct);
        switch (change)
        {
            case ViewChange.TargetDisabled:
                await users.SetStatusAsync(_member, UserStatus.Disabled, null, null, Ct);
                break;
            case ViewChange.AdminDisabled:
                await users.SetStatusAsync(_owner, UserStatus.Disabled, null, null, Ct);
                break;
            case ViewChange.TargetDeleted:
                await users.SetStatusAsync(_member, UserStatus.Deleted, null, null, Ct);
                break;
            case ViewChange.RecordEnded:
                await using (var db = pg.NewContext())
                    await db.ViewAsSessions.Where(v => v.Id == row.Id)
                        .ExecuteUpdateAsync(s => s.SetProperty(v => v.EndedAt, _host.Time.GetUtcNow()), Ct);
                break;
        }

        _host.Time.Advance(LiveWorker.SweepInterval);
        await controlClosed.Task.WaitAsync(TimeSpan.FromSeconds(10), Ct);
        // A close may come late on a busy machine; one that must not come is given a moment only.
        for (var i = 0; i < (stays ? 10 : 200) && view.State == HubConnectionState.Connected; i++) await Task.Delay(50, Ct);

        view.State.Should().Be(stays ? HubConnectionState.Connected : HubConnectionState.Disconnected);
        // the sweep only reads: ending the record is left to the cookie and circuit checks
        if (change != ViewChange.RecordEnded)
        {
            await using var check = pg.NewContext();
            (await check.ViewAsSessions.AsNoTracking().SingleAsync(v => v.Id == row.Id, Ct)).EndedAt.Should().BeNull();
        }
    }

    public enum ViewChange
    {
        TargetDisabled,
        AdminDisabled,
        TargetDeleted,
        TimeLimit,
        RecordEnded,
    }

    [Fact]
    public async Task Join_IsCappedPerConnection()
    {
        var (conn, _) = await ConnectAsync(_owner);
        var results = new List<bool>();
        for (var i = 0; i < 21; i++)
            results.Add(await JoinAsync(conn, await pg.CampaignAsync(_owner, $"C{i}")));

        results.Take(20).Should().AllSatisfy(r => r.Should().BeTrue());
        results[20].Should().BeFalse();
    }
}