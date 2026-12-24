using System.Security.Claims;

using AwesomeAssertions;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Members;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Tests.Encounters;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using NSubstitute;

using ZiggyCreatures.Caching.Fusion;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

using CampaignsPage = DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.Campaigns;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>
/// The campaign pages (members, invites, Game table) rendered over the real repositories, services and row-level security:
/// which panels and buttons each role gets.
/// </summary>
[Collection("postgres")]
public sealed class CampaignPageTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private readonly FusionCache _cache = new(new FusionCacheOptions());
    private readonly Combat.Live.RecordingAnnouncer _live = new();
    private FightHarness? _fight;
    private readonly FakeFightHp _fightHp = new();

    private GatedDbFactory _db = null!; // what the campaign pages read and write through
    private GatedDbFactory _sessionDb = null!; // the sessions alone, to hold back or break them

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _db = new GatedDbFactory(new TestDb(pg));
        _sessionDb = new GatedDbFactory(new TestDb(pg));
    }

    public async ValueTask DisposeAsync()
    {
        _ctx.Dispose(); // the page goes first, then the fight and the cache it talks to
        if (_fight is not null) await _fight.DisposeAsync();
        _cache.Dispose();
    }

    private void SignIn(long user)
    {
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized($"user{user}");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, user.ToString()));
    }

    private void RegisterRepositories()
    {
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        var db = _db;
        var campaigns = new CampaignRepository(db, TimeProvider.System, pg.Gate, pg.Session, null, _live);
        var heroes = new HeroRepository(db, TimeProvider.System, pg.Gate);
        _ctx.Services.AddSingleton(campaigns);
        _ctx.Services.AddSingleton(heroes);
        _ctx.Services.AddSingleton<IFightHeroHp>(_fightHp);
        _ctx.Services.AddSingleton(new NoteRepository(db, TimeProvider.System));
        _ctx.Services.AddSingleton(new HistoryRepository(db, TimeProvider.System, _live));
        _ctx.Services.AddSingleton(new DndMcpAICsharpFun.Features.Encounters.EncounterLibraryRepository(db, TimeProvider.System, _live));
        _ctx.Services.AddSingleton(new SessionRepository(_sessionDb, TimeProvider.System, pg.Gate, _live));
        _ctx.Services.AddSingleton(new SessionJournal(db, pg.Gate));
        _ctx.Services.AddSingleton(pg.Gate);
        _ctx.Services.AddSingleton(new CampaignMemberService(db, pg.Gate, _live));
        _ctx.Services.AddSingleton(TimeProvider.System);
        _ctx.Services.AddSingleton(pg.Session);
        _ctx.Services.AddSingleton(new RestRepository(
            db, PartyRestCardTests.Classes(), new FixedFeatureUses(), new CryptoRandomSource(), TimeProvider.System, _live));
        var maps = new MapRepository(db, TimeProvider.System, _live);
        _ctx.Services.AddSingleton(maps);
        var library = new MapLibraryRepository(db, TimeProvider.System, _live);
        _ctx.Services.AddSingleton(library);
        _ctx.Services.AddSingleton<IMapService>(new MapService(
            new FakeMapImageStore(), new MapImages(), library, pg.Session,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<MapService>.Instance));
        // No test gives a Bastion a facility, so the facility data is never asked.
        _ctx.Services.AddSingleton(new BastionService(
            new BastionRepository(db, TimeProvider.System, pg.Gate, _live), heroes, campaigns,
            Substitute.For<IBastionDataSource>(), TimeProvider.System, new CryptoRandomSource()));
    }

    private static string[] Tabs(IRenderedComponent<CampaignDetail> cut) =>
        [.. cut.FindAll("button.page-tab").Select(t => t.TextContent.Trim())];

    private IRenderedComponent<CampaignDetail> RenderDetail(long campaign, long user, string? address = null)
    {
        SignIn(user);
        RegisterRepositories();
        if (address is not null) _ctx.Services.GetRequiredService<NavigationManager>().NavigateTo(address);
        var cut = _ctx.Render<CampaignDetail>(p => p.Add(c => c.Id, campaign));
        cut.WaitForAssertion(() => cut.Find(".campaign-detail"), TimeSpan.FromSeconds(10));
        return cut;
    }

    [Fact]
    public async Task A_hero_card_follows_the_hit_points_of_the_running_fight()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var sheet = ComponentWorld.PlainSheet();
        (sheet.MaxHitPoints, sheet.CurrentHitPoints) = (30, 30);
        var hero = await ComponentWorld.HeroAsync(pg, c, PlayerId, "Mira", sheet);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDetail(c, OwnerId);
        cut.WaitForAssertion(() => cut.Find(".entity-card-stats").TextContent.Should().Contain("HP 30 / 30"), TimeSpan.FromSeconds(10));

        _fightHp.Hp[hero] = new FightHp(18, 30);
        var live = cut.FindComponent<DndMcpAICsharpFun.CompanionUI.Components.LiveUpdates>().Instance;
        await cut.InvokeAsync(() => live.OnChanged.InvokeAsync(
            new DndMcpAICsharpFun.CompanionUI.Live.LiveChange(DndMcpAICsharpFun.Features.Live.CampaignPart.Combat, null)));

        cut.WaitForAssertion(() => cut.Find(".entity-card-stats").TextContent.Should().Contain("HP 18 / 30"), TimeSpan.FromSeconds(10));
    }

    // ---- the Encounters tab ----

    [Theory]
    [InlineData(OwnerId, false, false, true)]
    [InlineData(CoDmId, false, false, true)]
    [InlineData(CoDmId, false, true, true)]
    [InlineData(PlayerId, false, false, false)]
    [InlineData(ViewerId, false, false, false)]
    [InlineData(StrangerId, true, false, false)]
    public async Task The_encounters_tab_and_its_link_are_for_the_owner_and_co_dms(long who, bool isPublic, bool archived, bool shown)
    {
        var c = await SeedCampaignAsync(pg, isPublic, archived);
        await CampaignEncounterAsync(c);
        using var user = pg.Session.RunAsUser(who);

        var cut = RenderDetail(c, who, CampaignDetailModel.TabHref(c, CampaignDetailModel.EncountersTab));

        Tabs(cut).Contains(CampaignDetailModel.EncountersTab).Should().Be(shown);
        if (shown)
            cut.WaitForAssertion(() => cut.Find(".camp-enc-name").TextContent.Should().Be("Ambush"), Wait);
        else
            cut.FindAll(".encounters-tab, .camp-enc-row").Should().BeEmpty();
    }

    [Fact]
    public async Task A_co_dm_who_becomes_a_player_loses_the_encounters_tab_and_its_content()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await CampaignEncounterAsync(c);
        using var user = pg.Session.RunAsUser(CoDmId);
        var cut = RenderDetail(c, CoDmId, CampaignDetailModel.TabHref(c, CampaignDetailModel.EncountersTab));
        cut.WaitForAssertion(() => cut.Find(".camp-enc-row"), Wait);

        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == c && m.UserId == CoDmId)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.Role, CampaignRole.Player), Ct);
        foreach (var live in cut.FindComponents<DndMcpAICsharpFun.CompanionUI.Components.LiveUpdates>().Select(l => l.Instance).ToList())
            await cut.InvokeAsync(() => live.OnChanged.InvokeAsync(new LiveChange(CampaignPart.Members, null)));

        cut.WaitForAssertion(() => cut.FindAll(".camp-enc-row, .encounters-tab").Should().BeEmpty(), Wait);
        Tabs(cut).Should().NotContain(CampaignDetailModel.EncountersTab);
    }

    // ---- party rest ----

    private static string[] PartyRestButtons(IRenderedComponent<CampaignDetail> cut) =>
        [.. cut.FindAll(".party-grid button").Select(b => b.TextContent.Trim()).Where(t => t == RestTexts.PartyTitle)];

    private async Task<long> RestingHeroAsync(long campaign, string name, bool open = false)
    {
        var sheet = ComponentWorld.PlainSheet();
        (sheet.MaxHitPoints, sheet.CurrentHitPoints) = (30, 10);
        var hero = await ComponentWorld.HeroAsync(pg, campaign, PlayerId, name, sheet);
        if (open) await SetShortRestAsync(hero, new OpenShortRest(DateTime.UtcNow, [], null));
        return hero;
    }

    private async Task SetShortRestAsync(long hero, OpenShortRest? rest)
    {
        await using var db = pg.NewContext();
        var row = await db.HeroStates.AsTracking().SingleAsync(s => s.HeroId == hero, Ct);
        row.ShortRest = rest;
        await db.SaveChangesAsync(Ct);
    }

    private static Task LiveAsync(IRenderedComponent<CampaignDetail> cut, CampaignPart part)
    {
        var live = cut.FindComponent<DndMcpAICsharpFun.CompanionUI.Components.LiveUpdates>().Instance;
        return cut.InvokeAsync(() => live.OnChanged.InvokeAsync(new LiveChange(part, null)));
    }

    [Theory]
    [InlineData(OwnerId, false, true)]
    [InlineData(CoDmId, false, true)]
    [InlineData(PlayerId, false, false)]
    [InlineData(ViewerId, false, false)]
    [InlineData(OwnerId, true, false)]
    public async Task The_party_rest_card_is_for_who_runs_a_live_campaign(long who, bool archived, bool shown)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: archived);
        await RestingHeroAsync(c, "Alda");
        using var user = pg.Session.RunAsUser(who);

        var cut = RenderDetail(c, who);

        cut.WaitForAssertion(() => cut.Find(".entity-card-name"), Wait);
        PartyRestButtons(cut).Should().HaveCount(shown ? 1 : 0);
    }

    [Fact]
    public async Task A_campaign_without_heroes_has_no_party_rest_card()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = RenderDetail(c, OwnerId);

        PartyRestButtons(cut).Should().BeEmpty();
    }

    [Fact]
    public async Task A_hero_card_says_its_short_rest_is_open_until_a_fight_closes_it()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await RestingHeroAsync(c, "Alda", open: true);
        using var user = pg.Session.RunAsUser(ViewerId);
        var cut = RenderDetail(c, ViewerId);
        cut.WaitForAssertion(
            () => cut.Find("a.entity-card .entity-card-meta").TextContent.Should().Be(RestTexts.OpenOnCard), Wait);

        await SetShortRestAsync(hero, null);
        await LiveAsync(cut, CampaignPart.Combat);

        cut.WaitForAssertion(() => cut.FindAll("a.entity-card .entity-card-meta").Should().BeEmpty(), Wait);
    }

    [Fact]
    public async Task A_live_change_keeps_the_open_party_rest_card_and_its_question()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await RestingHeroAsync(c, "Alda");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDetail(c, OwnerId);
        cut.WaitForAssertion(() => PartyRestButtons(cut).Should().HaveCount(1), Wait);
        Press(cut, RestTexts.PartyTitle);
        Press(cut, RestTexts.LongTitle);

        await RestingHeroAsync(c, "Bren");
        await LiveAsync(cut, CampaignPart.Party);

        cut.WaitForAssertion(() => cut.Find(".party-rest").TextContent.Should().Contain("Take a long rest with 2 heroes?"), Wait);
    }

    [Fact]
    public async Task A_party_short_rest_shows_on_the_hero_cards_at_once()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await RestingHeroAsync(c, "Alda");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDetail(c, OwnerId);
        cut.WaitForAssertion(() => PartyRestButtons(cut).Should().HaveCount(1), Wait);
        Press(cut, RestTexts.PartyTitle);

        Press(cut, RestTexts.ShortTitle);

        cut.WaitForAssertion(
            () => cut.Find("a.entity-card .entity-card-meta").TextContent.Should().Be(RestTexts.OpenOnCard), Wait);
        cut.WaitForAssertion(
            () => cut.FindAll(".party-rest-open li").Select(li => li.TextContent).Should().Equal("Alda"), Wait);
    }

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(ViewerId)]
    public async Task Everyone_in_the_campaign_has_its_maps_tab(long who)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(who);
        var cut = RenderDetail(c, who);
        cut.FindAll(".maps-tab").Should().BeEmpty("nothing is read before the tab is opened");

        OpenTab(cut, CampaignDetailModel.MapsTab);

        cut.WaitForAssertion(() => cut.Find(".maps-tab .map-empty"), TimeSpan.FromSeconds(10));
        cut.FindAll(".party-grid").Should().BeEmpty();
        cut.FindAll(".campaign-tab").Should().ContainSingle("no other tab is drawn under the maps");
    }

    [Fact]
    public async Task A_link_opens_the_maps_tab_at_once()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(ViewerId);

        var cut = RenderDetail(c, ViewerId, CampaignDetailModel.TabHref(c, CampaignDetailModel.MapsTab));

        cut.WaitForAssertion(() => cut.Find(".maps-tab .map-empty"), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task The_owner_adds_a_library_map_on_the_maps_tab()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await SeedOwnerAccountAsync(); // a library map belongs to a user
        await using (var db = pg.NewContext())
        {
            db.LibraryMaps.Add(Maps.MapWorld.NewRow(OwnerId, "Old crypt"));
            await db.SaveChangesAsync(Ct);
        }
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDetail(c, OwnerId, CampaignDetailModel.TabHref(c, CampaignDetailModel.MapsTab));
        cut.WaitForAssertion(() => cut.Find(".maps-tab .map-empty"), TimeSpan.FromSeconds(10));

        cut.Do(() => cut.FindAll(".maps-tab button").Single(b => b.TextContent.Trim() == "+ Add map").Click());
        cut.WaitForAssertion(() => cut.Find(".map-picker .map-card button"), TimeSpan.FromSeconds(10));
        cut.Do(() => cut.Find(".map-picker .map-card button").Click());
        cut.WaitForAssertion(() => cut.Find(".map-picker .map-added"), TimeSpan.FromSeconds(10));
        Press(cut, "Done");

        cut.WaitForAssertion(
            () => cut.FindAll(".maps-tab .map-card .map-name").Select(n => n.TextContent.Trim()).Should().Equal("Old crypt"), Wait);
    }

    private static void OpenMembers(IRenderedComponent<CampaignDetail> cut)
    {
        cut.Do(() => cut.FindAll("button.page-tab").Single(t => t.TextContent.Trim() == CampaignDetailModel.MembersTab).Click());
        cut.WaitForAssertion(() => cut.Find(".members-tab"), TimeSpan.FromSeconds(10));
    }

    private static AngleSharp.Dom.IElement MemberRow(IRenderedComponent<CampaignDetail> cut, string roleLabel) =>
        cut.FindAll("li.member-row").Single(r => r.QuerySelector(".role-chip")!.TextContent.Trim() == roleLabel);

    /// <summary>The invite list names the campaign's owner, so their account has to exist.</summary>
    private async Task SeedOwnerAccountAsync()
    {
        await using var db = pg.NewContext();
        db.Users.Add(new User(OwnerId, "Gale"));
        await db.SaveChangesAsync(Ct);
    }

    private async Task<CampaignRole> RoleOfAsync(long campaign, long user)
    {
        await using var db = pg.NewContext();
        return await db.CampaignMembers.Where(m => m.CampaignId == campaign && m.UserId == user).Select(m => m.Role).SingleAsync(Ct);
    }

    private async Task<MembershipStatus?> StatusOfAsync(long campaign, long user)
    {
        await using var db = pg.NewContext();
        return await db.CampaignMembers.Where(m => m.CampaignId == campaign && m.UserId == user)
            .Select(m => (MembershipStatus?)m.Status).SingleOrDefaultAsync(Ct);
    }

    // ---- campaign members ----

    [Fact]
    public async Task The_owner_sees_the_invite_form_and_every_member_with_role_and_remove_controls_except_their_own_row()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = RenderDetail(c, OwnerId);
        OpenMembers(cut);

        cut.FindAll(".invite-form input[type=email]").Should().ContainSingle();
        cut.FindAll(".invite-form button").Should().ContainSingle(b => b.TextContent == "Invite");
        cut.FindAll("li.member-row").Should().HaveCount(4);
        MemberRow(cut, "Owner").QuerySelectorAll("select, button").Should().BeEmpty();
        foreach (var role in new[] { "Co-DM", "Player", "Viewer" })
        {
            var row = MemberRow(cut, role);
            row.QuerySelectorAll("select").Should().ContainSingle();
            row.QuerySelectorAll("button").Should().ContainSingle(b => b.TextContent == "Remove");
        }
    }

    [Fact]
    public async Task The_owner_changing_a_role_saves_it()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDetail(c, OwnerId);
        OpenMembers(cut);

        cut.Do(() => MemberRow(cut, "Player").QuerySelector("select")!.Change(nameof(CampaignRole.Viewer)));

        // The list is read again after the save: the Player row is gone and the former Player is a second Viewer.
        cut.WaitForAssertion(() => cut.FindAll("li.member-row .role-chip").Count(r => r.TextContent.Trim() == "Viewer").Should().Be(2), TimeSpan.FromSeconds(10));
        (await RoleOfAsync(c, PlayerId)).Should().Be(CampaignRole.Viewer);
    }

    [Fact]
    public async Task The_note_boxes_stop_at_the_repository_limits()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        await new NoteRepository(new TestDb(pg), TimeProvider.System).CreateAsync(OwnerId, c, "t", "c");
        var cut = RenderDetail(c, OwnerId);
        cut.Do(() => cut.FindAll("button.page-tab").Single(t => t.TextContent.Trim() == CampaignDetailModel.NotesTab).Click());
        cut.WaitForAssertion(() => cut.Find(".note-card button.note-edit"), TimeSpan.FromSeconds(10));

        cut.Do(() => cut.Find(".note-card button.note-edit").Click());
        cut.Do(() => cut.FindAll("button").Single(b => b.TextContent.Trim() == "+ Add Note").Click());

        cut.FindAll("textarea").Select(t => t.GetAttribute("maxlength")).Should()
            .Equal($"{HistoryRepository.BodyMax}", $"{HistoryRepository.BodyMax}");
        cut.FindAll("input[placeholder=Title]").Select(t => t.GetAttribute("maxlength")).Should()
            .Equal($"{HistoryRepository.TitleMax}", $"{HistoryRepository.TitleMax}");
    }

    [Fact]
    public async Task The_owner_removing_a_member_asks_first_and_then_removes_them()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDetail(c, OwnerId);
        OpenMembers(cut);

        cut.Do(() => MemberRow(cut, "Viewer").QuerySelectorAll("button").Single(b => b.TextContent == "Remove").Click());
        cut.WaitForAssertion(() => MemberRow(cut, "Viewer").QuerySelectorAll("button").Should().Contain(b => b.TextContent == "Confirm remove"), TimeSpan.FromSeconds(10));
        (await StatusOfAsync(c, ViewerId)).Should().Be(MembershipStatus.Accepted, "nothing is removed before the question is answered");

        cut.Do(() => MemberRow(cut, "Viewer").QuerySelectorAll("button").Single(b => b.TextContent == "Confirm remove").Click());

        cut.WaitForAssertion(() => cut.FindAll("li.member-row").Should().HaveCount(3), TimeSpan.FromSeconds(10));
        (await StatusOfAsync(c, ViewerId)).Should().BeNull();
    }

    [Fact]
    public async Task A_co_dm_sees_the_member_list_but_has_no_way_to_change_it()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(CoDmId);

        var cut = RenderDetail(c, CoDmId);
        OpenMembers(cut);

        cut.FindAll("li.member-row").Should().HaveCount(4);
        cut.Find("ul.member-list").QuerySelectorAll("select, button").Should().BeEmpty();
        cut.FindAll(".invite-form").Should().BeEmpty();
    }

    [Fact]
    public async Task An_archived_campaign_gives_the_owner_no_invite_form_and_no_member_controls()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: true);
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = RenderDetail(c, OwnerId);
        OpenMembers(cut);

        cut.FindAll("li.member-row").Should().HaveCount(4);
        cut.FindAll(".invite-form").Should().BeEmpty();
        cut.Find("ul.member-list").QuerySelectorAll("select, button").Should().BeEmpty();
    }

    [Theory]
    [InlineData(PlayerId, false)]
    [InlineData(ViewerId, false)]
    [InlineData(StrangerId, true)]
    public async Task A_player_a_viewer_and_a_public_visitor_have_no_members_tab(long who, bool isPublic)
    {
        var c = await SeedCampaignAsync(pg, isPublic, archived: false);
        using var user = pg.Session.RunAsUser(who);

        var cut = RenderDetail(c, who);

        Tabs(cut).Should().Contain(CampaignDetailModel.PartyTab, "the page is loaded and has its tabs");
        Tabs(cut).Should().NotContain(CampaignDetailModel.MembersTab);
        cut.FindAll("li.member-row").Should().BeEmpty();
        cut.FindAll(".invite-form").Should().BeEmpty();
    }

    [Fact]
    public async Task The_owner_has_history_between_party_and_notes_and_the_notes_are_private_with_a_hint_and_no_visibility_select()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = RenderDetail(c, OwnerId);

        Tabs(cut).Take(4).Should().Equal(
            CampaignDetailModel.PartyTab, CampaignDetailModel.SessionsTab, CampaignDetailModel.HistoryTab,
            CampaignDetailModel.NotesTab);
        cut.Do(() => cut.FindAll("button.page-tab").Single(t => t.TextContent.Trim() == CampaignDetailModel.NotesTab).Click());
        cut.WaitForAssertion(() => cut.Markup.Should().Contain(CampaignDetailModel.NotesHintText), TimeSpan.FromSeconds(10));
        cut.FindAll("select").Should().BeEmpty();
        cut.Markup.Should().NotContain("Visible to");
    }

    [Theory]
    [InlineData(ViewerId, false)]
    [InlineData(StrangerId, true)]
    public async Task A_viewer_and_a_public_visitor_read_history_and_have_no_notes_tab(long who, bool isPublic)
    {
        var c = await SeedCampaignAsync(pg, isPublic, archived: false);
        using var user = pg.Session.RunAsUser(who);

        var cut = RenderDetail(c, who);

        Tabs(cut).Should().Contain(CampaignDetailModel.HistoryTab).And.NotContain(CampaignDetailModel.NotesTab);
        cut.Do(() => cut.FindAll("button.page-tab").Single(t => t.TextContent.Trim() == CampaignDetailModel.HistoryTab).Click());
        cut.WaitForAssertion(() => cut.Find(".history-tab"), TimeSpan.FromSeconds(10));
        cut.FindAll("button").Where(b => b.TextContent.Trim() == CampaignDetailModel.AddHistoryText).Should().BeEmpty();
    }

    [Fact]
    public async Task An_archived_campaign_shows_history_without_the_add_button()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: true);
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = RenderDetail(c, OwnerId);
        cut.Do(() => cut.FindAll("button.page-tab").Single(t => t.TextContent.Trim() == CampaignDetailModel.HistoryTab).Click());

        cut.WaitForAssertion(() => cut.Find(".history-tab"), TimeSpan.FromSeconds(10));
        cut.FindAll("button").Where(b => b.TextContent.Trim() == CampaignDetailModel.AddHistoryText).Should().BeEmpty();
    }

    [Fact]
    public async Task The_history_add_form_keeps_its_text_across_a_tab_switch()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDetail(c, OwnerId);
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        void Open(string tab) => cut.Do(() => cut.FindAll("button.page-tab").Single(t => t.TextContent.Trim() == tab).Click());
        Open(CampaignDetailModel.HistoryTab);
        cut.WaitForAssertion(
            () => cut.FindAll("button").Single(b => b.TextContent.Trim() == CampaignDetailModel.AddHistoryText), TimeSpan.FromSeconds(10));
        cut.Do(() => cut.FindAll("button").Single(b => b.TextContent.Trim() == CampaignDetailModel.AddHistoryText).Click());
        cut.WaitForAssertion(() => cut.Find(".add-history-form"), TimeSpan.FromSeconds(10));
        // The page may still re-render after opening: an element found before that is stale, so typing is tried again.
        cut.WaitForAssertion(() => cut.Find(".add-history-form input[placeholder=Title]").Input("Session 7"), TimeSpan.FromSeconds(10));
        cut.WaitForAssertion(() => cut.Find(".add-history-form textarea").Input("The bridge fell."), TimeSpan.FromSeconds(10));

        Open(CampaignDetailModel.PartyTab);
        Open(CampaignDetailModel.HistoryTab);

        cut.WaitForAssertion(() => cut.Find(".add-history-form"), TimeSpan.FromSeconds(5));
        cut.Find(".add-history-form input[placeholder=Title]").GetAttribute("value").Should().Be("Session 7");
        cut.Find(".add-history-form textarea").GetAttribute("value").Should().Be("The bridge fell.");
    }

    // ---- sessions ----

    /// <summary>A session names who started it, so their account has to exist.</summary>
    private async Task SeedUserAsync(long id)
    {
        await using var db = pg.NewContext();
        db.Users.Add(new User(id, $"user{id}"));
        await db.SaveChangesAsync(Ct);
    }

    private async Task<int> SessionsAsync()
    {
        await using var db = pg.NewContext();
        return await db.CampaignSessions.CountAsync(Ct);
    }

    private IReadOnlyList<string> Navigations() =>
        [.. ((BunitNavigationManager)_ctx.Services.GetRequiredService<NavigationManager>()).History.Select(h => h.Uri)];

    private static AngleSharp.Dom.IElement? RunButton(IRenderedComponent<CampaignDetail> cut) =>
        cut.FindAll(".run-session button").SingleOrDefault(b => b.TextContent.Trim() == SessionText.Run);

    private static Task ChangedAsync(IRenderedComponent<CampaignDetail> cut, DndMcpAICsharpFun.Features.Live.CampaignPart part)
    {
        var live = cut.FindComponent<DndMcpAICsharpFun.CompanionUI.Components.LiveUpdates>().Instance;
        return cut.InvokeAsync(() => live.OnChanged.InvokeAsync(new DndMcpAICsharpFun.CompanionUI.Live.LiveChange(part, null)));
    }

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(ViewerId)]
    public async Task A_link_opens_the_sessions_tab_and_a_live_change_reads_it_again(long who)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await SeedOwnerAccountAsync();
        using var user = pg.Session.RunAsUser(who);

        var cut = RenderDetail(c, who, CampaignDetailModel.TabHref(c, CampaignDetailModel.SessionsTab));

        cut.WaitForAssertion(() => cut.Find(".sessions-tab").TextContent.Should().Contain(SessionText.Empty), Wait);
        Tabs(cut)[1].Should().Be(CampaignDetailModel.SessionsTab);
        using (pg.Session.RunAsUser(OwnerId))
            await new SessionRepository(new TestDb(pg), TimeProvider.System, pg.Gate).RunAsync(OwnerId, c, Ct);
        await ChangedAsync(cut, DndMcpAICsharpFun.Features.Live.CampaignPart.Sessions);

        cut.WaitForAssertion(() => cut.Find(".session-open").TextContent.Trim().Should().Be("Session 1"), Wait);
    }

    [Fact]
    public async Task A_link_in_a_journal_opens_that_tab_of_the_page()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await SeedOwnerAccountAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        await new SessionRepository(new TestDb(pg), TimeProvider.System, pg.Gate).RunAsync(OwnerId, c, Ct);
        await new HistoryRepository(new TestDb(pg), TimeProvider.System)
            .AddAsync(OwnerId, c, "Met the duke", new DateOnly(2026, 1, 1), "b");
        var cut = RenderDetail(c, OwnerId, CampaignDetailModel.TabHref(c, CampaignDetailModel.SessionsTab));
        cut.WaitForAssertion(() => cut.Find(".session-open"), Wait);
        await cut.InvokeAsync(() => cut.Find(".session-open").Click());
        cut.WaitForAssertion(() => cut.Find(".journal-link"), Wait);

        await cut.InvokeAsync(() => cut.Find(".journal-link").Click());
        cut.WaitForAssertion(() => cut.Find(".history-tab"), Wait);

        OpenTab(cut, CampaignDetailModel.SessionsTab);
        cut.WaitForAssertion(() => cut.Find(".journal-link"), Wait);
    }

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(CoDmId)]
    public async Task Run_session_starts_one_session_and_goes_to_the_table_once(long dm)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await SeedUserAsync(dm);
        using var user = pg.Session.RunAsUser(dm);
        var cut = RenderDetail(c, dm);
        var before = Navigations().Count;

        var gate = _sessionDb.Hold();
        await cut.InvokeAsync(() => RunButton(cut)!.Click());
        await cut.InvokeAsync(() => RunButton(cut)!.Click());
        _sessionDb.Before = null;
        await cut.InvokeAsync(() => gate.SetResult());

        cut.WaitForAssertion(() => Navigations().Count.Should().Be(before + 1), Wait);
        Navigations()[0].Should().EndWith($"/campaigns/{c}/table");
        await cut.InvokeAsync(() => { });
        (await SessionsAsync()).Should().Be(1);
        Navigations().Should().HaveCount(before + 1);
    }

    [Theory]
    [InlineData(PlayerId, false, false)]
    [InlineData(ViewerId, false, false)]
    [InlineData(OwnerId, true, false)]
    [InlineData(OwnerId, false, true)]
    public async Task Run_session_is_a_plain_link_for_others_in_an_archived_campaign_and_in_a_look_only_view(
        long who, bool archived, bool lookOnly)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived);
        using var user = pg.Session.RunAsUser(who, readOnly: lookOnly);

        var cut = RenderDetail(c, who);

        RunButton(cut).Should().BeNull();
        cut.Find(".run-session a.button").GetAttribute("href").Should().Be($"/campaigns/{c}/table");
    }

    [Fact]
    public async Task A_session_that_cannot_start_says_so_and_still_offers_the_table()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await SeedOwnerAccountAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDetail(c, OwnerId);
        var before = Navigations().Count;

        _sessionDb.Fail();
        await cut.InvokeAsync(() => RunButton(cut)!.Click());

        cut.WaitForAssertion(() => cut.Find(".run-session .error").TextContent.Should().Be(SessionText.RunFailed), Wait);
        cut.Find(".run-session a").GetAttribute("href").Should().Be($"/campaigns/{c}/table");
        Navigations().Should().HaveCount(before);
        (await SessionsAsync()).Should().Be(0);
    }

    [Fact]
    public async Task A_note_goes_into_the_open_session_unless_none_is_picked_and_can_be_moved()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await SeedOwnerAccountAsync();
        var session = await RunSessionAsync(c);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = OpenAddNote(c, OwnerId, "Linked");
        string Picked() => cut.Find(".session-select select").GetAttribute("value") ?? "";
        async Task<long?> SessionOfAsync(string title)
        {
            await using var db = pg.NewContext();
            return (await db.Notes.SingleAsync(n => n.Title == title, Ct)).SessionId;
        }

        Picked().Should().Be($"{session.Id}");
        Press(cut, "Save");
        cut.WaitForAssertion(() => cut.FindAll(".add-note-form").Should().BeEmpty(), Wait);
        (await SessionOfAsync("Linked")).Should().Be(session.Id);

        Press(cut, "+ Add Note");
        cut.Do(() => cut.Find(".add-note-form input").Change("Loose"));
        cut.Do(() => cut.Find(".session-select select").Change(""));
        Press(cut, "Save");
        cut.WaitForAssertion(() => cut.FindAll(".add-note-form").Should().BeEmpty(), Wait);
        (await SessionOfAsync("Loose")).Should().BeNull();

        cut.Do(() => cut.Find("button[aria-label='Edit Loose']").Click());
        Picked().Should().BeEmpty();
        cut.Do(() => cut.Find(".session-select select").Change($"{session.Id}"));
        Press(cut, "Save");
        cut.WaitForAssertion(() => cut.FindAll(".session-select").Should().BeEmpty(), Wait);
        (await SessionOfAsync("Loose")).Should().Be(session.Id);
    }

    // ---- the session on the Game table ----

    private async Task<SessionView> RunSessionAsync(long campaign, string title = "")
    {
        using var user = pg.Session.RunAsUser(OwnerId);
        var sessions = new SessionRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        var session = (await sessions.RunAsync(OwnerId, campaign, Ct))!;
        if (title.Length > 0) await sessions.RenameAsync(campaign, session.Id, title, Ct);
        return session;
    }

    private async Task<DateTime?> EndOfAsync(long session)
    {
        await using var db = pg.NewContext();
        return await db.CampaignSessions.Where(s => s.Id == session).Select(s => s.EndedAt).SingleAsync(Ct);
    }

    private static Task PressTextAsync(IRenderedComponent<CampaignTable> cut, string selector, string text) =>
        cut.InvokeAsync(() => cut.FindAll(selector).Single(b => b.TextContent.Trim() == text).Click());

    [Theory]
    [InlineData(OwnerId, true)]
    [InlineData(CoDmId, true)]
    [InlineData(PlayerId, false)]
    [InlineData(ViewerId, false)]
    public async Task The_table_names_the_open_session_for_everyone_and_only_dms_can_end_it(long who, bool dm)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await SeedOwnerAccountAsync();
        await RunSessionAsync(c, "The broken bridge");
        using var user = pg.Session.RunAsUser(who);

        var cut = await RenderTableAsync(c, who);

        cut.WaitForAssertion(
            () => cut.Find(".table-session-name").TextContent.Should().Be("Session 1 · The broken bridge"), Wait);
        cut.FindAll(".table-session button").Select(b => b.TextContent.Trim())
            .Should().Equal(dm ? [SessionText.End] : []);
    }

    [Fact]
    public async Task End_session_asks_first_and_then_the_line_is_gone()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await SeedOwnerAccountAsync();
        var session = await RunSessionAsync(c);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderTableAsync(c, OwnerId);
        cut.WaitForAssertion(() => cut.Find(".table-session-name"), Wait);

        await PressTextAsync(cut, ".table-session button", SessionText.End);
        cut.Find(".table-session").TextContent.Should().Contain(SessionText.EndConfirm);
        (await EndOfAsync(session.Id)).Should().BeNull();
        await PressTextAsync(cut, ".table-session button.btn--danger", SessionText.End);

        cut.WaitForAssertion(() => cut.FindAll(".table-session-name").Should().BeEmpty(), Wait);
        (await EndOfAsync(session.Id)).Should().NotBeNull();
    }

    [Fact]
    public async Task The_table_reads_its_session_line_again_on_a_live_change()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await SeedOwnerAccountAsync();
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = await RenderTableAsync(c, PlayerId);
        cut.FindAll(".table-session-name").Should().BeEmpty();

        await RunSessionAsync(c);
        await ChangedAsync(cut, DndMcpAICsharpFun.Features.Live.CampaignPart.Sessions);

        cut.WaitForAssertion(() => cut.Find(".table-session-name").TextContent.Should().Be("Session 1"), Wait);
    }

    private async Task<long> CampaignEncounterAsync(long campaign)
    {
        await using var db = pg.NewContext();
        var row = new CampaignEncounter
        {
            CampaignId = campaign, Name = "Ambush", AddedAt = DateTime.UtcNow, Rated = Difficulty.Hard,
            Monsters = [new EncounterMonster("mm.goblin", "Goblin", 2, 0.25, 50)],
        };
        db.CampaignEncounters.Add(row);
        await db.SaveChangesAsync(Ct);
        return row.Id;
    }

    private async Task<int> LinksAsync()
    {
        await using var db = pg.NewContext();
        return await db.CampaignSessionEncounters.CountAsync(Ct);
    }

    private async Task<int> FightersAsync()
    {
        await using var db = pg.NewContext();
        return await db.Combatants.CountAsync(Ct);
    }

    private static string[] StartNames(IRenderedComponent<CampaignTable> cut) =>
        [.. cut.FindAll(".table-fight .start-enc-name").Select(n => n.TextContent.Trim())];

    /// <summary>Presses "Start fight" and waits until the fight is on the page.</summary>
    private static void StartFight(IRenderedComponent<CampaignTable> cut)
    {
        cut.WaitForAssertion(() => cut.Find(".start-enc-row button"), Wait);
        cut.Do(() => cut.Find(".start-enc-row button").Click());
        cut.WaitForAssertion(() => cut.FindAll(".combatant").Should().HaveCount(2), Wait);
    }

    [Fact]
    public async Task A_started_encounter_is_linked_to_the_open_session()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await SeedOwnerAccountAsync();
        var session = await RunSessionAsync(c);
        var encounter = await CampaignEncounterAsync(c);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderTableAsync(c, OwnerId);

        StartFight(cut);

        cut.WaitForAssertion(() => cut.FindAll(".table-fight .start-enc").Should().BeEmpty(), Wait);
        await DndMcpAICsharpFun.Tests.Combat.Live.Wait.UntilAsync(async () => await LinksAsync() == 1, "the link to the session");
        await using var db = pg.NewContext();
        var link = await db.CampaignSessionEncounters.SingleAsync(Ct);
        (link.SessionId, link.CampaignEncounterId).Should().Be((session.Id, encounter));
    }

    [Fact]
    public async Task The_tables_start_list_follows_added_removed_and_defeated_encounters()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var first = await CampaignEncounterAsync(c);
        using var user = pg.Session.RunAsUser(CoDmId);
        var cut = await RenderTableAsync(c, CoDmId);
        cut.WaitForAssertion(() => StartNames(cut).Should().Equal("Ambush"), Wait);
        cut.Find(".table-fight .start-enc-hint").TextContent.Should().Be("Players see the encounter's name unless Hidden is ticked.");

        await pg.FightOfAsync(c, first, defeated: true);
        await pg.EncounterAsync(c, "Bridge");
        await ChangedAsync(cut, DndMcpAICsharpFun.Features.Live.CampaignPart.Encounters);

        cut.WaitForAssertion(() => StartNames(cut).Should().Equal("Bridge"), Wait);
    }

    // ---- invites on the Campaigns page ----

    private IRenderedComponent<CampaignsPage> RenderCampaigns(long user)
    {
        SignIn(user);
        RegisterRepositories();
        var cut = _ctx.Render<CampaignsPage>();
        cut.WaitForAssertion(() => cut.Find(".campaigns-page .page-tabs"), TimeSpan.FromSeconds(10));
        return cut;
    }

    [Fact]
    public async Task An_invitee_sees_accept_and_decline_on_the_invites_tab_and_accepting_joins_the_campaign()
    {
        await SeedOwnerAccountAsync();
        var c = await pg.CampaignAsync(OwnerId, "Dragon Heist");
        await pg.MemberAsync(c, StrangerId, CampaignRole.Player, MembershipStatus.Invited);
        using var user = pg.Session.RunAsUser(StrangerId);
        var cut = RenderCampaigns(StrangerId);

        cut.Do(() => cut.FindAll("button.page-tab").Single(t => t.TextContent.Contains(CampaignsPageModel.InvitesTab)).Click());

        cut.WaitForAssertion(() => cut.Find(".campaign-card h3").TextContent.Should().Contain("Dragon Heist"), TimeSpan.FromSeconds(10));
        cut.FindAll(".campaign-card-actions button").Select(b => b.TextContent.Trim()).Should().Equal("Accept", "Decline");

        cut.Do(() => cut.FindAll(".campaign-card-actions button").Single(b => b.TextContent.Trim() == "Accept").Click());

        cut.WaitForAssertion(() => cut.FindAll(".campaign-card").Should().BeEmpty(), TimeSpan.FromSeconds(10));
        (await StatusOfAsync(c, StrangerId)).Should().Be(MembershipStatus.Accepted);
    }

    [Fact]
    public async Task An_invitee_in_a_look_only_view_is_refused_and_the_invite_stays()
    {
        await SeedOwnerAccountAsync();
        var c = await pg.CampaignAsync(OwnerId, "Dragon Heist");
        await pg.MemberAsync(c, StrangerId, CampaignRole.Player, MembershipStatus.Invited);
        using (pg.Session.RunAsUser(StrangerId, readOnly: true))
        {
            var cut = RenderCampaigns(StrangerId);
            cut.Do(() => cut.FindAll("button.page-tab").Single(t => t.TextContent.Contains(CampaignsPageModel.InvitesTab)).Click());
            cut.WaitForAssertion(() => cut.FindAll(".campaign-card").Should().ContainSingle(), TimeSpan.FromSeconds(10));

            cut.Do(() => cut.FindAll(".campaign-card-actions button").Single(b => b.TextContent.Trim() == "Accept").Click());

            // The Campaigns page model catches the refusal and says it as the page's notice (the bar is for refusals that reach the page).
            cut.WaitForAssertion(() => cut.Find("div.campaigns-page > p.muted").TextContent.Should().Be(LookOnlyException.Text), TimeSpan.FromSeconds(10));
        }
        (await StatusOfAsync(c, StrangerId)).Should().Be(MembershipStatus.Invited);
    }

    // ---- the Game table ----

    private sealed class NoMonsters : IEncounterMonsterSource
    {
        public Task<IReadOnlyList<MonsterRef>> FindAsync(
            DndVersion ed, double crGte, double crLte, string? theme, bool srdOnly, int limit, CancellationToken ct, string? environment = null) =>
            Task.FromResult<IReadOnlyList<MonsterRef>>([]);
    }

    private async Task<IRenderedComponent<CampaignTable>> RenderTableAsync(long campaign, long user)
    {
        var fight = _fight = await FightHarness.StartAsync(pg, campaign);
        SignIn(user);
        RegisterRepositories();
        var db = new TestDb(pg);
        var search = Substitute.For<IEntityRetrievalService>();
        var assessor = new EncounterAssessor();
        _ctx.Services.AddSingleton(fight.Service);
        _ctx.Services.AddSingleton(fight.Rolls);
        _ctx.Services.AddSingleton(new DndMcpAICsharpFun.Features.Campaigns.State.HeroStateRepository(
            db, PartyRestCardTests.Classes(), new TestDoubles.FixedFeatureUses(),
            new DndMcpAICsharpFun.Features.Dice.CryptoRandomSource(), TimeProvider.System, _live));
        _ctx.Services.AddSingleton(new CombatRepository(db, TimeProvider.System, pg.Gate, null, pg.Session));
        _ctx.Services.AddSingleton(new WeaponLookup(search, _cache));
        _ctx.Services.AddSingleton(new HeroAuraRepository(db, _live));
        _ctx.Services.AddSingleton(new CampaignLogRepository(db, TimeProvider.System, pg.Gate, null, pg.Session));
        _ctx.Services.AddSingleton(new ChatCardLoader(search, Microsoft.Extensions.Logging.Abstractions.NullLogger<ChatCardLoader>.Instance));
        _ctx.Services.AddSingleton(new DndMcpAICsharpFun.Features.Encounters.MonsterOffenceLoader(search, Microsoft.Extensions.Logging.Abstractions.NullLogger<DndMcpAICsharpFun.Features.Encounters.MonsterOffenceLoader>.Instance));
        _ctx.Services.AddSingleton<DndMcpAICsharpFun.Features.Dice.IRandomSource>(new DndMcpAICsharpFun.Features.Dice.CryptoRandomSource());
        _ctx.Services.AddSingleton(sp => new EncounterDesignService(
            assessor, new EncounterGenerator(new NoMonsters(), assessor), sp.GetRequiredService<HeroRepository>(),
            sp.GetRequiredService<CampaignRepository>(), search));
        _ctx.Services.AddSingleton(new MonsterCatalog(new NoMonsters(), new ZiggyCreatures.Caching.Fusion.FusionCache(new ZiggyCreatures.Caching.Fusion.FusionCacheOptions())));
        _ctx.Services.AddSingleton(new EncounterAdvisor(new EncounterPanelTests.ScriptedChat()));
        _ctx.Services.AddSingleton(Encounters.PartyTests.ServiceFor(pg));
        var cut = _ctx.Render<CampaignTable>(p => p.Add(c => c.Id, campaign));
        cut.WaitForAssertion(() => cut.Find(".campaign-table"), TimeSpan.FromSeconds(10));
        return cut;
    }

    private static string[] TableTabs(IRenderedComponent<CampaignTable> cut) =>
        [.. cut.FindAll(".table-side button.page-tab").Select(t => t.TextContent.Trim())];

    private static string? Layout(IRenderedComponent<CampaignTable> cut, string attribute) =>
        cut.Find(".table-layout").GetAttribute(attribute);

    private static (string? Open, string? Main, string? Tool) OpenTabs(IRenderedComponent<CampaignTable> cut) =>
        (Layout(cut, "data-tab"), Layout(cut, "data-main"), Layout(cut, "data-tool"));

    // On the renderer's thread: the panels are still reading, and a click from outside would only be queued.
    private static Task PressTab(IRenderedComponent<CampaignTable> cut, string row, string tab) =>
        cut.InvokeAsync(() => cut.FindAll($"{row} button.page-tab").Single(t => t.GetAttribute("data-name") == tab).Click());

    private static bool[] MapMarks(IRenderedComponent<CampaignTable> cut) =>
        [.. cut.FindAll("button.page-tab[data-name=Map]").Select(t => t.QuerySelector(".page-tab-mark") is not null)];

    private static Task ChangedAsync(IRenderedComponent<CampaignTable> cut, DndMcpAICsharpFun.Features.Live.CampaignPart part)
    {
        var live = cut.FindComponent<DndMcpAICsharpFun.CompanionUI.Components.LiveUpdates>().Instance;
        return cut.InvokeAsync(() => live.OnChanged.InvokeAsync(new DndMcpAICsharpFun.CompanionUI.Live.LiveChange(part, null)));
    }

    private async Task<long> MapAsync(long campaign, bool onTable)
    {
        await using (var db = pg.NewContext())
        {
            // A map's row names its creator.
            if (!await db.Users.AnyAsync(u => u.Id == OwnerId, Ct))
            {
                db.Users.Add(new User(OwnerId, "Gale"));
                await db.SaveChangesAsync(Ct);
            }
        }
        var row = (await Maps.MapWorld.SeedAsync(pg, campaign, 1, shown: true))[0];
        if (onTable) await PutOnTableAsync(campaign, row.MapId);
        return row.MapId;
    }

    private async Task PutOnTableAsync(long campaign, long mapId)
    {
        await using var db = pg.NewContext();
        await db.CampaignMaps.Where(m => m.CampaignId == campaign && m.OnTable)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.OnTable, false), Ct);
        await db.CampaignMaps.Where(m => m.CampaignId == campaign && m.MapId == mapId).ExecuteUpdateAsync(s => s.SetProperty(m => m.OnTable, true), Ct);
    }

    private static void WaitForMapPanel(IRenderedComponent<CampaignTable> cut) =>
        cut.WaitForAssertion(
            () => cut.FindAll(".table-map-view img, .table-map-empty").Should().NotBeEmpty(), TimeSpan.FromSeconds(10));

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(PlayerId)]
    [InlineData(ViewerId)]
    public async Task The_game_table_opens_on_the_fight_and_a_tool_never_changes_the_main_tab(long who)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(who);
        var cut = await RenderTableAsync(c, who);

        OpenTabs(cut).Should().Be(("Fight", "Fight", "Dice"));
        cut.FindAll(".table-main > .page-tabs button.page-tab").Select(t => t.TextContent.Trim()).Should().Equal("Fight", "Map");

        await PressTab(cut, ".table-side", "Log");
        OpenTabs(cut).Should().Be(("Log", "Fight", "Log"));
        await PressTab(cut, ".table-main", "Map");
        OpenTabs(cut).Should().Be(("Map", "Map", "Log"));
        await PressTab(cut, ".table-side", "Dice");
        OpenTabs(cut).Should().Be(("Dice", "Map", "Dice"));
        await PressTab(cut, ".table-side", "Fight");
        OpenTabs(cut).Should().Be(("Fight", "Fight", "Dice"));
    }

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(PlayerId)]
    public async Task A_new_map_marks_the_map_tab_and_leaves_the_open_tab_and_the_fight_alone(long who)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await MapAsync(c, onTable: true);
        var next = await MapAsync(c, onTable: false);
        using var user = pg.Session.RunAsUser(who);
        var cut = await RenderTableAsync(c, who);
        WaitForMapPanel(cut);
        MapMarks(cut).Should().Equal([false, false], "the map the page opened with is not news");
        // Text typed in the fight and not saved yet: the DM's fight name.
        if (who == OwnerId)
        {
            cut.WaitForAssertion(() => cut.Find("input.fight-start-name"), TimeSpan.FromSeconds(10));
            cut.Do(() => cut.Find("input.fight-start-name").Input("17"));
        }

        await PutOnTableAsync(c, next);
        await ChangedAsync(cut, DndMcpAICsharpFun.Features.Live.CampaignPart.Maps);

        cut.Find(".table-map-view img").GetAttribute("src").Should().Contain($"/maps/{next}/");
        MapMarks(cut).Should().Equal(true, true);
        cut.Find("button.page-tab[data-name=Map] .pf-sr").TextContent.Should().Be("new");
        OpenTabs(cut).Should().Be(("Fight", "Fight", "Dice"));
        if (who == OwnerId)
            cut.Find("input.fight-start-name").GetAttribute("value").Should().Be("17");

        await PressTab(cut, ".table-main", "Map");

        MapMarks(cut).Should().Equal(false, false);
    }

    [Fact]
    public async Task The_dms_own_change_with_the_map_open_sets_no_mark()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await MapAsync(c, onTable: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderTableAsync(c, OwnerId);
        WaitForMapPanel(cut);
        await PressTab(cut, ".table-main", "Map");

        cut.Do(() => cut.Find(".table-map-item input.map-ontable").Change(true));
        cut.WaitForAssertion(() => cut.Find(".table-map-view img"), TimeSpan.FromSeconds(10));
        await ChangedAsync(cut, DndMcpAICsharpFun.Features.Live.CampaignPart.Maps);

        MapMarks(cut).Should().Equal(false, false);
    }

    [Fact]
    public async Task A_tool_opened_after_the_map_hides_it_on_a_phone_so_only_the_phones_row_is_marked()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var next = await MapAsync(c, onTable: false);
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = await RenderTableAsync(c, PlayerId);
        WaitForMapPanel(cut);
        await PressTab(cut, ".table-side", "Map");
        await PressTab(cut, ".table-side", "Log");

        await PutOnTableAsync(c, next);
        await ChangedAsync(cut, DndMcpAICsharpFun.Features.Live.CampaignPart.Maps);

        MapMarks(cut).Should().Equal([false, true], "a wide screen still shows the map beside the log");
        await PressTab(cut, ".table-side", "Map");
        MapMarks(cut).Should().Equal(false, false);
    }

    [Fact]
    public async Task A_player_who_becomes_co_dm_gets_the_maps_to_choose_from_at_once()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await MapAsync(c, onTable: false);
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = await RenderTableAsync(c, PlayerId);
        WaitForMapPanel(cut);
        cut.FindAll(".table-map-item").Should().BeEmpty();

        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == c && m.UserId == PlayerId)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.Role, CampaignRole.CoDm), Ct);
        await ChangedAsync(cut, DndMcpAICsharpFun.Features.Live.CampaignPart.Members);

        cut.WaitForAssertion(() => cut.FindAll(".table-map-item").Should().ContainSingle(), TimeSpan.FromSeconds(10));
    }

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(CoDmId)]
    public async Task The_game_table_gives_a_dm_the_tracker_with_its_start_list_the_dice_and_the_log(long dm)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(dm);

        var cut = await RenderTableAsync(c, dm);

        TableTabs(cut).Should().Equal("Fight", "Map", "Dice", "Hero", "Log");
        cut.FindAll(".pane-hero").Should().ContainSingle();
        cut.FindAll(".table-fight .initiative-tracker:not(.player-fight)").Should().ContainSingle();
        cut.FindAll(".table-fight .player-fight").Should().BeEmpty();
        cut.WaitForAssertion(() => cut.FindAll(".table-fight .start-enc").Should().ContainSingle(), Wait);
        cut.FindAll(".encounter-panel").Should().BeEmpty();
        cut.FindAll(".pane-dice").Should().ContainSingle();
        cut.FindAll(".pane-log").Should().ContainSingle();
    }

    [Theory]
    [InlineData(PlayerId, false)]
    [InlineData(ViewerId, false)]
    [InlineData(StrangerId, true)]
    public async Task The_game_table_gives_everyone_else_the_masked_fight_the_dice_and_the_log_but_no_dm_tools(long who, bool isPublic)
    {
        var c = await SeedCampaignAsync(pg, isPublic, archived: false);
        using var user = pg.Session.RunAsUser(who);

        var cut = await RenderTableAsync(c, who);

        // Only a player has a hero to spend from.
        TableTabs(cut).Should().Equal(
            who == PlayerId ? ["Fight", "Map", "Dice", "Hero", "Log"] : ["Fight", "Map", "Dice", "Log"]);
        cut.FindAll(".pane-hero").Should().HaveCount(who == PlayerId ? 1 : 0);
        cut.FindAll(".table-fight .player-fight").Should().ContainSingle();
        cut.FindAll(".table-fight .initiative-tracker:not(.player-fight)").Should().BeEmpty();
        cut.FindAll(".start-enc").Should().BeEmpty();
        cut.FindAll(".pane-dice").Should().ContainSingle();
        cut.FindAll(".pane-log").Should().ContainSingle();
    }

    [Fact]
    public async Task An_archived_campaign_leaves_the_game_table_read_only_with_only_the_log()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: true);
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = await RenderTableAsync(c, OwnerId);

        cut.Find("p.error").TextContent.Should().Be(CampaignDetailModel.ArchivedBanner);
        TableTabs(cut).Should().Equal("Map", "Log");
        OpenTabs(cut).Should().Be(("Log", "Map", "Log"));
        cut.FindAll(".table-main > .page-tabs").Should().BeEmpty();
        cut.FindAll(".table-map").Should().ContainSingle();
        cut.FindAll(".table-map input").Should().BeEmpty();
        cut.FindAll(".table-fight").Should().BeEmpty();
        cut.FindAll(".pane-dice").Should().BeEmpty();
        cut.FindAll(".pane-hero").Should().BeEmpty();
        cut.FindAll(".start-enc").Should().BeEmpty();
        cut.FindAll(".pane-log").Should().ContainSingle();
    }

    [Fact]
    public async Task The_table_reads_its_hero_again_on_a_live_change_and_a_fight_takes_party_rest_away()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var sheet = ComponentWorld.PlainSheet();
        sheet.SpellSlots = [2, 0, 0, 0, 0, 0, 0, 0, 0];
        var alda = await ComponentWorld.HeroAsync(pg, c, PlayerId, "Alda", sheet);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderTableAsync(c, OwnerId);
        cut.WaitForAssertion(() => cut.FindAll(".pane-hero [aria-label^='Level 1 slot, 2 of 2']").Should().NotBeEmpty(), Wait);
        cut.Do(() => cut.FindAll(".pane-hero button").Single(b => b.TextContent.Trim() == RestTexts.PartyTitle).Click());

        await using (var db = pg.NewContext())
            await db.HeroStates.Where(s => s.HeroId == alda).ExecuteUpdateAsync(s => s.SetProperty(h => h.Exhaustion, 2), Ct);
        await ChangedAsync(cut, DndMcpAICsharpFun.Features.Live.CampaignPart.Party);
        cut.WaitForAssertion(() => cut.Find(".pane-hero .now-exhaustion .data").TextContent.Should().Be("2"), Wait);
        cut.FindAll(".pane-hero .party-rest").Should().ContainSingle("the open card stays over a party change");

        await _fight!.Service.StartAsync(c, OwnerId, "Ambush", DndVersion.Edition2014);
        await ChangedAsync(cut, DndMcpAICsharpFun.Features.Live.CampaignPart.Combat);

        cut.WaitForAssertion(() => cut.FindAll(".pane-hero .party-rest, .pane-hero .add-card").Should().BeEmpty(), Wait);
    }

    [Fact]
    public async Task A_stranger_to_a_private_campaign_is_sent_back_to_the_campaigns_list()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(StrangerId);
        _fight = await FightHarness.StartAsync(pg, c);
        SignIn(StrangerId);
        RegisterRepositories();

        var cut = _ctx.Render<CampaignTable>(p => p.Add(x => x.Id, c));

        var nav = _ctx.Services.GetRequiredService<NavigationManager>();
        cut.WaitForAssertion(() => nav.Uri.Should().EndWith("/campaigns"), TimeSpan.FromSeconds(10));
        cut.FindAll(".campaign-table").Should().BeEmpty();
    }

    // ---- forms that must not repeat, lie or lose what was typed ----

    private static void ClickOn(IRenderedComponent<CampaignDetail> cut, string selector, string text) =>
        cut.Do(() => cut.FindAll(selector).Single(e => e.TextContent.Trim() == text).Click());

    private static void OpenTab(IRenderedComponent<CampaignDetail> cut, string tab) => ClickOn(cut, "button.page-tab", tab);

    private static void Press(IRenderedComponent<CampaignDetail> cut, string text) => ClickOn(cut, "button", text);

    private static TimeSpan Wait => TimeSpan.FromSeconds(10);

    private async Task<int> NotesAsync()
    {
        await using var db = pg.NewContext();
        return await db.Notes.CountAsync(Ct);
    }

    private IRenderedComponent<CampaignDetail> OpenAddNote(long campaign, long user, string title)
    {
        var cut = RenderDetail(campaign, user);
        OpenTab(cut, CampaignDetailModel.NotesTab);
        Press(cut, "+ Add Note");
        cut.Do(() => cut.Find(".add-note-form input").Change(title));
        return cut;
    }

    [Fact]
    public async Task A_second_click_on_save_while_the_note_is_saving_adds_one_note()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = OpenAddNote(c, OwnerId, "Once");

        var gate = _db.Hold();
        Press(cut, "Save");
        Press(cut, "Save");
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => cut.FindAll(".add-note-form").Should().BeEmpty(), Wait);
        (await NotesAsync()).Should().Be(1);
    }

    [Fact]
    public async Task A_note_the_database_refuses_stays_in_the_form_and_says_so()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = OpenAddNote(c, PlayerId, "Kept");
        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == c && m.UserId == PlayerId).ExecuteDeleteAsync(Ct);

        Press(cut, "Save");

        cut.WaitForAssertion(() => cut.Find(".add-note-form .error").TextContent.Should().Be(CampaignDetailModel.FailureNotice), Wait);
        cut.Find(".add-note-form input").GetAttribute("value").Should().Be("Kept");
    }

    [Fact]
    public async Task A_note_that_could_not_be_deleted_says_so()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(PlayerId);
        await new NoteRepository(new TestDb(pg), TimeProvider.System).CreateAsync(PlayerId, c, "Stays", "x");
        var cut = RenderDetail(c, PlayerId);
        OpenTab(cut, CampaignDetailModel.NotesTab);
        await using (var db = pg.NewContext())
            await db.Campaigns.Where(x => x.Id == c).ExecuteUpdateAsync(s => s.SetProperty(x => x.ArchivedAt, DateTime.UtcNow), Ct);

        cut.Do(() => cut.Find("button.note-del").Click());

        cut.WaitForAssertion(() => cut.Find("p.error").TextContent.Should().Be(CampaignDetailModel.FailureNotice), Wait);
    }

    [Fact]
    public async Task A_book_that_could_not_be_saved_is_shown_as_the_database_has_it()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDetail(c, OwnerId);
        OpenTab(cut, CampaignDetailModel.SettingsTab);
        AngleSharp.Dom.IElement Box() => cut.FindAll(".book-group input[type=checkbox]")[0];
        cut.WaitForAssertion(() => cut.FindAll(".book-group input[type=checkbox]").Should().NotBeEmpty(), Wait);
        var was = Box().HasAttribute("checked");

        _db.Fail();
        await cut.InvokeAsync(() => Box().Change(!was));

        cut.WaitForAssertion(() => cut.Find("p.error[role=alert]").TextContent.Should().Be(CampaignDetailModel.FailureNotice), Wait);
        Box().HasAttribute("checked").Should().Be(was);
    }

    // A select keeps what the user picked unless it is drawn anew; a new event handler id is how that shows here.
    [Fact]
    public async Task A_setting_that_could_not_be_saved_redraws_its_select()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDetail(c, OwnerId);
        OpenTab(cut, CampaignDetailModel.SettingsTab);
        AngleSharp.Dom.IElement Select() => cut.FindAll("label.campaign-setting select")[0];
        cut.WaitForAssertion(() => cut.FindAll("label.campaign-setting select").Should().NotBeEmpty(), Wait);
        var before = Select().GetAttribute("blazor:onchange");

        _db.Fail();
        await cut.InvokeAsync(() => Select().Change(""));

        cut.WaitForAssertion(() => cut.Find("p.error[role=alert]").TextContent.Should().Be(CampaignDetailModel.FailureNotice), Wait);
        Select().GetAttribute("blazor:onchange").Should().NotBe(before);
    }

    [Fact]
    public async Task Add_hero_does_not_say_there_is_none_while_the_heroes_are_read()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = RenderDetail(c, PlayerId);

        var gate = _db.Hold();
        Press(cut, "+ Add hero");
        cut.Markup.Should().NotContain("No free hero");

        _db.Before = null;
        gate.SetResult();
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("No free hero"), Wait);
    }

    [Fact]
    public async Task The_public_texts_name_the_party_and_the_history()
    {
        var c = await SeedCampaignAsync(pg, isPublic: true, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDetail(c, OwnerId);

        OpenMembers(cut);
        cut.Markup.Should().Contain("can see its party, history and the maps shown to players.").And.NotContain("shared notes");
        OpenTab(cut, CampaignDetailModel.SettingsTab);
        cut.Markup.Should().Contain("can see its party, history and the maps shown to players)").And.NotContain("shared notes");
    }

    [Fact]
    public async Task Every_campaign_field_has_a_name()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        await new NoteRepository(new TestDb(pg), TimeProvider.System).CreateAsync(OwnerId, c, "t", "c");
        await ComponentWorld.HeroAsync(pg, c, OwnerId, "Free", sheet: null);
        var cut = RenderDetail(c, OwnerId);
        void AllNamed() => cut.FindAll("input, textarea, select").Should().NotBeEmpty().And.OnlyContain(f => f.HasAttribute("aria-label") || f.Closest("label") != null);

        OpenTab(cut, CampaignDetailModel.NotesTab);
        Press(cut, "+ Add Note");
        cut.FindAll("button.note-edit, button.note-del").Should().HaveCount(2)
            .And.OnlyContain(b => b.HasAttribute("aria-label"));
        cut.Do(() => cut.Find("button.note-edit").Click());
        AllNamed();
        OpenMembers(cut);
        AllNamed();
        OpenTab(cut, CampaignDetailModel.SettingsTab);
        AllNamed();
    }

    // ---- buttons that save: one press at a time, typed text stays ----

    private const string Invitee = "invitee@example.com";

    // Read the database until it says so; bUnit's WaitForAssertion can't await.
    private static async Task EventuallyAsync<T>(Func<Task<T>> read, T expected)
    {
        var until = DateTime.UtcNow + Wait;
        var seen = await read();
        while (!Equals(seen, expected) && DateTime.UtcNow < until)
        {
            await Task.Delay(50, Ct);
            seen = await read();
        }
        seen.Should().Be(expected);
    }

    private async Task SeedInviteeAsync()
    {
        await SeedOwnerAccountAsync(); // the invite is counted against the inviter's account
        await using var db = pg.NewContext();
        db.Users.Add(new User(StrangerId, "Nim") { KeycloakSubject = "sub-nim", Email = Invitee, CreatedAt = DateTimeOffset.UtcNow });
        await db.SaveChangesAsync(Ct);
    }

    private static void Invite(IRenderedComponent<CampaignDetail> cut, string email)
    {
        cut.Do(() => cut.Find(".invite-form input[type=email]").Change(email));
        cut.Do(() => cut.Find(".invite-form button").Click());
    }

    private static string? EmailIn(IRenderedComponent<CampaignDetail> cut) =>
        cut.Find(".invite-form input[type=email]").GetAttribute("value");

    private async Task<long> Campaign2024Async()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await using var db = pg.NewContext();
        await db.Campaigns.Where(x => x.Id == c).ExecuteUpdateAsync(
            s => s.SetProperty(x => x.Edition, DndVersion.Edition2024).SetProperty(x => x.UsesBastions, true), Ct);
        return c;
    }

    private async Task<IRenderedComponent<CampaignDetail>> WithNoteAsync(long campaign, long user)
    {
        await new NoteRepository(new TestDb(pg), TimeProvider.System).CreateAsync(user, campaign, "Old", "x");
        var cut = RenderDetail(campaign, user);
        OpenTab(cut, CampaignDetailModel.NotesTab);
        return cut;
    }

    [Fact]
    public async Task A_second_click_on_saving_a_note_edit_runs_one_write()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = await WithNoteAsync(c, PlayerId);
        cut.Do(() => cut.Find("button.note-edit").Click());
        cut.Do(() => cut.Find(".note-card input").Input("New title"));

        var gate = _db.Hold();
        var before = _db.Calls;
        Press(cut, "Save");
        Press(cut, "Save");
        await cut.InvokeAsync(() => { }); // a click can still be queued behind a render
        (_db.Calls - before).Should().Be(1);
        cut.FindAll(".note-card button").Should().OnlyContain(b => b.HasAttribute("disabled"));
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => cut.FindAll(".note-card input").Should().BeEmpty(), Wait);
        cut.Find(".note-card strong").TextContent.Should().Be("New title");
        cut.FindAll(".error").Where(e => e.TextContent != "").Should().NotContain(e => e.TextContent == CampaignDetailModel.FailureNotice);
    }

    [Fact]
    public async Task A_second_click_on_deleting_a_note_runs_one_delete()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = await WithNoteAsync(c, PlayerId);

        var gate = _db.Hold();
        var before = _db.Calls;
        cut.Do(() => cut.Find("button.note-del").Click());
        cut.Do(() => cut.Find("button.note-del").Click());
        await cut.InvokeAsync(() => { }); // a click can still be queued behind a render
        (_db.Calls - before).Should().Be(1);
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => cut.FindAll(".note-card").Should().BeEmpty(), Wait);
        cut.Markup.Should().NotContain(CampaignDetailModel.FailureNotice);
    }

    [Fact]
    public async Task A_refused_new_note_keeps_its_title_and_text()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = OpenAddNote(c, PlayerId, "Kept");
        cut.Do(() => cut.Find(".add-note-form textarea").Change("and this"));
        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == c && m.UserId == PlayerId).ExecuteDeleteAsync(Ct);

        Press(cut, "Save");

        cut.WaitForAssertion(() => cut.Find(".add-note-form .error").TextContent.Should().Be(CampaignDetailModel.FailureNotice), Wait);
        cut.Find(".add-note-form input").GetAttribute("value").Should().Be("Kept");
        cut.Find(".add-note-form textarea").GetAttribute("value").Should().Be("and this");
    }

    [Fact]
    public async Task A_note_without_a_title_says_so_and_cancel_or_a_good_save_clears_it()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = OpenAddNote(c, PlayerId, " ");

        Press(cut, "Save");
        cut.WaitForAssertion(() => cut.Find(".add-note-form .error").TextContent.Should().Be("Title is required."), Wait);
        Press(cut, "Cancel");
        Press(cut, "+ Add Note");
        cut.FindAll(".add-note-form .error").Should().BeEmpty();

        Press(cut, "Save");
        cut.WaitForAssertion(() => cut.Find(".add-note-form .error").TextContent.Should().Be("Title is required."), Wait);
        cut.Do(() => cut.Find(".add-note-form input").Change("Named"));
        Press(cut, "Save");

        cut.WaitForAssertion(() => cut.FindAll(".add-note-form").Should().BeEmpty(), Wait);
        cut.FindAll(".campaign-tab .error").Should().BeEmpty();
    }

    // Makes two quick changes and lets the second write go first: saved side by side, the older one would win.
    private async Task ChangeTwiceAsync(Func<Task> first, Func<Task> second)
    {
        var firstGate = _db.Hold();
        var one = first();
        var secondGate = _db.Hold();
        var two = second();
        _db.Before = null;
        secondGate.SetResult();
        // a save that waits its turn can't end yet; one that doesn't gets the time to land first
        await Task.WhenAny(two, Task.Delay(TimeSpan.FromSeconds(1), Ct));
        firstGate.SetResult();
        await Task.WhenAll(one, two).WaitAsync(Wait, Ct);
    }

    private async Task<DndMcpAICsharpFun.Domain.Campaign> CampaignRowAsync(long campaign)
    {
        await using var db = pg.NewContext();
        return await db.Campaigns.AsNoTracking().SingleAsync(x => x.Id == campaign, Ct);
    }

    private static List<AngleSharp.Dom.IElement> Books(IRenderedComponent<CampaignDetail> cut) =>
        [.. cut.FindAll(".book-group input[type=checkbox]")];

    private static int[] Unticked(IRenderedComponent<CampaignDetail> cut) =>
        [.. Enumerable.Range(0, Books(cut).Count).Where(i => !Books(cut)[i].HasAttribute("checked"))];

    private static Task TickAsync(IRenderedComponent<CampaignDetail> cut, int box) =>
        Books(cut)[box].ChangeAsync(new ChangeEventArgs { Value = true });

    [Fact]
    public async Task Two_quick_book_ticks_are_both_saved()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDetail(c, OwnerId);
        OpenTab(cut, CampaignDetailModel.SettingsTab);
        var unticked = Unticked(cut);
        var was = (await CampaignRowAsync(c)).AllowedBookKeys.Count;

        await ChangeTwiceAsync(() => TickAsync(cut, unticked[0]), () => TickAsync(cut, unticked[1]));

        (await CampaignRowAsync(c)).AllowedBookKeys.Should().HaveCount(was + 2);
    }

    [Fact]
    public async Task A_book_tick_and_an_edition_change_in_quick_succession_are_both_saved()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDetail(c, OwnerId);
        OpenTab(cut, CampaignDetailModel.SettingsTab);
        var box = Unticked(cut)[0];
        var was = (await CampaignRowAsync(c)).AllowedBookKeys.Count;

        await ChangeTwiceAsync(
            () => TickAsync(cut, box),
            () => cut.FindAll("label.campaign-setting select")[1]
                .ChangeAsync(new ChangeEventArgs { Value = nameof(DndVersion.Edition2024) }));

        var saved = await CampaignRowAsync(c);
        saved.Edition.Should().Be(DndVersion.Edition2024);
        saved.AllowedBookKeys.Should().HaveCount(was + 1);
    }

    [Fact]
    public async Task A_refused_invite_keeps_the_email_and_a_successful_one_clears_it()
    {
        await SeedInviteeAsync();
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDetail(c, OwnerId);
        OpenMembers(cut);

        Invite(cut, "nobody@example.com");
        cut.WaitForAssertion(
            () => cut.Find("p.error[role=alert]").TextContent.Should().Be(CampaignMemberService.Describe(InviteResult.NoSuchAccount)), Wait);
        EmailIn(cut).Should().Be("nobody@example.com");

        Invite(cut, Invitee);

        cut.WaitForAssertion(
            () => cut.Find("p.notice[role=status]").TextContent.Should().Be(CampaignMemberService.Describe(InviteResult.Invited)), Wait);
        EmailIn(cut).Should().BeNullOrEmpty();
    }

    [Fact]
    public async Task A_second_click_on_invite_runs_one_invite_and_a_role_picked_meanwhile_is_saved()
    {
        await SeedInviteeAsync();
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderDetail(c, OwnerId);
        OpenMembers(cut);
        cut.Do(() => cut.Find(".invite-form input[type=email]").Change(Invitee));

        var gate = _db.Hold();
        var before = _db.Calls;
        cut.Do(() => cut.Find(".invite-form button").Click());
        cut.Do(() => cut.Find(".invite-form button").Click());
        await cut.InvokeAsync(() => { }); // a click can still be queued behind a render
        (_db.Calls - before).Should().Be(1);
        cut.Find(".invite-form button").HasAttribute("disabled").Should().BeTrue();
        cut.FindAll("ul.member-list button").Should().OnlyContain(b => b.HasAttribute("disabled"));
        cut.Do(() => MemberRow(cut, "Player").QuerySelector("select")!.Change(nameof(CampaignRole.Viewer)));
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => cut.FindAll("li.member-row").Should().HaveCount(5), Wait);
        await EventuallyAsync(() => RoleOfAsync(c, PlayerId), CampaignRole.Viewer);
    }

    [Fact]
    public async Task A_second_click_on_leave_runs_one_leave()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = RenderDetail(c, PlayerId);
        Press(cut, "Leave campaign");

        var gate = _db.Hold();
        var before = _db.Calls;
        Press(cut, "Leave");
        Press(cut, "Leave campaign");
        Press(cut, "Leave");
        await cut.InvokeAsync(() => { }); // a click can still be queued behind a render
        (_db.Calls - before).Should().Be(1);
        _db.Before = null;
        gate.SetResult();

        var nav = _ctx.Services.GetRequiredService<NavigationManager>();
        cut.WaitForAssertion(() => nav.Uri.Should().EndWith("/campaigns"), Wait);
        (await StatusOfAsync(c, PlayerId)).Should().BeNull();
    }

    [Fact]
    public async Task A_second_click_on_adding_a_hero_runs_one_move()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var free = new Hero(0, null, "Free", DateTime.UtcNow) { UserId = PlayerId, PracticeEdition = DndVersion.Edition2014 };
        await using (var db = pg.NewContext())
        {
            db.Heroes.Add(free);
            await db.SaveChangesAsync(Ct);
        }
        var hero = free.Id;
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = RenderDetail(c, PlayerId);
        Press(cut, "+ Add hero");
        cut.WaitForAssertion(() => cut.Find(".party-add select"), Wait);
        cut.Do(() => cut.Find(".party-add select").Change(hero.ToString()));

        var gate = _db.Hold();
        var before = _db.Calls;
        Press(cut, "Add");
        Press(cut, "Add");
        await cut.InvokeAsync(() => { }); // a click can still be queued behind a render
        (_db.Calls - before).Should().Be(1);
        _db.Before = null;
        gate.SetResult();

        var nav = _ctx.Services.GetRequiredService<NavigationManager>();
        cut.WaitForAssertion(() => nav.Uri.Should().EndWith($"/campaigns/{c}/heroes/{hero}"), Wait);
        cut.Markup.Should().NotContain(HeroMovePicker.Message(MoveResult.AlreadyInCampaign));
    }

    [Fact]
    public async Task A_bastion_name_that_is_refused_is_said_and_kept()
    {
        var c = await Campaign2024Async();
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = RenderDetail(c, PlayerId);
        OpenTab(cut, CampaignDetailModel.BastionsTab);

        Press(cut, "Create");

        cut.WaitForAssertion(() => cut.Find(".campaign-tab p.error").TextContent.Should().Be(BastionService.ValidateName("")), Wait);
    }

    [Theory]
    [InlineData("add note")]
    [InlineData("edit note")]
    [InlineData("delete note")]
    [InlineData("create bastion")]
    [InlineData("invite")]
    [InlineData("remove member")]
    public async Task A_change_in_a_look_only_view_says_so_at_the_top_and_keeps_what_was_typed(string action)
    {
        var c = action == "create bastion" ? await Campaign2024Async() : await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using (pg.Session.RunAsUser(OwnerId))
            await new NoteRepository(new TestDb(pg), TimeProvider.System).CreateAsync(OwnerId, c, "Old", "x");
        using var user = pg.Session.RunAsUser(OwnerId, readOnly: true);
        var cut = RenderDetail(c, OwnerId);
        string? typed = null;
        Func<string?> kept = () => null;

        switch (action)
        {
            case "add note":
                OpenTab(cut, CampaignDetailModel.NotesTab);
                Press(cut, "+ Add Note");
                cut.Do(() => cut.Find(".add-note-form input").Change(typed = "Typed"));
                kept = () => cut.Find(".add-note-form input").GetAttribute("value");
                Press(cut, "Save");
                break;
            case "edit note":
                OpenTab(cut, CampaignDetailModel.NotesTab);
                cut.Do(() => cut.Find("button.note-edit").Click());
                cut.Do(() => cut.Find(".note-card input").Input(typed = "Typed"));
                kept = () => cut.Find(".note-card input").GetAttribute("value");
                Press(cut, "Save");
                break;
            case "delete note":
                OpenTab(cut, CampaignDetailModel.NotesTab);
                cut.Do(() => cut.Find("button.note-del").Click());
                break;
            case "create bastion":
                OpenTab(cut, CampaignDetailModel.BastionsTab);
                cut.Do(() => cut.Find("input[aria-label='Bastion name']").Input(typed = "Typed"));
                kept = () => cut.Find("input[aria-label='Bastion name']").GetAttribute("value");
                Press(cut, "Create");
                break;
            case "invite":
                OpenMembers(cut);
                typed = "typed@example.com";
                kept = () => EmailIn(cut);
                Invite(cut, typed);
                break;
            default:
                OpenMembers(cut);
                cut.Do(() => MemberRow(cut, "Viewer").QuerySelectorAll("button").Single(b => b.TextContent == "Remove").Click());
                cut.Do(() => MemberRow(cut, "Viewer").QuerySelectorAll("button").Single(b => b.TextContent == "Confirm remove").Click());
                break;
        }

        cut.WaitForAssertion(
            () => cut.Find(".campaign-detail > p.error[role=alert]").TextContent.Should().Be(LookOnlyException.Text), Wait);
        cut.FindAll("p.error").Where(e => e.TextContent == LookOnlyException.Text).Should().ContainSingle();
        kept().Should().Be(typed);
    }

    // ---- the Campaigns page ----

    private void SeedUser() => SignIn(OwnerId);

    [Fact]
    public async Task The_campaigns_page_does_not_say_there_are_none_while_it_reads()
    {
        await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        SeedUser();
        RegisterRepositories();

        var gate = _db.Hold();
        var cut = _ctx.Render<CampaignsPage>();
        cut.Markup.Should().Contain("Loading...").And.NotContain("No campaigns yet");

        _db.Before = null;
        gate.SetResult();
        cut.WaitForAssertion(() => cut.Find(".campaign-card"), Wait);
    }

    [Fact]
    public async Task A_second_click_on_create_adds_one_campaign()
    {
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderCampaigns(OwnerId);
        Press(cut, "+ New Campaign");
        cut.Do(() => cut.Find(".create-form input").Change("Once"));

        var gate = _db.Hold();
        cut.Do(() => cut.Find(".create-form button.btn-primary").Click());
        cut.Do(() => cut.Find(".create-form button.btn-primary").Click());
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => cut.FindAll(".create-form").Should().BeEmpty(), Wait);
        await using var db = pg.NewContext();
        (await db.Campaigns.CountAsync(Ct)).Should().Be(1);
    }

    [Fact]
    public async Task An_emptied_later_page_of_public_campaigns_keeps_its_previous_button()
    {
        var last = 0L;
        for (var i = 0; i <= CampaignsPageModel.PageSize; i++)
            last = await pg.CampaignAsync(OwnerId, $"Public {i}", isPublic: true);
        using var user = pg.Session.RunAsUser(StrangerId);
        var cut = RenderCampaigns(StrangerId);
        cut.WaitForAssertion(() => cut.FindAll(".campaign-card").Should().HaveCount(CampaignsPageModel.PageSize), Wait);
        Press(cut, "Next");
        cut.WaitForAssertion(() => cut.FindAll(".campaign-card").Should().ContainSingle(), Wait);
        var shown = cut.Find(".campaign-card h3").TextContent;
        await using (var db = pg.NewContext())
            await db.Campaigns.Where(x => shown.Contains(x.Name) && x.Name != "Public 1").ExecuteDeleteAsync(Ct);

        await cut.InvokeAsync(() => cut.FindComponent<DndMcpAICsharpFun.CompanionUI.Components.LiveUpdates>().Instance.OnInvitesChanged.InvokeAsync());

        cut.WaitForAssertion(() => cut.FindAll(".campaign-card").Should().BeEmpty(), Wait);
        cut.FindAll("button").Should().Contain(b => b.TextContent.Trim() == "Previous");
    }

    [Fact]
    public async Task One_list_shows_every_campaign_with_a_public_or_private_chip()
    {
        var mine = await pg.CampaignAsync(OwnerId, "Mine closed");
        var mineOpen = await pg.CampaignAsync(OwnerId, "Mine open", isPublic: true);
        var theirs = await pg.CampaignAsync(StrangerId, "Theirs open", isPublic: true);
        await pg.CampaignAsync(StrangerId, "Theirs closed");
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = RenderCampaigns(OwnerId);

        cut.WaitForAssertion(() => cut.FindAll(".campaign-card").Should().HaveCount(3), Wait);
        Chips(cut, mine).Should().Equal("Owner", "Private");
        Chips(cut, mineOpen).Should().Equal("Owner", "Public");
        Chips(cut, theirs).Should().Equal("Public");
        Card(cut, theirs).TextContent.Should().Contain("Read-only").And.NotContain("Delete");
        cut.FindAll("button").Should().NotContain(b => b.TextContent.Trim() == "Next", "one page needs no paging");
    }

    private static AngleSharp.Dom.IElement Card(IRenderedComponent<CampaignsPage> cut, long id) =>
        cut.FindAll(".campaign-card").Single(c => c.QuerySelector($"a[href='/campaigns/{id}']") is not null);

    private static IEnumerable<string> Chips(IRenderedComponent<CampaignsPage> cut, long id) =>
        Card(cut, id).QuerySelectorAll(".chip").Select(c => c.TextContent.Trim());

    private static void Press(IRenderedComponent<CampaignsPage> cut, string text) =>
        cut.Do(() => cut.FindAll("button").Single(b => b.TextContent.Trim() == text).Click());
}