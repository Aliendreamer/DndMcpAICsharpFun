using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Game table's "Hero" tab over the real state and rest services and row-level security.</summary>
[Collection("postgres")]
public sealed class TableHeroPanelTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private static TimeSpan Wait => TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private readonly Combat.Live.RecordingAnnouncer _live = new();
    private readonly FakeFightHp _fightHp = new();
    private FightHarness _fight = null!;
    private HeroStateRepository _states = null!;
    private long _campaign;

    // A warlock's counter: heroes without that class have none.
    private static readonly FeatureUse Cunning = UseBuilders.Use(
        "warlock.cunning", "Warlock", UseBuilders.Number(2), name: "Cunning", longRest: UseBuilders.All);

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        var db = new TestDb(pg);
        _campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        _fight = await FightHarness.StartAsync(pg, _campaign);
        var classes = PartyRestCardTests.Classes();
        _states = new HeroStateRepository(
            db, classes, new FixedFeatureUses(Cunning), new CryptoRandomSource(), TimeProvider.System, _live);
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(pg.Session);
        _ctx.Services.AddSingleton(new HeroRepository(db, TimeProvider.System, pg.Gate, _live));
        _ctx.Services.AddSingleton(_states);
        _ctx.Services.AddSingleton<IFightHeroHp>(_fightHp);
        _ctx.Services.AddSingleton(_fight.Service);
        _ctx.Services.AddSingleton(new RestRepository(
            db, classes, new FixedFeatureUses(), new CryptoRandomSource(), TimeProvider.System, _live));
    }

    public async ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        await _fight.DisposeAsync();
    }

    private async Task<long> HeroAsync(string name, long user = PlayerId, int slots = 2)
    {
        var sheet = ComponentWorld.PlainSheet();
        (sheet.MaxHitPoints, sheet.CurrentHitPoints) = (30, 20);
        sheet.SpellSlots = [slots, 0, 0, 0, 0, 0, 0, 0, 0];
        return await ComponentWorld.HeroAsync(pg, _campaign, user, name, sheet);
    }

    private IRenderedComponent<TableHeroPanel> Render(long user, CampaignRole role)
    {
        var access = new CampaignAccessInfo(_campaign, OwnerId, role, false, false, false, DndVersion.Edition2014, false, true);
        var cut = _ctx.Render<TableHeroPanel>(p => p
            .Add(c => c.CampaignId, _campaign)
            .Add(c => c.UserId, user)
            .Add(c => c.Access, access)
            .Add(c => c.Edition, DndVersion.Edition2014));
        cut.WaitForAssertion(() => cut.FindAll(".table-hero-loading").Should().BeEmpty(), Wait);
        return cut;
    }

    private static Task ReloadAsync(IRenderedComponent<TableHeroPanel> cut) =>
        cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());

    private static string[] Picker(IRenderedComponent<TableHeroPanel> cut) =>
        [.. cut.FindAll("select[aria-label='Hero'] option").Select(o => o.TextContent.Trim())];

    private static string Name(IRenderedComponent<TableHeroPanel> cut) =>
        cut.FindAll("select[aria-label='Hero'] option[selected]").Concat(cut.FindAll(".table-hero-head h3"))
            .First().TextContent.Trim();

    private static void Press(IRenderedComponent<TableHeroPanel> cut, string label) =>
        cut.Do(() => cut.FindAll($"[aria-label='{label}']")[0].Click());

    private static void PressText(IRenderedComponent<TableHeroPanel> cut, string text) =>
        cut.Do(() => cut.FindAll("button").Single(b => b.TextContent.Trim() == text).Click());

    private static bool HasButton(IRenderedComponent<TableHeroPanel> cut, string text) =>
        cut.FindAll("button").Any(b => b.TextContent.Trim() == text);

    private async Task<int> UsedSlotsAsync(long hero) => (await pg.HeroStateAsync(hero)).UsedSlots[0];

    [Fact]
    public async Task A_player_gets_only_their_own_hero_without_a_picker_and_a_link_to_its_page()
    {
        var alda = await HeroAsync("Alda");
        await HeroAsync("Zed", OwnerId);
        using var user = pg.Session.RunAsUser(PlayerId);

        var cut = Render(PlayerId, CampaignRole.Player);

        cut.FindAll("select").Should().BeEmpty();
        Name(cut).Should().Be("Alda");
        cut.Find(".table-hero-head a").GetAttribute("href").Should().Be($"/campaigns/{_campaign}/heroes/{alda}");
        cut.Find(".now-hp").TextContent.Should().Contain("20 / 30");
        HasButton(cut, "Party rest").Should().BeFalse();
        HasButton(cut, "Damage").Should().BeFalse("hit points are not changed here");
        HasButton(cut, "Add counter").Should().BeFalse("own counters are edited on the hero page");
        cut.Markup.Should().NotContain("Zed");
    }

    [Theory]
    [InlineData(OwnerId, CampaignRole.Owner)]
    [InlineData(CoDmId, CampaignRole.CoDm)]
    public async Task The_dm_picks_any_hero_of_the_campaign_and_spends_from_it(long who, CampaignRole role)
    {
        await HeroAsync("Alda");
        var zed = await HeroAsync("Zed", OwnerId);
        using var user = pg.Session.RunAsUser(who);
        var cut = Render(who, role);
        Picker(cut).Should().Equal("Alda", "Zed");

        cut.Do(() => cut.Find("select[aria-label='Hero']").Change(zed.ToString()));
        cut.WaitForAssertion(() =>
        {
            cut.Find(".table-hero-head a").GetAttribute("href").Should().EndWith($"/{zed}");
            cut.FindAll("[aria-label='Level 1 slot, 2 of 2 left: spend one']").Should().NotBeEmpty();
        }, Wait);
        Press(cut, "Level 1 slot, 2 of 2 left: spend one");

        cut.WaitForAssertion(() => cut.FindAll("[aria-label^='Level 1 slot, 1 of 2']").Should().NotBeEmpty(), Wait);
        (await UsedSlotsAsync(zed)).Should().Be(1);
        HasButton(cut, "Party rest").Should().BeTrue();
    }

    [Fact]
    public async Task A_player_spends_and_gives_back_and_sets_exhaustion()
    {
        var alda = await HeroAsync("Alda");
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = Render(PlayerId, CampaignRole.Player);

        Press(cut, "Level 1 slot, 2 of 2 left: spend one");
        cut.WaitForAssertion(() => cut.Find("[aria-label='Level 1 slot, 1 of 2 left: give one back']"), Wait);
        (await UsedSlotsAsync(alda)).Should().Be(1);

        Press(cut, "Level 1 slot, 1 of 2 left: give one back");
        cut.WaitForAssertion(() => cut.FindAll("[aria-label^='Level 1 slot, 2 of 2']").Should().NotBeEmpty(), Wait);
        (await UsedSlotsAsync(alda)).Should().Be(0);

        Press(cut, "Raise exhaustion");
        cut.WaitForAssertion(() => cut.Find(".now-exhaustion .data").TextContent.Should().Be("1"), Wait);
        (await pg.HeroStateAsync(alda)).Exhaustion.Should().Be(1);
    }

    [Fact]
    public async Task During_a_fight_a_player_spends_a_slot_a_warlock_slot_and_a_feature_use()
    {
        var sheet = ComponentWorld.PlainSheet();
        (sheet.MaxHitPoints, sheet.CurrentHitPoints) = (30, 20);
        sheet.Classes = [new ClassLevel { Class = "Warlock", Level = 3 }, new ClassLevel { Class = "Wizard", Level = 1 }];
        sheet.SpellSlots = [2, 2, 0, 0, 0, 0, 0, 0, 0];
        var alda = await ComponentWorld.HeroAsync(pg, _campaign, PlayerId, "Alda", sheet);
        using (_fight.AsUser(OwnerId))
        {
            (await _fight.Service.StartAsync(_campaign, OwnerId, "Ambush", DndVersion.Edition2014)).Should().Be(FightRefusal.None);
            (await _fight.Service.AddPartyAsync(_campaign, OwnerId)).Should().Be(FightRefusal.None);
        }
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = Render(PlayerId, CampaignRole.Player);
        _live.Clear();

        Press(cut, "Level 1 slot, 2 of 2 left: spend one");
        cut.WaitForAssertion(() => cut.FindAll("[aria-label^='Level 1 slot, 1 of 2']").Should().NotBeEmpty(), Wait);
        Press(cut, "Level 2 warlock slot, 2 of 2 left: spend one");
        cut.WaitForAssertion(() => cut.FindAll("[aria-label^='Level 2 warlock slot, 1 of 2']").Should().NotBeEmpty(), Wait);
        Press(cut, "Use one Cunning");
        cut.WaitForAssertion(
            () => cut.Find("[aria-label='Give back one Cunning']").HasAttribute("disabled").Should().BeFalse(), Wait);

        var state = await pg.HeroStateAsync(alda);
        (state.UsedSlots[0], state.UsedPactSlots, state.UsedFeatures[Cunning.Use.Key].Used)
            .Should().Be((1, 1, 1));
        _live.Items.Where(i => i.Part == CampaignPart.Party).Should().HaveCount(3, "the DM's page follows");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task During_a_fight_exhaustion_is_named_only_beside_a_maximum_the_fight_halved(bool halved)
    {
        var alda = await HeroAsync("Alda");
        await using (var db = pg.NewContext())
        {
            await db.HeroStates.Where(s => s.HeroId == alda)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Exhaustion, 4), Ct);
        }

        using (_fight.AsUser(OwnerId))
        {
            (await _fight.Service.StartAsync(_campaign, OwnerId, "Ambush", DndVersion.Edition2014)).Should().Be(FightRefusal.None);
            (await _fight.Service.AddPartyAsync(_campaign, OwnerId)).Should().Be(FightRefusal.None);
        }

        _fightHp.Hp[alda] = new FightHp(15, 15, 0, halved);
        using var user = pg.Session.RunAsUser(PlayerId);

        var cut = Render(PlayerId, CampaignRole.Player);

        cut.Find(".now-hp").TextContent.Should().Contain("15 / 15");
        cut.Find(".now-hp").TextContent.Contains("Exhaustion 4").Should().Be(halved);
    }

    [Theory]
    [InlineData(ViewerId)]
    [InlineData(StrangerId)]
    public async Task A_step_sent_as_someone_who_only_watches_is_refused(long who)
    {
        var alda = await HeroAsync("Alda");
        using var user = pg.Session.RunAsUser(who);

        var result = await _states.StepAsync(alda, new HeroStep.SpendSlot(1), Ct);

        result.Refusal.Should().Be(StepRefusal.NotAllowed);
        (await UsedSlotsAsync(alda)).Should().Be(0);
    }

    [Fact]
    public async Task In_a_look_only_view_the_press_shows_the_refusal()
    {
        var alda = await HeroAsync("Alda");
        using var user = pg.Session.RunAsUser(PlayerId, readOnly: true);
        var cut = Render(PlayerId, CampaignRole.Player);

        Press(cut, "Level 1 slot, 2 of 2 left: spend one");

        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be(LookOnlyException.Text), Wait);
        (await UsedSlotsAsync(alda)).Should().Be(0);
    }

    [Fact]
    public async Task A_change_by_another_user_shows_and_the_typed_amount_stays()
    {
        var alda = await HeroAsync("Alda");
        using (pg.Session.RunAsUser(OwnerId))
        {
            (await _states.StepAsync(
                    alda, new HeroStep.AddOwnCounter("Luck", 20, new UsesBack(), new UsesBack(All: true)), Ct))
                .Refusal.Should().Be(StepRefusal.None);
        }
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = Render(PlayerId, CampaignRole.Player);
        cut.Do(() => cut.Find("input[aria-label='Amount for Luck']").Change("7"));

        using (pg.Session.RunAsUser(OwnerId))
            await _states.StepAsync(alda, new HeroStep.SpendSlot(1), Ct);
        await ReloadAsync(cut);

        cut.WaitForAssertion(() => cut.FindAll("[aria-label^='Level 1 slot, 1 of 2']").Should().NotBeEmpty(), Wait);
        cut.Find("input[aria-label='Amount for Luck']").GetAttribute("value").Should().Be("7");
        cut.FindAll("button").Should().NotContain(b => b.TextContent.Trim() == HeroCounterTexts.EditText);
    }

    [Fact]
    public async Task The_picked_hero_leaving_falls_back_to_the_first_and_then_to_the_empty_text()
    {
        var alda = await HeroAsync("Alda");
        var bren = await HeroAsync("Bren");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(OwnerId, CampaignRole.Owner);
        cut.Do(() => cut.Find("select[aria-label='Hero']").Change(bren.ToString()));
        cut.WaitForAssertion(() => Name(cut).Should().Be("Bren"), Wait);

        await LeaveAsync(bren);
        await ReloadAsync(cut);
        cut.WaitForAssertion(() => Name(cut).Should().Be("Alda"), Wait);
        cut.Find(".table-hero-head a").GetAttribute("href").Should().EndWith($"/{alda}");

        await LeaveAsync(alda);
        await ReloadAsync(cut);
        cut.WaitForAssertion(
            () => cut.Markup.Should().Contain(HeroNowPanelRules.NoHeroText), Wait);
        cut.FindAll(".now-hp").Should().BeEmpty();
        HasButton(cut, "Party rest").Should().BeFalse();
    }

    // A removal or a new owner, as the server's own work does it.
    private async Task ChangeAsync(Func<AppDbContext, Task> change)
    {
        using var system = pg.Session.EnterSystemMode("test");
        await using var db = new TestDb(pg).CreateDbContext();
        await change(db);
    }

    private Task LeaveAsync(long hero) =>
        ChangeAsync(db => db.Heroes.Where(h => h.Id == hero).ExecuteDeleteAsync(Ct));

    [Fact]
    public async Task A_hero_that_changes_owner_leaves_the_players_tab()
    {
        var alda = await HeroAsync("Alda");
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = Render(PlayerId, CampaignRole.Player);

        await ChangeAsync(db => db.Heroes.Where(h => h.Id == alda)
            .ExecuteUpdateAsync(s => s.SetProperty(h => h.UserId, OwnerId), Ct));
        await ReloadAsync(cut);

        cut.WaitForAssertion(() => cut.Markup.Should().Contain(HeroNowPanelRules.NoOwnHeroText), Wait);
    }

    [Fact]
    public async Task An_open_short_rest_is_said_and_links_to_the_hero_page()
    {
        var alda = await HeroAsync("Alda");
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = Render(PlayerId, CampaignRole.Player);
        cut.Markup.Should().NotContain(HeroNowPanelRules.ShortRestOpenText);

        await _ctx.Services.GetRequiredService<RestRepository>().StartShortAsync(alda, Ct);
        await ReloadAsync(cut);

        cut.WaitForAssertion(() => cut.Find(".table-hero-rest").TextContent
            .Should().Contain(HeroNowPanelRules.ShortRestOpenText), Wait);
        cut.Find(".table-hero-rest a").GetAttribute("href").Should().Be($"/campaigns/{_campaign}/heroes/{alda}");
    }

    [Fact]
    public async Task A_fight_starting_takes_the_party_rest_card_away_and_nobody_has_rested()
    {
        var alda = await HeroAsync("Alda");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(OwnerId, CampaignRole.Owner);
        PressText(cut, RestTexts.PartyTitle);
        cut.WaitForAssertion(() => HasButton(cut, RestTexts.LongTitle).Should().BeTrue(), Wait);

        (await _fight.Service.StartAsync(_campaign, OwnerId, "Ambush", DndVersion.Edition2014)).Should().Be(FightRefusal.None);
        await ReloadAsync(cut);

        cut.WaitForAssertion(() => cut.FindAll(".party-rest, .add-card").Should().BeEmpty(), Wait);
        // The request a card that had not reloaded yet would send; the fight is empty.
        var rests = _ctx.Services.GetRequiredService<RestRepository>();
        var seen = new Dictionary<long, DateTime> { [alda] = (await pg.HeroStateAsync(alda)).UpdatedAt };
        (await rests.PartyLongAsync(_campaign, seen, Ct)).NotRested.Should().Equal((alda, "Alda", RestRefusal.InFight));
        (await rests.PartyShortAsync(_campaign, [alda], Ct)).NotRested.Should().Equal((alda, "Alda", RestRefusal.InFight));
        (await pg.HeroStateAsync(alda)).CurrentHp.Should().Be(20);
        await using var db = pg.NewContext();
        (await db.CampaignLogEntries.CountAsync(e => e.Kind == CampaignLogKind.Rest, Ct)).Should().Be(0);
    }

    [Fact]
    public async Task A_database_error_while_asking_for_the_fight_hides_the_party_rest_and_keeps_the_tab()
    {
        await HeroAsync("Alda");
        using var user = pg.Session.RunAsUser(OwnerId);
        _fight.Probe.RefusedWith = new Npgsql.NpgsqlException("gone");
        _fight.Probe.RefuseWhen = _ => true;

        var cut = Render(OwnerId, CampaignRole.Owner);

        _fight.Probe.Refused.Should().BeGreaterThan(0);
        Name(cut).Should().Be("Alda");
        HasButton(cut, RestTexts.PartyTitle).Should().BeFalse();
    }
}
