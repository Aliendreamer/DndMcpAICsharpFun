using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Live;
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

    private static List<(long CampaignId, string Part, long? ItemId)> Drain(Inbox inbox)
    {
        var all = new List<(long, string, long?)>();
        while (inbox.TryNext(out var m)) if (m.ItemId != Marker) all.Add(m);
        return all;
    }

    private async Task<long> CampaignWithMemberAsync(bool isPublic = false)
    {
        var campaign = await pg.CampaignAsync(_owner, "Table", isPublic: isPublic);
        await pg.MemberAsync(campaign, _member, CampaignRole.Player);
        return campaign;
    }

    [Fact]
    public async Task Member_JoinsAndReceivesIdsOnly()
    {
        var campaign = await CampaignWithMemberAsync();
        var (conn, inbox) = await ConnectAsync(_member);

        (await JoinAsync(conn, campaign)).Should().BeTrue();
        _host.Announcer.CampaignChanged(campaign, CampaignPart.Log);

        (await inbox.NextAsync(Ct)).Should().Be((campaign, "Log", (long?)null));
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
    public async Task Stranger_JoinsPublicCampaign()
    {
        var campaign = await CampaignWithMemberAsync(isPublic: true);
        var (conn, inbox) = await ConnectAsync(_stranger);

        (await JoinAsync(conn, campaign)).Should().BeTrue();
        _host.Announcer.CampaignChanged(campaign, CampaignPart.Party);

        (await inbox.NextAsync(Ct)).Part.Should().Be("Party");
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

        for (var round = 0; round < 10; round++)
        {
            var (conn, inbox) = await ConnectAsync(_member);

            // Remove the row while the join is in flight, then announce the removal.
            var join = JoinAsync(conn, campaign);
            await using (var db = pg.NewContext())
                await db.CampaignMembers.Where(m => m.CampaignId == campaign && m.UserId == _member).ExecuteDeleteAsync(Ct);
            _host.Announcer.CampaignChanged(campaign, CampaignPart.Members);
            await join;
            _host.Announcer.CampaignChanged(campaign, CampaignPart.Members);
            await FlushAsync(campaign, ownerInbox);
            Drain(inbox);

            _host.Announcer.CampaignChanged(campaign, CampaignPart.Notes);
            await FlushAsync(campaign, ownerInbox);

            Drain(inbox).Should().BeEmpty($"round {round}: the removed member must not stay in the group");
            await pg.MemberAsync(campaign, _member, CampaignRole.Player);
        }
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

    [Fact]
    public async Task DisabledUser_ConnectionIsClosedByTheSweep()
    {
        var (conn, _) = await ConnectAsync(_member);
        var closed = new TaskCompletionSource();
        conn.Closed += _ =>
        {
            closed.TrySetResult();
            return Task.CompletedTask;
        };

        await new UserRepository(new TestDb(pg), TimeProvider.System)
            .SetStatusAsync(_member, UserStatus.Disabled, null, null, Ct);
        _host.Time.Advance(LiveWorker.SweepInterval);

        await closed.Task.WaitAsync(TimeSpan.FromSeconds(10), Ct);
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
