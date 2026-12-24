using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Tests.Maps;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Game table's Map panel over the real repository and row-level security.</summary>
[Collection("postgres")]
public sealed class TableMapPanelTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private readonly RecordingAnnouncer _live = new();
    private readonly List<(long? Before, long? After)> _changes = [];
    private int _lookOnly;
    private GatedDbFactory _db = null!;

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

    private Task<long> CampaignAsync() => SeedCampaignAsync(pg, isPublic: false, archived: false);

    private IRenderedComponent<TableMapPanel> Render(long campaign, bool canWrite)
    {
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new MapRepository(_db, TimeProvider.System, _live));
        var cut = _ctx.Render<TableMapPanel>(p => p
            .Add(c => c.CampaignId, campaign)
            .Add(c => c.CanWrite, canWrite)
            .Add(c => c.OnTableChanged, change => _changes.Add(change))
            .Add(c => c.OnLookOnly, () => _lookOnly++));
        cut.WaitForAssertion(
            () => cut.FindAll(".table-map-view img, .table-map-empty").Should().NotBeEmpty(), Wait);
        return cut;
    }

    private async Task<CampaignMapView> SeedAsync(long campaign, string name, bool shown = false, bool onTable = false)
    {
        var row = (await MapWorld.SeedAsync(pg, campaign, 1, shown || onTable))[0];
        await using var db = pg.NewContext();
        await db.LibraryMaps.Where(m => m.Id == row.MapId).ExecuteUpdateAsync(s => s.SetProperty(m => m.Name, name), Ct);
        await db.CampaignMaps.Where(m => m.Id == row.LinkId)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.OnTable, onTable), Ct);
        return row;
    }

    private async Task PutOnTableAsync(long campaign, long? mapId)
    {
        await using var db = pg.NewContext();
        await db.CampaignMaps.Where(m => m.CampaignId == campaign && m.OnTable)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.OnTable, false), Ct);
        if (mapId is { } id)
            await db.CampaignMaps.Where(m => m.CampaignId == campaign && m.MapId == id)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.OnTable, true).SetProperty(m => m.ShownToPlayers, true), Ct);
    }

    private static Task ReloadAsync(IRenderedComponent<TableMapPanel> cut) =>
        cut.InvokeAsync(cut.Instance.ReloadFromLiveAsync);

    private static string? Shown(IRenderedComponent<TableMapPanel> cut) =>
        cut.FindAll(".table-map-view img").SingleOrDefault()?.GetAttribute("alt");

    private static AngleSharp.Dom.IElement Item(IRenderedComponent<TableMapPanel> cut, string name) =>
        cut.FindAll(".table-map-item").Single(i => i.QuerySelector(".map-name")!.TextContent.Trim() == name);

    private static void Tick(IRenderedComponent<TableMapPanel> cut, string name, bool value) =>
        cut.Do(() => Item(cut, name).QuerySelector("input.map-ontable")!.Change(value));

    private static bool Ticked(IRenderedComponent<TableMapPanel> cut, string name) =>
        Item(cut, name).QuerySelector("input.map-ontable")!.HasAttribute("checked");

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(PlayerId)]
    [InlineData(ViewerId)]
    public async Task Everyone_sees_the_map_on_the_table(long who)
    {
        var c = await CampaignAsync();
        await SeedAsync(c, "Harbour", shown: true);
        var crypt = await SeedAsync(c, "Crypt", onTable: true);
        using var user = pg.Session.RunAsUser(who);

        var cut = Render(c, canWrite: who == OwnerId);

        var img = cut.Find(".table-map-view img");
        img.GetAttribute("alt").Should().Be("Crypt");
        img.GetAttribute("src").Should().Be(MapEndpoints.ImageUrl(c, crypt.MapId, MapImageSize.Full));
        _changes.Should().BeEmpty("the first read is not news");
    }

    [Fact]
    public async Task An_empty_table_says_so()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, "Harbour", shown: true);
        using var user = pg.Session.RunAsUser(PlayerId);

        var cut = Render(c, canWrite: false);

        cut.Find(".table-map-empty").TextContent.Trim().Should().Be("No map is on the table.");
        cut.FindAll("button").Should().BeEmpty();
    }

    [Fact]
    public async Task Full_size_and_fit_switch()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, "Crypt", onTable: true);
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = Render(c, canWrite: false);
        cut.Find(".table-map-view").ClassList.Should().NotContain("full");

        cut.Find("button.table-map-size").TextContent.Trim().Should().Be("Full size");
        cut.Do(() => cut.Find("button.table-map-size").Click());

        cut.Find(".table-map-view").ClassList.Should().Contain("full");
        cut.Find("button.table-map-size").TextContent.Trim().Should().Be("Fit");
        cut.Do(() => cut.Find("button.table-map-size").Click());
        cut.Find(".table-map-view").ClassList.Should().NotContain("full");
    }

    [Fact]
    public async Task A_dm_gets_the_maps_with_on_table_boxes_and_a_link_to_the_maps_tab()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, "Harbour");
        await SeedAsync(c, "Crypt", onTable: true);
        using var user = pg.Session.RunAsUser(CoDmId);

        var cut = Render(c, canWrite: true);

        cut.FindAll(".table-map-item .map-name").Select(n => n.TextContent.Trim()).Should().Equal("Crypt", "Harbour");
        (Ticked(cut, "Crypt"), Ticked(cut, "Harbour")).Should().Be((true, false));
        Item(cut, "Harbour").QuerySelector("img")!.GetAttribute("src").Should().EndWith("/image?size=thumb");
        cut.Find("a.table-map-all").GetAttribute("href").Should().Be($"/campaigns/{c}?tab=Maps");
    }

    [Fact]
    public async Task Others_get_no_maps_to_choose_from_and_no_link()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, "Harbour", shown: true);
        using var user = pg.Session.RunAsUser(PlayerId);

        var cut = Render(c, canWrite: false);

        cut.FindAll(".table-map-item").Should().BeEmpty();
        cut.FindAll("input").Should().BeEmpty();
        cut.FindAll("a").Should().BeEmpty();
    }

    [Fact]
    public async Task Ticking_on_table_saves_and_shows_the_map_and_two_quick_ticks_are_both_saved()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, "Crypt");
        await SeedAsync(c, "Harbour");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, canWrite: true);
        var gate = _db.Hold();

        Tick(cut, "Crypt", true);
        Tick(cut, "Harbour", true);
        cut.FindAll("input[disabled]").Should().BeEmpty();
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => _live.Campaigns.Should().HaveCount(2), Wait);
        cut.WaitForAssertion(() => Shown(cut).Should().Be("Harbour"), Wait);
        (Ticked(cut, "Crypt"), Ticked(cut, "Harbour")).Should().Be((false, true));
        (await MapWorld.RowsAsync(pg, c)).Select(r => (r.Name, r.OnTable)).Should()
            .BeEquivalentTo([("Crypt", false), ("Harbour", true)]);

        Tick(cut, "Harbour", false);

        cut.WaitForAssertion(() => cut.Find(".table-map-empty").Should().NotBeNull(), Wait);
    }

    [Fact]
    public async Task A_refused_tick_puts_the_box_back_and_says_so()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, "Crypt");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, canWrite: true);
        await using (var db = pg.NewContext())
            await db.Campaigns.Where(x => x.Id == c)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.ArchivedAt, DateTime.UtcNow), Ct);

        Tick(cut, "Crypt", true);

        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be(CampaignMapsModel.ChangeRefusedText), Wait);
        Ticked(cut, "Crypt").Should().BeFalse();
    }

    [Fact]
    public async Task A_tick_in_a_look_only_view_tells_the_page()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, "Crypt");
        using var user = pg.Session.RunAsUser(OwnerId, readOnly: true);
        var cut = Render(c, canWrite: true);

        Tick(cut, "Crypt", true);

        cut.WaitForAssertion(() => _lookOnly.Should().Be(1), Wait);
        cut.WaitForAssertion(() => Ticked(cut, "Crypt").Should().BeFalse(), Wait);
    }

    [Fact]
    public async Task Show_older_appends_and_a_live_change_keeps_what_was_loaded()
    {
        var c = await CampaignAsync();
        await MapWorld.SeedAsync(pg, c, 30);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, canWrite: true);
        cut.FindAll(".table-map-item").Should().HaveCount(MapRepository.PageSize);

        cut.Do(() => cut.Find("button.map-older").Click());
        cut.WaitForAssertion(() => cut.FindAll(".table-map-item").Should().HaveCount(30), Wait);
        cut.FindAll("button.map-older").Should().BeEmpty();

        await ReloadAsync(cut);
        cut.FindAll(".table-map-item").Should().HaveCount(30);
    }

    [Fact]
    public async Task A_live_change_swaps_the_picture_and_reports_it_and_a_map_taken_off_leaves_the_empty_line()
    {
        var c = await CampaignAsync();
        var harbour = await SeedAsync(c, "Harbour", shown: true);
        var crypt = await SeedAsync(c, "Crypt", onTable: true);
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = Render(c, canWrite: false);

        await ReloadAsync(cut);
        _changes.Should().BeEmpty("nothing changed");

        await PutOnTableAsync(c, harbour.MapId);
        await ReloadAsync(cut);

        Shown(cut).Should().Be("Harbour");
        _changes.Should().Equal((crypt.MapId, harbour.MapId));

        await PutOnTableAsync(c, null);
        await ReloadAsync(cut);

        cut.Find(".table-map-empty").Should().NotBeNull();
        _changes[^1].Should().Be((harbour.MapId, (long?)null));
    }

    [Fact]
    public async Task A_picture_that_does_not_load_says_that_maps_are_not_available()
    {
        var c = await CampaignAsync();
        var harbour = await SeedAsync(c, "Harbour", shown: true);
        await SeedAsync(c, "Crypt", onTable: true);
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = Render(c, canWrite: false);

        // On the renderer's own thread: the panel may still draw once more, which gives the picture a new handler.
        await cut.InvokeAsync(() => cut.Find(".table-map-view img").TriggerEvent("onerror", new Microsoft.AspNetCore.Components.Web.ErrorEventArgs()));

        cut.WaitForAssertion(() => cut.Markup.Should().Contain(MapService.StoreDown));

        await PutOnTableAsync(c, harbour.MapId);
        await ReloadAsync(cut);
        cut.Markup.Should().NotContain(MapService.StoreDown, "the other map has not failed");
    }
}
