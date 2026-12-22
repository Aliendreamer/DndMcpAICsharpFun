using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Maps;

[Collection("postgres")]
public sealed class MapLibraryRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly RecordingAnnouncer _live = new();
    private MapLibraryRepository Repo() => new(new TestDb(pg), TimeProvider.System, _live);
    private MapRepository Links() => new(new TestDb(pg), TimeProvider.System);

    public async ValueTask InitializeAsync() => await MapWorld.ResetAsync(pg);

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static NewMap Picture(string name = "Crypt") =>
        new(name, Guid.NewGuid(), 1234, 800, 600, MapSource.Uploaded);

    private Task<long> CampaignAsync(bool archived = false) => SeedCampaignAsync(pg, isPublic: false, archived);

    private async Task<T> AsAsync<T>(long user, Func<MapLibraryRepository, Task<T>> act, bool admin = false)
    {
        using var _ = pg.Session.RunAsUser(user, isAdmin: admin);
        return await act(Repo());
    }

    private async Task<LibraryMap> AddAsAsync(long user, string name = "Crypt")
    {
        var result = await AsAsync(user, async r => await r.AddAsync(user, Picture(name), Ct));
        return result is LibraryMap map ? map : throw new InvalidOperationException($"not added: {result}");
    }

    private async Task ArchiveAsync(long campaign)
    {
        await using var db = pg.NewContext();
        await db.Database.ExecuteSqlAsync($"""UPDATE "Campaigns" SET "ArchivedAt" = now() WHERE "Id" = {campaign}""", Ct);
    }

    [Theory]
    [InlineData(null, MapLibraryRepository.NameMissing)]
    [InlineData("   ", MapLibraryRepository.NameMissing)]
    public void ValidateName_asks_for_a_name(string? name, string expected) =>
        MapLibraryRepository.ValidateName(name!).Should().Be(expected);

    [Fact]
    public void ValidateName_allows_120_characters()
    {
        MapLibraryRepository.ValidateName(new string('x', 120)).Should().BeNull();
        MapLibraryRepository.ValidateName(new string('x', 121)).Should().Be("Keep the name to 120 characters.");
    }

    [Fact]
    public async Task A_new_map_belongs_to_its_user_and_keeps_what_was_read_from_the_picture()
    {
        var picture = new NewMap("  Harbour  ", Guid.NewGuid(), 42, 800, 600, MapSource.Generated);

        using (pg.Session.RunAsUser(PlayerId))
            (await Repo().AddAsync(PlayerId, picture, Ct) is LibraryMap).Should().BeTrue();

        var row = (await MapWorld.LibraryRowsAsync(pg, PlayerId)).Should().ContainSingle().Subject;
        row.Name.Should().Be("Harbour");
        row.ImageKey.Should().Be(picture.ImageKey);
        (row.Bytes, row.Width, row.Height, row.Source).Should().Be((42L, 800, 600, MapSource.Generated));
        _live.Campaigns.Should().BeEmpty("no campaign uses it");
    }

    [Fact]
    public async Task Nobody_adds_a_map_to_another_users_library()
    {
        using var _ = pg.Session.RunAsUser(CoDmId);

        (await Repo().AddAsync(OwnerId, Picture(), Ct) is MapRefused { Reason: null }).Should().BeTrue();

        (await MapWorld.LibraryRowsAsync(pg)).Should().BeEmpty();
    }

    [Fact]
    public async Task Lists_newest_first_over_two_pages()
    {
        for (var i = 0; i < 30; i++) await AddAsAsync(OwnerId, $"M{i}");

        var first = await AsAsync(OwnerId, r => r.ListPageAsync(OwnerId, null, Ct));
        var second = await AsAsync(OwnerId, r => r.ListPageAsync(OwnerId, first.Maps[^1].Id, Ct));

        first.Maps.Should().HaveCount(24);
        first.HasOlder.Should().BeTrue();
        first.Maps[0].Name.Should().Be("M29");
        second.Maps.Should().HaveCount(6);
        second.HasOlder.Should().BeFalse();
        second.Maps[^1].Name.Should().Be("M0");
    }

    [Theory]
    [InlineData(CoDmId, false)]
    [InlineData(PlayerId, false)]
    [InlineData(StrangerId, false)]
    [InlineData(AdminId, true)]
    public async Task A_library_is_its_owners_alone(long who, bool admin)
    {
        var c = await CampaignAsync();
        var linked = await AddAsAsync(OwnerId, "linked");
        await MapWorld.LinkAsync(pg, c, linked.Id, shown: true);

        (await AsAsync(who, r => r.ListPageAsync(who, null, Ct), admin)).Maps.Should().BeEmpty();
        (await AsAsync(who, r => r.GetAsync(who, linked.Id, Ct), admin)).Should().BeNull();
        (await AsAsync(OwnerId, r => r.GetAsync(OwnerId, linked.Id, Ct))).Should().NotBeNull();
    }

    [Fact]
    public async Task The_list_names_every_campaign_that_uses_a_map_also_one_whose_link_the_owner_can_no_longer_read()
    {
        var mine = await CampaignAsync();
        var left = await CampaignAsync();
        var map = await AddAsAsync(CoDmId);
        var unused = await AddAsAsync(CoDmId, "unused");
        await MapWorld.LinkAsync(pg, mine, map.Id, addedBy: CoDmId);
        await MapWorld.LinkAsync(pg, left, map.Id, addedBy: CoDmId);
        // As a Player the hidden link is closed to its owner.
        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == left && m.UserId == CoDmId)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.Role, CampaignRole.Player), Ct);

        var page = await AsAsync(CoDmId, r => r.ListPageAsync(CoDmId, null, Ct));

        page.Maps.Single(m => m.Id == map.Id).UsedIn.Select(u => u.CampaignId).Should().BeEquivalentTo([mine, left]);
        page.Maps.Single(m => m.Id == map.Id).UsedIn.Should().OnlyContain(u => u.CampaignName.Length > 0);
        page.Maps.Single(m => m.Id == unused.Id).UsedIn.Should().BeEmpty();
    }

    [Fact]
    public async Task A_library_holds_200_maps()
    {
        await MapWorld.LibraryAsync(pg, OwnerId, 199);
        (await AsAsync(OwnerId, r => r.HasRoomAsync(OwnerId, Ct))).Should().BeTrue();
        await AddAsAsync(OwnerId);
        (await AsAsync(OwnerId, r => r.HasRoomAsync(OwnerId, Ct))).Should().BeFalse();

        var refused = await AsAsync(OwnerId, async r => await r.AddAsync(OwnerId, Picture(), Ct));

        (refused is MapRefused { Reason: MapLibraryRepository.TooMany }).Should().BeTrue();
        (await MapWorld.LibraryRowsAsync(pg)).Should().HaveCount(200);
    }

    [Fact]
    public async Task Two_uploads_at_199_maps_cannot_both_pass()
    {
        await MapWorld.LibraryAsync(pg, OwnerId, 199);

        for (var round = 0; round < 5; round++)
        {
            var results = await Task.WhenAll(
                AsAsync(OwnerId, async r => await r.AddAsync(OwnerId, Picture(), Ct)),
                AsAsync(OwnerId, async r => await r.AddAsync(OwnerId, Picture(), Ct)));

            results.Count(x => x is LibraryMap).Should().Be(1);
            results.Count(x => x is MapRefused { Reason: MapLibraryRepository.TooMany }).Should().Be(1);
            var rows = await MapWorld.LibraryRowsAsync(pg);
            rows.Should().HaveCount(200);

            var last = rows[^1].Id;
            await using var db = pg.NewContext();
            await db.LibraryMaps.Where(m => m.Id == last).ExecuteDeleteAsync(Ct);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("long")]
    public async Task A_bad_name_is_refused_with_its_sentence(string kind)
    {
        var map = await AddAsAsync(OwnerId);
        var name = kind == "" ? " " : new string('x', 121);
        var sentence = kind == "" ? MapLibraryRepository.NameMissing : MapLibraryRepository.NameTooLong;

        var added = await AsAsync(OwnerId, async r => await r.AddAsync(OwnerId, Picture(name), Ct));
        var renamed = await AsAsync(OwnerId, r => r.RenameAsync(OwnerId, map.Id, name, Ct));

        (added is MapRefused { Reason: var reason } && reason == sentence).Should().BeTrue();
        renamed.Should().BeFalse();
        (await MapWorld.LibraryRowsAsync(pg)).Should().ContainSingle().Which.Name.Should().Be("Crypt");
    }

    [Fact]
    public async Task Rename_and_delete_announce_once_for_each_campaign_that_uses_the_map()
    {
        var one = await CampaignAsync();
        var two = await CampaignAsync(archived: false);
        await CampaignAsync();
        var map = await AddAsAsync(OwnerId);
        await MapWorld.LinkAsync(pg, one, map.Id);
        await MapWorld.LinkAsync(pg, two, map.Id);

        (await AsAsync(OwnerId, r => r.RenameAsync(OwnerId, map.Id, " Old crypt ", Ct))).Should().BeTrue();

        var row = (await MapWorld.LibraryRowsAsync(pg)).Single();
        row.Name.Should().Be("Old crypt");
        row.UpdatedAt.Should().BeAfter(row.CreatedAt);
        _live.Campaigns.Should().BeEquivalentTo(
            [(one, CampaignPart.Maps, (long?)null), (two, CampaignPart.Maps, (long?)null)]);
        _live.Campaigns.Clear();

        (await AsAsync(OwnerId, r => r.DeleteAsync(OwnerId, map.Id, Ct))).Should().Be(map.ImageKey);

        (await MapWorld.LibraryRowsAsync(pg)).Should().BeEmpty();
        (await MapWorld.RowsAsync(pg, one)).Should().BeEmpty();
        (await MapWorld.RowsAsync(pg, two)).Should().BeEmpty();
        _live.Campaigns.Should().BeEquivalentTo(
            [(one, CampaignPart.Maps, (long?)null), (two, CampaignPart.Maps, (long?)null)]);
    }

    [Fact]
    public async Task A_deleted_map_leaves_the_table_an_archived_campaign_and_a_campaign_the_owner_can_no_longer_read()
    {
        var table = await CampaignAsync();
        var old = await CampaignAsync();
        var map = await AddAsAsync(CoDmId);
        await MapWorld.LinkAsync(pg, table, map.Id, onTable: true, addedBy: CoDmId);
        await MapWorld.LinkAsync(pg, old, map.Id, addedBy: CoDmId);
        await ArchiveAsync(old);
        using (pg.Session.RunAsUser(PlayerId))
            (await Links().OnTableAsync(table, Ct))!.MapId.Should().Be(map.Id);

        (await AsAsync(CoDmId, r => r.DeleteAsync(CoDmId, map.Id, Ct))).Should().Be(map.ImageKey);

        using (pg.Session.RunAsUser(PlayerId))
        {
            (await Links().OnTableAsync(table, Ct)).Should().BeNull();
            (await Links().GetAsync(table, map.Id, Ct)).Should().BeNull();
        }
        (await MapWorld.RowsAsync(pg, old)).Should().BeEmpty();
        _live.Campaigns.Select(x => x.Item1).Should().BeEquivalentTo([table, old]);
    }

    [Theory]
    [InlineData(CoDmId, false)]
    [InlineData(PlayerId, false)]
    [InlineData(StrangerId, false)]
    [InlineData(AdminId, true)]
    public async Task A_refused_rename_or_delete_changes_nothing_and_tells_nobody(long who, bool admin)
    {
        var c = await CampaignAsync();
        var map = await AddAsAsync(OwnerId);
        await MapWorld.LinkAsync(pg, c, map.Id, shown: true);

        // Their own id over someone else's map, and the owner's id over their own session.
        foreach (var asUser in new[] { who, OwnerId })
        {
            (await AsAsync(who, r => r.RenameAsync(asUser, map.Id, "x", Ct), admin)).Should().BeFalse();
            (await AsAsync(who, r => r.DeleteAsync(asUser, map.Id, Ct), admin)).Should().BeNull();
        }

        (await MapWorld.LibraryRowsAsync(pg)).Should().ContainSingle().Which.Name.Should().Be("Crypt");
        (await MapWorld.RowsAsync(pg, c)).Should().ContainSingle();
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task A_look_only_session_reads_and_changes_nothing()
    {
        var c = await CampaignAsync();
        var map = await AddAsAsync(OwnerId);
        await MapWorld.LinkAsync(pg, c, map.Id);

        using var _ = pg.Session.RunAsUser(OwnerId, readOnly: true);
        (await Repo().GetAsync(OwnerId, map.Id, Ct)).Should().NotBeNull();
        (await Repo().ListPageAsync(OwnerId, null, Ct)).Maps.Should().ContainSingle();
        Func<Task>[] writes =
        [
            async () => await Repo().AddAsync(OwnerId, Picture(), Ct),
            () => Repo().RenameAsync(OwnerId, map.Id, "x", Ct),
            () => Repo().DeleteAsync(OwnerId, map.Id, Ct),
        ];
        foreach (var write in writes)
            await write.Should().ThrowExactlyAsync<LookOnlyException>();

        (await MapWorld.LibraryRowsAsync(pg)).Should().ContainSingle().Which.Name.Should().Be("Crypt");
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task The_cleanup_gets_every_key_in_system_mode()
    {
        var one = await AddAsAsync(OwnerId);
        var two = await AddAsAsync(PlayerId);

        using var _ = pg.Session.EnterSystemMode("test");
        (await Repo().AllImageKeysAsync(Ct)).Should().BeEquivalentTo([one.ImageKey, two.ImageKey]);
        (await Repo().ImageKeyInUseAsync(one.ImageKey, Ct)).Should().BeTrue();
        (await Repo().ImageKeyInUseAsync(Guid.NewGuid(), Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task The_cleanup_keys_are_refused_outside_system_mode()
    {
        await AddAsAsync(OwnerId);
        var none = () => Repo().AllImageKeysAsync(Ct);
        var oneKey = () => Repo().ImageKeyInUseAsync(Guid.NewGuid(), Ct);

        await none.Should().ThrowExactlyAsync<InvalidOperationException>();
        await oneKey.Should().ThrowExactlyAsync<InvalidOperationException>();

        using var _ = pg.Session.RunAsUser(OwnerId);
        await none.Should().ThrowExactlyAsync<InvalidOperationException>();
        await oneKey.Should().ThrowExactlyAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task A_picture_belongs_to_one_map()
    {
        var picture = Picture();
        using var _ = pg.Session.RunAsUser(OwnerId);
        (await Repo().AddAsync(OwnerId, picture, Ct) is LibraryMap).Should().BeTrue();

        var again = await Repo().AddAsync(OwnerId, picture, Ct);

        (again is MapRefused { Reason: null }).Should().BeTrue();
        (await MapWorld.LibraryRowsAsync(pg)).Should().ContainSingle();
    }

    [Fact]
    public async Task The_database_holds_the_name_rule_and_lets_the_app_change_the_name_only()
    {
        var map = await AddAsAsync(OwnerId);

        await using (var owner = pg.NewContext())
        {
            var emptyName = () => owner.Database.ExecuteSqlAsync($"""UPDATE "Maps" SET "Name" = '' WHERE "Id" = {map.Id}""", Ct);
            (await emptyName.Should().ThrowAsync<Npgsql.PostgresException>()).Which.ConstraintName.Should().Be("CK_Maps_Name");
        }

        using var _ = pg.Session.RunAsUser(OwnerId);
        await using var db = new TestDb(pg).CreateDbContext();
        var steal = () => db.Database.ExecuteSqlAsync($"""UPDATE "Maps" SET "UserId" = {CoDmId} WHERE "Id" = {map.Id}""", Ct);
        var repoint = () => db.Database.ExecuteSqlAsync($"""UPDATE "Maps" SET "ImageKey" = {Guid.NewGuid()} WHERE "Id" = {map.Id}""", Ct);

        (await steal.Should().ThrowAsync<Npgsql.PostgresException>()).Which.SqlState.Should().Be("42501");
        (await repoint.Should().ThrowAsync<Npgsql.PostgresException>()).Which.SqlState.Should().Be("42501");
    }
}
