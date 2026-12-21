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

    private IRenderedComponent<InitiativeTracker> RenderTracker(FightHarness fight, long campaign, long user)
    {
        Register(fight);
        return _ctx.Render<InitiativeTracker>(p => p
            .Add(c => c.CampaignId, campaign)
            .Add(c => c.UserId, user)
            .Add(c => c.Edition, DndVersion.Edition2014));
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
    public async Task A_dm_pressing_next_turn_moves_the_fight_on()
    {
        var (fight, campaign) = await FightAsync();
        using var user = fight.AsUser(OwnerId);
        var cut = RenderTracker(fight, campaign, OwnerId);
        WaitForRows(cut, 2);
        var before = await fight.FightAsync();

        cut.Find("button.fight-next").Click();

        await Wait.UntilAsync(async () =>
        {
            var now = await fight.FightAsync();
            return (now.Round, now.CurrentTurnId, now.FirstTurnPassed) != (before.Round, before.CurrentTurnId, before.FirstTurnPassed);
        }, "the turn moved");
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

            cut.Find("button.fight-next").Click();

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

        cut.Find("button.btn--primary").Click(); // "Start fight"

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

        cut.Find("button[aria-label='Hit Mira']").Click();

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
}
