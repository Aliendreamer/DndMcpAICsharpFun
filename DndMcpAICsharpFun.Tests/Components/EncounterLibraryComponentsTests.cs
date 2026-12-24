using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Encounters;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The encounter library panels (save bar, My encounters, the campaign's list) over the real repository and row-level security.</summary>
[Collection("postgres")]
public sealed class EncounterLibraryComponentsTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private EncounterLibraryRepository Repo() => new(new TestDb(pg), TimeProvider.System, new RecordingAnnouncer());

    private void Services()
    {
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(Repo());
        _ctx.Services.AddSingleton(pg.Session);
        _ctx.Services.AddSingleton(new DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceRepository(new TestDb(pg)));
        _ctx.Services.AddSingleton(new DndMcpAICsharpFun.Features.Campaigns.HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate));
        _ctx.Services.AddSingleton(new MonsterCatalog(new CampaignPageTests.NoMonsters(), new ZiggyCreatures.Caching.Fusion.FusionCache(new ZiggyCreatures.Caching.Fusion.FusionCacheOptions())));
    }

    private static EncounterMonster Goblins => new("goblin", "Goblin", 3, 0.25, 50, 2, 7, "2d6", 15);

    private static EncounterDraft Draft(string name) =>
        new(name, DndVersion.Edition2014, [Goblins, new("wolf", "Wolf", 1, 0.25, 50)], Difficulty.Hard, Difficulty.Medium, 300, 600, "forest", "beasts", [3, 3, 3, 3]);

    private static EncounterPanelState State() => new(
        new BuiltEncounter(
            new EncounterAssessment(Difficulty.Medium, 300, 600, [], EncounterMonster.Flatten([Goblins])), true, null, [3, 3], "forest"),
        Difficulty.Hard, DndVersion.Edition2014, "beasts");

    private async Task<long> SaveAsync(long user, string name)
    {
        using var _ = pg.Session.RunAsUser(user);
        return (await Repo().SaveAsync(user, Draft(name), Ct)).Id!.Value;
    }

    // The panels re-render after their own reads; an element found before one is stale, so the action is tried again.
    private static void Retry(IRenderedComponent<EncounterLibraryPanel> cut, Action act) => cut.WaitForAssertion(act, Wait);

    private async Task SaveManyAsync(int n)
    {
        for (var i = 1; i <= n; i++) await SaveAsync(OwnerId, $"Enc {i:00}");
    }

    private IRenderedComponent<EncounterLibraryPanel> RenderLibrary()
    {
        Services();
        return _ctx.Render<EncounterLibraryPanel>(p => p.Add(c => c.UserId, OwnerId));
    }

    [Fact]
    public async Task Library_steps_back_a_page_when_deleting_the_last_row_of_the_last_page()
    {
        await SaveManyAsync(21);
        using var _ = pg.Session.RunAsUser(OwnerId);
        var cut = RenderLibrary();
        cut.WaitForAssertion(() => cut.FindAll("li.enc-lib-row").Count.Should().Be(20), Wait);
        cut.Do(() => cut.FindAll("button").Single(b => b.TextContent == "Next").Click());
        cut.WaitForAssertion(() => cut.FindAll("li.enc-lib-row").Count.Should().Be(1), Wait);

        cut.Do(() => cut.FindAll("li.enc-lib-row button").Single(b => b.TextContent == "Delete").Click());
        Retry(cut, () => cut.FindAll("li.enc-lib-row button").Single(b => b.TextContent == "Delete" && b.ClassList.Contains("btn") && !b.ClassList.Contains("btn--ghost")).Click());

        cut.WaitForAssertion(() => cut.Find(".enc-lib-range").TextContent.Should().Be("1–20 of 20"), Wait);
        cut.FindAll("li.enc-lib-row").Count.Should().Be(20);
    }

    [Fact]
    public async Task Save_bar_keeps_the_built_encounter_under_a_name()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        Services();
        (long Id, string Name)? saved = null;
        var cut = _ctx.Render<EncounterSaveBar>(p => p
            .Add(c => c.State, State()).Add(c => c.UserId, OwnerId)
            .Add(c => c.OnSaved, EventCallback.Factory.Create<(long Id, string Name)>(this, s => saved = s)));

        cut.Do(() => cut.Find("button.enc-save-open").Click());
        cut.Do(() => cut.Find("input.enc-save-name").Input("  Goblin ambush "));
        cut.Do(() => cut.Find("button.enc-save-ok").Click());

        cut.WaitForAssertion(() => saved.Should().NotBeNull(), Wait);
        saved!.Value.Name.Should().Be("Goblin ambush");
        var row = (await Repo().ListPageAsync(OwnerId, null, 1, 100, Ct)).Items.Single();
        row.Name.Should().Be("Goblin ambush");
        row.Target.Should().Be(Difficulty.Hard);
        row.Rated.Should().Be(Difficulty.Medium);
        row.Environment.Should().Be("forest");
        row.PartyLevels.Should().Equal(3, 3);
        row.Monsters.Should().ContainSingle().Which.Should().Be(Goblins);
        cut.Find(".enc-save-message").TextContent.Should().Be(EncounterLibraryRules.SavedText);
        cut.FindAll("button.enc-save-update").Should().BeEmpty("a new encounter is not being edited, so there is nothing to Update");
        cut.FindAll(".enc-save-editing").Should().BeEmpty();
    }

    [Fact]
    public async Task Save_bar_shows_a_refusal_and_updates_a_loaded_encounter()
    {
        var id = await SaveAsync(OwnerId, "Taken");
        using var _ = pg.Session.RunAsUser(OwnerId);
        Services();
        var cut = _ctx.Render<EncounterSaveBar>(p => p
            .Add(c => c.State, State()).Add(c => c.UserId, OwnerId).Add(c => c.LoadedId, id).Add(c => c.LoadedName, "Taken"));

        cut.Do(() => cut.Find("button.enc-save-open").Click());
        cut.Do(() => cut.Find("input.enc-save-name").Input("taken"));
        cut.Do(() => cut.Find("button.enc-save-ok").Click());
        cut.WaitForAssertion(() => cut.Find(".enc-save-message").TextContent.Should().Be(EncounterLibraryRepository.NameTaken), Wait);

        await cut.InvokeAsync(() => cut.Find("button.enc-save-cancel").Click());
        cut.WaitForAssertion(() => cut.Find(".enc-save-editing").TextContent.Should().Contain("Editing").And.Contain("Taken"), Wait);
        cut.Find("button.enc-save-open").TextContent.Should().Be(EncounterLibraryRules.SaveAsNewText);
        cut.Find("button.enc-save-update").TextContent.Should().Contain("Taken");
        cut.Do(() => cut.Find("button.enc-save-update").Click());
        cut.WaitForAssertion(() => cut.Find(".enc-save-message").TextContent.Should().Be(EncounterLibraryRules.UpdatedText), Wait);
        (await Repo().ListPageAsync(OwnerId, null, 1, 100, Ct)).Items.Single().Monsters.Should().ContainSingle().Which.Count.Should().Be(3);
    }

    [Fact]
    public async Task Library_lists_encounters_with_their_links_and_loads_one()
    {
        var used = await SaveAsync(OwnerId, "Used one");
        await SaveAsync(OwnerId, "Fresh");
        var c = await pg.CampaignAsync(OwnerId, "Dragon heist");
        using var _ = pg.Session.RunAsUser(OwnerId);
        await Repo().UseInCampaignAsync(OwnerId, used, c, Ct);
        Services();
        SavedEncounterView? loaded = null;
        var cut = _ctx.Render<EncounterLibraryPanel>(p => p
            .Add(x => x.UserId, OwnerId)
            .Add(x => x.OnLoad, EventCallback.Factory.Create<SavedEncounterView>(this, v => loaded = v)));

        cut.WaitForAssertion(() => cut.FindAll("li.enc-lib-row").Should().HaveCount(2), Wait);
        var rows = cut.FindAll("li.enc-lib-row");
        rows[0].TextContent.Should().Contain("Fresh").And.Contain("Not used yet");
        rows[1].TextContent.Should().Contain("Used one").And.Contain("Used in: Dragon heist").And.Contain("3× Goblin, 1× Wolf");

        Retry(cut, () => cut.Find("button[aria-label='Edit Used one']").Click());
        loaded.Should().NotBeNull();
        loaded!.Id.Should().Be(used);
        loaded.Monsters.Should().HaveCount(2);
    }

    [Fact]
    public async Task Library_renames_with_a_refusal_for_a_taken_name_and_deletes_after_a_confirm()
    {
        await SaveAsync(OwnerId, "One");
        await SaveAsync(OwnerId, "Two");
        using var _ = pg.Session.RunAsUser(OwnerId);
        Services();
        (long Id, string Name)? renamed = null;
        long? deleted = null;
        var cut = _ctx.Render<EncounterLibraryPanel>(p => p
            .Add(x => x.UserId, OwnerId)
            .Add(x => x.OnRenamed, EventCallback.Factory.Create<(long Id, string Name)>(this, r => renamed = r))
            .Add(x => x.OnDeleted, EventCallback.Factory.Create<long>(this, d => deleted = d)));
        cut.WaitForAssertion(() => cut.FindAll("li.enc-lib-row").Should().HaveCount(2), Wait);

        Retry(cut, () => cut.Find("button[aria-label='Rename One']").Click());
        Retry(cut, () => cut.Find(".enc-lib-edit input").Input("two"));
        Retry(cut, () => cut.Find(".enc-lib-edit button").Click());
        cut.WaitForAssertion(() => cut.Find("p.error").TextContent.Should().Be(EncounterLibraryRepository.NameTaken), Wait);

        // The buttons are locked until the list has been read again, and a press on a locked button is ignored.
        Retry(cut, () => cut.Find(".enc-lib-edit input").Input("Three"));
        Retry(cut, () => cut.Find(".enc-lib-edit button:not([disabled])").Click());
        cut.WaitForAssertion(() => renamed.Should().NotBeNull(), Wait);
        cut.WaitForAssertion(() => cut.FindAll("li.enc-lib-row b.enc-lib-name").Select(n => n.TextContent).Should().Equal("Three", "Two"), Wait);

        Retry(cut, () => cut.Find("button[aria-label='Delete Two']:not([disabled])").Click());
        cut.FindAll("li.enc-lib-row").Should().HaveCount(2, "nothing is deleted before the confirm");
        Retry(cut, () => cut.Find(".enc-lib-confirm button:not([disabled])").Click());
        cut.WaitForAssertion(() => cut.FindAll("li.enc-lib-row").Should().ContainSingle(), Wait);
        deleted.Should().NotBeNull();
    }

    [Fact]
    public async Task Library_uses_an_encounter_in_a_campaign_the_user_runs_and_shows_the_link()
    {
        var run = await pg.CampaignAsync(OwnerId, "Run");
        var play = await pg.CampaignAsync(PlayerId, "Play");
        await pg.MemberAsync(play, OwnerId, CampaignRole.Player);
        await SaveAsync(OwnerId, "One");
        using var _ = pg.Session.RunAsUser(OwnerId);
        Services();
        var cut = _ctx.Render<EncounterLibraryPanel>(p => p.Add(x => x.UserId, OwnerId));
        cut.WaitForAssertion(() => cut.FindAll("li.enc-lib-row").Should().ContainSingle(), Wait);

        Retry(cut, () => cut.Find("button[aria-label='Use in campaign… One']").Click());
        cut.FindAll(".enc-lib-use option").Select(o => o.TextContent).Should().Equal("Run");
        Retry(cut, () => cut.Find(".enc-lib-use button:not(.btn--ghost)").Click());

        cut.WaitForAssertion(() => cut.Find(".enc-lib-used").TextContent.Should().Be("Used in: Run"), Wait);
        (await Repo().ListForCampaignAsync(run, Ct)).Should().ContainSingle();
    }

    // ----- the campaign page's Encounters tab -----

    private IRenderedComponent<CampaignEncountersPanel> RenderTab(long campaign, long user, EventCallback? lookOnly = null)
    {
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddSingleton(pg.Gate);
        return _ctx.Render<CampaignEncountersPanel>(p =>
        {
            p.Add(x => x.CampaignId, campaign).Add(x => x.UserId, user);
            if (lookOnly is { } callback) p.Add(x => x.OnLookOnly, callback);
        });
    }

    private static Task LiveAsync(IRenderedComponent<CampaignEncountersPanel> cut, CampaignPart part)
    {
        var live = cut.FindComponent<LiveUpdates>().Instance;
        return cut.InvokeAsync(() => live.OnChanged.InvokeAsync(new LiveChange(part, null)));
    }

    private static string[] Badges(IRenderedComponent<CampaignEncountersPanel> cut) =>
        [.. cut.FindAll("li.camp-enc-row .camp-enc-badge").Select(b => b.TextContent.Trim())];

    [Fact]
    public async Task A_defeated_encounter_says_so_and_can_be_set_to_not_used()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var fought = await pg.EncounterAsync(c, "Fought");
        await pg.EncounterAsync(c, "Waiting");
        await pg.FightOfAsync(c, fought, defeated: true);
        using var _ = pg.Session.RunAsUser(CoDmId);
        Services();
        var cut = RenderTab(c, CoDmId);
        cut.WaitForAssertion(() => Badges(cut).Should().BeEquivalentTo([EncounterLibraryRules.DefeatedBadge, EncounterLibraryRules.NotUsedBadge]), Wait);
        cut.FindAll("button[aria-label='Set to not used Waiting']").Should().BeEmpty();

        cut.Do(() => cut.Find("button[aria-label='Set to not used Fought']").Click());

        cut.WaitForAssertion(() => Badges(cut).Should().Equal(EncounterLibraryRules.NotUsedBadge, EncounterLibraryRules.NotUsedBadge), Wait);
        cut.FindAll("button[aria-label='Set to not used Fought']").Should().BeEmpty();
    }

    [Fact]
    public async Task The_tab_of_an_archived_campaign_is_read_only()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: true);
        var fought = await pg.EncounterAsync(c, "Fought");
        await pg.FightOfAsync(c, fought, defeated: true);
        using var _ = pg.Session.RunAsUser(CoDmId);
        Services();

        var cut = RenderTab(c, CoDmId);

        cut.WaitForAssertion(() => cut.FindAll("li.camp-enc-row").Should().ContainSingle(), Wait);
        Badges(cut).Should().Equal(EncounterLibraryRules.DefeatedBadge);
        cut.FindAll("button").Should().BeEmpty();
    }

    [Fact]
    public async Task The_tab_empties_itself_when_the_role_goes()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await pg.EncounterAsync(c, "Secret");
        using var _ = pg.Session.RunAsUser(CoDmId);
        Services();
        var cut = RenderTab(c, CoDmId);
        cut.WaitForAssertion(() => cut.FindAll("li.camp-enc-row").Should().ContainSingle(), Wait);

        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == c && m.UserId == CoDmId)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.Role, CampaignRole.Player), Ct);
        await LiveAsync(cut, CampaignPart.Members);

        cut.WaitForAssertion(() => cut.Markup.Trim().Should().BeEmpty(), Wait);
    }

    [Fact]
    public async Task The_tab_adds_from_my_encounters_and_removes()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await SaveAsync(CoDmId, "Mine");
        using var _ = pg.Session.RunAsUser(CoDmId);
        Services();
        var cut = RenderTab(c, CoDmId);
        cut.WaitForAssertion(() => cut.Find(".camp-enc-empty"), Wait);

        cut.Do(() => cut.Find("button.camp-enc-add").Click());
        cut.WaitForAssertion(() => cut.FindAll("li.enc-pick-row b").Select(o => o.TextContent).Should().Equal("Mine"), Wait);
        // The environment dropdown narrows the list ("Mine" is a forest encounter).
        cut.Do(() => cut.Find("select.encounter-environment").Change("urban"));
        cut.WaitForAssertion(() => cut.FindAll("li.enc-pick-row").Should().BeEmpty(), Wait);
        cut.Do(() => cut.Find("select.encounter-environment").Change("forest"));
        cut.WaitForAssertion(() => cut.FindAll("li.enc-pick-row").Should().ContainSingle(), Wait);
        cut.Do(() => cut.Find("button[aria-label='Add Mine']").Click());
        // The picker stays open for the next one and marks what the campaign has.
        cut.WaitForAssertion(() => cut.Find("li.enc-pick-row .enc-pick-added"), Wait);
        cut.Do(() => cut.Find(".map-picker-head button:not([disabled])").Click());
        cut.WaitForAssertion(() => cut.FindAll("li.camp-enc-row").Should().ContainSingle(), Wait);

        // Removing asks first: Cancel keeps it.
        cut.Do(() => cut.Find("button[aria-label='Remove Mine']").Click());
        cut.WaitForAssertion(() => cut.Find(".clear-confirm").TextContent.Should().Contain("Mine"), Wait);
        cut.Do(() => cut.Find(".clear-confirm .btn-cancel").Click());
        cut.WaitForAssertion(() => cut.Find("button[aria-label='Remove Mine']"), Wait);
        await using (var db = pg.NewContext())
            (await db.CampaignEncounters.CountAsync(e => e.CampaignId == c, Ct)).Should().Be(1);

        cut.Do(() => cut.Find("button[aria-label='Remove Mine']").Click());
        cut.Do(() => cut.Find(".clear-confirm .btn-danger").Click());
        cut.WaitForAssertion(() => cut.FindAll("li.camp-enc-row").Should().BeEmpty(), Wait);
        (await Repo().ListPageAsync(CoDmId, null, 1, 100, Ct)).Items.Should().ContainSingle("the saved encounter stays");
    }

    private GatedDbFactory GatedServices()
    {
        var db = new GatedDbFactory(new TestDb(pg));
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new EncounterLibraryRepository(db, TimeProvider.System, new RecordingAnnouncer()));
        _ctx.Services.AddSingleton(pg.Session);
        return db;
    }

    // The next call fails; the reads after it work.
    [Fact]
    public async Task Save_bar_second_press_while_saving_saves_once()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        var db = GatedServices();
        var saves = 0;
        var cut = _ctx.Render<EncounterSaveBar>(p => p
            .Add(c => c.State, State()).Add(c => c.UserId, OwnerId)
            .Add(c => c.OnSaved, EventCallback.Factory.Create<(long Id, string Name)>(this, _ => saves++)));
        cut.Do(() => cut.Find("button.enc-save-open").Click());
        cut.Do(() => cut.Find("input.enc-save-name").Input("Once"));

        var calls = db.Calls;
        var gate = db.Hold();
        cut.Do(() => cut.Find("button.enc-save-ok").Click());
        cut.Do(() => cut.Find("button.enc-save-ok").Click());
        await cut.InvokeAsync(() => { }); // a click can still be queued behind a render
        (db.Calls - calls).Should().Be(1);
        cut.Find("button.enc-save-ok").HasAttribute("disabled").Should().BeTrue();

        db.Before = null;
        gate.SetResult();
        cut.WaitForAssertion(() => cut.Find(".enc-save-message[role=status]").TextContent.Should().Be(EncounterLibraryRules.SavedText), Wait);
        saves.Should().Be(1);
        (await Repo().ListPageAsync(OwnerId, null, 1, 100, Ct)).Items.Should().ContainSingle();
    }

    // ----- the Game table's start list -----

    private readonly List<(string Name, bool RollHp, bool Hidden)> _starts = [];
    private Func<Task<bool>> _started = () => Task.FromResult(true);

    private IRenderedComponent<EncounterStartList> RenderStartList(long campaign) =>
        _ctx.Render<EncounterStartList>(p => p
            .Add(x => x.CampaignId, campaign)
            .Add(x => x.Start, (CampaignEncounterView e, bool rollHp, bool hidden) =>
            {
                _starts.Add((e.Name, rollHp, hidden));
                return _started();
            }));

    private static string[] Startable(IRenderedComponent<EncounterStartList> cut) =>
        [.. cut.FindAll("li.start-enc-row .start-enc-name").Select(n => n.TextContent.Trim())];

    private static void Tick(IRenderedComponent<EncounterStartList> cut, string label) =>
        cut.Do(() => cut.Find($"label.start-enc-opt:contains('{label}') input").Change(true));

    private static bool Ticked(IRenderedComponent<EncounterStartList> cut, string label) =>
        cut.Find($"label.start-enc-opt:contains('{label}') input").HasAttribute("checked");

    [Fact]
    public async Task The_start_list_shows_what_is_not_defeated_and_starts_with_the_ticked_choices()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var fought = await pg.EncounterAsync(c, "Fought");
        var fled = await pg.EncounterAsync(c, "Fled");
        await pg.FightOfAsync(c, fought, defeated: true);
        await pg.FightOfAsync(c, fled, defeated: false);
        using var _ = pg.Session.RunAsUser(OwnerId);
        Services();
        var cut = RenderStartList(c);
        cut.WaitForAssertion(() => Startable(cut).Should().Equal("Fled"), Wait);
        cut.Find(".start-enc-summary").TextContent.Should().Contain("4× Goblin, 1× Ogre");

        Tick(cut, EncounterLibraryRules.HiddenText);
        cut.Do(() => cut.Find("button[aria-label='Start fight Fled']").Click());

        cut.WaitForAssertion(() => _starts.Should().Equal(("Fled", false, true)), Wait);
    }

    [Fact]
    public async Task The_start_list_keeps_its_ticks_and_follows_a_live_reload()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var first = await pg.EncounterAsync(c, "First");
        using var _ = pg.Session.RunAsUser(OwnerId);
        Services();
        var cut = RenderStartList(c);
        cut.WaitForAssertion(() => Startable(cut).Should().Equal("First"), Wait);
        Tick(cut, EncounterLibraryRules.RollHpText);
        Tick(cut, EncounterLibraryRules.HiddenText);

        await pg.EncounterAsync(c, "Second");
        await pg.FightOfAsync(c, first, defeated: true);
        await cut.InvokeAsync(cut.Instance.ReloadFromLiveAsync);

        cut.WaitForAssertion(() => Startable(cut).Should().Equal("Second"), Wait);
        Ticked(cut, EncounterLibraryRules.RollHpText).Should().BeTrue();
        Ticked(cut, EncounterLibraryRules.HiddenText).Should().BeTrue();
    }

    [Fact]
    public async Task A_refused_start_reads_the_list_again()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var gone = await pg.EncounterAsync(c, "Gone");
        using var _ = pg.Session.RunAsUser(OwnerId);
        Services();
        _started = async () =>
        {
            await Repo().RemoveFromCampaignAsync(gone, Ct);
            return false;
        };
        var cut = RenderStartList(c);
        cut.WaitForAssertion(() => Startable(cut).Should().Equal("Gone"), Wait);

        cut.Do(() => cut.Find("button[aria-label='Start fight Gone']").Click());

        cut.WaitForAssertion(() => Startable(cut).Should().BeEmpty(), Wait);
        cut.FindAll("p.error").Should().BeEmpty("the tracker says why");
    }

}
