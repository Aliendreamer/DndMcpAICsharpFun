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
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using SkiaSharp;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Maps page over the real repository, service and row-level security; only the picture store is a double.</summary>
[Collection("postgres")]
public sealed partial class CampaignMapsPageTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private readonly FakeMapImageStore _store = new();
    private readonly FakeMapGenerator _generator = new(); // no image server unless a test sets one up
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

    private IRenderedComponent<CampaignMaps> RenderNow(long campaign, long user)
    {
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized($"user{user}");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, user.ToString()));
        _ctx.Services.AddLogging();
        var maps = new MapRepository(_db, TimeProvider.System, _live);
        _ctx.Services.AddSingleton(new CampaignRepository(_db, TimeProvider.System, pg.Gate, pg.Session, null, _live));
        _ctx.Services.AddSingleton(pg.Gate);
        _ctx.Services.AddSingleton(maps);
        _ctx.Services.AddSingleton<IMapService>(new MapService(
            _store, new MapImages(), maps, pg.Gate, pg.Session, NullLogger<MapService>.Instance));
        _ctx.Services.AddSingleton<DndMcpAICsharpFun.Features.Maps.Generation.IMapGenerator>(_generator);
        return _ctx.Render<CampaignMaps>(p => p.Add(c => c.Id, campaign));
    }

    private IRenderedComponent<CampaignMaps> Render(long campaign, long user)
    {
        var cut = RenderNow(campaign, user);
        cut.WaitForAssertion(
            () => (cut.FindAll(".map-card").Count > 0 || cut.FindAll(".map-empty").Count > 0).Should().BeTrue(), Wait);
        return cut;
    }

    private async Task<List<CampaignMap>> SeedAsync(long campaign, bool shown, params string[] names)
    {
        var rows = await MapWorld.SeedAsync(pg, campaign, names.Length, shown);
        await using var db = pg.NewContext();
        for (var i = 0; i < names.Length; i++)
        {
            rows[i].Name = names[i];
            await db.CampaignMaps.Where(m => m.Id == rows[i].Id)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.Name, names[i]), Ct);
        }
        return rows;
    }

    private static string[] Names(IRenderedComponent<CampaignMaps> cut) =>
        [.. cut.FindAll(".map-card .map-name").Select(n => n.TextContent.Trim())];

    private static AngleSharp.Dom.IElement Card(IRenderedComponent<CampaignMaps> cut, string name) =>
        cut.FindAll(".map-card").Single(c => c.QuerySelector(".map-name")?.TextContent.Trim() == name);

    private static void Press(IRenderedComponent<CampaignMaps> cut, string name, string button) =>
        Card(cut, name).QuerySelectorAll("button").Single(b => b.TextContent.Trim() == button).Click();

    private static void Tick(IRenderedComponent<CampaignMaps> cut, string name, string box, bool value) =>
        Card(cut, name).QuerySelector($"input.{box}")!.Change(value);

    private static bool Ticked(IRenderedComponent<CampaignMaps> cut, string name, string box) =>
        Card(cut, name).QuerySelector($"input.{box}")!.HasAttribute("checked");

    private static string? Typed(IRenderedComponent<CampaignMaps> cut, string selector) =>
        cut.Find(selector).GetAttribute("value");

    private static void Submit(IRenderedComponent<CampaignMaps> cut) => cut.Find("form.map-upload").Submit();

    private static void PickFile(IRenderedComponent<CampaignMaps> cut, byte[] bytes, string fileName) =>
        cut.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromBinary(bytes, fileName));

    private static Task ReloadAsync(IRenderedComponent<CampaignMaps> cut, CampaignPart? part = CampaignPart.Maps)
    {
        var live = cut.FindComponent<DndMcpAICsharpFun.CompanionUI.Components.LiveUpdates>().Instance;
        return cut.InvokeAsync(() => live.OnChanged.InvokeAsync(new DndMcpAICsharpFun.CompanionUI.Live.LiveChange(part, null)));
    }

    private static byte[] Png()
    {
        using var bitmap = new SKBitmap(8, 6);
        bitmap.Erase(SKColors.Teal);
        using var data = bitmap.Encode(SKEncodedImageFormat.Png, 90);
        return data.ToArray();
    }

    private sealed class BrowserFile(long size, Exception? broken = null) : IBrowserFile
    {
        public int Reads { get; private set; }
        public string Name => "harbour.png";
        public DateTimeOffset LastModified => default;
        public long Size => size;
        public string ContentType => "image/png";

        public Stream OpenReadStream(long maxAllowedSize = 512000, CancellationToken cancellationToken = default)
        {
            Reads++;
            throw broken ?? new InvalidOperationException("should not be read");
        }
    }

    private static Task PickAsync(IRenderedComponent<CampaignMaps> cut, IBrowserFile file)
    {
        var input = cut.FindComponent<InputFile>().Instance;
        return cut.InvokeAsync(() => input.OnChange.InvokeAsync(new InputFileChangeEventArgs([file])));
    }

    // ----- who sees what -----

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(CoDmId)]
    public async Task A_dm_gets_the_upload_form_and_every_maps_controls(long who)
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: false, "Old crypt");
        using var user = pg.Session.RunAsUser(who);

        var cut = Render(c, who);

        cut.FindAll("form.map-upload input").Should().HaveCount(2);
        Card(cut, "Old crypt").QuerySelectorAll("input[type=checkbox]").Should().HaveCount(2);
        Card(cut, "Old crypt").QuerySelectorAll("button").Select(b => b.TextContent.Trim()).Should()
            .Contain(["Rename", "Delete"]);
        var image = Card(cut, "Old crypt").QuerySelector("img")!;
        image.GetAttribute("alt").Should().Be("Old crypt");
        image.GetAttribute("loading").Should().Be("lazy");
        image.GetAttribute("src").Should().EndWith("/image?size=thumb");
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
    [InlineData(OwnerId, CampaignMapsModel.NoMapsUploadText)]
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
        cut.Markup.Should().Contain(CampaignDetailModel.ArchivedBanner);
        cut.FindAll("input").Should().BeEmpty();
        cut.FindAll("button").Should().ContainSingle().Which.ClassList.Should().Contain("map-thumb");
    }

    [Fact]
    public async Task Storage_that_is_not_set_up_says_so_and_offers_no_upload()
    {
        _store.IsConfigured = false;
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = Render(c, OwnerId);

        cut.Markup.Should().Contain(CampaignMapsModel.NoStorageText);
        cut.FindAll("form.map-upload").Should().BeEmpty();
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
    public async Task Someone_who_cannot_see_the_campaign_is_sent_away()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(StrangerId);

        var cut = RenderNow(c, StrangerId);

        cut.WaitForAssertion(
            () => _ctx.Services.GetRequiredService<NavigationManager>().Uri.Should().EndWith("/campaigns"), Wait);
    }

    // ----- upload -----

    [Fact]
    public async Task An_upload_is_listed_first_hidden_and_clears_the_form()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: false, "Harbour");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);
        var input = cut.FindComponent<InputFile>().Instance;
        cut.Find("input.map-name-input").Input("Old crypt");
        PickFile(cut, Png(), "scan-7.png");
        Typed(cut, "input.map-name-input").Should().Be("Old crypt", "a typed name is kept");

        Submit(cut);

        cut.WaitForAssertion(() => Names(cut).Should().Equal("Old crypt", "Harbour"), Wait);
        Ticked(cut, "Old crypt", "map-players").Should().BeFalse();
        Ticked(cut, "Old crypt", "map-ontable").Should().BeFalse();
        cut.WaitForAssertion(() => Typed(cut, "input.map-name-input").Should().Be(""), Wait);
        cut.FindComponent<InputFile>().Instance.Should().NotBeSameAs(input, "the browser keeps the file in the old input");

        Submit(cut);
        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be(MapRepository.NameMissing), Wait);
    }

    [Fact]
    public async Task An_empty_name_is_filled_from_the_file()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);

        PickFile(cut, Png(), "Bandit camp.v2.png");

        Typed(cut, "input.map-name-input").Should().Be("Bandit camp.v2");
    }

    [Fact]
    public async Task A_refused_upload_says_why_and_keeps_the_name()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);
        cut.Find("input.map-name-input").Input("Old crypt");
        PickFile(cut, [1, 2, 3, 4], "map.png");

        Submit(cut);

        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be(MapImages.NotAPicture), Wait);
        Typed(cut, "input.map-name-input").Should().Be("Old crypt");
        _store.Saved.Should().BeEmpty();
    }

    [Fact]
    public async Task No_file_is_a_sentence()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);
        cut.Find("input.map-name-input").Input("Old crypt");

        Submit(cut);

        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be(CampaignMapsModel.NoFileText), Wait);
    }

    [Fact]
    public async Task A_file_over_the_limit_is_refused_unread()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);
        var file = new BrowserFile(MapImages.MaxBytes + 1L);
        await PickAsync(cut, file);

        Submit(cut);

        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be(MapImages.TooManyBytes), Wait);
        file.Reads.Should().Be(0);
        Typed(cut, "input.map-name-input").Should().Be("harbour");
    }

    [Fact]
    public async Task A_broken_connection_while_reading_says_so_and_keeps_the_name()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);
        await PickAsync(cut, new BrowserFile(100, new IOException("gone")));

        Submit(cut);

        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be(CampaignMapsModel.ReadFileFailedText), Wait);
        Typed(cut, "input.map-name-input").Should().Be("harbour");
    }

    [Fact]
    public async Task Two_presses_on_upload_add_one_map_and_the_page_says_uploading_meanwhile()
    {
        var c = await CampaignAsync();
        var gate = new TaskCompletionSource();
        var saving = new TaskCompletionSource();
        _store.OnSave = () =>
        {
            saving.TrySetResult();
            return gate.Task;
        };
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);
        PickFile(cut, Png(), "crypt.png");

        Submit(cut);
        await saving.Task.WaitAsync(Wait, Ct);
        cut.Markup.Should().Contain(CampaignMapsModel.UploadingText);
        Submit(cut);
        gate.SetResult();

        cut.WaitForAssertion(() => Names(cut).Should().Equal("crypt"), Wait);
        cut.Markup.Should().NotContain(CampaignMapsModel.UploadingText);
        (await MapWorld.RowsAsync(pg, c)).Should().ContainSingle();
        _store.Saved.Should().ContainSingle();
    }

    [Fact]
    public async Task An_upload_in_a_look_only_view_is_refused_and_stores_nothing()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId, readOnly: true);
        var cut = Render(c, OwnerId);
        PickFile(cut, Png(), "crypt.png");

        Submit(cut);

        cut.WaitForAssertion(() => cut.Find(".look-only-bar").TextContent.Should().Contain(LookOnlyException.Text), Wait);
        _store.Calls.Should().BeEmpty();
    }

    // ----- the two boxes, rename, delete -----

    [Fact]
    public async Task On_table_ticks_players_and_unticking_players_takes_it_off()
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
        await using (var db = pg.NewContext())
            await db.Campaigns.Where(x => x.Id == c)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.ArchivedAt, DateTime.UtcNow), Ct);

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
    public async Task Rename_saves_the_new_name_and_a_bad_one_keeps_the_box_open()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: false, "Old crypt");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);

        Press(cut, "Old crypt", "Rename");
        cut.Find("input.map-rename-input").Input("  ");
        cut.Find("form.map-rename").Submit();
        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be(MapRepository.NameMissing), Wait);

        cut.Find("input.map-rename-input").Input("Deep crypt");
        cut.Find("form.map-rename").Submit();

        cut.WaitForAssertion(() => Names(cut).Should().Equal("Deep crypt"), Wait);
        cut.FindAll("form.map-rename").Should().BeEmpty();
    }

    [Fact]
    public async Task Delete_asks_first_and_then_removes_the_map_and_its_pictures()
    {
        var c = await CampaignAsync();
        var seeded = await SeedAsync(c, shown: false, "Doomed");
        _store.Put(new MapImageRef(c, seeded[0].ImageKey), DateTimeOffset.UtcNow);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);

        Press(cut, "Doomed", "Delete");
        cut.Markup.Should().Contain(CampaignMapsModel.DeleteConfirmText);
        Names(cut).Should().Equal("Doomed");

        Press(cut, "Doomed", "Confirm delete");

        cut.WaitForAssertion(() => cut.FindAll(".map-card").Should().BeEmpty(), Wait);
        _store.Stored.Should().BeEmpty();
    }

    // ----- paging and live updates -----

    private static string[] Numbered(int count) => [.. Enumerable.Range(0, count).Select(i => $"M{i:00}")];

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
            await db.CampaignMaps.Where(m => m.Id == seeded[2].Id).ExecuteDeleteAsync(Ct);
        await SeedAsync(c, shown: true, "New");
        await ReloadAsync(cut);

        Names(cut).Should().HaveCount(30);
        Names(cut)[0].Should().Be("New");
        Names(cut).Should().Contain("M00").And.NotContain("M02");
    }

    [Fact]
    public async Task A_live_change_keeps_the_typed_name_the_open_rename_and_the_large_picture()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: true, Numbered(24));
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId);
        // On the renderer's thread, so no render comes between finding an element of this long list and using it.
        await cut.InvokeAsync(() => cut.Find("input.map-name-input").Input("Half typed"));
        await cut.InvokeAsync(() => Press(cut, "M00", "Rename"));
        await cut.InvokeAsync(() => cut.Find("input.map-rename-input").Input("Half renamed"));
        await cut.InvokeAsync(() => cut.FindAll("button.map-thumb")[^1].Click());

        await SeedAsync(c, shown: true, "From the other DM");
        await ReloadAsync(cut);

        Names(cut)[0].Should().Be("From the other DM");
        Typed(cut, "input.map-name-input").Should().Be("Half typed");
        Typed(cut, "input.map-rename-input").Should().Be("Half renamed");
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
    public async Task The_large_picture_closes_when_its_map_is_gone()
    {
        var c = await CampaignAsync();
        var seeded = await SeedAsync(c, shown: true, "Old crypt", "Harbour");
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = Render(c, PlayerId);
        Card(cut, "Old crypt").QuerySelector("button.map-thumb")!.Click();

        await using (var db = pg.NewContext())
            await db.CampaignMaps.Where(m => m.Id == seeded[0].Id)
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

        await using (var db = pg.NewContext())
            await db.Campaigns.Where(x => x.Id == c)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.ArchivedAt, DateTime.UtcNow), Ct);
        await ReloadAsync(cut, CampaignPart.Members);

        Names(cut).Should().Equal("Secret");
        cut.FindAll("input").Should().BeEmpty();
        cut.Markup.Should().Contain(CampaignDetailModel.ArchivedBanner);
    }

    [Theory]
    [InlineData(CampaignPart.Members, "/campaigns?notice=closed")]
    [InlineData(CampaignPart.Deleted, "/campaigns?notice=deleted")]
    public async Task Losing_the_campaign_leaves_the_page(CampaignPart part, string target)
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = Render(c, PlayerId);

        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == c && m.UserId == PlayerId).ExecuteDeleteAsync(Ct);
        await ReloadAsync(cut, part);

        _ctx.Services.GetRequiredService<NavigationManager>().Uri.Should().EndWith(target);
    }
}
