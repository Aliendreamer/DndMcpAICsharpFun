using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Features.Maps.Generation;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Maps;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>Describing a map on the Maps page: the image model is a double the test ends by hand.</summary>
public sealed partial class CampaignMapsPageTests
{
    private const string Description = "flooded crypt with a broken altar";

    private static MapPicture Drawn(params byte[] full) => new(full.Length > 0 ? full : [1, 2, 3], [4], 8, 6);

    private IRenderedComponent<CampaignMaps> RenderDrawing(long campaign, long user = OwnerId)
    {
        _generator.Configured = true;
        return Render(campaign, user);
    }

    private static void Describe(IRenderedComponent<CampaignMaps> cut, string text = Description) =>
        cut.Find("textarea.map-draw-text").Input(text);

    private static void Create(IRenderedComponent<CampaignMaps> cut) => cut.Find("form.map-draw").Submit();

    private static AngleSharp.Dom.IElement DraftButton(IRenderedComponent<CampaignMaps> cut, string text) =>
        cut.FindAll(".map-draft button").Single(b => b.TextContent.Trim() == text);

    private static void Keep(IRenderedComponent<CampaignMaps> cut) => cut.Find("form.map-draft-form").Submit();

    // A press can be queued behind a render, so the drawing may start a moment later.
    private void WaitForDrawing(IRenderedComponent<CampaignMaps> cut, int drawing) =>
        cut.WaitForAssertion(() => _generator.Drawings.Count.Should().BeGreaterThan(drawing), Wait);

    private void End(IRenderedComponent<CampaignMaps> cut, MapDrawing result, int drawing = 0)
    {
        WaitForDrawing(cut, drawing);
        _generator.Drawings[drawing].Result.SetResult(result);
        cut.WaitForAssertion(
            () => cut.Find("form.map-draw button[type=submit]").HasAttribute("disabled").Should().BeFalse(), Wait);
    }

    private IRenderedComponent<CampaignMaps> WithPicture(long campaign)
    {
        var cut = RenderDrawing(campaign);
        Describe(cut);
        Create(cut);
        End(cut, Drawn());
        return cut;
    }

    [Theory]
    [InlineData(OwnerId, true)]
    [InlineData(CoDmId, true)]
    [InlineData(PlayerId, false)]
    [InlineData(ViewerId, false)]
    public async Task Only_the_dms_are_offered_a_drawing(long who, bool offered)
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(who);

        var cut = RenderDrawing(c, who);

