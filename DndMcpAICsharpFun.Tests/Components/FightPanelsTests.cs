using AngleSharp.Dom;

using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Encounters;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>
/// The DM's fight tracker and the players' fight panel, rendered over the real fight service (with its actors) and
/// row-level security: what each role sees of a running fight and what it can change.
/// </summary>
[Collection("postgres")]
public sealed class FightPanelsTests(PostgresFixture pg) : IAsyncLifetime
{
    // Numbers a player must never see unless the DM shows everything.
    private const int SecretHp = 4711;
    private const string RealName = "Goblin Boss";
    private const string PlayerName = "Shadow";
    private const string HiddenName = "Lich";

    private readonly BunitContext _ctx = new();
    private FightHarness? _fight;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public async ValueTask DisposeAsync()
    {
        _ctx.Dispose(); // the page goes first, then the fight it talks to
        if (_fight is not null) await _fight.DisposeAsync();
    }

    private async Task<(FightHarness Fight, long Campaign)> FightAsync(IRandomSource? random = null)
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var fight = _fight = await FightHarness.StartAsync(pg, campaign, random: random);
        (await fight.StartFightAsync("Ambush")).Refusal.Should().Be(FightRefusal.None);
        (await fight.AddFighterAsync(RealName, SecretHp, playerName: PlayerName)).Refusal.Should().Be(FightRefusal.None);
        (await fight.AddFighterAsync(HiddenName, 99, hidden: true)).Refusal.Should().Be(FightRefusal.None);
        // Initiative is rolled on adding; fixed here, so that the first turn (the open row) is the boss's.
        await InitiativeAsync(fight, RealName, 20);
        await InitiativeAsync(fight, HiddenName, 10);
        return (fight, campaign);
    }

    private static async Task InitiativeAsync(FightHarness fight, string name, int roll) =>
        await fight.DoAsync(FightHarness.Dm, new SetInitiative(await FighterIdAsync(fight, name), roll));

    /// <summary>Two player heroes (the Player's Mira, the Co-DM's Brom) drafted into the running fight by the DM.</summary>
    private static async Task AddPartyAsync(FightHarness fight, long campaign)
    {
        await fight.HeroAsync("Mira", 20, 20, PlayerId);
        await fight.HeroAsync("Brom", 30, 30, CoDmId);
        using var dm = fight.AsUser(OwnerId);
        (await fight.Service.AddPartyAsync(campaign, OwnerId)).Should().Be(FightRefusal.None);
    }

    private void Register(FightHarness fight)
    {
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(fight.Service);
        _ctx.Services.AddSingleton(fight.Rolls);
        _ctx.Services.AddSingleton(new CombatRepository(new TestDb(pg), TimeProvider.System, pg.Gate, null, pg.Session));
        _ctx.Services.AddSingleton(new HeroStateRepository(
            new ProbeDb(pg, fight.Probe), PartyRestCardTests.Classes(), new TestDoubles.FixedFeatureUses(),
            new CryptoRandomSource(), TimeProvider.System, fights: fight.HeroMax));
    }

    private IRenderedComponent<InitiativeTracker> RenderTracker(FightHarness fight, long campaign, long user, DndVersion edition = DndVersion.Edition2014)
    {
        Register(fight);
        return _ctx.Render<InitiativeTracker>(p => p
            .Add(c => c.CampaignId, campaign)
            .Add(c => c.UserId, user)
            .Add(c => c.Edition, edition));
    }

    private IRenderedComponent<PlayerFightPanel> RenderPlayerPanel(FightHarness fight, long campaign, long user)
    {
        Register(fight);
        var cut = _ctx.Render<PlayerFightPanel>(p => p.Add(c => c.CampaignId, campaign).Add(c => c.UserId, user));
        // The fight is read asynchronously; every world here has a running fight, so the head shows its name.
        cut.WaitForAssertion(() => cut.Find(".fight-name").TextContent.Should().Be("Ambush"), TimeSpan.FromSeconds(10));
        return cut;
    }

    private static IElement TrackerRow(IRenderedComponent<InitiativeTracker> cut, string name) =>
        cut.FindAll("li.combatant").Single(r => r.QuerySelector(".c-name")!.TextContent.Trim().StartsWith(name));

    private static void Press(IRenderedComponent<InitiativeTracker> cut, string name) =>
        cut.Do(() => TrackerRow(cut, name).QuerySelector("button.c-line-btn")!.Click());

    /// <summary>Presses the fighter's line unless it is open already, so that its controls are there.</summary>
    private static void Open(IRenderedComponent<InitiativeTracker> cut, string name)
    {
        Press(cut, name);
        cut.WaitForAssertion(() => TrackerRow(cut, name).QuerySelector(".c-detail").Should().NotBeNull(), TimeSpan.FromSeconds(10));
    }

    private static string OpenName(IRenderedComponent<InitiativeTracker> cut) =>
        cut.FindAll("li.combatant").Single(r => r.QuerySelector(".c-detail") is not null).QuerySelector(".c-name")!.TextContent.Trim();

    private static string HpText(IRenderedComponent<InitiativeTracker> cut, string name) =>
        TrackerRow(cut, name).QuerySelector(".c-hp-text")!.TextContent;

    private static void WaitForHp(IRenderedComponent<InitiativeTracker> cut, string name, int hp) =>
        cut.WaitForAssertion(() => HpText(cut, name).Should().StartWith($"{hp} "), TimeSpan.FromSeconds(10));

    private static void Hit(IRenderedComponent<InitiativeTracker> cut, string name, int amount)
    {
        cut.Do(() => TrackerRow(cut, name).QuerySelector("input.c-amount")!.Change(amount.ToString()));
        cut.Do(() => TrackerRow(cut, name).QuerySelector("button.c-hit")!.Click());
    }

    // Found and pressed in one go on the renderer: a render in between would replace the button.
    private static Task PressHitAsync(IRenderedComponent<InitiativeTracker> cut) =>
        cut.InvokeAsync(() => { TrackerRow(cut, RealName).QuerySelector("button.c-hit")!.Click(); });

    private static IElement PanelRow(IRenderedComponent<PlayerFightPanel> cut, string name) =>
        cut.FindAll("li.pf-row").Single(r => r.QuerySelector(".c-name")!.TextContent.Contains(name));

    private static void WaitForRows(IRenderedComponent<InitiativeTracker> cut, int count) =>
        cut.WaitForAssertion(() => cut.FindAll("li.combatant").Should().HaveCount(count), TimeSpan.FromSeconds(10));

    // ---- the DM's tracker ----

    [Fact]
    public async Task A_dm_sees_every_fighter_with_the_numbers_the_name_for_players_and_the_hidden_flag()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);

        var cut = RenderTracker(fight, campaign, OwnerId);

        WaitForRows(cut, 2);
        var boss = TrackerRow(cut, RealName);
        boss.QuerySelector(".c-hp-text")!.TextContent.Replace(" ", "").Should().Contain($"{SecretHp}/{SecretHp}HP");
        boss.QuerySelector(".c-player-name")!.TextContent.Should().Contain(PlayerName, "the first fighter's turn, so it is open");
        boss.QuerySelector(".c-hidden-tag").Should().BeNull();
        TrackerRow(cut, HiddenName).QuerySelector(".c-hidden-tag").Should().NotBeNull();
        cut.Find("button.fight-next").Should().NotBeNull();

        // A fight without heroes has no hit points to review: ending asks only whether to end it.
        await cut.Find("button.fight-end").ClickAsync(new());

        cut.Find(".end-review-title").TextContent.Should().Be(FightTrackerRules.EndQuestionText);
        cut.FindAll(".end-review-list").Should().BeEmpty();
        cut.Find(".end-review-actions .btn--primary").TextContent.Should().Be(FightTrackerRules.EndText);
        await cut.Find(".end-review-actions .btn--primary").ClickAsync(new());
        cut.WaitForAssertion(() => cut.Find(".fight-empty").Should().NotBeNull(), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task A_fighters_line_is_read_as_it_is_shown_hidden_downed_and_stable()
    {
        var (fight, campaign) = await FightAsync();
        await AddPartyAsync(fight, campaign);
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 4);

        Open(cut, "Mira");
        Hit(cut, "Mira", 20);
        WaitForHp(cut, "Mira", 0);
        cut.Do(() => TrackerRow(cut, "Mira").QuerySelector("select.c-successes")!.Change("3"));
        cut.WaitForAssertion(() => TrackerRow(cut, "Mira").QuerySelector("button.c-line-btn")!.TextContent
            .Should().Contain(FightTrackerRules.StableText), TimeSpan.FromSeconds(10));

        // An aria-label would replace what is inside the button, so a screen reader would miss what it doesn't repeat.
        var line = TrackerRow(cut, "Mira").QuerySelector("button.c-line-btn")!;
        line.HasAttribute("aria-label").Should().BeFalse();
        line.QuerySelectorAll("[role=img]").Select(m => m.GetAttribute("aria-label"))
            .Should().Contain(FightTrackerRules.SuccessesText(3));
        TrackerRow(cut, HiddenName).QuerySelector("button.c-line-btn")!.TextContent.Should().Contain("Hidden");
    }

    [Fact]
    public async Task A_second_next_turn_while_the_first_runs_is_ignored()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        fight.Probe.SlowNext(_ => true);

        var first = cut.Find("button.fight-next").ClickAsync(new());
        await fight.Probe.Entered.Task;
        var second = cut.Find("button.fight-next").ClickAsync(new());
        await Task.WhenAll(first, second);

        // Two fighters: a second advance would have started round 2.
        (await fight.FightAsync()).Round.Should().Be(1);
    }

    [Fact]
    public async Task Two_quick_hit_point_changes_are_both_sent()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        fight.Probe.SlowNext(_ => true);

        Task first = Task.CompletedTask;
        cut.Do(() => first = TrackerRow(cut, RealName).QuerySelector("button.c-hit")!.ClickAsync(new()));
        await fight.Probe.Entered.Task;
        Press(cut, HiddenName);
        Task second = Task.CompletedTask;
        cut.Do(() => second = TrackerRow(cut, HiddenName).QuerySelector("button.c-hit")!.ClickAsync(new()));
        await Task.WhenAll(first, second);

        var fighters = (await fight.FightAsync()).Fighters;
        fighters.Single(f => f.Name == RealName).CurrentHp.Should().Be(SecretHp - 1);
        fighters.Single(f => f.Name == HiddenName).CurrentHp.Should().Be(98);
    }

    [Fact]
    public async Task A_typed_value_is_saved_while_next_turn_is_still_running()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        fight.Probe.SlowNext(_ => true);

        var next = cut.Find("button.fight-next").ClickAsync(new());
        await fight.Probe.Entered.Task;
        var typed = TrackerRow(cut, RealName).QuerySelector("input.c-init")!.ChangeAsync(new() { Value = "17" });
        await Task.WhenAll(next, typed);

        (await fight.FightAsync()).Fighters.Single(f => f.Name == RealName).InitiativeRoll.Should().Be(17);
    }

    [Fact]
    public async Task An_amount_set_without_leaving_the_field_does_not_block_live_updates()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);

        // What an arrow next to the field (or Enter) sends: input and change, and no blur.
        await cut.InvokeAsync(() => TrackerRow(cut, RealName).QuerySelector("input.c-amount")!.Input("5"));
        await cut.InvokeAsync(() => TrackerRow(cut, RealName).QuerySelector("input.c-amount")!.Change("5"));
        var boss = (await fight.FightAsync()).Fighters.Single(f => f.Name == RealName);
        await fight.DoAsync(FightHarness.CoDm, new AdjustHp(boss.Id, -11));
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());

        cut.WaitForAssertion(
            () => TrackerRow(cut, RealName).QuerySelector(".c-hp-text")!.TextContent.Should().Contain($"{SecretHp - 11} "),
            TimeSpan.FromSeconds(5));
    }

    // ---- temporary hit points ----

    private static async Task<Fighter> MiraAsync(FightHarness fight) =>
        (await fight.FightAsync()).Fighters.Single(f => f.Name == "Mira");

    private static async Task GiveTempAsync(FightHarness fight, int amount) =>
        await fight.DoAsync(FightHarness.Dm, new GainTempHp((await MiraAsync(fight)).Id, amount));

    [Fact]
    public async Task The_end_review_shows_the_temporary_hit_points_and_asks_again_when_they_changed()
    {
        var (fight, campaign) = await FightAsync();
        await AddPartyAsync(fight, campaign);
        await GiveTempAsync(fight, 3);
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 4);
        await cut.Find("button.fight-end").ClickAsync(new());
        string Now() => cut.FindAll(".hp-review-row").Single(r => r.TextContent.Contains("Mira"))
            .QuerySelector(".muted")!.TextContent;
        Now().Should().Be("now 20, 3 temporary");

        await GiveTempAsync(fight, 9);
        cut.Do(() => cut.Find(".end-review-actions .btn--primary").Click());

        cut.WaitForAssertion(() => Now().Should().Be("now 20, 9 temporary"), TimeSpan.FromSeconds(10));
        (await fight.FightAsync()).Fighters.Should().NotBeEmpty("nothing was ended yet");
    }

    [Fact]
    public async Task A_player_given_the_tracker_sees_no_fighters_and_cannot_start_a_fight()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(PlayerId);
        var cut = RenderTracker(fight, campaign, PlayerId);
        // The empty panel is also what shows while the first read runs, so this waits for a whole read.
        await cut.InvokeAsync(cut.Instance.ReloadFromLiveAsync);
        (await fight.Service.GetForDmAsync(campaign, PlayerId)).Should().BeNull("a player has no DM view of the fight");
        cut.Find(".fight-empty").TextContent.Should().Contain("No fight running");
        cut.FindAll("li.combatant").Should().BeEmpty();
        cut.FindAll("button").Should().BeEmpty();
    }

    // ---- rounds ----

    [Fact]
    public async Task Only_the_dm_reads_the_rounds_of_a_running_fight()
    {
        var (fight, campaign) = await FightAsync();
        var boss = await FighterIdAsync(fight, RealName);
        await fight.DoAsync(FightHarness.Dm, new AdjustHp(boss, -7));

        using (fight.AsUser(OwnerId))
        {
            var dm = RenderTracker(fight, campaign, OwnerId);
            WaitForRows(dm, 2);
            dm.Do(() => dm.Find("button.fight-rounds-open").Click());
            dm.Find(".fight-rounds-list").TextContent.Should().Contain($"{RealName} is hit for 7");
        }

        using var user = fight.AsUser(PlayerId);
        var panel = _ctx.Render<PlayerFightPanel>(p => p.Add(c => c.CampaignId, campaign).Add(c => c.UserId, PlayerId));
        panel.WaitForAssertion(() => panel.FindAll("li.pf-row").Should().HaveCount(1), TimeSpan.FromSeconds(10));
        panel.FindAll(".fight-rounds").Should().BeEmpty();
        var tracker = _ctx.Render<InitiativeTracker>(p => p
            .Add(c => c.CampaignId, campaign).Add(c => c.UserId, PlayerId).Add(c => c.Edition, DndVersion.Edition2014));
        await tracker.InvokeAsync(tracker.Instance.ReloadFromLiveAsync);
        tracker.FindAll(".fight-rounds").Should().BeEmpty();
    }

    [Fact]
    public async Task A_past_fights_lines_are_read_only_when_its_rounds_are_opened()
    {
        var (fight, campaign) = await FightAsync();
        static string Lines(string monster) => FightLineJson.Write(
            [new FightLine(1, 1, FightLineKind.Down, null, new FightLineName(null, monster, null, false, false))]);
        await using var db = pg.NewContext();
        var past = new DndMcpAICsharpFun.Features.Combat.Combat
        {
            CampaignId = campaign,
            Name = "Old mill",
            Edition = DndVersion.Edition2014,
            Status = CombatStatus.Ended,
            Round = 1,
            EndedAt = DateTime.UtcNow,
            FromStory = true,
            LinesJson = Lines("Rat"),
        };
        db.Combats.Add(past);
        await db.SaveChangesAsync(Xunit.TestContext.Current.CancellationToken);
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        cut.WaitForAssertion(() => cut.Find(".fight-history .badge").TextContent.Should().Be(SessionText.FromStory),
            TimeSpan.FromSeconds(10));

        // Lines read with the list would still name the rat.
        past.LinesJson = Lines("Wolf");
        await db.SaveChangesAsync(Xunit.TestContext.Current.CancellationToken);
        cut.Do(() => cut.Find(".fight-history button.fight-rounds-open").Click());

        cut.WaitForAssertion(
            () => cut.Find(".fight-history .fight-rounds-list").TextContent.Should().Contain("Wolf goes down"),
            TimeSpan.FromSeconds(10));
    }

    // ---- the players' panel ----

    [Fact]
    public async Task A_player_sees_the_name_for_players_a_health_word_and_no_monster_numbers_or_hidden_fighter()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(PlayerId);

        var cut = RenderPlayerPanel(fight, campaign, PlayerId);

        cut.WaitForAssertion(() => cut.FindAll("li.pf-row").Should().HaveCount(1), TimeSpan.FromSeconds(10));
        var row = PanelRow(cut, PlayerName);
        row.QuerySelector(".c-hp-text")!.TextContent.Should().Be("Unhurt");
        cut.Markup.Should().NotContain(RealName).And.NotContain(SecretHp.ToString()).And.NotContain(HiddenName);
    }

    [Fact]
    public async Task A_player_can_change_only_their_own_hero_and_it_is_saved()
    {
        var (fight, campaign) = await FightAsync();
        await AddPartyAsync(fight, campaign);
        using var user = fight.AsUser(PlayerId);
        var cut = RenderPlayerPanel(fight, campaign, PlayerId);
        cut.WaitForAssertion(() => cut.FindAll("li.pf-row").Should().HaveCount(3), TimeSpan.FromSeconds(10));

        cut.FindAll("button[aria-label='Hit Mira']").Should().ContainSingle();
        cut.FindAll("button[aria-label='Heal Mira']").Should().ContainSingle();
        cut.FindAll("button[aria-label='Hit Brom']").Should().BeEmpty("Brom is the Co-DM's hero");
        cut.FindAll($"button[aria-label='Hit {PlayerName}']").Should().BeEmpty("a monster has no player controls");
        cut.FindAll("button").Where(b => b.TextContent is "Next turn" or "Start fight").Should().BeEmpty();

        cut.Do(() => cut.Find("button[aria-label='Hit Mira']").Click());

        cut.WaitForAssertion(() => PanelRow(cut, "Mira").QuerySelector(".c-hp-text")!.TextContent.Should().Be("19/20"), TimeSpan.FromSeconds(10));
        (await fight.FightAsync()).Fighters.Single(f => f.Name == "Mira").CurrentHp.Should().Be(19);
    }

    [Fact]
    public async Task A_viewer_sees_the_fight_but_has_no_controls()
    {
        var (fight, campaign) = await FightAsync();
        await AddPartyAsync(fight, campaign);
        using var user = fight.AsUser(ViewerId);

        var cut = RenderPlayerPanel(fight, campaign, ViewerId);

        cut.WaitForAssertion(() => cut.FindAll("li.pf-row").Should().HaveCount(3), TimeSpan.FromSeconds(10));
        cut.FindAll("button").Should().BeEmpty();
        cut.FindAll("input").Should().BeEmpty();
        cut.Markup.Should().NotContain(RealName).And.NotContain(HiddenName);
    }

    [Fact]
    public async Task An_archived_campaign_shows_a_player_no_fight()
    {
        var (fight, campaign) = await FightAsync();
        await using (var db = pg.NewContext())
        {
            var now = DateTime.UtcNow;
            await db.Campaigns.Where(c => c.Id == campaign)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.ArchivedAt, now), Xunit.TestContext.Current.CancellationToken);
        }
        using var user = fight.AsUser(PlayerId);
        // The fight still runs, but the archived campaign hands the player nothing.
        (await fight.FightAsync()).Name.Should().Be("Ambush");
        (await fight.Service.GetForPlayerAsync(campaign, PlayerId)).Should().BeNull();

        Register(fight);
        var cut = _ctx.Render<PlayerFightPanel>(p => p.Add(c => c.CampaignId, campaign).Add(c => c.UserId, PlayerId));

        // The empty panel is also what shows while the first read runs, so this waits for a whole read.
        await cut.InvokeAsync(cut.Instance.ReloadFromLiveAsync);
        cut.Find(".fight-empty").TextContent.Should().Contain(PlayerFightPanelRules.NoFightText);
        cut.FindAll("li.pf-row").Should().BeEmpty();
    }

    [Fact]
    public async Task A_players_second_hit_while_the_first_runs_is_ignored()
    {
        var (fight, campaign) = await FightAsync();
        await AddPartyAsync(fight, campaign);
        using var user = fight.AsUser(PlayerId);
        var cut = RenderPlayerPanel(fight, campaign, PlayerId);
        cut.WaitForAssertion(() => cut.FindAll("li.pf-row").Should().HaveCount(3), TimeSpan.FromSeconds(10));
        fight.Probe.SlowNext(_ => true);

        var first = cut.Find("button[aria-label='Hit Mira']").ClickAsync(new());
        await fight.Probe.Entered.Task;
        var second = cut.Find("button[aria-label='Hit Mira']").ClickAsync(new());
        await Task.WhenAll(first, second);

        (await fight.FightAsync()).Fighters.Single(f => f.Name == "Mira").CurrentHp.Should().Be(19);
    }

    /// <summary>How many of the fight's journal events hold a fighter with these two JSON values, in the order written.</summary>
    private static async Task<long> JournalAsync(FightHarness fight, string first, string then)
    {
        var id = (await fight.FightAsync()).CombatId;
        return await fight.ExecuteScalarAsync(
            $"SELECT count(*) FROM akka.journal WHERE persistence_id = 'fight-{id}' " +
            $"AND convert_from(message, 'UTF8') LIKE '%{first}%{then}%'");
    }

    private async Task<(FightHarness Fight, IRenderedComponent<PlayerFightPanel> Cut)> PartyPanelAsync()
    {
        var (fight, campaign) = await FightAsync();
        await AddPartyAsync(fight, campaign);
        var cut = RenderPlayerPanel(fight, campaign, PlayerId);
        cut.WaitForAssertion(() => cut.FindAll("li.pf-row").Should().HaveCount(3), TimeSpan.FromSeconds(10));
        return (fight, cut);
    }

    [Fact]
    public async Task An_initiative_typed_while_a_hit_runs_is_saved_after_it()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (fight, cut) = await PartyPanelAsync();
        fight.Probe.SlowNext(_ => true);

        var hit = cut.Find("button[aria-label='Hit Mira']").ClickAsync(new());
        await fight.Probe.Entered.Task;
        var typed = cut.Find("input[aria-label='Initiative for Mira']").ChangeAsync(new() { Value = "17" });
        await Task.WhenAll(hit, typed);

        var mira = (await fight.FightAsync()).Fighters.Single(f => f.Name == "Mira");
        (mira.CurrentHp, mira.InitiativeRoll).Should().Be((19, 17));
        (await JournalAsync(fight, "\"InitiativeRoll\":17", "\"CurrentHp\":19")).Should().BeGreaterThan(0);
        (await JournalAsync(fight, "\"InitiativeRoll\":17", "\"CurrentHp\":20")).Should().Be(0, "the hit was sent first");
    }

    [Fact]
    public async Task A_players_good_read_clears_the_read_error_and_a_refusal_stays()
    {
        var (fight, campaign) = await FightAsync();
        await AddPartyAsync(fight, campaign);
        using var user = fight.AsUser(PlayerId);
        var cut = RenderPlayerPanel(fight, campaign, PlayerId);
        cut.WaitForAssertion(() => cut.FindAll("li.pf-row").Should().HaveCount(3), TimeSpan.FromSeconds(10));
        fight.Probe.RefuseWhen = _ => true;
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());
        cut.Find("p.fight-error").TextContent.Should().Be(FightTrackerRules.ReadFailedText);

        fight.Probe.RefuseWhen = null;
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());
        cut.FindAll("p.fight-error").Should().BeEmpty();

        using (pg.Session.RunAsUser(PlayerId, readOnly: true))
            await cut.Find("button[aria-label='Hit Mira']").ClickAsync(new());
        cut.WaitForAssertion(() => cut.Find("p.fight-error").TextContent.Should().Be(LookOnlyException.Text), TimeSpan.FromSeconds(10));
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());
        cut.Find("p.fight-error").TextContent.Should().Be(LookOnlyException.Text);
    }

    // ---- concentration ----

    private static async Task<long> FighterIdAsync(FightHarness fight, string name) =>
        (await fight.FightAsync()).Fighters.Single(f => f.Name == name).Id;

    private static async Task<string?> ConcentrationOfAsync(FightHarness fight, string name) =>
        (await fight.FightAsync()).Fighters.Single(f => f.Name == name).Concentration;

    [Fact]
    public async Task A_second_spell_asks_first_and_is_sent_only_on_yes()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var id = await FighterIdAsync(fight, RealName);
        (await fight.Service.SetConcentrationAsync(campaign, OwnerId, id, "Bless")).Should().Be(FightRefusal.None);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);

        cut.Do(() => TrackerRow(cut, RealName).QuerySelector("input.c-concentration")!.Change("Haste"));

        cut.WaitForAssertion(
            () => TrackerRow(cut, RealName).QuerySelector(".c-conc-confirm")!.TextContent.Should().Contain("Casting Haste ends concentration on Bless"),
            TimeSpan.FromSeconds(10));
        (await ConcentrationOfAsync(fight, RealName)).Should().Be("Bless", "nothing is sent before the answer");

        cut.Do(() => TrackerRow(cut, RealName).QuerySelector("button.c-conc-no")!.Click());
        cut.WaitForAssertion(() => TrackerRow(cut, RealName).QuerySelector(".c-conc-confirm").Should().BeNull());
        (await ConcentrationOfAsync(fight, RealName)).Should().Be("Bless");

        cut.Do(() => TrackerRow(cut, RealName).QuerySelector("input.c-concentration")!.Change("Haste"));
        cut.WaitForAssertion(() => TrackerRow(cut, RealName).QuerySelector("button.c-conc-yes").Should().NotBeNull());
        cut.Do(() => TrackerRow(cut, RealName).QuerySelector("button.c-conc-yes")!.Click());

        await Wait.UntilAsync(async () => await ConcentrationOfAsync(fight, RealName) == "Haste", "replaced");
        cut.WaitForAssertion(() => TrackerRow(cut, RealName).QuerySelector(".c-conc-confirm").Should().BeNull(), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task Damage_to_a_concentrating_fighter_shows_the_save_dc_and_the_next_change_clears_it()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var id = await FighterIdAsync(fight, RealName);
        (await fight.Service.SetConcentrationAsync(campaign, OwnerId, id, "Bless")).Should().Be(FightRefusal.None);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);

        cut.Do(() => TrackerRow(cut, RealName).QuerySelector("input.c-amount")!.Change("24"));
        await PressHitAsync(cut); // Hit

        cut.WaitForAssertion(
            () => TrackerRow(cut, RealName).QuerySelector(".c-conc-dc")!.TextContent.Should().Contain("Concentration save DC 12"),
            TimeSpan.FromSeconds(10));

        cut.Do(() => TrackerRow(cut, RealName).QuerySelector("button.c-heal")!.Click());
        cut.WaitForAssertion(() => TrackerRow(cut, RealName).QuerySelector(".c-conc-dc").Should().BeNull(), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task The_save_dc_counts_the_damage_that_temporary_hit_points_took()
    {
        var (fight, campaign) = await FightAsync();
        await AddPartyAsync(fight, campaign);
        using var user = fight.AsUser(OwnerId);
        var mira = await FighterIdAsync(fight, "Mira");
        (await fight.Service.SetConcentrationAsync(campaign, OwnerId, mira, "Bless")).Should().Be(FightRefusal.None);
        (await fight.DoAsync(FightHarness.Dm, new GainTempHp(mira, 5))).Refusal.Should().Be(FightRefusal.None);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 4);
        Open(cut, "Mira");

        Hit(cut, "Mira", 24);

        // From the 19 hit points lost it would be 10.
        cut.WaitForAssertion(
            () => TrackerRow(cut, "Mira").QuerySelector(".c-conc-dc")!.TextContent.Should().Contain("Concentration save DC 12"),
            TimeSpan.FromSeconds(10));
        var fighter = (await fight.FightAsync()).Fighters.Single(f => f.Id == mira);
        (fighter.CurrentHp, fighter.TempHp).Should().Be((1, 0));
    }

    [Fact]
    public async Task A_name_being_typed_is_not_replaced_by_a_live_reload()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        cut.Do(() => TrackerRow(cut, RealName).QuerySelector("input.c-concentration")!.Input("Blu"));
        var id = await FighterIdAsync(fight, RealName);
        (await fight.Service.SendAsync(campaign, OwnerId, new AdjustHp(id, -5))).Should().Be(FightRefusal.None);

        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());

        TrackerRow(cut, RealName).QuerySelector(".c-hp-text")!.TextContent.Should().Contain($"{SecretHp} ", "the reload waits while a name is typed");
        cut.Do(() => TrackerRow(cut, RealName).QuerySelector("input.c-concentration")!.Change("Bless"));
        await Wait.UntilAsync(async () => await ConcentrationOfAsync(fight, RealName) == "Bless", "typed name saved");
    }

    [Fact]
    public async Task A_player_sets_and_clears_their_own_heros_concentration_and_has_no_control_on_others()
    {
        var (fight, campaign) = await FightAsync();
        await AddPartyAsync(fight, campaign);
        using (fight.AsUser(OwnerId))
        {
            var brom = await FighterIdAsync(fight, "Brom");
            (await fight.Service.SetConcentrationAsync(campaign, OwnerId, brom, "Bane")).Should().Be(FightRefusal.None);
        }
        using var user = fight.AsUser(PlayerId);
        var cut = RenderPlayerPanel(fight, campaign, PlayerId);
        cut.WaitForAssertion(() => cut.FindAll("li.pf-row").Should().HaveCount(3), TimeSpan.FromSeconds(10));

        PanelRow(cut, "Brom").QuerySelector("input.c-concentration").Should().BeNull();
        PanelRow(cut, "Brom").QuerySelector(".pf-conc")!.TextContent.Should().Contain("Bane");
        PanelRow(cut, PlayerName).QuerySelector("input.c-concentration").Should().BeNull();

        cut.Do(() => PanelRow(cut, "Mira").QuerySelector("input.c-concentration")!.Change("Bless"));
        await Wait.UntilAsync(async () => await ConcentrationOfAsync(fight, "Mira") == "Bless", "player set it");

        cut.WaitForAssertion(() => PanelRow(cut, "Mira").QuerySelector("input.c-concentration")!.GetAttribute("value").Should().Be("Bless"),
            TimeSpan.FromSeconds(10));
        cut.Do(() => PanelRow(cut, "Mira").QuerySelector("input.c-concentration")!.Change(""));
        await Wait.UntilAsync(async () => await ConcentrationOfAsync(fight, "Mira") is null, "player cleared it");
    }

    [Fact]
    public async Task The_save_dc_uses_the_fights_edition_not_the_pages()
    {
        var (fight, campaign) = await FightAsync(); // the fight runs under 2014 (no cap)
        using var user = fight.AsUser(OwnerId);
        var id = await FighterIdAsync(fight, RealName);
        (await fight.Service.SetConcentrationAsync(campaign, OwnerId, id, "Bless")).Should().Be(FightRefusal.None);
        var cut = RenderTracker(fight, campaign, OwnerId, DndVersion.Edition2024); // the campaign is now 2024
        WaitForRows(cut, 2);

        cut.Do(() => TrackerRow(cut, RealName).QuerySelector("input.c-amount")!.Change("70"));
        await PressHitAsync(cut);

        cut.WaitForAssertion(
            () => TrackerRow(cut, RealName).QuerySelector(".c-conc-dc")!.TextContent.Should().Contain("Concentration save DC 35"),
            TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task A_pending_name_goes_when_the_held_spell_is_gone()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var id = await FighterIdAsync(fight, RealName);
        (await fight.Service.SetConcentrationAsync(campaign, OwnerId, id, "Bless")).Should().Be(FightRefusal.None);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        cut.Do(() => TrackerRow(cut, RealName).QuerySelector("input.c-concentration")!.Change("Haste"));
        cut.WaitForAssertion(() => TrackerRow(cut, RealName).QuerySelector(".c-conc-confirm").Should().NotBeNull(), TimeSpan.FromSeconds(10));
        (await fight.Service.SetConcentrationAsync(campaign, OwnerId, id, null)).Should().Be(FightRefusal.None);

        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());

        cut.WaitForAssertion(
            () => TrackerRow(cut, RealName).QuerySelector("input.c-concentration")!.GetAttribute("value").Should().BeNullOrEmpty(),
            TimeSpan.FromSeconds(10));
        TrackerRow(cut, RealName).QuerySelector(".c-conc-confirm").Should().BeNull();
    }

    // ---- one line per fighter ----

    [Fact]
    public async Task A_row_being_typed_in_stays_open_when_the_turn_changes_elsewhere()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        cut.Do(() => TrackerRow(cut, RealName).QuerySelector("input.c-amount")!.Input("9"));

        await fight.DoAsync(FightHarness.CoDm, new NextTurn());
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());
        await cut.InvokeAsync(() => TrackerRow(cut, RealName).QuerySelector("input.c-amount")!.Change("9"));

        cut.WaitForAssertion(
            () => TrackerRow(cut, HiddenName).ClassList.Should().Contain("current"), TimeSpan.FromSeconds(10));
        OpenName(cut).Should().StartWith(RealName);
        TrackerRow(cut, RealName).QuerySelector("input.c-amount")!.GetAttribute("value").Should().Be("9");
    }

    // ---- undo ----

    // ---- starting from an encounter, and ending it ----

    private async Task<(FightHarness Fight, long Campaign, CampaignEncounterView Encounter)> EncounterWorldAsync()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var fight = _fight = await FightHarness.StartAsync(pg, campaign);
        await fight.HeroAsync("Mira", 20, 12, PlayerId);
        var id = await pg.EncounterAsync(campaign, "Bridge ambush", CampaignEncounterSeed.Goblins(2), CampaignEncounterSeed.Ogre());
        var view = new CampaignEncounterView(id, campaign, null, null, "Bridge ambush", DndVersion.Edition2014,
            [CampaignEncounterSeed.Goblins(2), CampaignEncounterSeed.Ogre()], Difficulty.Medium, Difficulty.Medium, 0, 0, null, null, [3, 3, 3], "Owner",
            DateTime.UtcNow);
        return (fight, campaign, view);
    }

    private static async Task<bool> StartEncounterAsync(
        IRenderedComponent<InitiativeTracker> cut, CampaignEncounterView encounter, bool hidden = false)
    {
        var started = false;
        await cut.InvokeAsync(async () => started = await cut.Instance.StartEncounterAsync(encounter, hidden));
        return started;
    }

    [Theory]
    [InlineData(true, true)]
    public async Task The_end_review_stores_whether_the_encounter_was_defeated(bool monstersDown, bool ticked)
    {
        var (fight, campaign, encounter) = await EncounterWorldAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        (await StartEncounterAsync(cut, encounter)).Should().BeTrue();
        WaitForRows(cut, 4);
        var combat = (await fight.FightAsync()).CombatId;
        if (monstersDown)
        {
            foreach (var monster in (await fight.FightAsync()).Fighters.Where(f => !f.IsPlayer).ToList())
                await fight.DoAsync(FightHarness.Dm, new AdjustHp(monster.Id, -1000));
            await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());
            WaitForHp(cut, "Ogre", 0);
        }

        cut.Do(() => cut.Find("button.fight-end").Click());
        cut.WaitForAssertion(() => cut.Find(".end-defeated").TextContent.Trim().Should().Be("Encounter defeated"));
        cut.Find(".end-defeated input").HasAttribute("checked").Should().Be(ticked);
        cut.Do(() => cut.Find(".end-review-actions .btn--primary").Click());

        cut.WaitForAssertion(() => cut.Find(".fight-empty"), TimeSpan.FromSeconds(10));
        (await fight.CombatRowAsync(combat))!.Defeated.Should().Be(ticked);
    }

    // ---- exhaustion of a hero's fighter ----

    private static async Task<long> HeroIdAsync(FightHarness fight, string name) =>
        (await fight.FightAsync()).Fighters.Single(f => f.Name == name).HeroId!.Value;

    private static async Task ExhaustAsync(FightHarness fight, string name, int level) =>
        await fight.ExecuteAsync(
            $"""UPDATE "HeroStates" SET "Exhaustion" = {level} WHERE "HeroId" = {await HeroIdAsync(fight, name)}""");

    private async Task<int> LevelOfAsync(long heroId)
    {
        await using var db = pg.NewContext();
        return (await db.HeroStates.AsNoTracking().SingleAsync(s => s.HeroId == heroId, Xunit.TestContext.Current.CancellationToken))
            .Exhaustion;
    }

    private static string[] LineNotes(IRenderedComponent<InitiativeTracker> cut, string name) =>
        [.. TrackerRow(cut, name).QuerySelectorAll(".c-title .c-exhaustion").Select(e => e.TextContent.Trim())];

    private static void WaitForLevel(IRenderedComponent<InitiativeTracker> cut, string name, int level) =>
        cut.WaitForAssertion(
            () => LineNotes(cut, name).Should().Equal($"Exhaustion {level}"), TimeSpan.FromSeconds(10));

    private static void PressExhaustion(IRenderedComponent<InitiativeTracker> cut, string name)
    {
        Open(cut, name);
        cut.Do(() => TrackerRow(cut, name).QuerySelector("button.c-add-cond")!.Click());
        cut.Do(() => TrackerRow(cut, name).QuerySelectorAll(".c-conds .cond")
            .Single(b => b.TextContent.Trim() == "Exhaustion").Click());
    }

    private static void PressLevel(IRenderedComponent<InitiativeTracker> cut, string name, int level) =>
        cut.Do(() => TrackerRow(cut, name).QuerySelectorAll("button.c-level")
            .Single(b => b.TextContent.Trim() == level.ToString()).Click());

    private async Task<(FightHarness Fight, long Campaign)> PartyFightAsync(IRandomSource? random = null)
    {
        var (fight, campaign) = await FightAsync(random);
        await AddPartyAsync(fight, campaign);
        return (fight, campaign);
    }

    [Fact]
    public async Task Players_and_viewers_see_the_level_of_shown_heroes_only()
    {
        var (fight, campaign) = await PartyFightAsync();
        await ExhaustAsync(fight, "Mira", 6);
        await ExhaustAsync(fight, "Brom", 3);
        var brom = (await fight.FightAsync()).Fighters.Single(f => f.Name == "Brom");
        await fight.DoAsync(FightHarness.Dm, new SetHidden(brom.Id, true));
        using var user = fight.AsUser(PlayerId);

        var cut = RenderPlayerPanel(fight, campaign, PlayerId);

        cut.WaitForAssertion(
            () => PanelRow(cut, "Mira").QuerySelectorAll(".c-exhaustion").Select(e => e.TextContent.Trim())
                .Should().Equal("Exhaustion 6", HeroNowPanelRules.DeathText),
            TimeSpan.FromSeconds(10));
        cut.Markup.Should().NotContain("Brom").And.NotContain("Exhaustion 3");
        (await fight.Service.GetForPlayerAsync(campaign, PlayerId))!.Fighters.Select(f => f.Exhaustion)
            .Should().BeEquivalentTo([6, 0]);
    }

    [Fact]
    public async Task The_dm_picks_a_level_for_a_heros_fighter_and_no_tag_is_set()
    {
        var (fight, campaign) = await PartyFightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 4);
        var mira = await HeroIdAsync(fight, "Mira");

        PressExhaustion(cut, "Mira");
        TrackerRow(cut, "Mira").QuerySelectorAll("button.c-level").Select(b => b.TextContent.Trim())
            .Should().Equal("0", "1", "2", "3", "4", "5", "6");
        PressLevel(cut, "Mira", 2);

        WaitForLevel(cut, "Mira", 2);
        (await LevelOfAsync(mira)).Should().Be(2);
        (await MiraAsync(fight)).Conditions.Should().BeEmpty();
        cut.WaitForAssertion(() => TrackerRow(cut, "Mira").QuerySelectorAll("button.c-level.on")
            .Select(b => b.TextContent.Trim()).Should().Equal("2"), TimeSpan.FromSeconds(10));

        PressLevel(cut, "Mira", 0);

        cut.WaitForAssertion(() => LineNotes(cut, "Mira").Should().BeEmpty(), TimeSpan.FromSeconds(10));
        (await LevelOfAsync(mira)).Should().Be(0);
    }

    [Fact]
    public async Task A_monsters_exhaustion_stays_a_tag()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);

        PressExhaustion(cut, RealName);

        cut.WaitForAssertion(
            () => TrackerRow(cut, RealName).QuerySelectorAll(".c-title .c-tag").Select(e => e.TextContent.Trim())
                .Should().Equal("Exhaustion"),
            TimeSpan.FromSeconds(10));
        cut.FindAll("button.c-level").Should().BeEmpty();
    }

    [Fact]
    public async Task A_level_that_cannot_be_saved_says_why()
    {
        var (fight, campaign) = await PartyFightAsync();
        var mira = await HeroIdAsync(fight, "Mira");
        using var user = fight.AsUser(CoDmId);
        var cut = RenderTracker(fight, campaign, CoDmId);
        WaitForRows(cut, 4);
        PressExhaustion(cut, "Mira");
        void SaysAfterPressing(string? text)
        {
            PressLevel(cut, "Mira", 2);
            cut.WaitForAssertion(() => cut.Find("p.fight-error").TextContent.Should().Be(text), TimeSpan.FromSeconds(10));
        }

        using (pg.Session.RunAsUser(CoDmId, readOnly: true))
            SaysAfterPressing(LookOnlyException.Text);
        (await LevelOfAsync(mira)).Should().Be(0);

        fight.Probe.RefuseWhen = sql => sql.StartsWith("UPDATE \"HeroStates\"", StringComparison.Ordinal);
        SaysAfterPressing(FightTrackerRules.WriteFailedText);
        LineNotes(cut, "Mira").Should().BeEmpty();
        fight.Probe.RefuseWhen = null;

        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == campaign && m.UserId == CoDmId)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.Role, CampaignRole.Player), Xunit.TestContext.Current.CancellationToken);
        SaysAfterPressing(HeroNowPanelRules.RefusalText(StepRefusal.NotAllowed));
        (await LevelOfAsync(mira)).Should().Be(0);
    }

    [Fact]
    public async Task A_failed_read_of_the_levels_shows_none_and_keeps_the_fight()
    {
        var (fight, campaign) = await PartyFightAsync();
        await ExhaustAsync(fight, "Mira", 2);
        fight.Probe.RefuseWhen = sql =>
            sql.StartsWith("SELECT", StringComparison.Ordinal) && sql.Contains("\"HeroStates\"", StringComparison.Ordinal);
        using var user = fight.AsUser(OwnerId);

        var cut = RenderTracker(fight, campaign, OwnerId);

        WaitForRows(cut, 4);
        LineNotes(cut, "Mira").Should().BeEmpty();
        cut.FindAll("p.fight-error").Should().BeEmpty();
        using (fight.AsUser(PlayerId))
        {
            var view = await fight.Service.GetForPlayerAsync(campaign, PlayerId);
            view!.Fighters.Should().HaveCount(3).And.OnlyContain(f => f.Exhaustion == 0);
        }
        fight.Probe.Refused.Should().Be(2);
    }

    [Fact]
    public async Task The_dms_own_choice_in_the_end_review_is_what_is_stored()
    {
        var (fight, campaign, encounter) = await EncounterWorldAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        (await StartEncounterAsync(cut, encounter)).Should().BeTrue();
        WaitForRows(cut, 4);
        var combat = (await fight.FightAsync()).CombatId;

        cut.Do(() => cut.Find("button.fight-end").Click());
        cut.WaitForAssertion(() => cut.Find(".end-defeated input"));
        cut.Find(".end-defeated input").HasAttribute("checked").Should().BeFalse("the monsters are still up");
        cut.Do(() => cut.Find(".end-defeated input").Change(true));
        cut.Do(() => cut.Find(".end-review-actions .btn--primary").Click());

        cut.WaitForAssertion(() => cut.Find(".fight-empty"), TimeSpan.FromSeconds(10));
        (await fight.CombatRowAsync(combat))!.Defeated.Should().BeTrue();
    }

    // ---- death saves and conditions ----

    private static async Task<Fighter> FighterAsync(FightHarness fight, string name) =>
        (await fight.FightAsync()).Fighters.Single(f => f.Name == name);

    /// <summary>Mira (the Player's) and Brom (the Co-DM's) both at 0 hit points, Mira first in the order.</summary>
    private async Task<(FightHarness Fight, long Campaign)> DownedPartyAsync()
    {
        // Every die rolls 14, so that a death save is one success.
        var (fight, campaign) = await PartyFightAsync(new ScriptedRandom([.. Enumerable.Repeat(14, 8)]));
        await InitiativeAsync(fight, "Mira", 30);
        await fight.DoAsync(FightHarness.Dm, new AdjustHp((await FighterAsync(fight, "Mira")).Id, -20));
        await fight.DoAsync(FightHarness.Dm, new AdjustHp((await FighterAsync(fight, "Brom")).Id, -30));
        return (fight, campaign);
    }

    [Fact]
    public async Task A_player_rolls_one_death_save_for_their_own_hero_on_its_turn()
    {
        var (fight, campaign) = await DownedPartyAsync();
        using var user = fight.AsUser(PlayerId);
        var cut = RenderPlayerPanel(fight, campaign, PlayerId);

        PanelRow(cut, "Brom").QuerySelectorAll("button.death-save").Should().BeEmpty();
        await cut.InvokeAsync(() => PanelRow(cut, "Mira").QuerySelector("button.death-save")!.ClickAsync(new()));

        cut.WaitForAssertion(() => cut.FindAll("button.death-save").Should().BeEmpty(), TimeSpan.FromSeconds(10));
        cut.WaitForAssertion(
            () => PanelRow(cut, "Mira").QuerySelectorAll("[aria-label='Successes 1 of 3']").Should().ContainSingle(),
            TimeSpan.FromSeconds(10));
        (await FighterAsync(fight, "Mira")).DeathSaveRound.Should().Be(1);
        (await fight.Rolls.GetAsync(campaign, PlayerId))!.History.Should().ContainSingle();
    }

    [Fact]
    public async Task A_dm_adds_a_failure_and_may_roll_the_current_heros_save()
    {
        var (fight, campaign) = await DownedPartyAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 4);

        TrackerRow(cut, "Mira").QuerySelectorAll("button.death-save").Should().ContainSingle();
        TrackerRow(cut, "Brom").QuerySelectorAll("button.death-save").Should().BeEmpty("it isn't its turn");
        Open(cut, "Brom");
        cut.Do(() => TrackerRow(cut, "Brom").QuerySelector("button.c-plus-failure")!.Click());

        cut.WaitForAssertion(
            () => TrackerRow(cut, "Brom").QuerySelectorAll("[aria-label='Failures 1 of 3']").Should().NotBeEmpty(),
            TimeSpan.FromSeconds(10));
        (await FighterAsync(fight, "Brom")).DeathFailures.Should().Be(1);
    }

    [Fact]
    public async Task The_end_review_keeps_the_ticked_conditions_only()
    {
        var (fight, campaign) = await PartyFightAsync();
        var mira = await FighterAsync(fight, "Mira");
        await fight.DoAsync(FightHarness.Dm, new ToggleCondition(mira.Id, Condition.Poisoned));
        await fight.DoAsync(FightHarness.Dm, new ToggleCondition(mira.Id, Condition.Prone));
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 4);

        cut.Do(() => cut.Find("button.fight-end").Click());
        cut.WaitForAssertion(() => cut.Find("input[aria-label='Keep Prone on Mira']"), TimeSpan.FromSeconds(10));
        cut.Do(() => cut.Find("input[aria-label='Keep Prone on Mira']").Change(false));
        cut.Do(() => cut.Find(".end-review-actions .btn--primary").Click());

        cut.WaitForAssertion(() => cut.Find(".fight-empty"), TimeSpan.FromSeconds(10));
        await using var db = pg.NewContext();
        var state = await db.HeroStates.AsNoTracking()
            .SingleAsync(s => s.HeroId == mira.HeroId, Xunit.TestContext.Current.CancellationToken);
        state.Conditions.Should().Equal(Condition.Poisoned);
    }
}