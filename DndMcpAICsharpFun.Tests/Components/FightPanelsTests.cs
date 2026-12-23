using AngleSharp.Dom;

using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Combat.Live;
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
        return (fight, campaign);
    }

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

    // Found and pressed in one go on the renderer: a render in between would replace the button.
    private static Task PressHitAsync(IRenderedComponent<InitiativeTracker> cut) =>
        cut.InvokeAsync(() => { TrackerRow(cut, RealName).QuerySelector("button.c-act-btn")!.Click(); });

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
        boss.QuerySelector(".c-player-name")!.TextContent.Should().Contain(PlayerName);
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

        TrackerRow(cut, RealName).QuerySelector("button.c-act-btn")!.Click(); // "Hit", amount 1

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

        var first = TrackerRow(cut, RealName).QuerySelector("button.c-act-btn")!.ClickAsync(new());
        await fight.Probe.Entered.Task;
        var second = TrackerRow(cut, HiddenName).QuerySelector("button.c-act-btn")!.ClickAsync(new());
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

        cut.Do(() => cut.Find("button.btn--primary").Click()); // "Start fight"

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

        TrackerRow(cut, RealName).QuerySelectorAll("button.c-act-btn")[1].Click(); // Heal
        cut.WaitForAssertion(() => TrackerRow(cut, RealName).QuerySelector(".c-conc-dc").Should().BeNull(), TimeSpan.FromSeconds(10));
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
}
