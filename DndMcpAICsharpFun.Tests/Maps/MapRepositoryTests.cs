using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Maps;

[Collection("postgres")]
public sealed class MapRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly RecordingAnnouncer _live = new();
    private MapRepository Repo() => new(new TestDb(pg), TimeProvider.System, _live);

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        await using var db = pg.NewContext();
        foreach (var id in new[] { OwnerId, CoDmId, PlayerId, ViewerId, StrangerId, AdminId })
            db.Users.Add(new User(id, $"user{id}")
            {
                KeycloakSubject = $"sub-{id}", Email = $"user{id}@example.com", CreatedAt = DateTimeOffset.UtcNow,
            });
        await db.SaveChangesAsync(Ct);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static NewMap Picture(long campaign, string name = "Crypt") =>
        new(campaign, name, Guid.NewGuid(), 1234, 800, 600, MapSource.Uploaded);

    private Task<long> CampaignAsync(bool isPublic = false, bool archived = false) =>
        SeedCampaignAsync(pg, isPublic, archived);

    private async Task<CampaignMap> AddAsAsync(long user, long campaign, string name = "Crypt")
    {
        using var _ = pg.Session.RunAsUser(user);
        var result = await Repo().AddAsync(user, Picture(campaign, name), Ct);
        return result is CampaignMap map ? map : throw new InvalidOperationException($"not added: {result}");
    }

    private async Task<T> AsAsync<T>(long user, Func<MapRepository, Task<T>> act, bool admin = false)
    {
        using var _ = pg.Session.RunAsUser(user, isAdmin: admin);
        return await act(Repo());
    }

    /// <summary>Every row of the campaign, read past row-level security.</summary>
    private async Task<List<CampaignMap>> RowsAsync(long campaign)
    {
        await using var db = pg.NewContext();
        return await db.CampaignMaps.AsNoTracking().Where(m => m.CampaignId == campaign).OrderBy(m => m.Id).ToListAsync(Ct);
    }

    private async Task SeedRowsAsync(long campaign, int count)
    {
        await using var db = pg.NewContext();
        for (var i = 0; i < count; i++)
            db.CampaignMaps.Add(new CampaignMap
            {
                CampaignId = campaign, Name = $"m{i}", ImageKey = Guid.NewGuid(), Bytes = 1, Width = 1, Height = 1,
                Source = MapSource.Uploaded, CreatedByUserId = OwnerId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow,
            });
        await db.SaveChangesAsync(Ct);
    }

    [Theory]
    [InlineData(null, MapRepository.NameMissing)]
    [InlineData("   ", MapRepository.NameMissing)]
    public void ValidateName_asks_for_a_name(string? name, string expected) =>
        MapRepository.ValidateName(name!).Should().Be(expected);

    [Fact]
    public void ValidateName_allows_120_characters()
    {
        MapRepository.ValidateName(new string('x', 120)).Should().BeNull();
        MapRepository.ValidateName(new string('x', 121)).Should().Be("Keep the name to 120 characters.");
    }

    [Fact]
    public async Task A_new_map_is_hidden_and_keeps_what_was_read_from_the_picture()
    {
        var c = await CampaignAsync();
        var picture = new NewMap(c, "  Harbour  ", Guid.NewGuid(), 42, 800, 600, MapSource.Generated);

        using (pg.Session.RunAsUser(CoDmId))
            (await Repo().AddAsync(CoDmId, picture, Ct) is CampaignMap).Should().BeTrue();

        var row = (await RowsAsync(c)).Should().ContainSingle().Subject;
        row.Name.Should().Be("Harbour");
        row.ImageKey.Should().Be(picture.ImageKey);
        (row.Bytes, row.Width, row.Height, row.Source).Should().Be((42L, 800, 600, MapSource.Generated));
        (row.ShownToPlayers, row.OnTable).Should().Be((false, false));
        row.CreatedByUserId.Should().Be(CoDmId);
        _live.Campaigns.Should().Equal((c, CampaignPart.Maps, (long?)null));
    }

    [Fact]
    public async Task Lists_newest_first_over_two_pages()
    {
        var c = await CampaignAsync();
        for (var i = 0; i < 30; i++) await AddAsAsync(OwnerId, c, $"M{i}");

        var first = await AsAsync(OwnerId, r => r.ListPageAsync(c, null, Ct));
        var second = await AsAsync(OwnerId, r => r.ListPageAsync(c, first.Maps[^1].Id, Ct));

        first.Maps.Should().HaveCount(24);
        first.HasOlder.Should().BeTrue();
        first.Maps[0].Name.Should().Be("M29");
        second.Maps.Should().HaveCount(6);
        second.HasOlder.Should().BeFalse();
        second.Maps[^1].Name.Should().Be("M0");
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
        await AsAsync(OwnerId, r => r.SetShownAsync(c, shown.Id, true, Ct));

        var page = await AsAsync(who, r => r.ListPageAsync(c, null, Ct), admin);
        var secret = await AsAsync(who, r => r.GetAsync(c, hidden.Id, Ct), admin);
        var open = await AsAsync(who, r => r.GetAsync(c, shown.Id, Ct), admin);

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
        (await AsAsync(AdminId, r => r.GetAsync(c, hidden.Id, Ct), admin: true)).Should().BeNull();
    }

    [Fact]
    public async Task A_stranger_sees_nothing_of_a_private_campaign_even_when_shown()
    {
        var c = await CampaignAsync();
        var map = await AddAsAsync(OwnerId, c);
        await AsAsync(OwnerId, r => r.SetOnTableAsync(c, map.Id, true, Ct));

        (await AsAsync(StrangerId, r => r.ListPageAsync(c, null, Ct))).Maps.Should().BeEmpty();
        (await AsAsync(StrangerId, r => r.GetAsync(c, map.Id, Ct))).Should().BeNull();
        (await AsAsync(StrangerId, r => r.OnTableAsync(c, Ct))).Should().BeNull();
        (await AsAsync(PlayerId, r => r.OnTableAsync(c, Ct)))!.Id.Should().Be(map.Id);
    }

    [Fact]
    public async Task A_campaign_holds_100_maps()
    {
        var c = await CampaignAsync();
        await SeedRowsAsync(c, 99);
        (await AsAsync(OwnerId, r => r.HasRoomAsync(c, Ct))).Should().BeTrue();
        await AddAsAsync(OwnerId, c);
        (await AsAsync(OwnerId, r => r.HasRoomAsync(c, Ct))).Should().BeFalse();
        _live.Campaigns.Clear();

        var refused = await AsAsync(OwnerId, async r => await r.AddAsync(OwnerId, Picture(c), Ct));

        (refused is MapRefused { Reason: MapRepository.TooMany }).Should().BeTrue();
        (await RowsAsync(c)).Should().HaveCount(100);
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Two_uploads_at_99_maps_cannot_both_pass()
    {
        var c = await CampaignAsync();
        await SeedRowsAsync(c, 99);

        for (var round = 0; round < 5; round++)
        {
            var results = await Task.WhenAll(
                AsAsync(OwnerId, async r => await r.AddAsync(OwnerId, Picture(c), Ct)),
                AsAsync(CoDmId, async r => await r.AddAsync(CoDmId, Picture(c), Ct)));

            results.Count(x => x is CampaignMap).Should().Be(1);
            results.Count(x => x is MapRefused { Reason: MapRepository.TooMany }).Should().Be(1);
            var rows = await RowsAsync(c);
            rows.Should().HaveCount(100);

            var last = rows[^1].Id;
            await using var db = pg.NewContext();
            await db.CampaignMaps.Where(m => m.Id == last).ExecuteDeleteAsync(Ct);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("long")]
    public async Task A_bad_name_is_refused_with_its_sentence(string kind)
    {
        var c = await CampaignAsync();
        var map = await AddAsAsync(OwnerId, c);
        var name = kind == "" ? " " : new string('x', 121);
        var sentence = kind == "" ? MapRepository.NameMissing : MapRepository.NameTooLong;
        _live.Campaigns.Clear();

        var added = await AsAsync(OwnerId, async r => await r.AddAsync(OwnerId, Picture(c, name), Ct));
        var renamed = await AsAsync(OwnerId, r => r.RenameAsync(c, map.Id, name, Ct));

        (added is MapRefused { Reason: var reason } && reason == sentence).Should().BeTrue();
        renamed.Should().BeFalse();
        (await RowsAsync(c)).Should().ContainSingle().Which.Name.Should().Be("Crypt");
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Rename_show_and_delete()
    {
        var c = await CampaignAsync();
        var map = await AddAsAsync(OwnerId, c);
        _live.Campaigns.Clear();

        (await AsAsync(CoDmId, r => r.RenameAsync(c, map.Id, " Old crypt ", Ct))).Should().BeTrue();
        (await AsAsync(CoDmId, r => r.SetShownAsync(c, map.Id, true, Ct))).Should().BeTrue();
        var row = (await RowsAsync(c)).Single();
        (row.Name, row.ShownToPlayers).Should().Be(("Old crypt", true));
        row.UpdatedAt.Should().BeAfter(row.CreatedAt);

        (await AsAsync(CoDmId, r => r.DeleteAsync(c, map.Id, Ct))).Should().Be(map.ImageKey);
        (await RowsAsync(c)).Should().BeEmpty();
        _live.Campaigns.Should().Equal(Enumerable.Repeat((c, CampaignPart.Maps, (long?)null), 3));
    }

    [Fact]
    public async Task On_the_table_shows_the_map_and_takes_the_old_one_off()
    {
        var c = await CampaignAsync();
        var crypt = await AddAsAsync(OwnerId, c, "Old crypt");
        var harbour = await AddAsAsync(OwnerId, c, "Harbour");
        _live.Campaigns.Clear();

        (await AsAsync(OwnerId, r => r.SetOnTableAsync(c, crypt.Id, true, Ct))).Should().BeTrue();
        (await AsAsync(OwnerId, r => r.SetOnTableAsync(c, harbour.Id, true, Ct))).Should().BeTrue();

        (await RowsAsync(c)).Select(m => (m.Name, m.ShownToPlayers, m.OnTable))
            .Should().Equal(("Old crypt", true, false), ("Harbour", true, true));
        _live.Campaigns.Should().Equal(Enumerable.Repeat((c, CampaignPart.Maps, (long?)null), 2));
    }

    [Fact]
    public async Task Off_the_table_keeps_the_map_shown()
    {
        var c = await CampaignAsync();
        var map = await AddAsAsync(OwnerId, c);
        await AsAsync(OwnerId, r => r.SetOnTableAsync(c, map.Id, true, Ct));

        (await AsAsync(OwnerId, r => r.SetOnTableAsync(c, map.Id, false, Ct))).Should().BeTrue();

        var row = (await RowsAsync(c)).Single();
        (row.ShownToPlayers, row.OnTable).Should().Be((true, false));
    }

    [Fact]
    public async Task Hiding_a_map_takes_it_off_the_table()
    {
        var c = await CampaignAsync();
        var map = await AddAsAsync(OwnerId, c);
        await AsAsync(OwnerId, r => r.SetOnTableAsync(c, map.Id, true, Ct));

        (await AsAsync(OwnerId, r => r.SetShownAsync(c, map.Id, false, Ct))).Should().BeTrue();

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
                AsAsync(OwnerId, r => r.SetOnTableAsync(c, a.Id, true, Ct)),
                AsAsync(CoDmId, r => r.SetOnTableAsync(c, b.Id, true, Ct)));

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
        await AsAsync(OwnerId, r => r.SetOnTableAsync(mine, kept.Id, true, Ct));
        _live.Campaigns.Clear();

        using var _ = pg.Session.RunAsUser(OwnerId);
        (await Repo().GetAsync(mine, theirs.Id, Ct)).Should().BeNull();
        (await Repo().RenameAsync(mine, theirs.Id, "x", Ct)).Should().BeFalse();
        (await Repo().SetShownAsync(mine, theirs.Id, true, Ct)).Should().BeFalse();
        (await Repo().SetOnTableAsync(mine, theirs.Id, true, Ct)).Should().BeFalse();
        (await Repo().SetOnTableAsync(mine, theirs.Id, false, Ct)).Should().BeFalse();
        (await Repo().DeleteAsync(mine, theirs.Id, Ct)).Should().BeNull();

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
        var c = await CampaignAsync(isPublic: false, archived: archived);
        await SeedRowsAsync(c, 2);
        await using (var db = pg.NewContext())
        {
            var first = await db.CampaignMaps.OrderBy(m => m.Id).FirstAsync(Ct);
            (first.ShownToPlayers, first.OnTable) = (true, true);
            await db.SaveChangesAsync(Ct);
        }

        var before = await RowsAsync(c);
        var (onTable, hidden) = (before[0].Id, before[1].Id);

        using var _ = pg.Session.RunAsUser(who, isAdmin: who == AdminId);
        (await Repo().AddAsync(who, Picture(c), Ct) is MapRefused { Reason: null }).Should().BeTrue();
        foreach (var id in new[] { onTable, hidden })
        {
            (await Repo().RenameAsync(c, id, "x", Ct)).Should().BeFalse();
            (await Repo().SetShownAsync(c, id, true, Ct)).Should().BeFalse();
            (await Repo().SetShownAsync(c, id, false, Ct)).Should().BeFalse();
            (await Repo().SetOnTableAsync(c, id, true, Ct)).Should().BeFalse();
            (await Repo().SetOnTableAsync(c, id, false, Ct)).Should().BeFalse();
            (await Repo().DeleteAsync(c, id, Ct)).Should().BeNull();
        }

        (await RowsAsync(c)).Should().BeEquivalentTo(before);
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task A_look_only_session_reads_and_changes_nothing()
    {
        var c = await CampaignAsync();
        var map = await AddAsAsync(OwnerId, c);
        var before = await RowsAsync(c);
        _live.Campaigns.Clear();

        using var _ = pg.Session.RunAsUser(OwnerId, readOnly: true);
        (await Repo().GetAsync(c, map.Id, Ct)).Should().NotBeNull();
        Func<Task>[] writes =
        [
            async () => await Repo().AddAsync(OwnerId, Picture(c), Ct),
            () => Repo().RenameAsync(c, map.Id, "x", Ct),
            () => Repo().SetShownAsync(c, map.Id, true, Ct),
            () => Repo().SetOnTableAsync(c, map.Id, true, Ct),
            () => Repo().DeleteAsync(c, map.Id, Ct),
        ];
        foreach (var write in writes)
            await write.Should().ThrowExactlyAsync<LookOnlyException>();

        (await RowsAsync(c)).Should().BeEquivalentTo(before);
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Deleting_the_creator_keeps_the_map()
    {
        var c = await CampaignAsync();
        var map = await AddAsAsync(CoDmId, c);

        await using (var db = pg.NewContext())
            await db.Users.Where(u => u.Id == CoDmId).ExecuteDeleteAsync(Ct);

        var row = (await RowsAsync(c)).Should().ContainSingle().Subject;
        row.Id.Should().Be(map.Id);
        row.CreatedByUserId.Should().BeNull();
    }

    [Fact]
    public async Task Deleting_the_campaign_removes_its_maps()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        var campaigns = new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        var c = await campaigns.CreateAsync(OwnerId, "C", "");
        await Repo().AddAsync(OwnerId, Picture(c), Ct);

        (await campaigns.DeleteAsync(c, OwnerId)).Should().BeTrue();

        (await RowsAsync(c)).Should().BeEmpty();
        (await Repo().AddAsync(OwnerId, Picture(c), Ct) is MapRefused { Reason: null }).Should().BeTrue();
    }

    [Fact]
    public async Task The_cleanup_gets_every_key_in_system_mode()
    {
        var one = await AddAsAsync(OwnerId, await CampaignAsync());
        var two = await AddAsAsync(OwnerId, await CampaignAsync(isPublic: true));

        using var _ = pg.Session.EnterSystemMode("test");
        (await Repo().AllImageKeysAsync(Ct)).Should().BeEquivalentTo([one.ImageKey, two.ImageKey]);
    }

    [Fact]
    public async Task A_picture_belongs_to_one_map()
    {
        var c = await CampaignAsync();
        var picture = Picture(c);
        using var _ = pg.Session.RunAsUser(OwnerId);
        (await Repo().AddAsync(OwnerId, picture, Ct) is CampaignMap).Should().BeTrue();
        _live.Campaigns.Clear();

        var again = await Repo().AddAsync(OwnerId, picture, Ct);

        (again is MapRefused { Reason: null }).Should().BeTrue();
        (await RowsAsync(c)).Should().ContainSingle();
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task The_cleanup_keys_are_refused_outside_system_mode()
    {
        await AddAsAsync(OwnerId, await CampaignAsync());
        var none = () => Repo().AllImageKeysAsync(Ct);
        var oneKey = () => Repo().ImageKeyInUseAsync(Guid.NewGuid(), Ct);

        await none.Should().ThrowExactlyAsync<InvalidOperationException>();
        await oneKey.Should().ThrowExactlyAsync<InvalidOperationException>();

        using var _ = pg.Session.RunAsUser(OwnerId);
        await none.Should().ThrowExactlyAsync<InvalidOperationException>();
        await oneKey.Should().ThrowExactlyAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task The_database_holds_the_name_and_table_rules()
    {
        var c = await CampaignAsync();
        await SeedRowsAsync(c, 2);
        await using var db = pg.NewContext();
        var ids = await db.CampaignMaps.OrderBy(m => m.Id).Select(m => m.Id).ToListAsync(Ct);

        var emptyName = () => db.Database.ExecuteSqlAsync($"""UPDATE "CampaignMaps" SET "Name" = '' WHERE "Id" = {ids[0]}""", Ct);
        var hiddenOnTable = () => db.Database.ExecuteSqlAsync($"""UPDATE "CampaignMaps" SET "OnTable" = TRUE WHERE "Id" = {ids[0]}""", Ct);
        var twoOnTable = () => db.Database.ExecuteSqlAsync($"""UPDATE "CampaignMaps" SET "OnTable" = TRUE, "ShownToPlayers" = TRUE WHERE "CampaignId" = {c}""", Ct);

        (await emptyName.Should().ThrowAsync<Npgsql.PostgresException>()).Which.ConstraintName.Should().Be("CK_CampaignMaps_Name");
        (await hiddenOnTable.Should().ThrowAsync<Npgsql.PostgresException>()).Which.ConstraintName.Should().Be("CK_CampaignMaps_OnTableShown");
        (await twoOnTable.Should().ThrowAsync<Npgsql.PostgresException>()).Which.ConstraintName.Should().Be("IX_CampaignMaps_OnTable");
    }
}
