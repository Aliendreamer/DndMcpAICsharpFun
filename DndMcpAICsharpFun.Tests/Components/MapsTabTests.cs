using System.Security.Claims;

using AwesomeAssertions;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Maps;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>A campaign's Maps tab over the real repository and row-level security.</summary>
[Collection("postgres")]
public sealed class MapsTabTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private readonly FakeMapImageStore _store = new();
    private readonly RecordingAnnouncer _live = new();
    private GatedDbFactory _db = null!; // the page's own reads and writes; seeding goes around it

    public async ValueTask InitializeAsync()
    {
        await MapWorld.ResetAsync(pg);
        _db = new GatedDbFactory(new TestDb(pg));
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private Task<long> CampaignAsync(bool isPublic = false, bool archived = false) =>
        SeedCampaignAsync(pg, isPublic, archived);

    private IRenderedComponent<MapsTab> RenderNow(long campaign, long user)
    {
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized($"user{user}");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, user.ToString()));
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(pg.Gate);
        _ctx.Services.AddSingleton(new MapRepository(_db, TimeProvider.System, _live));
        _ctx.Services.AddSingleton<IMapService>(new MapService(
            _store, new MapImages(), new MapLibraryRepository(_db, TimeProvider.System, _live), pg.Session,
            NullLogger<MapService>.Instance));
        return _ctx.Render<MapsTab>(p => p.Add(c => c.Id, campaign));
    }

    private IRenderedComponent<MapsTab> Render(long campaign, long user)
    {
        var cut = RenderNow(campaign, user);
        cut.WaitForAssertion(
            () => (cut.FindAll(".map-card").Count > 0 || cut.FindAll(".map-empty").Count > 0).Should().BeTrue(), Wait);
        return cut;
    }

    /// <summary>Maps of the Owner's linked to the campaign with these names, oldest first.</summary>
    private async Task<List<CampaignMapView>> SeedAsync(long campaign, bool shown, params string[] names)
    {
        var rows = await MapWorld.SeedAsync(pg, campaign, names.Length, shown);
        await using var db = pg.NewContext();
        for (var i = 0; i < names.Length; i++)
            await db.LibraryMaps.Where(m => m.Id == rows[i].MapId)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.Name, names[i]), Ct);
        return rows;
    }

    private static string[] Names(IRenderedComponent<MapsTab> cut) =>
        [.. cut.FindAll(".map-card .map-name").Select(n => n.TextContent.Trim())];

    private static AngleSharp.Dom.IElement Card(IRenderedComponent<MapsTab> cut, string name) =>
        cut.FindAll(".map-card").Single(c => c.QuerySelector(".map-name")?.TextContent.Trim() == name);

    private static void Press(IRenderedComponent<MapsTab> cut, string name, string button) =>
        Card(cut, name).QuerySelectorAll("button").Single(b => b.TextContent.Trim() == button).Click();

    private static void Tick(IRenderedComponent<MapsTab> cut, string name, string box, bool value) =>
        Card(cut, name).QuerySelector($"input.{box}")!.Change(value);

    private static bool Ticked(IRenderedComponent<MapsTab> cut, string name, string box) =>
        Card(cut, name).QuerySelector($"input.{box}")!.HasAttribute("checked");

    private static Task ReloadAsync(IRenderedComponent<MapsTab> cut, CampaignPart? part = CampaignPart.Maps)
    {
        var live = cut.FindComponent<DndMcpAICsharpFun.CompanionUI.Components.LiveUpdates>().Instance;
        return cut.InvokeAsync(() => live.OnChanged.InvokeAsync(new DndMcpAICsharpFun.CompanionUI.Live.LiveChange(part, null)));
    }

    // ----- who sees what -----

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(CoDmId)]
    public async Task A_dm_gets_every_maps_controls(long who)
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: false, "Old crypt");
        using var user = pg.Session.RunAsUser(who);

        var cut = Render(c, who);

        cut.FindAll("form").Should().BeEmpty("maps are uploaded and renamed in the library");
        Card(cut, "Old crypt").QuerySelectorAll("input[type=checkbox]").Should().HaveCount(2);
        Card(cut, "Old crypt").QuerySelectorAll("label").Select(l => l.TextContent.Trim()).Should()
            .Equal("Visible", "On table");
        Card(cut, "Old crypt").QuerySelectorAll("button").Select(b => b.TextContent.Trim()).Should()
            .Contain("Remove").And.NotContain(["Rename", "Delete"]);
        var image = Card(cut, "Old crypt").QuerySelector("img")!;
        image.GetAttribute("alt").Should().Be("Old crypt");
        image.GetAttribute("loading").Should().Be("lazy");
        image.GetAttribute("src").Should().StartWith($"/campaigns/{c}/maps/").And.EndWith("/image?size=thumb");
    }

    [Theory]
    [InlineData(PlayerId, false)]
    [InlineData(ViewerId, false)]
    [InlineData(StrangerId, true)]
    [InlineData(AdminId, false)]
    public async Task Everyone_else_sees_only_the_shown_pictures_and_their_names(long who, bool isPublic)
    {
        var c = await CampaignAsync(isPublic);
        await SeedAsync(c, shown: true, "<b>Harbour</b>");
        await SeedAsync(c, shown: false, "Secret");
        using var user = pg.Session.RunAsUser(who, isAdmin: who == AdminId);

        var cut = Render(c, who);

        Names(cut).Should().Equal("<b>Harbour</b>");
        cut.FindAll("b").Should().BeEmpty("a name is text, never markup");
        cut.FindAll("input").Should().BeEmpty();
        cut.FindAll("button").Should().ContainSingle().Which.ClassList.Should().Contain("map-thumb");
    }

    [Theory]
    [InlineData(PlayerId, CampaignMapsModel.NothingShownText)]
    [InlineData(OwnerId, CampaignMapsModel.NoMapsText)]
    public async Task An_empty_list_says_so(long who, string text)
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(who);

        var cut = Render(c, who);

        cut.Find(".map-empty").TextContent.Trim().Should().Be(text);
    }

    [Fact]
    public async Task An_archived_campaign_shows_pictures_and_no_controls()
    {
        var c = await CampaignAsync(archived: true);
        await SeedAsync(c, shown: false, "Old crypt");
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = Render(c, OwnerId);

        Names(cut).Should().Equal("Old crypt");
        cut.FindAll("input").Should().BeEmpty();
        cut.FindAll("button").Should().ContainSingle().Which.ClassList.Should().Contain("map-thumb");
    }

    [Fact]
    public async Task Storage_that_is_not_set_up_says_so()
    {
        _store.IsConfigured = false;
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = Render(c, OwnerId);

        cut.Markup.Should().Contain(CampaignMapsModel.NoStorageText);
        cut.Find(".map-empty").TextContent.Trim().Should().Be(CampaignMapsModel.NoMapsText);
    }

    [Fact]
    public async Task A_picture_that_does_not_load_says_that_maps_are_not_available()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: true, "Old crypt");
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = Render(c, PlayerId);

        cut.Find(".map-thumb img").TriggerEvent("onerror", new Microsoft.AspNetCore.Components.Web.ErrorEventArgs());

        cut.Markup.Should().Contain(MapService.StoreDown);
    }

    [Fact]
    public async Task Someone_who_cannot_see_the_campaign_gets_nothing()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: true, "Old crypt");
        using var user = pg.Session.RunAsUser(StrangerId);

        var cut = RenderNow(c, StrangerId);
        await cut.InvokeAsync(() => { });

        cut.FindAll(".campaign-maps").Should().BeEmpty();
    }

    // ----- the two boxes and remove -----

    [Fact]
    public async Task On_table_ticks_visible_and_unticking_visible_takes_it_off()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: false, "Old crypt");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);

        Tick(cut, "Old crypt", "map-ontable", true);

        cut.WaitForAssertion(() => _live.Campaigns.Should().HaveCount(1), Wait);
        cut.WaitForAssertion(() => Ticked(cut, "Old crypt", "map-players").Should().BeTrue(), Wait);
        Ticked(cut, "Old crypt", "map-ontable").Should().BeTrue();

        Tick(cut, "Old crypt", "map-players", false);

        cut.WaitForAssertion(() => _live.Campaigns.Should().HaveCount(2), Wait);
        cut.WaitForAssertion(() => Ticked(cut, "Old crypt", "map-ontable").Should().BeFalse(), Wait);
        var row = (await MapWorld.RowsAsync(pg, c)).Single();
        (row.ShownToPlayers, row.OnTable).Should().Be((false, false));
    }

    [Fact]
    public async Task Two_quick_ticks_are_both_saved_in_order()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: false, "Old crypt", "Harbour");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);
        var gate = _db.Hold();

        Tick(cut, "Old crypt", "map-ontable", true);
        Tick(cut, "Harbour", "map-ontable", true);
        Card(cut, "Harbour").QuerySelectorAll("input[disabled]").Should().BeEmpty();
        gate.SetResult();

        cut.WaitForAssertion(() => _live.Campaigns.Should().HaveCount(2), Wait);
        cut.WaitForAssertion(() =>
        {
            Ticked(cut, "Harbour", "map-ontable").Should().BeTrue();
            Ticked(cut, "Old crypt", "map-ontable").Should().BeFalse();
        }, Wait);
        var rows = await MapWorld.RowsAsync(pg, c);
        rows.Select(r => (r.Name, r.ShownToPlayers, r.OnTable)).Should()
            .BeEquivalentTo([("Old crypt", true, false), ("Harbour", true, true)]);
    }

    [Fact]
    public async Task A_refused_tick_puts_the_box_back_and_says_so()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: false, "Old crypt");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);
        await ArchiveAsync(c);

        Tick(cut, "Old crypt", "map-players", true);

        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be(CampaignMapsModel.ChangeRefusedText), Wait);
        Ticked(cut, "Old crypt", "map-players").Should().BeFalse();
    }

    [Fact]
    public async Task A_tick_in_a_look_only_view_shows_the_look_only_line()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: false, "Old crypt");
        using var user = pg.Session.RunAsUser(OwnerId, readOnly: true);
        var cut = Render(c, OwnerId);

        Tick(cut, "Old crypt", "map-players", true);

        cut.WaitForAssertion(() => cut.Find(".look-only-bar").TextContent.Should().Contain(LookOnlyException.Text), Wait);
        cut.WaitForAssertion(() => Ticked(cut, "Old crypt", "map-players").Should().BeFalse(), Wait);
    }

    [Fact]
    public async Task Remove_asks_first_and_then_takes_the_map_out_but_not_out_of_the_library()
    {
        var c = await CampaignAsync();
        var seeded = await SeedAsync(c, shown: false, "Old crypt");
        _store.Put(new MapImageRef(OwnerId, seeded[0].ImageKey), DateTimeOffset.UtcNow);
        using var user = pg.Session.RunAsUser(CoDmId);
        var cut = Render(c, CoDmId);

        Press(cut, "Old crypt", "Remove");
        cut.Markup.Should().Contain("It stays in its owner");
        Press(cut, "Old crypt", "Cancel");
        Names(cut).Should().Equal("Old crypt");

        Press(cut, "Old crypt", "Remove");
        Press(cut, "Old crypt", "Confirm remove");

        cut.WaitForAssertion(() => cut.FindAll(".map-card").Should().BeEmpty(), Wait);
        (await MapWorld.RowsAsync(pg, c)).Should().BeEmpty();
        (await MapWorld.LibraryRowsAsync(pg)).Should().ContainSingle();
        _store.Calls.Should().BeEmpty();
        _live.Campaigns.Should().ContainSingle();
    }

    [Fact]
    public async Task A_refused_remove_says_so()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: false, "Old crypt");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);
        Press(cut, "Old crypt", "Remove");
        await ArchiveAsync(c);

        Press(cut, "Old crypt", "Confirm remove");

        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be(CampaignMapsModel.ChangeRefusedText), Wait);
        (await MapWorld.RowsAsync(pg, c)).Should().ContainSingle();
    }

    [Fact]
    public async Task A_remove_in_a_look_only_view_shows_the_look_only_line()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: false, "Old crypt");
        using var user = pg.Session.RunAsUser(OwnerId, readOnly: true);
        var cut = Render(c, OwnerId);
        Press(cut, "Old crypt", "Remove");

        Press(cut, "Old crypt", "Confirm remove");

        cut.WaitForAssertion(() => cut.Find(".look-only-bar").TextContent.Should().Contain(LookOnlyException.Text), Wait);
        (await MapWorld.RowsAsync(pg, c)).Should().ContainSingle();
    }

    // ----- paging and live updates -----

    private static string[] Numbered(int count) => [.. Enumerable.Range(0, count).Select(i => $"M{i:00}")];

    private async Task ArchiveAsync(long campaign)
    {
        await using var db = pg.NewContext();
        await db.Campaigns.Where(x => x.Id == campaign)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.ArchivedAt, DateTime.UtcNow), Ct);
    }

    [Fact]
    public async Task Show_older_appends_and_a_live_change_keeps_what_was_loaded()
    {
        var c = await CampaignAsync();
        var seeded = await SeedAsync(c, shown: true, Numbered(30));
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);
        Names(cut).Should().HaveCount(MapRepository.PageSize);
        Names(cut)[0].Should().Be("M29");

        cut.Find("button.map-older").Click();
        cut.WaitForAssertion(() => Names(cut).Should().HaveCount(30), Wait);
        cut.FindAll("button.map-older").Should().BeEmpty();

        await using (var db = pg.NewContext())
            await db.CampaignMaps.Where(m => m.Id == seeded[2].LinkId).ExecuteDeleteAsync(Ct);
        await SeedAsync(c, shown: true, "New");
        await ReloadAsync(cut);

        Names(cut).Should().HaveCount(30);
        Names(cut)[0].Should().Be("New");
        Names(cut).Should().Contain("M00").And.NotContain("M02");
    }

    [Fact]
    public async Task A_live_change_keeps_the_large_picture_of_the_oldest_map_and_shows_a_new_name()
    {
        var c = await CampaignAsync();
        var seeded = await SeedAsync(c, shown: true, Numbered(24));
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);
        await cut.InvokeAsync(() => cut.FindAll("button.map-thumb")[^1].Click());

        await SeedAsync(c, shown: true, "From the other DM");
        await using (var db = pg.NewContext())
            await db.LibraryMaps.Where(m => m.Id == seeded[1].MapId)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.Name, "Renamed in the library"), Ct);
        await ReloadAsync(cut);

        Names(cut)[0].Should().Be("From the other DM");
        Names(cut).Should().Contain("Renamed in the library");
        cut.Find(".map-dialog img").GetAttribute("alt").Should().Be("M00");
    }

    [Fact]
    public async Task The_large_picture_closes_with_Escape_and_gives_the_focus_back()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: true, "Old crypt", "Harbour");
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = Render(c, PlayerId);
        var thumb = Card(cut, "Old crypt").QuerySelector("button.map-thumb")!;
        // bUnit writes an element's reference into the markup only for the render that added it.
        var reference = thumb.GetAttribute("blazor:elementreference");
        reference.Should().NotBeNullOrEmpty();
        thumb.Click();
        cut.Find(".map-dialog img").GetAttribute("src").Should().EndWith("/image?size=full");

        cut.Find("[role=dialog]").KeyDown("Escape");

        cut.FindAll("[role=dialog]").Should().BeEmpty();
        var focused = _ctx.JSInterop.VerifyFocusAsyncInvoke(calledTimes: 2);
        focused[1].Arguments[0].Should().BeOfType<ElementReference>().Which.Id.Should().Be(reference);
    }

    [Fact]
    public async Task The_large_picture_closes_when_its_map_is_hidden()
    {
        var c = await CampaignAsync();
        var seeded = await SeedAsync(c, shown: true, "Old crypt", "Harbour");
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = Render(c, PlayerId);
        Card(cut, "Old crypt").QuerySelector("button.map-thumb")!.Click();

        await using (var db = pg.NewContext())
            await db.CampaignMaps.Where(m => m.Id == seeded[0].LinkId)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.ShownToPlayers, false), Ct);
        await ReloadAsync(cut);

        Names(cut).Should().Equal("Harbour");
        cut.FindAll("[role=dialog]").Should().BeEmpty();
    }

    [Fact]
    public async Task Controls_and_hidden_maps_go_away_when_the_role_changes()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: true, "Harbour");
        await SeedAsync(c, shown: false, "Secret");
        using var user = pg.Session.RunAsUser(CoDmId);
        var cut = Render(c, CoDmId);
        Names(cut).Should().Equal("Secret", "Harbour");

        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == c && m.UserId == CoDmId)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.Role, CampaignRole.Player), Ct);
        await ReloadAsync(cut, CampaignPart.Members);

        Names(cut).Should().Equal("Harbour");
        cut.FindAll("input").Should().BeEmpty();
    }

    [Fact]
    public async Task Controls_go_away_when_the_campaign_is_archived()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: false, "Secret");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);

        await ArchiveAsync(c);
        await ReloadAsync(cut, CampaignPart.Members);

        Names(cut).Should().Equal("Secret");
        cut.FindAll("input").Should().BeEmpty();
    }

    [Theory]
    [InlineData(CampaignPart.Members)]
    [InlineData(CampaignPart.Deleted)]
    public async Task Losing_the_campaign_empties_the_tab(CampaignPart part)
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: true, "Old crypt");
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = Render(c, PlayerId);

        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == c && m.UserId == PlayerId).ExecuteDeleteAsync(Ct);
        await ReloadAsync(cut, part);

        cut.FindAll(".campaign-maps").Should().BeEmpty();
    }
}
