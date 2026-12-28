using System.Security.Claims;

using AwesomeAssertions;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Pages;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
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

/// <summary>The library page over the real repository, service and row-level security; only the picture store is a double.</summary>
[Collection("postgres")]
public sealed partial class MapLibraryPageTests(PostgresFixture pg) : IAsyncLifetime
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

    private IRenderedComponent<MapLibrary> RenderNow(long user)
    {
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized($"user{user}");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, user.ToString()));
        _ctx.Services.AddLogging();
        var library = new MapLibraryRepository(_db, TimeProvider.System, _live);
        _ctx.Services.AddSingleton(library);
        _ctx.Services.AddSingleton<IMapService>(new MapService(
            _store, new MapImages(), library, pg.Session, NullLogger<MapService>.Instance));
        _ctx.Services.AddSingleton<DndMcpAICsharpFun.Features.Maps.Generation.IMapGenerator>(_generator);
        return _ctx.Render<MapLibrary>();
    }

    private IRenderedComponent<MapLibrary> Render(long user = OwnerId)
    {
        var cut = RenderNow(user);
        cut.WaitForAssertion(
            () => (cut.FindAll(".map-card").Count > 0 || cut.FindAll(".map-empty").Count > 0).Should().BeTrue(), Wait);
        return cut;
    }

    /// <summary>Maps with these names, oldest first.</summary>
    private async Task<List<LibraryMap>> SeedAsync(long owner, params string[] names)
    {
        var rows = names.Select(name => MapWorld.NewRow(owner, name)).ToList();
        await using var db = pg.NewContext();
        foreach (var row in rows)
        {
            db.LibraryMaps.Add(row);
            await db.SaveChangesAsync(Ct);
        }
        return rows;
    }

    private static string[] Names(IRenderedComponent<MapLibrary> cut) =>
        [.. cut.FindAll(".map-card .map-name").Select(n => n.TextContent.Trim())];

    private static AngleSharp.Dom.IElement Card(IRenderedComponent<MapLibrary> cut, string name) =>
        cut.FindAll(".map-card").Single(c => c.QuerySelector(".map-name")?.TextContent.Trim() == name);

    private static void Press(IRenderedComponent<MapLibrary> cut, string name, string button) =>
        cut.Do(() => Card(cut, name).QuerySelectorAll("button").Single(b => b.TextContent.Trim() == button).Click());

    private static string? Typed(IRenderedComponent<MapLibrary> cut, string selector) =>
        cut.Find(selector).GetAttribute("value");

    private static void Submit(IRenderedComponent<MapLibrary> cut) => cut.Do(() => cut.Find("form.map-upload").Submit());

    private static void PickFile(IRenderedComponent<MapLibrary> cut, byte[] bytes, string fileName) =>
        cut.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromBinary(bytes, fileName));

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

    private static Task PickAsync(IRenderedComponent<MapLibrary> cut, IBrowserFile file)
    {
        var input = cut.FindComponent<InputFile>().Instance;
        return cut.InvokeAsync(() => input.OnChange.InvokeAsync(new InputFileChangeEventArgs([file])));
    }

    // ----- whose maps -----

    [Fact]
    public async Task Someone_elses_maps_are_not_listed_also_when_a_campaign_shows_them()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await MapWorld.SeedAsync(pg, c, 1, shown: true);
        await SeedAsync(PlayerId, "<b>Harbour</b>");
        using var user = pg.Session.RunAsUser(PlayerId);

        var cut = Render(PlayerId);

        Names(cut).Should().Equal("<b>Harbour</b>");
        cut.FindAll("b").Should().BeEmpty("a name is text, never markup");
    }

    [Fact]
    public void Storage_that_is_not_set_up_says_so_and_offers_no_upload()
    {
        _store.IsConfigured = false;
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = Render();

        cut.Markup.Should().Contain(CampaignMapsModel.NoStorageText);
        cut.FindAll("form.map-upload").Should().BeEmpty();
        cut.Find(".map-empty").TextContent.Trim().Should().Be(MapLibraryText.NoMapsText);
    }

    // ----- upload -----

    [Fact]
    public void A_refused_upload_says_why_and_keeps_the_name()
    {
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render();
        cut.Do(() => cut.Find("input.map-name-input").Input("Old crypt"));
        PickFile(cut, [1, 2, 3, 4], "map.png");

        Submit(cut);

        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be(MapImages.NotAPicture), Wait);
        Typed(cut, "input.map-name-input").Should().Be("Old crypt");
        _store.Saved.Should().BeEmpty();
    }

    [Fact]
    public async Task A_file_over_the_limit_is_refused_unread()
    {
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render();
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
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render();
        await PickAsync(cut, new BrowserFile(100, new IOException("gone")));

        Submit(cut);

        cut.WaitForAssertion(
            () => cut.Find("[role=alert]").TextContent.Should().Be(MapLibraryText.ReadFileFailedText), Wait);
        Typed(cut, "input.map-name-input").Should().Be("harbour");
    }

    [Fact]
    public async Task Two_presses_on_upload_add_one_map_and_the_page_says_uploading_meanwhile()
    {
        var gate = new TaskCompletionSource();
        var saving = new TaskCompletionSource();
        _store.OnSave = () =>
        {
            saving.TrySetResult();
            return gate.Task;
        };
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render();
        PickFile(cut, Png(), "crypt.png");

        Submit(cut);
        await saving.Task.WaitAsync(Wait, Ct);
        cut.Markup.Should().Contain(MapLibraryText.UploadingText);
        Submit(cut);
        gate.SetResult();

        cut.WaitForAssertion(() => Names(cut).Should().Equal("crypt"), Wait);
        cut.Markup.Should().NotContain(MapLibraryText.UploadingText);
        (await MapWorld.LibraryRowsAsync(pg)).Should().ContainSingle();
        _store.Saved.Should().ContainSingle();
    }

    // ----- several at once -----

    private static void PickFiles(IRenderedComponent<MapLibrary> cut, params (string Name, byte[] Bytes)[] files) =>
        cut.FindComponent<InputFile>().UploadFiles(
            [.. files.Select(f => InputFileContent.CreateFromBinary(f.Bytes, f.Name))]);

    [Fact]
    public void Several_pictures_are_named_after_their_files_and_a_refused_one_does_not_stop_the_others()
    {
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render();
        cut.Do(() => cut.Find("input.map-name-input").Input("Typed before"));
        PickFiles(cut, ("Crypt 1.png", Png()), ("Crypt 2.png", [1, 2, 3, 4]), ("Crypt 3.png", Png()));

        Submit(cut);

        cut.WaitForAssertion(() => Names(cut).Should().Equal("Crypt 1", "Crypt 3"), Wait);
        cut.WaitForAssertion(
            () => cut.Find("[role=alert]").TextContent.Should().Contain("Crypt 2.png").And.Contain(MapImages.NotAPicture)
                .And.NotContain("Crypt 1").And.NotContain("Crypt 3"), Wait);
    }

    [Fact]
    public async Task A_library_that_gets_full_takes_what_fits_and_names_the_rest()
    {
        await MapWorld.LibraryAsync(pg, OwnerId, MapLibraryRepository.MaxPerUser - 1);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render();
        PickFiles(cut, ("a.png", Png()), ("b.png", Png()), ("c.png", Png()));

        Submit(cut);

        cut.WaitForAssertion(
            () => cut.Find("[role=alert]").TextContent.Should().Contain(MapLibraryRepository.TooMany), Wait);
        var added = (await MapWorld.LibraryRowsAsync(pg)).Select(r => r.Name).Intersect(["a", "b", "c"]).Single();
        string[] missing = [.. new[] { "a", "b", "c" }.Where(n => n != added).Select(n => $"{n}.png")];
        cut.Find("[role=alert]").TextContent.Should().ContainAll(missing).And.NotContain($"{added}.png");
    }

    [Fact]
    public async Task More_pictures_than_one_upload_takes_are_refused_unread()
    {
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render();
        BrowserFile[] files = [.. Enumerable.Range(0, MapLibraryText.MaxAtOnce + 1).Select(_ => new BrowserFile(100))];
        var input = cut.FindComponent<InputFile>().Instance;
        await cut.InvokeAsync(() => input.OnChange.InvokeAsync(new InputFileChangeEventArgs(files)));

        Submit(cut);

        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be(MapLibraryText.TooManyFilesText), Wait);
        files.Sum(f => f.Reads).Should().Be(0);
    }

    // ----- rename and delete -----

    [Fact]
    public async Task Rename_saves_the_new_name_and_a_bad_one_keeps_the_box_open()
    {
        await SeedAsync(OwnerId, "Old crypt");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render();

        Press(cut, "Old crypt", "Rename");
        cut.Do(() => cut.Find("input.map-rename-input").Input("  "));
        cut.Do(() => cut.Find("form.map-rename").Submit());
        cut.WaitForAssertion(
            () => cut.Find("[role=alert]").TextContent.Should().Be(MapLibraryRepository.NameMissing), Wait);

        cut.Do(() => cut.Find("input.map-rename-input").Input("Deep crypt"));
        cut.Do(() => cut.Find("form.map-rename").Submit());

        cut.WaitForAssertion(() => Names(cut).Should().Equal("Deep crypt"), Wait);
        cut.FindAll("form.map-rename").Should().BeEmpty();
    }

    [Fact]
    public async Task Delete_asks_first_and_then_removes_the_map_from_every_campaign_and_its_pictures()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var seeded = await SeedAsync(OwnerId, "Doomed");
        await MapWorld.LinkAsync(pg, c, seeded[0].Id, onTable: true);
        _store.Put(new MapImageRef(OwnerId, seeded[0].ImageKey), DateTimeOffset.UtcNow);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render();

        AskDelete(cut, "Doomed");
        cut.Markup.Should().Contain(MapLibraryText.DeleteConfirmText);
        Names(cut).Should().Equal("Doomed");

        Press(cut, "Doomed", "Confirm delete");

        cut.WaitForAssertion(() => cut.FindAll(".map-card").Should().BeEmpty(), Wait);
        _store.Stored.Should().BeEmpty();
        (await MapWorld.RowsAsync(pg, c)).Should().BeEmpty();
        _live.Campaigns.Should().ContainSingle();
    }

    // ----- where a map is used -----

    private async Task<long> CampaignNamedAsync(string name)
    {
        var id = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await using var db = pg.NewContext();
        await db.Campaigns.Where(x => x.Id == id).ExecuteUpdateAsync(s => s.SetProperty(x => x.Name, name), Ct);
        return id;
    }

    private static void AskDelete(IRenderedComponent<MapLibrary> cut, string name)
    {
        Press(cut, name, "Delete");
        cut.WaitForAssertion(
            () => Card(cut, name).QuerySelectorAll("button").Select(b => b.TextContent.Trim()).Should()
                .Contain("Confirm delete"),
            Wait);
    }

    [Fact]
    public async Task The_delete_question_names_the_campaigns_as_they_are_when_delete_is_pressed()
    {
        var maps = await SeedAsync(OwnerId, "Doomed");
        var gone = await CampaignNamedAsync("Left already");
        await MapWorld.LinkAsync(pg, gone, maps[0].Id);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render();

        await using (var db = pg.NewContext())
            await db.CampaignMaps.Where(m => m.CampaignId == gone).ExecuteDeleteAsync(Ct);
        await MapWorld.LinkAsync(pg, await CampaignNamedAsync("Wild Coast"), maps[0].Id);
        await MapWorld.LinkAsync(pg, await CampaignNamedAsync("Ash"), maps[0].Id);
        var gate = _db.Hold();
        Press(cut, "Doomed", "Delete");
        await cut.InvokeAsync(() => { });
        cut.Markup.Should().NotContain(MapLibraryText.DeleteConfirmText, "the campaigns are not read yet");
        gate.SetResult();

        cut.WaitForAssertion(
            () => Card(cut, "Doomed").TextContent.Should()
                .Contain("Delete this map for good? It also leaves: Ash, Wild Coast."),
            Wait);
        (await MapWorld.LibraryRowsAsync(pg)).Should().ContainSingle();
    }

    [Fact]
    public async Task Delete_asks_nothing_when_the_campaigns_cannot_be_read()
    {
        await SeedAsync(OwnerId, "Doomed");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render();
        _db.Fail();

        Press(cut, "Doomed", "Delete");

        cut.WaitForAssertion(
            () => cut.Find("[role=alert]").TextContent.Should().Be(CampaignDetailModel.FailureNotice), Wait);
        cut.Markup.Should().NotContain("Confirm delete");
    }

    [Fact]
    public async Task Delete_of_a_map_that_went_before_the_press_takes_its_card_away_and_says_so()
    {
        var maps = await SeedAsync(OwnerId, "Doomed");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render();
        await using (var db = pg.NewContext())
            await db.LibraryMaps.Where(m => m.Id == maps[0].Id).ExecuteDeleteAsync(Ct);

        Press(cut, "Doomed", "Delete");

        cut.WaitForAssertion(
            () => cut.Find("[role=alert]").TextContent.Should().Be(MapLibraryText.ChangeRefusedText), Wait);
        cut.FindAll(".map-card").Should().BeEmpty();
    }

    // ----- paging and the large picture -----

    private static string[] Numbered(int count) => [.. Enumerable.Range(0, count).Select(i => $"M{i:00}")];

    [Fact]
    public async Task A_later_read_keeps_the_open_rename_and_the_large_picture_of_the_oldest_map()
    {
        await SeedAsync(OwnerId, Numbered(24));
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render();
        // On the renderer's thread, so no render comes between finding an element of this long list and using it.
        await cut.InvokeAsync(() => Press(cut, "M00", "Rename"));
        await cut.InvokeAsync(() => cut.Find("input.map-rename-input").Input("Half renamed"));
        await cut.InvokeAsync(() => cut.FindAll("button.map-thumb")[^1].Click());

        // A 25th map pushes M00 off the first page.
        await cut.InvokeAsync(() => PickFile(cut, Png(), "new.png"));
        await cut.InvokeAsync(() => Submit(cut));

        cut.WaitForAssertion(() => Names(cut)[0].Should().Be("new"), Wait);
        Typed(cut, "input.map-rename-input").Should().Be("Half renamed");
        cut.Find(".map-dialog img").GetAttribute("alt").Should().Be("M00");
    }

    [Fact]
    public async Task The_large_picture_closes_when_its_map_is_gone()
    {
        var seeded = await SeedAsync(OwnerId, "Old crypt", "Harbour");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render();
        await cut.InvokeAsync(() => Card(cut, "Old crypt").QuerySelector("button.map-thumb")!.Click());
        await using (var db = pg.NewContext())
            await db.LibraryMaps.Where(m => m.Id == seeded[0].Id).ExecuteDeleteAsync(Ct);

        await cut.InvokeAsync(() => PickFile(cut, Png(), "new.png"));
        await cut.InvokeAsync(() => Submit(cut));

        cut.WaitForAssertion(() => Names(cut).Should().Equal("new", "Harbour"), Wait);
        cut.FindAll("[role=dialog]").Should().BeEmpty();
    }
}