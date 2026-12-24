using System.Security.Claims;

using AwesomeAssertions;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Members;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Tests.LevelUp;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The hero page over the real repositories and row-level security: what it offers to whom.</summary>
[Collection("postgres")]
public sealed class HeroPageTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;
    private static TimeSpan Wait => TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private readonly ISpellInfoService _spells = Substitute.For<ISpellInfoService>();
    private readonly IEntityRetrievalService _retrieval = Substitute.For<IEntityRetrievalService>(); // the build review
    private GatedDbFactory _db = null!; // the page's hero reads and writes
    private readonly SourceLog _sourceLog = new();
    private readonly FakeFightHp _fightHp = new();

    private sealed class SourceLog : ILogger<HeroPageSource>
    {
        public List<(LogLevel Level, Exception? Error, string Text)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Entries.Add((logLevel, exception, formatter(state, exception)));
    }

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _db = new GatedDbFactory(new TestDb(pg));
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private static CharacterSheet Sheet()
    {
        var sheet = ComponentWorld.PlainSheet();
        sheet.Features.Add(new CharacterFeature { Name = "Sneak Attack" });
        sheet.SpellsKnown = ["Alpha", "Beta"];
        sheet.SpellcastingAbility = "Intelligence";
        return sheet;
    }

    private IRenderedComponent<HeroDetail> Render(long campaign, long hero, long user, bool edit = false)
    {
        var cut = Open(campaign, hero, user, edit);
        cut.WaitForAssertion(() => cut.Find(".hero-detail .hero-toolbar"), Wait);
        return cut;
    }

    // The page as it is right after it was asked for: its reads may not have answered yet.
    private IRenderedComponent<HeroDetail> Open(long campaign, long hero, long user, bool edit = false, BastionService? bastions = null)
    {
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized($"user{user}");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, user.ToString()));
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var db = new TestDb(pg);
        var heroes = new HeroRepository(_db, TimeProvider.System, pg.Gate);
        var data = new MulticlassEngineTests.FakeClassData();
        var engine = new LevelUpEngine(data, new LevelUpPlanner());
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(heroes);
        _ctx.Services.AddSingleton(new CampaignRepository(db, TimeProvider.System, pg.Gate, pg.Session));
        _ctx.Services.AddSingleton(pg.Gate);
        _ctx.Services.AddSingleton(Members());
        _ctx.Services.AddSingleton(bastions ?? new BastionService(null!, null!, null!, null!, TimeProvider.System, null!)); // 2024 only
        _ctx.Services.AddSingleton(new BuildFollowService(heroes, new PopularBuildRepository(db)));
        _ctx.Services.AddSingleton<IClassDataSource>(data);
        _ctx.Services.AddSingleton(engine);
        _ctx.Services.AddSingleton(new HeroLevelUpService(engine, data, heroes));
        _ctx.Services.AddSingleton(Substitute.For<IEquipmentCatalog>());
        _ctx.Services.AddSingleton(_spells);
        _ctx.Services.AddSingleton(Substitute.For<ILanguageCatalog>());
        _ctx.Services.AddSingleton(new BuildCritiqueService(heroes, _retrieval));
        _ctx.Services.AddSingleton(new HeroSpellLoadoutRepository(db, TimeProvider.System, new RecordingAnnouncer()));
        _ctx.Services.AddSingleton(pg.Session);
        _ctx.Services.AddSingleton(new HeroSummaryService(new PopularBuildRepository(db), data));
        _ctx.Services.AddSingleton(new DndMcpAICsharpFun.Features.Campaigns.State.HeroStateRepository(
            db, data, new FixedFeatureUses(), new DndMcpAICsharpFun.Features.Dice.CryptoRandomSource(), TimeProvider.System));
        _ctx.Services.AddSingleton<DndMcpAICsharpFun.Features.Combat.Live.IFightHeroHp>(_fightHp);
        _ctx.Services.AddSingleton(new DndMcpAICsharpFun.Features.Campaigns.Rests.RestRepository(
            db, data, new FixedFeatureUses(), new DndMcpAICsharpFun.Features.Dice.CryptoRandomSource(), TimeProvider.System));
        _ctx.Services.AddScoped<IHeroPageSource, HeroPageSource>();
        _ctx.Services.AddSingleton<ILogger<HeroPageSource>>(_sourceLog);
        var query = edit ? "?edit=true" : "";
        _ctx.Services.GetRequiredService<NavigationManager>().NavigateTo($"/campaigns/{campaign}/heroes/{hero}{query}");
        return _ctx.Render<HeroDetail>(p => p.Add(c => c.CampaignId, campaign).Add(c => c.HeroId, hero));
    }

    // The page renders again after its own reads; an element found before one is stale, so the click is tried again.
    private static void Press(IRenderedComponent<HeroDetail> cut, string selector, string text) =>
        cut.WaitForAssertion(() => cut.FindAll(selector).Single(b => b.TextContent.Trim() == text).Click(), Wait);

    private static void OpenTab(IRenderedComponent<HeroDetail> cut, string tab) => Press(cut, "button.page-tab", tab);

    private static bool Offers(IRenderedComponent<HeroDetail> cut, string button) =>
        cut.FindAll("button").Any(b => b.TextContent.Trim() == button);

    private CampaignMemberService Members() => new(new TestDb(pg), pg.Gate, new RecordingAnnouncer());

    // Finds and clicks on the page's own thread, so no render comes between the two.
    private static Task ClickAsync(IRenderedComponent<HeroDetail> cut, Func<AngleSharp.Dom.IElement> button) =>
        cut.InvokeAsync(() => button().ClickAsync(new()));

    // The message another user's change sends to the open page.
    private static Task LiveAsync(IRenderedComponent<HeroDetail> cut, CampaignPart part, long? item = null)
    {
        var live = cut.FindComponent<LiveUpdates>().Instance;
        return cut.InvokeAsync(() => live.OnChanged.InvokeAsync(new LiveChange(part, item)));
    }

    private async Task<(long Campaign, long Hero)> SeedAsync(long heroOwner = OwnerId)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        return (c, await ComponentWorld.HeroAsync(pg, c, heroOwner, "Mira", Sheet()));
    }

    // A hero with slots and hit points to spend; its first version makes the state.
    private async Task<(long Campaign, long Hero)> SeedCasterAsync()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var sheet = Sheet();
        sheet.MaxHitPoints = 30;
        sheet.CurrentHitPoints = 12;
        sheet.SpellSlots = [3, 0, 0, 0, 0, 0, 0, 0, 0];
        return (c, await ComponentWorld.HeroAsync(pg, c, OwnerId, "Mira", sheet));
    }

    [Fact]
    public async Task Exhaustion_4_halves_the_maximum_and_the_speed_on_the_page_and_names_itself()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var sheet = Sheet();
        (sheet.MaxHitPoints, sheet.CurrentHitPoints, sheet.Speed) = (30, 12, 30);
        var hero = await ComponentWorld.HeroAsync(pg, c, OwnerId, "Mira", sheet);
        await using (var db = pg.NewContext())
        {
            await db.HeroStates.Where(s => s.HeroId == hero)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Exhaustion, 3), Xunit.TestContext.Current.CancellationToken);
        }

        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, hero, OwnerId);
        cut.WaitForAssertion(() => cut.Find(".now-hp").TextContent.Should().Contain("12 / 30"), Wait);
        cut.Find(".combat-stats").TextContent.Should().Contain("Max HP 30").And.Contain("Speed 15 ft Exhaustion 3");

        await ClickAsync(cut, () => cut.Find("button[aria-label='Raise exhaustion']"));

        cut.WaitForAssertion(() =>
        {
            cut.Find(".combat-stats").TextContent.Should()
                .Contain("Max HP 15 Exhaustion 4").And.Contain("Speed 15 ft Exhaustion 4");
            cut.Find(".now-hp").TextContent.Should().Contain("12 / 15").And.Contain("Exhaustion 4");
        }, Wait);
    }

    [Fact]
    public async Task A_2024_hero_with_exhaustion_2_shows_a_lower_speed_and_the_same_maximum()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var sheet = Sheet();
        (sheet.MaxHitPoints, sheet.CurrentHitPoints, sheet.Speed) = (30, 30, 30);
        var hero = await ComponentWorld.HeroAsync(pg, c, OwnerId, "Mira", sheet);
        await using (var db = pg.NewContext())
        {
            var ct = Xunit.TestContext.Current.CancellationToken;
            await db.Campaigns.Where(x => x.Id == c)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Edition, DndVersion.Edition2024), ct);
            await db.HeroStates.Where(s => s.HeroId == hero)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Exhaustion, 2), ct);
        }

        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, hero, OwnerId);

        cut.WaitForAssertion(() =>
        {
            cut.Find(".combat-stats").TextContent.Should()
                .Contain("Speed 20 ft Exhaustion 2").And.Contain("Max HP 30").And.NotContain("Max HP 30 Exhaustion");
            cut.Find(".now-hp").TextContent.Should().Contain("30 / 30").And.NotContain("Exhaustion");
        }, Wait);
    }

    [Fact]
    public async Task The_current_sheet_starts_with_the_Now_panel_and_says_the_values_there_only()
    {
        var (c, hero) = await SeedCasterAsync();
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = Render(c, hero, OwnerId);

        cut.WaitForAssertion(() => cut.Find(".sheet-col").Children[0].ClassList.Should().Contain("now-panel"), Wait);
        cut.Find(".now-hp").TextContent.Should().Contain("12 / 30");
        cut.Find(".combat-stats").TextContent.Should().Contain("Max HP").And.NotContain("12");
        cut.FindAll(".spell-slots").Should().BeEmpty();

        await ClickAsync(cut, () => cut.Find("button[aria-label='Level 1 slot, 3 of 3 left: spend one']"));

        cut.WaitForAssertion(() => cut.FindAll("button[aria-label^='Level 1 slot, 2 of 3 left']").Should().HaveCount(3), Wait);
        await using var db = pg.NewContext();
        (await db.HeroStates.SingleAsync(s => s.HeroId == hero, Ct)).UsedSlots[0].Should().Be(1);
        (await db.HeroSnapshots.CountAsync(s => s.HeroId == hero, Ct)).Should().Be(1);
    }

    [Fact]
    public async Task A_long_rest_from_the_page_gives_the_hit_points_back()
    {
        var (c, hero) = await SeedCasterAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, hero, OwnerId);

        Press(cut, ".rest-box button", "Long rest");
        cut.WaitForAssertion(() => cut.Find(".rest-gains").TextContent.Should().Contain("+18 HP"), Wait);
        Press(cut, ".rest-box button", "Take the long rest");

        cut.WaitForAssertion(() => cut.Find(".now-hp").TextContent.Should().Contain("30 / 30"), Wait);
        cut.Find(".rest-box [role=status]").TextContent.Should().Be("Long rest taken: +18 HP.");
        await using var db = pg.NewContext();
        (await db.HeroStates.SingleAsync(s => s.HeroId == hero, Ct)).CurrentHp.Should().Be(30);
    }

    [Fact]
    public async Task In_a_fight_the_panel_shows_the_hit_points_of_the_fight_and_follows_them()
    {
        var (c, hero) = await SeedCasterAsync();
        await using (var seed = pg.NewContext())
        {
            var fight = seed.Combats.Add(new global::DndMcpAICsharpFun.Features.Combat.Combat
            {
                UserId = OwnerId, CampaignId = c, Name = "Fight", Edition = DndVersion.Edition2014,
                Status = DndMcpAICsharpFun.Features.Combat.CombatStatus.Active, CreatedAt = DateTime.UtcNow,
            }).Entity;
            await seed.SaveChangesAsync(Ct);
            seed.Combatants.Add(new DndMcpAICsharpFun.Features.Combat.Combatant
            {
                CombatId = fight.Id, HeroId = hero, Name = "Mira", IsPlayer = true, MaxHp = 30, CurrentHp = 12,
            });
            await seed.SaveChangesAsync(Ct);
        }
        _fightHp.Hp[hero] = new(12, 30);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, hero, OwnerId);
        cut.WaitForAssertion(() => cut.Find(".now-hp").TextContent.Should().Contain("12 / 30"), Wait);

        _fightHp.Hp[hero] = new(4, 28, 3);
        await LiveAsync(cut, CampaignPart.Combat);

        cut.WaitForAssertion(() => cut.Find(".now-hp").TextContent.Should().Contain("4 / 28"), Wait);
        cut.Find(".now-panel").TextContent.Should().Contain("Temp 3");
        cut.Find(".now-panel").TextContent.Should().Contain("In a fight: HP changes on the Game table.");
    }

    [Fact]
    public async Task The_owner_copies_the_hero_into_another_campaign_and_lands_on_the_copy()
    {
        var (c, hero) = await SeedCasterAsync();
        var target = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, hero, OwnerId);

        await ClickAsync(cut, () => cut.FindAll(".hero-toolbar button").Single(b => b.TextContent.Trim() == "Copy to campaign"));
        cut.WaitForAssertion(() => cut.FindAll(".hero-copy select").Should().HaveCount(2), Wait);
        cut.FindAll(".hero-copy select option").Select(o => o.GetAttribute("value")).Should().NotContain(c.ToString());
        await cut.FindAll(".hero-copy select")[0].ChangeAsync(new() { Value = target.ToString() });
        cut.WaitForAssertion(() => cut.Find(".hero-copy .btn-primary").HasAttribute("disabled").Should().BeFalse(), Wait);
        await ClickAsync(cut, () => cut.Find(".hero-copy .btn-primary"));

        await using var db = pg.NewContext();
        var copy = await db.Heroes.SingleAsync(h => h.CampaignId == target, Ct);
        var nav = _ctx.Services.GetRequiredService<NavigationManager>();
        cut.WaitForAssertion(() => nav.Uri.Should().EndWith($"/campaigns/{target}/heroes/{copy.Id}"), Wait);
        copy.Name.Should().Be("Mira");
        (await db.HeroStates.SingleAsync(s => s.HeroId == copy.Id, Ct)).CurrentHp.Should().Be(30);
        (await db.HeroStates.SingleAsync(s => s.HeroId == hero, Ct)).CurrentHp.Should().Be(12);
    }

    [Fact]
    public async Task Another_members_hero_has_no_copy_button()
    {
        var (c, hero) = await SeedAsync(PlayerId);
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = Render(c, hero, OwnerId);

        cut.WaitForAssertion(() => cut.Find(".now-panel"), Wait);
        cut.FindAll(".hero-toolbar button").Select(b => b.TextContent.Trim()).Should().NotContain("Copy to campaign");
    }

    [Fact]
    public async Task An_old_version_has_no_Now_panel_and_keeps_its_slots()
    {
        var (c, hero) = await SeedCasterAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, hero, OwnerId);

        OpenTab(cut, "History");
        cut.WaitForAssertion(() => cut.Find("button.history-item").Click(), Wait);

        cut.WaitForAssertion(() => cut.Find(".history-notice").Should().NotBeNull(), Wait);
        cut.FindAll(".now-panel").Should().BeEmpty();
        cut.Find(".spell-slots").TextContent.Trim().Should().Be("Lv 1: 3");
    }

    [Fact]
    public async Task The_editor_has_no_Current_HP_and_no_Now_panel()
    {
        var (c, hero) = await SeedCasterAsync();
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = Render(c, hero, OwnerId, edit: true);

        cut.WaitForAssertion(() => Offers(cut, "Save Character").Should().BeTrue(), Wait);
        cut.Markup.Should().Contain("Max HP").And.NotContain("Current HP");
        cut.FindAll(".now-panel").Should().BeEmpty();
    }

    [Theory]
    [InlineData(PlayerId, false)]
    [InlineData(CoDmId, true)]
    public async Task The_database_and_the_panel_agree_on_who_may_press(long who, bool may)
    {
        var (c, hero) = await SeedCasterAsync();
        using var user = pg.Session.RunAsUser(who);

        var cut = Render(c, hero, who);

        cut.WaitForAssertion(() => cut.Find(".now-hp").TextContent.Should().Contain("12 / 30"), Wait);
        cut.FindAll(".now-panel button").Any().Should().Be(may);
    }

    [Theory]
    [InlineData(PlayerId, OwnerId, false)]
    [InlineData(ViewerId, OwnerId, false)]
    [InlineData(CoDmId, OwnerId, true)]
    [InlineData(PlayerId, PlayerId, true)]
    public async Task Old_sheets_and_the_review_are_offered_only_to_who_can_open_them(long who, long heroOwner, bool offered)
    {
        var (c, hero) = await SeedAsync(heroOwner);
        using var user = pg.Session.RunAsUser(who);
        var cut = Render(c, hero, who);

        OpenTab(cut, "History");
        cut.WaitForAssertion(() => cut.FindAll(".history-item").Should().ContainSingle("the list itself stays"), Wait);
        cut.FindAll("button.history-item").Should().HaveCount(offered ? 1 : 0);

        OpenTab(cut, "Summary");
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("Strengths"), Wait);
        Offers(cut, "Review this build").Should().Be(offered);
    }

    [Fact]
    public async Task The_edit_address_opens_no_editor_for_someone_who_may_not_edit()
    {
        var (c, hero) = await SeedAsync();
        using var user = pg.Session.RunAsUser(ViewerId);

        var cut = Render(c, hero, ViewerId, edit: true);

        Offers(cut, "Save Character").Should().BeFalse();
    }

    [Fact]
    public async Task A_second_click_while_the_sheet_is_saving_adds_one_snapshot()
    {
        var (c, hero) = await SeedAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, hero, OwnerId, edit: true);
        cut.WaitForAssertion(() => Offers(cut, "Save Character").Should().BeTrue(), Wait);
        cut.Do(() => cut.FindAll("button").Single(b => b.TextContent.Trim() == "Save Character").Click());
        AngleSharp.Dom.IElement Save() => cut.FindAll("button").Single(b => b.TextContent.Trim() == "Save Snapshot");

        var gate = _db.Hold();
        Save().Click();
        Save().Click();
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => cut.FindAll(".save-prompt").Should().BeEmpty(), Wait);
        await using var db = pg.NewContext();
        (await db.HeroSnapshots.CountAsync(s => s.HeroId == hero, Ct)).Should().Be(2);
    }

    [Fact]
    public async Task A_late_spell_answer_does_not_fill_another_spells_popup()
    {
        var (c, hero) = await SeedAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var alpha = new TaskCompletionSource<SpellInfo?>();
        _spells.GetAsync("Alpha", Arg.Any<DndVersion>(), Arg.Any<CancellationToken>()).Returns(alpha.Task);
        _spells.GetAsync("Beta", Arg.Any<DndVersion>(), Arg.Any<CancellationToken>()).Returns(Info("Beta text"));
        var cut = Render(c, hero, OwnerId);
        void Open(string spell) => Press(cut, "button.chip-text--button", spell);

        Open("Alpha");
        cut.WaitForAssertion(() => cut.Find("button.spell-close").Click(), Wait);
        Open("Beta");
        cut.WaitForAssertion(() => cut.Find(".spell-dialog").TextContent.Should().Contain("Beta text"), Wait);
        await cut.InvokeAsync(() => alpha.SetResult(Info("Alpha text")));
        cut.Render();

        cut.Find(".spell-dialog").TextContent.Should().Contain("Beta text").And.NotContain("Alpha text");

        static SpellInfo Info(string text) => new("Spell", 1, "Evocation", "1 action", "60 feet", "V", "Instantaneous", text, "PHB");
    }

    [Fact]
    public async Task A_Co_DM_who_becomes_a_Viewer_loses_edit_and_level_up_without_a_reload()
    {
        var (c, hero) = await SeedAsync();
        using var user = pg.Session.RunAsUser(CoDmId);
        var cut = Render(c, hero, CoDmId);
        Offers(cut, "Edit").Should().BeTrue();
        Offers(cut, "Level up").Should().BeTrue();

        using (pg.Session.RunAsUser(OwnerId))
            (await Members().ChangeRoleAsync(c, OwnerId, CoDmId, CampaignRole.Viewer, Ct)).Should().BeTrue();
        await LiveAsync(cut, CampaignPart.Members);

        cut.WaitForAssertion(() => Offers(cut, "Edit").Should().BeFalse(), Wait);
        Offers(cut, "Level up").Should().BeFalse();
        cut.Find("h1").TextContent.Should().Be("Mira", "a Viewer still reads the hero");
    }

    [Fact]
    public async Task A_hero_that_loads_late_does_not_replace_the_hero_opened_after_it()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var first = await ComponentWorld.HeroAsync(pg, c, OwnerId, "Mira", ComponentWorld.PlainSheet());
        var second = await ComponentWorld.HeroAsync(pg, c, OwnerId, "Tarn", ComponentWorld.PlainSheet());
        using var user = pg.Session.RunAsUser(OwnerId);
        var gate = new TaskCompletionSource();
        _db.Before = () =>
        {
            _db.Before = null; // only the first hero's first read waits
            return gate.Task;
        };
        var cut = Open(c, first, OwnerId);

        cut.Render(p => p.Add(x => x.CampaignId, c).Add(x => x.HeroId, second));
        cut.WaitForAssertion(() => cut.Find("h1").TextContent.Should().Be("Tarn"), Wait);
        var renders = cut.RenderCount;
        await cut.InvokeAsync(() => gate.SetResult());
        // The page renders once more when the first load has ended, whatever it did with its answer.
        cut.WaitForState(() => cut.RenderCount > renders, Wait);

        cut.Find("h1").TextContent.Should().Be("Tarn");
    }

    [Fact]
    public async Task A_review_of_a_hero_that_changed_while_it_ran_is_dropped()
    {
        var (c, hero) = await SeedAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var search = new TaskCompletionSource<IList<EntityDiagnosticResult>>();
        _retrieval.SearchDiagnosticAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>()).Returns(search.Task);
        var cut = Render(c, hero, OwnerId);
        OpenTab(cut, "Summary");
        Press(cut, "button", "Review this build");
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("Working…"), Wait);

        var newer = Sheet();
        newer.SetSingleClass("Rogue", "", 6);
        await using (var db = pg.NewContext())
        {
            db.HeroSnapshots.Add(new HeroSnapshot(0, hero, 1, "Level 6", 6, DateTime.UtcNow.AddMinutes(1), newer));
            await db.SaveChangesAsync(Ct);
        }
        await LiveAsync(cut, CampaignPart.Party, hero);
        cut.WaitForAssertion(() => cut.Find(".hero-subline").TextContent.Should().Contain("Rogue 6"), Wait);
        await cut.InvokeAsync(() => search.SetResult([]));

        cut.WaitForAssertion(() => cut.Find(".critique-section").TextContent.Should().Contain(HeroPageRules.ReviewHeroChangedText), Wait);
        cut.Find(".critique-section").TextContent.Should().NotContain("No issues found").And.NotContain("Untaken Choices");
    }

    [Fact]
    public async Task A_player_removed_while_editing_keeps_the_typed_value_and_saves_it_to_the_practice_hero()
    {
        var (c, hero) = await SeedAsync(PlayerId);
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = Render(c, hero, PlayerId, edit: true);
        cut.WaitForAssertion(() => Offers(cut, "Save Character").Should().BeTrue(), Wait);
        AngleSharp.Dom.IElement ArmorClass() =>
            cut.FindAll(".edit-grid label").Single(l => l.TextContent.Trim().StartsWith("AC", StringComparison.Ordinal))
                .QuerySelector("input")!;
        ArmorClass().Change("17");

        using (pg.Session.RunAsUser(OwnerId))
            (await Members().RemoveAsync(c, OwnerId, PlayerId, Ct)).Should().BeTrue();
        await LiveAsync(cut, CampaignPart.Members);

        cut.WaitForAssertion(() => cut.Markup.Should().Contain(HeroLiveAccess.LeftCampaignText), Wait);
        ArmorClass().GetAttribute("value").Should().Be("17");

        Press(cut, "button", "Save Character");
        Press(cut, "button", "Save Snapshot");

        var nav = _ctx.Services.GetRequiredService<BunitNavigationManager>();
        cut.WaitForAssertion(() => new Uri(nav.Uri).PathAndQuery.Should().Be($"/heroes/{hero}"), Wait);
        nav.History.First().Options.ReplaceHistoryEntry.Should().BeTrue();
        await using var db = pg.NewContext();
        var saved = await db.HeroSnapshots.Where(s => s.HeroId == hero).OrderByDescending(s => s.Id).FirstAsync(Ct);
        saved.Sheet.ArmorClass.Should().Be(17);
        (await db.Heroes.SingleAsync(h => h.Id == hero, Ct)).CampaignId.Should().BeNull();
    }

    [Fact]
    public async Task The_sheet_is_shown_when_the_Bastion_links_cannot_be_read()
    {
        var c = await pg.CampaignAsync(OwnerId, "World", edition: DndVersion.Edition2024);
        var hero = await ComponentWorld.HeroAsync(pg, c, OwnerId, "Mira", Sheet());
        using var user = pg.Session.RunAsUser(OwnerId);
        var broken = new GatedDbFactory(new TestDb(pg));
        broken.Fail();
        var bastions = new BastionService(new BastionRepository(broken, TimeProvider.System, pg.Gate),
            null!, null!, null!, TimeProvider.System, null!);

        var cut = Open(c, hero, OwnerId, bastions: bastions);

        cut.WaitForAssertion(() => cut.Find(".sheet-columns").TextContent.Should().Contain("Sneak Attack"), Wait);
        broken.Calls.Should().Be(1, "the links were asked for and the read failed");
        cut.FindAll(".bastion-link").Should().BeEmpty();
        _sourceLog.Entries.Should().ContainSingle(e => e.Level == LogLevel.Warning && e.Error != null)
            .Which.Text.Should().Contain($"hero {hero}");
    }

    [Fact]
    public async Task The_class_and_feature_fields_of_the_editor_have_names()
    {
        var (c, hero) = await SeedAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, hero, OwnerId, edit: true);
        cut.WaitForAssertion(() => Offers(cut, "Save Character").Should().BeTrue(), Wait);

        cut.FindAll(".class-edit-row select, .class-edit-row input, .feature-edit input").Should().HaveCount(5)
            .And.OnlyContain(f => f.HasAttribute("aria-label"));
    }
}