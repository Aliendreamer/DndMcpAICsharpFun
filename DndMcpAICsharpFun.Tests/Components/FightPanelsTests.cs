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

    private async Task<(FightHarness Fight, long Campaign)> FightAsync()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var fight = _fight = await FightHarness.StartAsync(pg, campaign);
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

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(CoDmId)]
    public async Task A_dm_sees_every_fighter_with_the_numbers_the_name_for_players_and_the_hidden_flag(long dmUser)
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(dmUser);

        var cut = RenderTracker(fight, campaign, dmUser);

        WaitForRows(cut, 2);
        var boss = TrackerRow(cut, RealName);
        boss.QuerySelector(".c-hp-text")!.TextContent.Replace(" ", "").Should().Contain($"{SecretHp}/{SecretHp}HP");
        boss.QuerySelector(".c-player-name")!.TextContent.Should().Contain(PlayerName, "the first fighter's turn, so it is open");
        boss.QuerySelector(".c-hidden-tag").Should().BeNull();
        TrackerRow(cut, HiddenName).QuerySelector(".c-hidden-tag").Should().NotBeNull();
        cut.Find("button.fight-next").Should().NotBeNull();
    }

    [Fact]
    public async Task A_dm_hit_takes_hit_points_off_the_fighter_in_the_running_fight()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);

        TrackerRow(cut, RealName).QuerySelector("button.c-hit")!.Click(); // amount 1

        cut.WaitForAssertion(
            () => TrackerRow(cut, RealName).QuerySelector(".c-hp-text")!.TextContent.Should().Contain($"{SecretHp - 1} "),
            TimeSpan.FromSeconds(10));
        (await fight.FightAsync()).Fighters.Single(f => f.Name == RealName).CurrentHp.Should().Be(SecretHp - 1);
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

    [Fact]
    public async Task A_dm_pressing_next_turn_moves_the_fight_on()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        var before = await fight.FightAsync();

        cut.Do(() => cut.Find("button.fight-next").Click());

        await Wait.UntilAsync(async () =>
        {
            var now = await fight.FightAsync();
            return (now.Round, now.CurrentTurnId, now.FirstTurnPassed) != (before.Round, before.CurrentTurnId, before.FirstTurnPassed);
        }, "the turn moved");
    }

    [Fact]
    public async Task Ending_a_fight_without_heroes_asks_only_whether_to_end_it()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);

        await cut.Find("button.fight-end").ClickAsync(new());

        cut.Find(".end-review-title").TextContent.Should().Be(FightTrackerRules.EndQuestionText);
        cut.FindAll(".end-review-list").Should().BeEmpty();
        cut.Find(".end-review-actions .btn--primary").TextContent.Should().Be(FightTrackerRules.EndText);
        await cut.Find(".end-review-actions .btn--primary").ClickAsync(new());
        cut.WaitForAssertion(() => cut.Find(".fight-empty").Should().NotBeNull(), TimeSpan.FromSeconds(10));
    }

    // ---- temporary hit points ----

    private static async Task<Fighter> MiraAsync(FightHarness fight) =>
        (await fight.FightAsync()).Fighters.Single(f => f.Name == "Mira");

    private static async Task GiveTempAsync(FightHarness fight, int amount) =>
        await fight.DoAsync(FightHarness.Dm, new GainTempHp((await MiraAsync(fight)).Id, amount));

    private static void WaitForTemp(IRenderedComponent<InitiativeTracker> cut, string text) =>
        cut.WaitForAssertion(
            () => TrackerRow(cut, "Mira").QuerySelector(".c-temp")!.TextContent.Should().Be(text), TimeSpan.FromSeconds(10));

    [Fact]
    public async Task A_dm_gives_a_heros_fighter_temporary_hit_points_under_more_and_a_hit_takes_them_first()
    {
        var (fight, campaign) = await FightAsync();
        await AddPartyAsync(fight, campaign);
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 4);
        Open(cut, "Mira");
        cut.Do(() => TrackerRow(cut, "Mira").QuerySelector("button.c-more-btn")!.Click());

        cut.Do(() => TrackerRow(cut, "Mira").QuerySelector("input.c-amount")!.Change("5"));
        cut.Do(() => TrackerRow(cut, "Mira").QuerySelector("button.c-temp-btn")!.Click());
        WaitForTemp(cut, "+5 temp");
        TrackerRow(cut, "Mira").QuerySelector("button.c-line-btn")!.GetAttribute("aria-label")
            .Should().Contain("5 temporary HP");

        Hit(cut, "Mira", 7);

        cut.WaitForAssertion(
            () => cut.Find(".fight-undo span").TextContent.Should().Be("Mira: Hit 7, now 18 HP, 0 temporary"),
            TimeSpan.FromSeconds(10));
        TrackerRow(cut, "Mira").QuerySelector(".c-temp").Should().BeNull();

        cut.Do(() => cut.Find(".fight-undo button").Click());

        WaitForTemp(cut, "+5 temp");
        WaitForHp(cut, "Mira", 20);
    }

    [Fact]
    public async Task Giving_temporary_hit_points_takes_the_undo_line_of_that_fighter_away()
    {
        var (fight, campaign) = await FightAsync();
        await AddPartyAsync(fight, campaign);
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 4);
        Open(cut, "Mira");
        cut.Do(() => TrackerRow(cut, "Mira").QuerySelector("button.c-more-btn")!.Click());
        Hit(cut, "Mira", 2);
        cut.WaitForAssertion(() => cut.FindAll(".fight-undo").Should().ContainSingle(), TimeSpan.FromSeconds(10));

        cut.Do(() => TrackerRow(cut, "Mira").QuerySelector("button.c-temp-btn")!.Click());

        WaitForTemp(cut, "+2 temp");
        cut.WaitForAssertion(() => cut.FindAll(".fight-undo").Should().BeEmpty(), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task A_monster_has_no_temporary_hit_points_button()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        Open(cut, RealName);

        cut.Do(() => TrackerRow(cut, RealName).QuerySelector("button.c-more-btn")!.Click());

        cut.WaitForAssertion(() => TrackerRow(cut, RealName).QuerySelector(".c-more").Should().NotBeNull(), TimeSpan.FromSeconds(10));
        cut.FindAll("button.c-temp-btn").Should().BeEmpty();
    }

    [Fact]
    public async Task A_player_gives_their_own_hero_temporary_hit_points_and_sees_those_of_others()
    {
        var (fight, campaign) = await FightAsync();
        await AddPartyAsync(fight, campaign);
        var brom = (await fight.FightAsync()).Fighters.Single(f => f.Name == "Brom");
        await fight.DoAsync(FightHarness.Dm, new GainTempHp(brom.Id, 3));
        using var user = fight.AsUser(PlayerId);
        var cut = RenderPlayerPanel(fight, campaign, PlayerId);
        PanelRow(cut, "Brom").QuerySelector(".pf-temp")!.TextContent.Should().Be("+3 temp");
        cut.FindAll("button[aria-label='Temporary HP for Brom']").Should().BeEmpty();

        cut.Do(() => cut.Find("input[aria-label='Amount for Mira']").Change("6"));
        cut.Do(() => cut.Find("button[aria-label='Temporary HP for Mira']").Click());

        cut.WaitForAssertion(
            () => PanelRow(cut, "Mira").QuerySelector(".pf-temp")!.TextContent.Should().Be("+6 temp"), TimeSpan.FromSeconds(10));
        (await MiraAsync(fight)).TempHp.Should().Be(6);
    }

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
    public async Task Ending_a_fight_with_heroes_asks_to_review_their_hp()
    {
        var (fight, campaign) = await FightAsync();
        await AddPartyAsync(fight, campaign);
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 4);

        await cut.Find("button.fight-end").ClickAsync(new());

        cut.Find(".end-review-title").TextContent.Should().Be(FightTrackerRules.ReviewHpText);
        cut.FindAll(".hp-review-row").Should().HaveCount(2);
        cut.Find(".end-review-actions .btn--primary").TextContent.Should().Be(FightTrackerRules.ApproveAndEndText);
    }

    [Fact]
    public async Task A_dm_in_a_look_only_view_is_refused_and_told_so()
    {
        var (fight, campaign) = await FightAsync();
        var before = await fight.FightAsync();
        using var user = fight.AsUser(OwnerId);
        IRenderedComponent<InitiativeTracker> cut;
        using (pg.Session.RunAsUser(OwnerId, readOnly: true))
        {
            cut = RenderTracker(fight, campaign, OwnerId);
            WaitForRows(cut, 2);

            cut.Do(() => cut.Find("button.fight-next").Click());

            cut.WaitForAssertion(() => cut.Find("p.fight-error").TextContent.Should().Be(LookOnlyException.Text), TimeSpan.FromSeconds(10));
        }
        var after = await fight.FightAsync();
        (after.Round, after.CurrentTurnId, after.FirstTurnPassed).Should().Be((before.Round, before.CurrentTurnId, before.FirstTurnPassed));
    }

    [Fact]
    public async Task A_player_given_the_tracker_sees_no_fighters_and_cannot_start_a_fight()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(PlayerId);
        var cut = RenderTracker(fight, campaign, PlayerId);
        // The empty panel is also what shows while the first read runs; the read is done once the page has rendered again.
        cut.WaitForAssertion(() => cut.RenderCount.Should().BeGreaterThanOrEqualTo(2), TimeSpan.FromSeconds(10));
        (await fight.Service.GetForDmAsync(campaign, PlayerId)).Should().BeNull("a player has no DM view of the fight");
        cut.Find(".fight-empty").TextContent.Should().Contain("No fight running");
        cut.FindAll("li.combatant").Should().BeEmpty();

        cut.Do(() => cut.Find("button.fight-start-empty").Click());

        cut.WaitForAssertion(() => cut.Find("p.fight-error").TextContent.Should().Be(FightTrackerRules.WriteFailedText), TimeSpan.FromSeconds(10));
        cut.FindAll("li.combatant").Should().BeEmpty();
        (await fight.FightAsync()).Name.Should().Be("Ambush");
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
    public async Task A_player_sees_monster_numbers_once_the_dm_shows_everything()
    {
        var (fight, campaign) = await FightAsync();
        using (fight.AsUser(OwnerId))
            (await fight.Service.SendAsync(campaign, OwnerId, new SetShowAll(true))).Should().Be(FightRefusal.None);
        using var user = fight.AsUser(PlayerId);

        var cut = RenderPlayerPanel(fight, campaign, PlayerId);

        cut.WaitForAssertion(() => PanelRow(cut, PlayerName).QuerySelector(".c-hp-text")!.TextContent.Should().Be($"{SecretHp}/{SecretHp}"), TimeSpan.FromSeconds(10));
        cut.Markup.Should().NotContain(HiddenName);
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

        // The empty panel is also what shows while the first read runs; the read is done once the page has rendered again.
        cut.WaitForAssertion(() => cut.RenderCount.Should().BeGreaterThanOrEqualTo(2), TimeSpan.FromSeconds(10));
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
    public async Task A_concentration_typed_while_a_hit_runs_is_saved_after_it()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (fight, cut) = await PartyPanelAsync();
        fight.Probe.SlowNext(_ => true);

        var hit = cut.Find("button[aria-label='Hit Mira']").ClickAsync(new());
        await fight.Probe.Entered.Task;
        var typed = PanelRow(cut, "Mira").QuerySelector("input.c-concentration")!.ChangeAsync(new() { Value = "Bless" });
        await Task.WhenAll(hit, typed);

        var mira = (await fight.FightAsync()).Fighters.Single(f => f.Name == "Mira");
        (mira.CurrentHp, mira.Concentration).Should().Be((19, "Bless"));
        (await JournalAsync(fight, "\"CurrentHp\":19", "\"Concentration\":\"Bless\"")).Should().BeGreaterThan(0);
        (await JournalAsync(fight, "\"CurrentHp\":20", "\"Concentration\":\"Bless\"")).Should().Be(0, "the hit was sent first");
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
    public async Task A_dm_sets_what_a_fighter_concentrates_on()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);

        cut.Do(() => TrackerRow(cut, RealName).QuerySelector("input.c-concentration")!.Change("Hold Person"));

        await Wait.UntilAsync(async () => await ConcentrationOfAsync(fight, RealName) == "Hold Person", "concentration saved");
        cut.WaitForAssertion(
            () => TrackerRow(cut, RealName).QuerySelector("input.c-concentration")!.GetAttribute("value").Should().Be("Hold Person"),
            TimeSpan.FromSeconds(10));
    }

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
    public async Task Clearing_concentration_needs_no_question()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var id = await FighterIdAsync(fight, RealName);
        (await fight.Service.SetConcentrationAsync(campaign, OwnerId, id, "Bless")).Should().Be(FightRefusal.None);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);

        cut.Do(() => TrackerRow(cut, RealName).QuerySelector("input.c-concentration")!.Change(""));

        await Wait.UntilAsync(async () => await ConcentrationOfAsync(fight, RealName) is null, "cleared");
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
    public async Task Damage_that_ends_concentration_at_zero_hp_shows_no_dc()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var id = await FighterIdAsync(fight, RealName);
        (await fight.Service.SetConcentrationAsync(campaign, OwnerId, id, "Bless")).Should().Be(FightRefusal.None);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);

        cut.Do(() => TrackerRow(cut, RealName).QuerySelector("input.c-amount")!.Change(SecretHp.ToString()));
        await PressHitAsync(cut);

        await Wait.UntilAsync(async () => await ConcentrationOfAsync(fight, RealName) is null, "ended at 0 HP");
        cut.WaitForAssertion(() => TrackerRow(cut, RealName).QuerySelector("input.c-concentration")!.GetAttribute("value").Should().BeNullOrEmpty(),
            TimeSpan.FromSeconds(10));
        TrackerRow(cut, RealName).QuerySelector(".c-conc-dc").Should().BeNull();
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
    public async Task A_monsters_concentration_is_not_shown_to_players()
    {
        var (fight, campaign) = await FightAsync();
        using (fight.AsUser(OwnerId))
        {
            var id = await FighterIdAsync(fight, RealName);
            (await fight.Service.SetConcentrationAsync(campaign, OwnerId, id, "Secret Spell")).Should().Be(FightRefusal.None);
        }
        using var user = fight.AsUser(PlayerId);

        var cut = RenderPlayerPanel(fight, campaign, PlayerId);

        cut.WaitForAssertion(() => cut.FindAll("li.pf-row").Should().HaveCount(1), TimeSpan.FromSeconds(10));
        cut.Markup.Should().NotContain("Secret Spell");
        cut.FindAll("input.c-concentration").Should().BeEmpty();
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
    public async Task Only_the_current_fighter_is_open_and_pressing_another_line_opens_that_one()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);

        OpenName(cut).Should().StartWith(RealName);
        cut.FindAll("button.c-line-btn input").Should().BeEmpty("a control holds no other control");
        var line = TrackerRow(cut, HiddenName).QuerySelector("button.c-line-btn")!;
        line.GetAttribute("aria-expanded").Should().Be("false");
        line.GetAttribute("aria-label").Should().StartWith(HiddenName);
        TrackerRow(cut, HiddenName).QuerySelector("input.c-init").Should().NotBeNull("initiative is typed in the line");

        Press(cut, HiddenName);
        cut.WaitForAssertion(() => OpenName(cut).Should().StartWith(HiddenName));
        Press(cut, HiddenName);
        cut.WaitForAssertion(() => OpenName(cut).Should().StartWith(HiddenName, "pressing the open line keeps it open"));
        cut.FindAll(".c-detail").Should().HaveCount(1);
    }

    [Fact]
    public async Task The_line_shows_conditions_with_their_rounds_and_a_mark_for_concentration()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var id = await FighterIdAsync(fight, HiddenName);
        (await fight.Service.SendAsync(campaign, OwnerId, new ToggleCondition(id, Condition.Prone))).Should().Be(FightRefusal.None);
        (await fight.Service.SendAsync(campaign, OwnerId, new SetConditionRounds(id, Condition.Prone, 3))).Should().Be(FightRefusal.None);
        (await fight.Service.SetConcentrationAsync(campaign, OwnerId, id, "Bless")).Should().Be(FightRefusal.None);

        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);

        var line = TrackerRow(cut, HiddenName).QuerySelector("button.c-line-btn")!;
        line.TextContent.Should().Contain("Prone (3 rounds)").And.Contain("Concentrating");
    }

    [Fact]
    public async Task Next_turn_goes_back_to_the_new_current_fighter()
    {
        var (fight, campaign) = await FightAsync();
        (await fight.AddFighterAsync("Third", 5)).Refusal.Should().Be(FightRefusal.None);
        await InitiativeAsync(fight, "Third", 5);
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 3);
        Open(cut, "Third");

        cut.Do(() => cut.Find("button.fight-next").Click());

        cut.WaitForAssertion(() => OpenName(cut).Should().StartWith(HiddenName), TimeSpan.FromSeconds(10));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_row_being_typed_in_stays_open_when_the_turn_changes_elsewhere(bool pressedFirst)
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        if (pressedFirst) Open(cut, RealName);
        cut.Do(() => TrackerRow(cut, RealName).QuerySelector("input.c-amount")!.Input("9"));

        await fight.DoAsync(FightHarness.CoDm, new NextTurn());
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());
        await cut.InvokeAsync(() => TrackerRow(cut, RealName).QuerySelector("input.c-amount")!.Change("9"));

        cut.WaitForAssertion(
            () => TrackerRow(cut, HiddenName).ClassList.Should().Contain("current"), TimeSpan.FromSeconds(10));
        OpenName(cut).Should().StartWith(RealName);
        TrackerRow(cut, RealName).QuerySelector("input.c-amount")!.GetAttribute("value").Should().Be("9");
    }

    [Fact]
    public async Task A_fighter_that_left_the_fight_closes_and_the_current_one_opens()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        Open(cut, HiddenName);

        await fight.DoAsync(FightHarness.CoDm, new RemoveFighter(await FighterIdAsync(fight, HiddenName)));
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());

        cut.WaitForAssertion(() => cut.FindAll("li.combatant").Should().HaveCount(1), TimeSpan.FromSeconds(10));
        OpenName(cut).Should().StartWith(RealName);
    }

    private int Scrolls() => _ctx.JSInterop.Invocations.Count(i => i.Identifier == "scrollCurrentFighter");

    [Fact]
    public async Task A_turn_changed_elsewhere_scrolls_to_the_new_current_fighter()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        await fight.DoAsync(FightHarness.CoDm, new NextTurn());
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        cut.WaitForAssertion(() => Scrolls().Should().BePositive(), TimeSpan.FromSeconds(10));
        var before = Scrolls();

        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());
        Scrolls().Should().Be(before, "the turn is the same");

        await fight.DoAsync(FightHarness.CoDm, new NextTurn());
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());

        cut.WaitForAssertion(() => Scrolls().Should().Be(before + 1), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task Typing_initiative_before_the_first_turn_does_not_scroll_the_list()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);

        cut.Do(() => TrackerRow(cut, HiddenName).QuerySelector("input.c-init")!.Change("30"));

        cut.WaitForAssertion(
            () => cut.Find("li.combatant .c-name").TextContent.Should().Contain(HiddenName), TimeSpan.FromSeconds(10));
        await cut.InvokeAsync(() => { }); // whatever follows the last render has run
        Scrolls().Should().Be(0);
    }

    [Fact]
    public async Task A_new_fights_first_read_does_not_scroll()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        await fight.DoAsync(FightHarness.CoDm, new NextTurn());
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        cut.WaitForAssertion(() => Scrolls().Should().BePositive(), TimeSpan.FromSeconds(10));
        var before = Scrolls();

        (await fight.Service.EndAsync(campaign, OwnerId, new Dictionary<long, int>(), false)).Refusal.Should().Be(FightRefusal.None);
        (await fight.StartFightAsync("Next")).Refusal.Should().Be(FightRefusal.None);
        (await fight.AddFighterAsync("Wolf", 11)).Refusal.Should().Be(FightRefusal.None);
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());

        WaitForRows(cut, 1);
        await cut.InvokeAsync(() => { });
        Scrolls().Should().Be(before);
    }

    [Theory]
    [InlineData("button.c-more-btn")]
    [InlineData("button.c-add-cond")]
    public async Task Opening_a_menu_keeps_the_row_open_when_the_turn_moves_on(string button)
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        await fight.DoAsync(FightHarness.CoDm, new NextTurn());
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        var open = OpenName(cut);
        cut.Do(() => TrackerRow(cut, open).QuerySelector(button)!.Click());

        await fight.DoAsync(FightHarness.CoDm, new NextTurn());
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());

        cut.WaitForAssertion(
            () => cut.Find("li.combatant.current .c-name").TextContent.Trim().Should().NotBe(open), TimeSpan.FromSeconds(10));
        OpenName(cut).Should().Be(open);
    }

    // ---- undo ----

    [Fact]
    public async Task Undo_puts_back_the_hit_points_and_the_concentration_the_hit_ended()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var id = await FighterIdAsync(fight, RealName);
        (await fight.Service.SetConcentrationAsync(campaign, OwnerId, id, "Bless")).Should().Be(FightRefusal.None);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        cut.FindAll(".fight-undo").Should().BeEmpty();

        Hit(cut, RealName, SecretHp);
        cut.WaitForAssertion(
            () => cut.Find(".fight-undo span").TextContent.Should().Be($"{RealName}: Hit {SecretHp}, now 0 HP"),
            TimeSpan.FromSeconds(10));
        cut.Do(() => cut.Find(".fight-undo button").Click());

        WaitForHp(cut, RealName, SecretHp);
        cut.WaitForAssertion(() => cut.FindAll(".fight-undo").Should().BeEmpty(), TimeSpan.FromSeconds(10));
        (await ConcentrationOfAsync(fight, RealName)).Should().Be("Bless");
    }

    [Fact]
    public async Task Undo_after_someone_else_changed_the_hit_points_changes_nothing_and_says_so()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        Hit(cut, RealName, 5);
        cut.WaitForAssertion(() => cut.Find(".fight-undo"), TimeSpan.FromSeconds(10));
        await fight.DoAsync(FightHarness.CoDm, new AdjustHp(await FighterIdAsync(fight, RealName), -2));

        cut.Do(() => cut.Find(".fight-undo button").Click());

        cut.WaitForAssertion(
            () => cut.Find("p.fight-error").TextContent.Should().Be(FightTrackerRules.HpChangedSinceText), TimeSpan.FromSeconds(10));
        cut.FindAll(".fight-undo").Should().BeEmpty();
        WaitForHp(cut, RealName, SecretHp - 7);
    }

    [Fact]
    public async Task A_heal_that_changes_nothing_takes_the_undo_line_away()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        Hit(cut, RealName, 5);
        cut.WaitForAssertion(() => cut.Find(".fight-undo"), TimeSpan.FromSeconds(10));

        Press(cut, HiddenName);
        cut.WaitForAssertion(() => TrackerRow(cut, HiddenName).QuerySelector("button.c-heal").Should().NotBeNull());
        cut.Do(() => TrackerRow(cut, HiddenName).QuerySelector("button.c-heal")!.Click()); // already at its maximum

        cut.WaitForAssertion(() => cut.FindAll(".fight-undo").Should().BeEmpty(), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task The_undo_line_goes_when_its_fighter_left_the_fight()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        Hit(cut, RealName, 5);
        cut.WaitForAssertion(() => cut.Find(".fight-undo"), TimeSpan.FromSeconds(10));

        await fight.DoAsync(FightHarness.CoDm, new RemoveFighter(await FighterIdAsync(fight, RealName)));
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());

        WaitForRows(cut, 1);
        cut.FindAll(".fight-undo").Should().BeEmpty();
    }

    // ---- starting from an encounter, and ending it ----

    [Fact]
    public async Task A_typed_fight_name_is_gone_after_an_encounter_was_started()
    {
        var (fight, campaign, encounter) = await EncounterWorldAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        cut.WaitForAssertion(() => cut.Find(".fight-start-name"), TimeSpan.FromSeconds(10));
        cut.Do(() => cut.Find(".fight-start-name").Input("Typed"));

        (await StartEncounterAsync(cut, encounter)).Should().BeTrue();
        WaitForRows(cut, 4);
        (await fight.Service.EndAsync(campaign, OwnerId, new Dictionary<long, int>(), false)).Refusal.Should().Be(FightRefusal.None);
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());

        cut.WaitForAssertion(
            () => (cut.Find(".fight-start-name").GetAttribute("value") ?? "").Should().BeEmpty(), TimeSpan.FromSeconds(10));
    }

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
        await cut.InvokeAsync(async () => started = await cut.Instance.StartEncounterAsync(encounter, rollHp: false, hidden));
        return started;
    }

    [Fact]
    public async Task Starting_an_encounter_shows_its_monsters_and_the_party()
    {
        var (fight, campaign, encounter) = await EncounterWorldAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);

        (await StartEncounterAsync(cut, encounter)).Should().BeTrue();

        WaitForRows(cut, 4);
        cut.Find(".fight-name").TextContent.Should().Be("Bridge ambush");
        HpText(cut, "Mira").Should().StartWith("12 ");
    }

    [Fact]
    public async Task Starting_an_encounter_while_a_fight_runs_adds_nothing_and_says_so()
    {
        var (fight, campaign, encounter) = await EncounterWorldAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        cut.WaitForAssertion(() => cut.Find("button.fight-start-empty"), TimeSpan.FromSeconds(10));
        (await fight.StartFightAsync("Theirs")).Refusal.Should().Be(FightRefusal.None);

        (await StartEncounterAsync(cut, encounter)).Should().BeFalse();

        cut.WaitForAssertion(
            () => cut.Find("p.fight-error").TextContent.Should().Be(FightTrackerRules.AlreadyRunningText), TimeSpan.FromSeconds(10));
        cut.Find(".fight-name").TextContent.Should().Be("Theirs");
        (await fight.FightAsync()).Fighters.Should().BeEmpty();
    }

    [Fact]
    public async Task The_start_area_stands_above_the_empty_fight_while_none_runs()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var fight = _fight = await FightHarness.StartAsync(pg, campaign);
        using var user = fight.AsUser(OwnerId);
        Register(fight);

        var cut = _ctx.Render<InitiativeTracker>(p => p
            .Add(c => c.CampaignId, campaign)
            .Add(c => c.UserId, OwnerId)
            .Add(c => c.StartArea, "<p class=\"my-start\">Encounters here</p>"));

        cut.WaitForAssertion(() => cut.Find(".fight-empty > .my-start + .fight-start"), TimeSpan.FromSeconds(10));
        cut.Find("button.fight-start-empty").TextContent.Should().Be("Start an empty fight");
        cut.Do(() => cut.Find("button.fight-start-empty").Click());
        cut.WaitForAssertion(() => cut.FindAll(".my-start").Should().BeEmpty(), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task A_fight_without_an_encounter_is_not_asked_whether_it_was_defeated()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);

        cut.Do(() => cut.Find("button.fight-end").Click());

        cut.WaitForAssertion(() => cut.Find(".end-review"));
        cut.FindAll(".end-defeated").Should().BeEmpty();
    }

    [Theory]
    [InlineData(false, false)]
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

    private async Task<(FightHarness Fight, long Campaign)> PartyFightAsync()
    {
        var (fight, campaign) = await FightAsync();
        await AddPartyAsync(fight, campaign);
        return (fight, campaign);
    }

    [Fact]
    public async Task The_dms_row_shows_a_heros_exhaustion_and_nothing_at_level_0()
    {
        var (fight, campaign) = await PartyFightAsync();
        await ExhaustAsync(fight, "Mira", 2);
        using var user = fight.AsUser(OwnerId);

        var cut = RenderTracker(fight, campaign, OwnerId);

        WaitForRows(cut, 4);
        WaitForLevel(cut, "Mira", 2);
        TrackerRow(cut, "Mira").QuerySelector("button.c-line-btn")!.GetAttribute("aria-label")
            .Should().Contain("Exhaustion 2");
        LineNotes(cut, "Brom").Should().BeEmpty();
        LineNotes(cut, RealName).Should().BeEmpty();
    }

    [Theory]
    [InlineData(PlayerId)]
    [InlineData(ViewerId)]
    public async Task Players_and_viewers_see_the_level_of_shown_heroes_only(long who)
    {
        var (fight, campaign) = await PartyFightAsync();
        await ExhaustAsync(fight, "Mira", 6);
        await ExhaustAsync(fight, "Brom", 3);
        var brom = (await fight.FightAsync()).Fighters.Single(f => f.Name == "Brom");
        await fight.DoAsync(FightHarness.Dm, new SetHidden(brom.Id, true));
        using var user = fight.AsUser(who);

        var cut = RenderPlayerPanel(fight, campaign, who);

        cut.WaitForAssertion(
            () => PanelRow(cut, "Mira").QuerySelectorAll(".c-exhaustion").Select(e => e.TextContent.Trim())
                .Should().Equal("Exhaustion 6", HeroNowPanelRules.DeathText),
            TimeSpan.FromSeconds(10));
        cut.Markup.Should().NotContain("Brom").And.NotContain("Exhaustion 3");
        (await fight.Service.GetForPlayerAsync(campaign, who))!.Fighters.Select(f => f.Exhaustion)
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
    public async Task Level_4_in_2014_halves_the_fighters_maximum_on_the_dms_row()
    {
        var (fight, campaign) = await PartyFightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 4);

        PressExhaustion(cut, "Mira");
        PressLevel(cut, "Mira", 4);

        cut.WaitForAssertion(
            () => HpText(cut, "Mira").Replace(" ", "").Should().Contain("10/10HP"), TimeSpan.FromSeconds(10));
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
    public async Task An_old_tag_on_a_heros_fighter_can_still_be_removed()
    {
        var (fight, campaign) = await PartyFightAsync();
        await fight.DoAsync(FightHarness.Dm, new ToggleCondition((await MiraAsync(fight)).Id, Condition.Exhaustion));
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 4);
        Open(cut, "Mira");

        cut.Do(() => TrackerRow(cut, "Mira").QuerySelector("button.cond-remove")!.Click());

        cut.WaitForAssertion(
            () => TrackerRow(cut, "Mira").QuerySelectorAll(".cond-chip").Should().BeEmpty(), TimeSpan.FromSeconds(10));
        (await MiraAsync(fight)).Conditions.Should().BeEmpty();
    }

    [Fact]
    public async Task A_players_own_change_reaches_the_dms_row_and_leaves_the_open_menu()
    {
        var (fight, campaign) = await PartyFightAsync();
        var mira = await HeroIdAsync(fight, "Mira");
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 4);
        PressExhaustion(cut, "Mira");

        using (fight.AsUser(PlayerId))
        {
            var states = _ctx.Services.GetRequiredService<HeroStateRepository>();
            (await states.StepAsync(mira, new HeroStep.SetExhaustion(3), Xunit.TestContext.Current.CancellationToken))
                .Refusal.Should().Be(StepRefusal.None);
        }
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());

        WaitForLevel(cut, "Mira", 3);
        TrackerRow(cut, "Mira").QuerySelectorAll("button.c-level.on").Select(b => b.TextContent.Trim())
            .Should().Equal("3");
    }

    [Fact]
    public async Task A_level_set_in_a_look_only_view_is_refused_and_told_so()
    {
        var (fight, campaign) = await PartyFightAsync();
        var mira = await HeroIdAsync(fight, "Mira");
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 4);
        PressExhaustion(cut, "Mira");

        using (pg.Session.RunAsUser(OwnerId, readOnly: true))
        {
            PressLevel(cut, "Mira", 2);
            cut.WaitForAssertion(
                () => cut.Find("p.fight-error").TextContent.Should().Be(LookOnlyException.Text), TimeSpan.FromSeconds(10));
        }
        (await LevelOfAsync(mira)).Should().Be(0);
    }

    [Fact]
    public async Task A_level_the_database_refuses_says_so()
    {
        var (fight, campaign) = await PartyFightAsync();
        var mira = await HeroIdAsync(fight, "Mira");
        using var user = fight.AsUser(CoDmId);
        var cut = RenderTracker(fight, campaign, CoDmId);
        WaitForRows(cut, 4);
        PressExhaustion(cut, "Mira");
        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == campaign && m.UserId == CoDmId)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.Role, CampaignRole.Player), Xunit.TestContext.Current.CancellationToken);

        PressLevel(cut, "Mira", 2);

        cut.WaitForAssertion(
            () => cut.Find("p.fight-error").TextContent.Should().Be(HeroNowPanelRules.RefusalText(StepRefusal.NotAllowed)),
            TimeSpan.FromSeconds(10));
        (await LevelOfAsync(mira)).Should().Be(0);
    }

    [Fact]
    public async Task A_level_that_fails_to_save_shows_the_usual_message()
    {
        var (fight, campaign) = await PartyFightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 4);
        PressExhaustion(cut, "Mira");
        fight.Probe.RefuseWhen = sql => sql.StartsWith("UPDATE \"HeroStates\"", StringComparison.Ordinal);

        PressLevel(cut, "Mira", 2);

        cut.WaitForAssertion(
            () => cut.Find("p.fight-error").TextContent.Should().Be(FightTrackerRules.WriteFailedText),
            TimeSpan.FromSeconds(10));
        LineNotes(cut, "Mira").Should().BeEmpty();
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
        cut.Do(() => cut.Find(".end-defeated input").Change(true));
        cut.Do(() => cut.Find(".end-review-actions .btn--primary").Click());

        cut.WaitForAssertion(() => cut.Find(".fight-empty"), TimeSpan.FromSeconds(10));
        (await fight.CombatRowAsync(combat))!.Defeated.Should().BeTrue();
    }
}
