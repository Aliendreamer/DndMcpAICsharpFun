using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Members;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Maps;

/// <summary>The links between campaigns and library maps.</summary>
[Collection("postgres")]
public sealed class MapRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly RecordingAnnouncer _live = new();
    private MapRepository Repo() => new(new TestDb(pg), TimeProvider.System, _live);

    public async ValueTask InitializeAsync() => await MapWorld.ResetAsync(pg);

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private Task<long> CampaignAsync(bool isPublic = false, bool archived = false) =>
        SeedCampaignAsync(pg, isPublic, archived);

    private async Task<T> AsAsync<T>(long user, Func<MapRepository, Task<T>> act, bool admin = false)
    {
        using var _ = pg.Session.RunAsUser(user, isAdmin: admin);
        return await act(Repo());
    }

    private async Task<long> LibraryMapAsync(long owner = OwnerId, string name = "Crypt")
    {
        var map = (await MapWorld.LibraryAsync(pg, owner)).Single();
        await using var db = pg.NewContext();
        await db.LibraryMaps.Where(m => m.Id == map.Id).ExecuteUpdateAsync(s => s.SetProperty(m => m.Name, name), Ct);
        return map.Id;
    }

    /// <summary>A new map of the user's, linked by them.</summary>
    private async Task<long> AddAsAsync(long user, long campaign, string name = "Crypt")
    {
        var map = await LibraryMapAsync(user, name);
        (await AsAsync(user, r => r.LinkAsync(user, campaign, map, Ct))).Should().Be(LinkMapResult.Added);
        return map;
    }

    private Task<List<CampaignMapView>> RowsAsync(long campaign) => MapWorld.RowsAsync(pg, campaign);

    private static (long, CampaignPart, long?) Told(long campaign) => (campaign, CampaignPart.Maps, null);

    private async Task SetAsync(long campaign, long user, CampaignRole role)
    {
        await using var db = pg.NewContext();
        await db.CampaignMembers.Where(m => m.CampaignId == campaign && m.UserId == user)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.Role, role), Ct);
    }

    [Fact]
    public async Task A_linked_map_is_hidden_off_the_table_and_says_who_added_it()
    {
        var c = await CampaignAsync();
        var map = await LibraryMapAsync(CoDmId, "Old crypt");

        (await AsAsync(CoDmId, r => r.LinkAsync(CoDmId, c, map, Ct))).Should().Be(LinkMapResult.Added);

        var row = (await RowsAsync(c)).Should().ContainSingle().Subject;
        (row.MapId, row.Name, row.OwnerUserId, row.ShownToPlayers, row.OnTable)
            .Should().Be((map, "Old crypt", CoDmId, false, false));
        await using var db = pg.NewContext();
        (await db.CampaignMaps.SingleAsync(Ct)).AddedByUserId.Should().Be(CoDmId);
        _live.Campaigns.Should().Equal(Told(c));
        (await AsAsync(CoDmId, r => r.LinkedMapIdsAsync(c, Ct))).Should().Equal(map);
    }

    [Fact]
    public async Task A_dm_cannot_link_someone_elses_map_or_one_that_does_not_exist()
    {
        var c = await CampaignAsync();
        var theirs = await LibraryMapAsync(OwnerId);

        (await AsAsync(CoDmId, r => r.LinkAsync(CoDmId, c, theirs, Ct))).Should().Be(LinkMapResult.Refused);
        (await AsAsync(CoDmId, r => r.LinkAsync(OwnerId, c, theirs, Ct))).Should().Be(LinkMapResult.Refused);
        (await AsAsync(CoDmId, r => r.LinkAsync(CoDmId, c, theirs + 100, Ct))).Should().Be(LinkMapResult.Refused);

        (await RowsAsync(c)).Should().BeEmpty();
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task The_same_map_is_in_a_campaign_once()
    {
        var c = await CampaignAsync();
        var map = await AddAsAsync(OwnerId, c);
        _live.Campaigns.Clear();

        (await AsAsync(OwnerId, r => r.LinkAsync(OwnerId, c, map, Ct))).Should().Be(LinkMapResult.AlreadyThere);

        (await RowsAsync(c)).Should().ContainSingle();
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Two_adds_of_the_same_map_at_once_make_one_link_and_no_error()
    {
        for (var round = 0; round < 5; round++)
        {
            var c = await CampaignAsync();
            var map = await LibraryMapAsync();
            _live.Campaigns.Clear();

            var results = await Task.WhenAll(
                AsAsync(OwnerId, r => r.LinkAsync(OwnerId, c, map, Ct)),
                AsAsync(OwnerId, r => r.LinkAsync(OwnerId, c, map, Ct)));

            results.Should().BeEquivalentTo([LinkMapResult.Added, LinkMapResult.AlreadyThere]);
            (await RowsAsync(c)).Should().ContainSingle();
            _live.Campaigns.Should().Equal(Told(c));
        }
    }

    [Fact]
    public async Task One_map_lies_in_two_campaigns_with_its_own_switches_in_each()
    {
        var a = await CampaignAsync();
        var b = await CampaignAsync();
        var map = await AddAsAsync(OwnerId, a);
        await AsAsync(OwnerId, r => r.LinkAsync(OwnerId, b, map, Ct));
        _live.Campaigns.Clear();

        (await AsAsync(OwnerId, r => r.SetOnTableAsync(a, map, true, Ct))).Should().BeTrue();

        (await RowsAsync(a)).Single().Should().BeEquivalentTo(new { ShownToPlayers = true, OnTable = true });
        (await RowsAsync(b)).Single().Should().BeEquivalentTo(new { ShownToPlayers = false, OnTable = false });
        _live.Campaigns.Should().Equal(Told(a));
    }

    [Fact]
    public async Task A_map_hidden_in_one_campaign_and_visible_in_another_does_not_reach_a_player_of_the_first()
    {
        var hiddenHere = await CampaignAsync();
        var shownThere = await CampaignAsync();
        var map = await AddAsAsync(OwnerId, hiddenHere);
        await AsAsync(OwnerId, r => r.LinkAsync(OwnerId, shownThere, map, Ct));
        await AsAsync(OwnerId, r => r.SetOnTableAsync(shownThere, map, true, Ct));
        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == shownThere && m.UserId == PlayerId)
                .ExecuteDeleteAsync(Ct);

        foreach (var campaign in new[] { hiddenHere, shownThere })
        {
            (await AsAsync(PlayerId, r => r.ListPageAsync(campaign, null, Ct))).Maps.Should().BeEmpty();
            (await AsAsync(PlayerId, r => r.GetAsync(campaign, map, Ct))).Should().BeNull();
            (await AsAsync(PlayerId, r => r.OnTableAsync(campaign, Ct))).Should().BeNull();
        }
    }

    [Fact]
    public async Task Lists_newest_link_first_over_two_pages()
    {
        var c = await CampaignAsync();
        var rows = await MapWorld.SeedAsync(pg, c, 30);

        var first = await AsAsync(OwnerId, r => r.ListPageAsync(c, null, Ct));
        var second = await AsAsync(OwnerId, r => r.ListPageAsync(c, first.Maps[^1].LinkId, Ct));

        first.Maps.Should().HaveCount(24);
        first.HasOlder.Should().BeTrue();
        first.Maps[0].MapId.Should().Be(rows[^1].MapId);
        second.Maps.Should().HaveCount(6);
        second.HasOlder.Should().BeFalse();
        second.Maps[^1].MapId.Should().Be(rows[0].MapId);
    }

    [Theory]
    [InlineData(PlayerId, false)]
    [InlineData(ViewerId, false)]
    [InlineData(StrangerId, false)]
    [InlineData(PlayerId, true)]
    [InlineData(AdminId, true)]
    public async Task A_hidden_map_reaches_only_those_who_run_the_campaign(long who, bool admin)
    {
        var c = await CampaignAsync(isPublic: true);
        var hidden = await AddAsAsync(OwnerId, c, "secret");
        var shown = await AddAsAsync(OwnerId, c, "open");
        await AsAsync(OwnerId, r => r.SetShownAsync(c, shown, true, Ct));

        var page = await AsAsync(who, r => r.ListPageAsync(c, null, Ct), admin);
        var secret = await AsAsync(who, r => r.GetAsync(c, hidden, Ct), admin);
        var open = await AsAsync(who, r => r.GetAsync(c, shown, Ct), admin);

        page.Maps.Select(m => m.Name).Should().Equal("open");
        secret.Should().BeNull();
        open.Should().NotBeNull();
    }

    [Fact]
    public async Task An_admin_who_plays_in_the_campaign_does_not_see_its_secrets()
    {
        var c = await CampaignAsync();
        await pg.MemberAsync(c, AdminId, CampaignRole.Player);
        var hidden = await AddAsAsync(OwnerId, c);

        (await AsAsync(AdminId, r => r.ListPageAsync(c, null, Ct), admin: true)).Maps.Should().BeEmpty();
        (await AsAsync(AdminId, r => r.GetAsync(c, hidden, Ct), admin: true)).Should().BeNull();
    }

    [Fact]
    public async Task A_stranger_sees_nothing_of_a_private_campaign_even_when_shown()
    {
        var c = await CampaignAsync();
        var map = await AddAsAsync(OwnerId, c);
        await AsAsync(OwnerId, r => r.SetOnTableAsync(c, map, true, Ct));

        (await AsAsync(StrangerId, r => r.ListPageAsync(c, null, Ct))).Maps.Should().BeEmpty();
        (await AsAsync(StrangerId, r => r.GetAsync(c, map, Ct))).Should().BeNull();
        (await AsAsync(StrangerId, r => r.OnTableAsync(c, Ct))).Should().BeNull();
        (await AsAsync(PlayerId, r => r.OnTableAsync(c, Ct)))!.MapId.Should().Be(map);
    }

    [Fact]
    public async Task A_campaign_holds_100_maps()
    {
        var c = await CampaignAsync();
        await MapWorld.SeedAsync(pg, c, 99);
        await AddAsAsync(OwnerId, c);
        var next = await LibraryMapAsync();
        _live.Campaigns.Clear();

        (await AsAsync(OwnerId, r => r.LinkAsync(OwnerId, c, next, Ct))).Should().Be(LinkMapResult.Full);

        (await RowsAsync(c)).Should().HaveCount(100);
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Two_adds_at_99_maps_cannot_both_pass()
    {
        var c = await CampaignAsync();
        await MapWorld.SeedAsync(pg, c, 99);
        var mine = await LibraryMapAsync(OwnerId);
        var theirs = await LibraryMapAsync(CoDmId);

        for (var round = 0; round < 5; round++)
        {
            var results = await Task.WhenAll(
                AsAsync(OwnerId, r => r.LinkAsync(OwnerId, c, mine, Ct)),
                AsAsync(CoDmId, r => r.LinkAsync(CoDmId, c, theirs, Ct)));

            results.Should().BeEquivalentTo([LinkMapResult.Added, LinkMapResult.Full]);
            (await RowsAsync(c)).Should().HaveCount(100);

            await using var db = pg.NewContext();
            await db.CampaignMaps.Where(l => l.MapId == mine || l.MapId == theirs).ExecuteDeleteAsync(Ct);
        }
    }

    [Fact]
    public async Task Show_and_unlink()
    {
        var c = await CampaignAsync();
        var map = await AddAsAsync(OwnerId, c);
        _live.Campaigns.Clear();

        (await AsAsync(CoDmId, r => r.SetShownAsync(c, map, true, Ct))).Should().BeTrue();
        (await RowsAsync(c)).Single().ShownToPlayers.Should().BeTrue();

        // A Co-DM takes out a map that is not theirs; it stays in its owner's library.
        (await AsAsync(CoDmId, r => r.UnlinkAsync(c, map, Ct))).Should().BeTrue();
        (await RowsAsync(c)).Should().BeEmpty();
        (await MapWorld.LibraryRowsAsync(pg)).Should().ContainSingle();
        _live.Campaigns.Should().Equal(Told(c), Told(c));
    }

    [Fact]
    public async Task On_the_table_shows_the_map_and_takes_the_old_one_off()
    {
        var c = await CampaignAsync();
        var crypt = await AddAsAsync(OwnerId, c, "Old crypt");
        var harbour = await AddAsAsync(OwnerId, c, "Harbour");
        _live.Campaigns.Clear();

        (await AsAsync(OwnerId, r => r.SetOnTableAsync(c, crypt, true, Ct))).Should().BeTrue();
        (await AsAsync(OwnerId, r => r.SetOnTableAsync(c, harbour, true, Ct))).Should().BeTrue();

        (await RowsAsync(c)).Select(m => (m.Name, m.ShownToPlayers, m.OnTable))
            .Should().Equal(("Old crypt", true, false), ("Harbour", true, true));
        _live.Campaigns.Should().Equal(Told(c), Told(c));
    }

    [Fact]
    public async Task Off_the_table_keeps_the_map_shown()
    {
        var c = await CampaignAsync();
        var map = await AddAsAsync(OwnerId, c);
        await AsAsync(OwnerId, r => r.SetOnTableAsync(c, map, true, Ct));

        (await AsAsync(OwnerId, r => r.SetOnTableAsync(c, map, false, Ct))).Should().BeTrue();

        var row = (await RowsAsync(c)).Single();
        (row.ShownToPlayers, row.OnTable).Should().Be((true, false));
    }

    [Fact]
    public async Task Hiding_a_map_takes_it_off_the_table()
    {
        var c = await CampaignAsync();
        var map = await AddAsAsync(OwnerId, c);
        await AsAsync(OwnerId, r => r.SetOnTableAsync(c, map, true, Ct));

        (await AsAsync(OwnerId, r => r.SetShownAsync(c, map, false, Ct))).Should().BeTrue();

        var row = (await RowsAsync(c)).Single();
        (row.ShownToPlayers, row.OnTable).Should().Be((false, false));
        (await AsAsync(OwnerId, r => r.OnTableAsync(c, Ct))).Should().BeNull();
    }

    [Fact]
    public async Task Two_DMs_putting_different_maps_on_the_table_leave_exactly_one()
    {
        var c = await CampaignAsync();
        var a = await AddAsAsync(OwnerId, c, "a");
        var b = await AddAsAsync(OwnerId, c, "b");

        for (var round = 0; round < 10; round++)
        {
            var results = await Task.WhenAll(
                AsAsync(OwnerId, r => r.SetOnTableAsync(c, a, true, Ct)),
                AsAsync(CoDmId, r => r.SetOnTableAsync(c, b, true, Ct)));

            results.Should().Equal(true, true);
            (await RowsAsync(c)).Count(m => m.OnTable).Should().Be(1);
        }
    }

    [Fact]
    public async Task A_map_of_another_campaign_is_not_touched()
    {
        var mine = await CampaignAsync();
        var other = await CampaignAsync();
        var kept = await AddAsAsync(OwnerId, mine, "kept");
        var theirs = await AddAsAsync(OwnerId, other, "theirs");
        await AsAsync(OwnerId, r => r.SetOnTableAsync(mine, kept, true, Ct));
        _live.Campaigns.Clear();

        using var _ = pg.Session.RunAsUser(OwnerId);
        (await Repo().GetAsync(mine, theirs, Ct)).Should().BeNull();
        (await Repo().SetShownAsync(mine, theirs, true, Ct)).Should().BeFalse();
        (await Repo().SetOnTableAsync(mine, theirs, true, Ct)).Should().BeFalse();
        (await Repo().SetOnTableAsync(mine, theirs, false, Ct)).Should().BeFalse();
        (await Repo().UnlinkAsync(mine, theirs, Ct)).Should().BeFalse();

        (await RowsAsync(other)).Single().Should().BeEquivalentTo(new { Name = "theirs", ShownToPlayers = false, OnTable = false });
        (await RowsAsync(mine)).Single().OnTable.Should().BeTrue("the refused change must not take the old one off");
        _live.Campaigns.Should().BeEmpty();
    }

    [Theory]
    [InlineData(PlayerId, false)]
    [InlineData(ViewerId, false)]
    [InlineData(StrangerId, false)]
    [InlineData(AdminId, false)]
    [InlineData(OwnerId, true)]
    [InlineData(CoDmId, true)]
    public async Task A_refused_write_changes_nothing_and_tells_nobody(long who, bool archived)
    {
        var c = await CampaignAsync(archived: archived);
        var seeded = await MapWorld.SeedAsync(pg, c, 2);
        await using (var db = pg.NewContext())
        {
            var first = await db.CampaignMaps.OrderBy(m => m.Id).FirstAsync(Ct);
            (first.ShownToPlayers, first.OnTable) = (true, true);
            await db.SaveChangesAsync(Ct);
        }

        var before = await RowsAsync(c);
        var own = await LibraryMapAsync(who);

        using var _ = pg.Session.RunAsUser(who, isAdmin: who == AdminId);
        (await Repo().LinkAsync(who, c, own, Ct)).Should().Be(LinkMapResult.Refused);
        foreach (var id in seeded.Select(m => m.MapId))
        {
            (await Repo().SetShownAsync(c, id, true, Ct)).Should().BeFalse();
            (await Repo().SetShownAsync(c, id, false, Ct)).Should().BeFalse();
            (await Repo().SetOnTableAsync(c, id, true, Ct)).Should().BeFalse();
            (await Repo().SetOnTableAsync(c, id, false, Ct)).Should().BeFalse();
            (await Repo().UnlinkAsync(c, id, Ct)).Should().BeFalse();
        }

        (await RowsAsync(c)).Should().BeEquivalentTo(before);
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task A_look_only_session_reads_and_changes_nothing()
    {
        var c = await CampaignAsync();
        var map = await AddAsAsync(OwnerId, c);
        var other = await LibraryMapAsync();
        var before = await RowsAsync(c);
        _live.Campaigns.Clear();

        using var _ = pg.Session.RunAsUser(OwnerId, readOnly: true);
        (await Repo().GetAsync(c, map, Ct)).Should().NotBeNull();
        Func<Task>[] writes =
        [
            () => Repo().LinkAsync(OwnerId, c, other, Ct),
            () => Repo().SetShownAsync(c, map, true, Ct),
            () => Repo().SetOnTableAsync(c, map, true, Ct),
            () => Repo().UnlinkAsync(c, map, Ct),
        ];
        foreach (var write in writes)
            await write.Should().ThrowExactlyAsync<LookOnlyException>();

        (await RowsAsync(c)).Should().BeEquivalentTo(before);
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Deleting_the_account_of_who_added_a_map_keeps_the_link()
    {
        var c = await CampaignAsync();
        var map = await LibraryMapAsync(OwnerId);
        await MapWorld.LinkAsync(pg, c, map, addedBy: CoDmId);

        await using (var db = pg.NewContext())
        {
            await db.Users.Where(u => u.Id == CoDmId).ExecuteDeleteAsync(Ct);
            (await db.CampaignMaps.SingleAsync(Ct)).AddedByUserId.Should().BeNull();
        }
    }

    [Fact]
    public async Task Deleting_the_campaign_removes_its_links_and_keeps_the_maps()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        var campaigns = new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        var c = await campaigns.CreateAsync(OwnerId, "C", "");
        var map = await LibraryMapAsync();
        (await Repo().LinkAsync(OwnerId, c, map, Ct)).Should().Be(LinkMapResult.Added);

        (await campaigns.DeleteAsync(c, OwnerId)).Should().BeTrue();

        (await RowsAsync(c)).Should().BeEmpty();
        (await MapWorld.LibraryRowsAsync(pg)).Should().ContainSingle();
        (await Repo().LinkAsync(OwnerId, c, map, Ct)).Should().Be(LinkMapResult.Refused);
    }

    // ----- leaving -----

    private CampaignMemberService Members() =>
        new(new TestDb(pg), pg.Gate, _live);

    private async Task<(long Campaign, long Theirs, long Mine)> CampaignWithTwoOwnersAsync(bool archived = false)
    {
        var c = await CampaignAsync();
        var theirs = await LibraryMapAsync(CoDmId, "theirs");
        var mine = await LibraryMapAsync(OwnerId, "mine");
        await MapWorld.LinkAsync(pg, c, theirs, onTable: true, addedBy: CoDmId);
        await MapWorld.LinkAsync(pg, c, mine);
        if (archived)
        {
            await using var db = pg.NewContext();
            await db.Database.ExecuteSqlAsync($"""UPDATE "Campaigns" SET "ArchivedAt" = now() WHERE "Id" = {c}""", Ct);
        }
        return (c, theirs, mine);
    }

    [Theory]
    [InlineData("leave")]
    [InlineData("remove")]
    [InlineData("viewer")]
    public async Task A_member_who_goes_takes_their_maps_along(string how)
    {
        var (c, theirs, mine) = await CampaignWithTwoOwnersAsync();

        using (pg.Session.RunAsUser(how == "leave" ? CoDmId : OwnerId))
        {
            var done = how switch
            {
                "leave" => await Members().LeaveAsync(c, CoDmId, Ct),
                "remove" => await Members().RemoveAsync(c, OwnerId, CoDmId, Ct),
                _ => await Members().ChangeRoleAsync(c, OwnerId, CoDmId, CampaignRole.Viewer, Ct),
            };
            done.Should().BeTrue();
        }

        (await RowsAsync(c)).Select(m => m.MapId).Should().Equal(mine);
        (await MapWorld.LibraryRowsAsync(pg, CoDmId)).Select(m => m.Id).Should().Equal(theirs);
    }

    [Fact]
    public async Task A_co_dm_who_becomes_a_player_keeps_their_maps_in_the_campaign()
    {
        var (c, theirs, mine) = await CampaignWithTwoOwnersAsync();

        using (pg.Session.RunAsUser(OwnerId))
            (await Members().ChangeRoleAsync(c, OwnerId, CoDmId, CampaignRole.Player, Ct)).Should().BeTrue();

        (await RowsAsync(c)).Select(m => m.MapId).Should().Equal(theirs, mine);
    }

    [Fact]
    public async Task Nothing_moves_in_an_archived_campaign()
    {
        var (c, theirs, mine) = await CampaignWithTwoOwnersAsync(archived: true);

        using (pg.Session.RunAsUser(CoDmId))
            (await Members().LeaveAsync(c, CoDmId, Ct)).Should().BeTrue();

        (await RowsAsync(c)).Select(m => m.MapId).Should().Equal(theirs, mine);
    }

    // ----- what the database itself holds -----

    [Fact]
    public async Task The_database_holds_the_table_rules()
    {
        var c = await CampaignAsync();
        await MapWorld.SeedAsync(pg, c, 2);
        await using var db = pg.NewContext();
        var ids = await db.CampaignMaps.OrderBy(m => m.Id).Select(m => m.Id).ToListAsync(Ct);

        var hiddenOnTable = () => db.Database.ExecuteSqlAsync($"""UPDATE "CampaignMaps" SET "OnTable" = TRUE WHERE "Id" = {ids[0]}""", Ct);
        var twoOnTable = () => db.Database.ExecuteSqlAsync($"""UPDATE "CampaignMaps" SET "OnTable" = TRUE, "ShownToPlayers" = TRUE WHERE "CampaignId" = {c}""", Ct);

        (await hiddenOnTable.Should().ThrowAsync<Npgsql.PostgresException>()).Which.ConstraintName.Should().Be("CK_CampaignMaps_OnTableShown");
        (await twoOnTable.Should().ThrowAsync<Npgsql.PostgresException>()).Which.ConstraintName.Should().Be("IX_CampaignMaps_OnTable");
    }

    [Fact]
    public async Task A_link_cannot_be_pointed_at_another_map_or_campaign()
    {
        var c = await CampaignAsync();
        var other = await CampaignAsync();
        var map = await AddAsAsync(OwnerId, c);
        var hidden = await LibraryMapAsync(CoDmId);

        using var _ = pg.Session.RunAsUser(OwnerId);
        await using var db = new TestDb(pg).CreateDbContext();
        var repoint = () => db.Database.ExecuteSqlAsync($"""UPDATE "CampaignMaps" SET "MapId" = {hidden} WHERE "MapId" = {map}""", Ct);
        var move = () => db.Database.ExecuteSqlAsync($"""UPDATE "CampaignMaps" SET "CampaignId" = {other} WHERE "MapId" = {map}""", Ct);

        (await repoint.Should().ThrowAsync<Npgsql.PostgresException>()).Which.SqlState.Should().Be("42501");
        (await move.Should().ThrowAsync<Npgsql.PostgresException>()).Which.SqlState.Should().Be("42501");
    }
}