        cut.FindAll("form.map-draw").Should().HaveCount(offered ? 1 : 0);
    }

    [Theory]
    [InlineData(false, true, false)]
    [InlineData(true, false, false)]
    [InlineData(true, true, true)]
    public async Task No_prompt_without_an_image_server_without_storage_or_when_archived(
        bool server, bool storage, bool archived)
    {
        _store.IsConfigured = storage;
        _generator.Configured = server;
        var c = await CampaignAsync(archived: archived);
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = Render(c, OwnerId);

        cut.FindAll("form.map-draw").Should().BeEmpty();
        cut.FindAll("form.map-upload").Should().HaveCount(storage && !archived ? 1 : 0);
    }

    [Fact]
    public async Task The_prompt_has_labelled_fields_with_their_defaults_and_says_what_it_costs()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = RenderDrawing(c);

        var form = cut.Find("form.map-draw");
        form.QuerySelectorAll("label > span").Select(s => s.TextContent.Trim()).Should()
            .Equal("Describe a map", "Type", "Place", "Light", "Shape");
        cut.Find("textarea.map-draw-text").GetAttribute("maxlength").Should().Be("500");
        cut.Find("textarea.map-draw-text").GetAttribute("rows").Should().Be("2");
        form.TextContent.Should().Contain(
            "Making a map unloads the chat model: chat answers wait about a minute until it is done.");

        Create(cut);

        _generator.Drawings.Single().Request.Should().Be(new MapRequest(
            "", MapKind.Dungeon, MapPlace.Underground, MapLight.Torchlight, MapShape.Square));
    }

    [Fact]
    public async Task Create_shows_the_drawing_card_and_then_the_picture()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDrawing(c);
        Describe(cut);

        Create(cut);

        var line = cut.Find(".map-list > .map-draft:first-child [role=status]");
        line.TextContent.Trim().Should().Be("Making the map… Chat answers wait until it is done.");
        DraftButton(cut, "Stop").HasAttribute("disabled").Should().BeFalse();
        cut.Find("form.map-draw button[type=submit]").HasAttribute("disabled").Should().BeTrue();
        Create(cut);
        _generator.Drawings.Should().ContainSingle("a second press is ignored");

        End(cut, Drawn());

        cut.Find(".map-draft img").GetAttribute("src").Should().Be("data:image/webp;base64,AQID");
        cut.Find("input.map-draft-name").GetAttribute("value").Should().Be("Dungeon map");
        cut.FindAll(".map-draft button").Select(b => b.TextContent.Trim()).Should()
            .Contain(["Keep", "Try again", "Discard"]);
        cut.FindAll(".map-draft [role=status]").Should().BeEmpty();
        (await MapWorld.RowsAsync(pg, c)).Should().BeEmpty("nothing is saved before Keep");
    }

    [Fact]
    public async Task The_drawn_picture_opens_large_and_gives_the_focus_back()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = WithPicture(c);

        cut.Find(".map-draft button.map-thumb").Click();
        cut.Find(".map-dialog img").GetAttribute("src").Should().Be("data:image/webp;base64,AQID");
        cut.Find("[role=dialog]").KeyDown("Escape");

        cut.FindAll("[role=dialog]").Should().BeEmpty();
        _ctx.JSInterop.VerifyFocusAsyncInvoke(calledTimes: 2);
    }

    [Fact]
    public async Task The_rest_of_the_page_works_while_a_map_is_drawn()
    {
        var c = await CampaignAsync();
        await SeedAsync(c, shown: false, "Old crypt");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDrawing(c);
        Create(cut);

        WaitForDrawing(cut, 0);
        // On the renderer's thread: a render between finding a field and using it would drop the event.
        await cut.InvokeAsync(() => Tick(cut, "Old crypt", "map-players", true));
        cut.WaitForAssertion(() => _live.Campaigns.Should().HaveCount(1), Wait);
        await cut.InvokeAsync(() => Press(cut, "Old crypt", "Rename"));
        cut.WaitForAssertion(() => cut.Find("input.map-rename-input"), Wait);
        await cut.InvokeAsync(() => cut.Find("input.map-rename-input").Input("Deep crypt"));
        await cut.InvokeAsync(() => cut.Find("form.map-rename").Submit());
        cut.WaitForAssertion(() => Names(cut).Should().Equal("Deep crypt"), Wait);
        PickFile(cut, Png(), "harbour.png");
        Submit(cut);
        cut.WaitForAssertion(() => Names(cut).Should().Equal("harbour", "Deep crypt"), Wait);

        cut.FindAll(".map-draft [role=status]").Should().ContainSingle();
    }

    [Fact]
    public async Task Stop_cancels_the_drawing_and_shows_no_picture_and_no_error()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDrawing(c);
        Create(cut);

        WaitForDrawing(cut, 0);
        await cut.InvokeAsync(() => DraftButton(cut, "Stop").Click());

        _generator.Drawings.Single().Token.IsCancellationRequested.Should().BeTrue();
        DraftButton(cut, "Stop").HasAttribute("disabled").Should().BeTrue();
        End(cut, new MapNotDrawn(MapGenerator.Stopped));
        cut.FindAll(".map-draft").Should().BeEmpty();
        cut.FindAll("[role=alert]").Should().BeEmpty();
    }

    [Fact]
    public async Task A_map_that_is_not_drawn_says_why()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDrawing(c);
        Create(cut);

        End(cut, new MapNotDrawn(MapGenerator.Busy));

        cut.Find("[role=alert]").TextContent.Should().Be(MapGenerator.Busy);
        cut.FindAll(".map-draft").Should().BeEmpty();
    }

    [Fact]
    public async Task Keep_saves_once_with_the_typed_name_as_generated_and_the_card_goes()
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
        var cut = WithPicture(c);
        cut.Find("input.map-draft-name").Input("The drowned altar");

        Keep(cut);
        await saving.Task.WaitAsync(Wait, Ct);
        foreach (var button in new[] { "Keep", "Try again", "Discard" })
            DraftButton(cut, button).HasAttribute("disabled").Should().BeTrue(button);
        Keep(cut);
        gate.SetResult();

        cut.WaitForAssertion(() => Names(cut).Should().Equal("The drowned altar"), Wait);
        cut.FindAll(".map-draft").Should().BeEmpty();
        var row = (await MapWorld.RowsAsync(pg, c)).Single();
        (row.Source, row.ShownToPlayers).Should().Be((MapSource.Generated, false));
        _store.Saved.Should().ContainSingle();
        cut.Find("textarea.map-draw-text").GetAttribute("value").Should().Be(Description);
    }

    [Fact]
    public async Task A_refused_keep_says_why_and_the_picture_stays()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = WithPicture(c);
        cut.Find("input.map-draft-name").Input("  ");

        Keep(cut);

        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be(MapRepository.NameMissing), Wait);
        cut.FindAll(".map-draft img").Should().ContainSingle();
        _store.Saved.Should().BeEmpty();
    }

    [Fact]
    public async Task Keep_in_a_look_only_view_shows_the_look_only_line()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId, readOnly: true);
        var cut = WithPicture(c);

        Keep(cut);

        cut.WaitForAssertion(() => cut.Find(".look-only-bar").TextContent.Should().Contain(LookOnlyException.Text), Wait);
        cut.FindAll(".map-draft img").Should().ContainSingle();
        _store.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task Try_again_draws_the_same_choices_and_keeps_the_typed_name()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDrawing(c);
        Describe(cut);
        cut.Find("select.map-draw-kind").Change(nameof(MapKind.Cave));
        cut.Find("select.map-draw-place").Change(nameof(MapPlace.Snow));
        cut.Find("select.map-draw-light").Change(nameof(MapLight.Moonlight));
        cut.Find("select.map-draw-shape").Change(nameof(MapShape.Wide));
        Create(cut);
        End(cut, Drawn());
        cut.Find("input.map-draft-name").GetAttribute("value").Should().Be("Cave map");
        cut.Find("input.map-draft-name").Input("Ice hole");
        Describe(cut, "something else");
        cut.Find("select.map-draw-kind").Change(nameof(MapKind.Town));

        DraftButton(cut, "Try again").Click();

        WaitForDrawing(cut, 1);
        cut.WaitForAssertion(() => cut.FindAll(".map-draft img").Should().BeEmpty(), Wait);
        _generator.Drawings[1].Request.Should().Be(new MapRequest(
            Description, MapKind.Cave, MapPlace.Snow, MapLight.Moonlight, MapShape.Wide));
        End(cut, Drawn(9), drawing: 1);
        cut.Find(".map-draft img").GetAttribute("src").Should().Be("data:image/webp;base64,CQ==");
        cut.Find("input.map-draft-name").GetAttribute("value").Should().Be("Ice hole");
    }

    [Fact]
    public async Task Discard_saves_nothing_and_the_description_stays()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = WithPicture(c);

        DraftButton(cut, "Discard").Click();

        cut.FindAll(".map-draft").Should().BeEmpty();
        cut.Find("textarea.map-draw-text").GetAttribute("value").Should().Be(Description);
        _store.Calls.Should().BeEmpty();
        (await MapWorld.RowsAsync(pg, c)).Should().BeEmpty();
    }

    [Fact]
    public async Task Leaving_the_page_cancels_and_a_late_picture_is_dropped()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDrawing(c);
        Create(cut);
        var drawing = _generator.Drawings.Single();

        await _ctx.DisposeComponentsAsync();

        drawing.Token.IsCancellationRequested.Should().BeTrue();
        drawing.Result.SetResult(Drawn());
        await _ctx.Renderer.Dispatcher.InvokeAsync(() => { });
        _ctx.Renderer.UnhandledException.IsCompleted.Should().BeFalse();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_lost_role_or_an_archived_campaign_cancels_and_removes_the_card(bool archive)
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(CoDmId);
        var cut = RenderDrawing(c, CoDmId);
        Create(cut);

        await using (var db = pg.NewContext())
        {
            if (archive)
                await db.Campaigns.Where(x => x.Id == c)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.ArchivedAt, DateTime.UtcNow), Ct);
            else
                await db.CampaignMembers.Where(m => m.CampaignId == c && m.UserId == CoDmId)
                    .ExecuteUpdateAsync(s => s.SetProperty(m => m.Role, CampaignRole.Player), Ct);
        }
        await ReloadAsync(cut, CampaignPart.Members);

        _generator.Drawings.Single().Token.IsCancellationRequested.Should().BeTrue();
        cut.FindAll(".map-draft").Should().BeEmpty();
        cut.FindAll("form.map-draw").Should().BeEmpty();
        _generator.Drawings.Single().Result.SetResult(Drawn());
        await cut.InvokeAsync(() => { });
        cut.FindAll(".map-draft").Should().BeEmpty();
    }

    [Fact]
    public async Task A_lost_role_forgets_a_drawn_picture()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(CoDmId);
        var cut = RenderDrawing(c, CoDmId);
        Create(cut);
        End(cut, Drawn());

        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == c && m.UserId == CoDmId)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.Role, CampaignRole.Player), Ct);
        await ReloadAsync(cut, CampaignPart.Members);
        cut.FindAll(".map-draft").Should().BeEmpty();

        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == c && m.UserId == CoDmId)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.Role, CampaignRole.CoDm), Ct);
        await ReloadAsync(cut, CampaignPart.Members);
        cut.FindAll("form.map-draw").Should().ContainSingle();
        cut.FindAll(".map-draft").Should().BeEmpty();
    }

    [Fact]
    public async Task A_live_change_keeps_the_card_the_typed_name_and_the_description()
    {
        var c = await CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = WithPicture(c);
        cut.Find("input.map-draft-name").Input("Half typed");

        await SeedAsync(c, shown: true, "From the other DM");
        await ReloadAsync(cut);

        Names(cut).Should().Equal("From the other DM");
        cut.Find(".map-draft img").GetAttribute("src").Should().Be("data:image/webp;base64,AQID");
        cut.Find("input.map-draft-name").GetAttribute("value").Should().Be("Half typed");
        cut.Find("textarea.map-draw-text").GetAttribute("value").Should().Be(Description);
    }
}
