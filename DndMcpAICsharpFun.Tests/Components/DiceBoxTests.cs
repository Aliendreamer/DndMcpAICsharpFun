using System.Text.Json;

using AngleSharp.Dom;

using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using ZiggyCreatures.Caching.Fusion;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;
using static DndMcpAICsharpFun.Tests.Components.ComponentWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Game table's dice box, rendered over the real roll service (with its table actors) and row-level security.</summary>
[Collection("postgres")]
public sealed class DiceBoxTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string Longsword = "Longsword";
    private const string Greatsword = "Greatsword";
    private const string Longbow = "Longbow";

    private readonly BunitContext _ctx = new();
    private readonly FusionCache _cache = new(new FusionCacheOptions());
    private FightHarness? _fight;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public async ValueTask DisposeAsync()
    {
        _ctx.Dispose(); // the page goes first, then the table it talks to
        if (_fight is not null) await _fight.DisposeAsync();
        _cache.Dispose();
    }

    private static CharacterSheet DuelistSheet()
    {
        var sheet = PlainSheet();
        sheet.Features.Add(new CharacterFeature { Name = "Dueling" });
        sheet.Equipment.AddRange([Longsword, Greatsword, Longbow]);
        return sheet;
    }

    private sealed class WeaponStore : IEntityRetrievalService
    {
        private static EntityEnvelope Weapon(string name, string json, string edition)
        {
            using var doc = JsonDocument.Parse(json);
            return new($"PHB.weapon.{name}", EntityType.Weapon, name, "PHB", edition, 1,
                new FirstAppearance("PHB", edition, 1), [], [], "", doc.RootElement.Clone());
        }

        public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct)
        {
            var edition = query.Edition ?? "Edition2014";
            IReadOnlyList<EntityEnvelope> weapons = query.Type != EntityType.Weapon ? [] :
            [
                Weapon(Longsword, """{"type":"M","weaponCategory":"martial","dmg1":"1d8","property":["V"]}""", edition),
                Weapon(Greatsword, """{"type":"M","weaponCategory":"martial","dmg1":"2d6","property":["H","2H"]}""", edition),
                Weapon(Longbow, """{"type":"R","weaponCategory":"martial","dmg1":"1d8","property":["A","H","2H"]}""", edition),
            ];
            return Task.FromResult(weapons);
        }

        public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) => Task.FromResult<EntityFullResult?>(null);

        public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntitySearchResult>>([]);

        public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) =>
            Task.FromResult(new EntitySetResult(0, 0, []));

        public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntityDiagnosticResult>>([]);
    }

    private WeaponLookup Weapons() => new(new WeaponStore(), _cache);

    private async Task<(FightHarness Fight, long Campaign, IRenderedComponent<DiceBox> Box)> OpenAsync(FightTimings? timings = null)
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await HeroAsync(pg, campaign, PlayerId, "Mira", DuelistSheet());
        var weapons = Weapons();
        var fight = _fight = await FightHarness.StartAsync(pg, campaign, timings, random: new ScriptedRandom(4, 9), weapons: weapons);

        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate));
        _ctx.Services.AddSingleton(weapons);
        _ctx.Services.AddSingleton(fight.Rolls);
        _ctx.Services.AddSingleton<IFightHeroHp>(
            new FightHeroHp(fight.Service, Microsoft.Extensions.Logging.Abstractions.NullLogger<FightHeroHp>.Instance));

        var box = _ctx.Render<DiceBox>(p => p
            .Add(c => c.CampaignId, campaign)
            .Add(c => c.UserId, PlayerId)
            .Add(c => c.Role, CampaignRole.Player)
            .Add(c => c.CanRoll, true)
            .Add(c => c.Edition, DndVersion.Edition2014));
        box.WaitForAssertion(
            () => box.FindAll("select option").Should().Contain(o => o.TextContent.Trim() == $"{Longsword} damage"), TimeSpan.FromSeconds(10));
        return (fight, campaign, box);
    }

    private static void Pick(IRenderedComponent<DiceBox> box, string label)
    {
        var option = box.FindAll("select option").Single(o => o.TextContent.Trim() == label);
        box.Find("select").Change(option.GetAttribute("value"));
        // The pick has taken effect once the page shows that option as the chosen one.
        box.WaitForAssertion(
            () => box.FindAll("select option").Single(o => o.TextContent.Trim() == label).HasAttribute("selected").Should().BeTrue(),
            TimeSpan.FromSeconds(10));
    }

    private static bool HasBuff(IRenderedComponent<DiceBox> box, RollBuff buff) =>
        box.FindAll(".dice-buffs label").Any(l => l.TextContent.Trim() == RollBuffs.Label(buff));

    private static void Tick(IRenderedComponent<DiceBox> box, RollBuff buff, bool on) =>
        box.FindAll(".dice-buffs label").Single(l => l.TextContent.Trim() == RollBuffs.Label(buff))
            .QuerySelector("input")!.Change(on);

    private static bool IsTicked(IRenderedComponent<DiceBox> box, RollBuff buff) =>
        box.FindAll(".dice-buffs label").Single(l => l.TextContent.Trim() == RollBuffs.Label(buff))
            .QuerySelector("input")!.HasAttribute("checked");

    // ---- the steps of a save ----

    private static void AddD20(IRenderedComponent<DiceBox> box) => box.Find("button[aria-label^='Add a d20']").Click();

    [Fact]
    public async Task A_second_roll_while_the_first_runs_is_ignored()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (fight, campaign, box) = await OpenAsync();
        AddD20(box);
        fight.Probe.SlowNext(_ => true);

        var first = box.Find("button.dice-roll").ClickAsync(new());
        await fight.Probe.Entered.Task;
        var second = box.Find("button.dice-roll").ClickAsync(new());
        await Task.WhenAll(first, second);

        (await fight.Rolls.GetAsync(campaign, PlayerId))!.History.Should().ContainSingle();
    }

    [Fact]
    public async Task A_hero_in_a_fight_shows_the_fights_conditions_before_the_roll()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (fight, campaign, box) = await OpenAsync();
        Pick(box, $"{Longsword} attack");
        Press(box, 20);
        (await fight.StartFightAsync("Ambush")).Refusal.Should().Be(FightRefusal.None);
        using (fight.AsUser(OwnerId))
            (await fight.Service.AddPartyAsync(campaign, OwnerId)).Should().Be(FightRefusal.None);
        var mira = (await fight.FightAsync()).Fighters.Single(f => f.Name == "Mira");
        await fight.DoAsync(FightHarness.Dm, new ToggleCondition(mira.Id, Condition.Poisoned));

        await box.InvokeAsync(() => box.Instance.ReloadFightAsync());

        box.WaitForAssertion(
            () => box.FindAll(".dice-conditions").Select(e => e.TextContent.Trim()).Should().Equal("disadvantage: Poisoned"),
            TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task A_roll_with_no_answer_in_time_says_to_check_the_rolls()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (fight, _, box) = await OpenAsync(FightTimings.Default with { RequestTimeout = TimeSpan.FromSeconds(2) });
        AddD20(box);
        fight.Probe.SlowTime = TimeSpan.FromSeconds(2.5);
        fight.Probe.SlowNext(_ => true);

        await box.Find("button.dice-roll").ClickAsync(new());

        box.WaitForAssertion(() => box.Find("p.error").TextContent.Should().Be(DiceBoxRules.TimeoutText), TimeSpan.FromSeconds(10));
        box.Find("button.dice-roll").HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public async Task A_good_read_clears_the_read_error_and_a_refusal_stays()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (fight, campaign, box) = await OpenAsync();
        fight.Probe.RefuseWhen = _ => true;
        await box.InvokeAsync(() => box.Instance.ReloadFromLiveAsync(false));
        box.Find("p.error").TextContent.Should().NotBeEmpty();

        fight.Probe.RefuseWhen = null;
        await box.InvokeAsync(() => box.Instance.ReloadFromLiveAsync(false));
        box.FindAll("p.error").Should().BeEmpty();

        // Not a member any more: the roll is refused, and the reads that follow are good.
        await fight.ExecuteAsync($"DELETE FROM \"CampaignMembers\" WHERE \"CampaignId\" = {campaign} AND \"UserId\" = {PlayerId}");
        AddD20(box);
        await box.Find("button.dice-roll").ClickAsync(new());
        var refused = DiceBoxRules.Text(RollRefusal.NotAllowed);
        box.WaitForAssertion(() => box.Find("p.error").TextContent.Should().Be(refused), TimeSpan.FromSeconds(10));
        await box.InvokeAsync(() => box.Instance.ReloadFromLiveAsync(false));
        box.Find("p.error").TextContent.Should().Be(refused);
    }

    [Fact]
    public async Task A_ticked_buff_is_sent_and_remembered_when_the_purpose_changes_and_back()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (fight, campaign, box) = await OpenAsync();
        var save = box.FindAll("select option").First(o => o.TextContent.Trim().EndsWith(" save")).TextContent.Trim();
        Pick(box, save);
        box.WaitForAssertion(() => HasBuff(box, RollBuff.Bless).Should().BeTrue(), TimeSpan.FromSeconds(10));
        Tick(box, RollBuff.Bless, true);

        Pick(box, $"{Longsword} damage");
        Pick(box, save);
        box.WaitForAssertion(() => IsTicked(box, RollBuff.Bless).Should().BeTrue(), TimeSpan.FromSeconds(10));

        box.Find("button[aria-label^='Add a d20']").Click();
        box.Find("button.dice-roll").Click();

        box.WaitForAssertion(() => box.Find(".dice-total").Should().NotBeNull(), TimeSpan.FromSeconds(10));
        var rolls = (await fight.Rolls.GetAsync(campaign, PlayerId))!;
        var payload = JsonSerializer.Deserialize<RollLogPayload>(rolls.History.Single().PayloadJson)!;
        payload.Buffs!.Select(b => b.Buff).Should().Equal(RollBuff.Bless);
    }

    [Fact]
    public async Task A_live_reload_keeps_the_ticked_buffs_and_the_picked_dice()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (_, _, box) = await OpenAsync();
        Pick(box, $"{Longsword} damage");
        box.WaitForAssertion(() => HasBuff(box, RollBuff.Hex).Should().BeTrue(), TimeSpan.FromSeconds(10));
        Tick(box, RollBuff.Hex, true);
        Press(box, 8);
        Press(box, 8);

        await box.InvokeAsync(() => box.Instance.ReloadFromLiveAsync(true));

        box.WaitForAssertion(() => IsTicked(box, RollBuff.Hex).Should().BeTrue(), TimeSpan.FromSeconds(10));
        box.WaitForAssertion(() => Picked(box).Should().Equal("2d8 ✕"));
    }

    private async Task ExhaustAsync(int level)
    {
        await using var db = pg.NewContext();
        await db.HeroStates.ExecuteUpdateAsync(
            s => s.SetProperty(x => x.Exhaustion, level), Xunit.TestContext.Current.CancellationToken);
    }

    private static string? ExhaustionLine(IRenderedComponent<DiceBox> box) =>
        box.FindAll(".dice-dock .dice-exhaustion").SingleOrDefault()?.TextContent.Trim();

    [Fact]
    public async Task The_picker_shows_what_exhaustion_will_do_and_follows_a_live_change()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (_, _, box) = await OpenAsync();
        Pick(box, "Initiative");
        ExhaustionLine(box).Should().BeNull();
        Press(box, 20);

        await ExhaustAsync(1);
        await box.InvokeAsync(() => box.Instance.ReloadFromLiveAsync(true));

        box.WaitForAssertion(() => ExhaustionLine(box).Should().Be("Exhaustion 1: disadvantage"), TimeSpan.FromSeconds(10));
        Picked(box).Should().Equal("1d20 ✕");
        box.Do(() => box.FindAll("button").Single(b => b.TextContent.Trim() == "Advantage").Click());
        box.WaitForAssertion(() => ExhaustionLine(box).Should().Be("Exhaustion 1: cancels advantage"));

        await ExhaustAsync(0);
        await box.InvokeAsync(() => box.Instance.ReloadFromLiveAsync(true));
        box.WaitForAssertion(() => ExhaustionLine(box).Should().BeNull(), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task A_scratchpad_reroll_keeps_the_first_rolls_exhaustion()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (_, box) = await OpenScratchAsync();
        await ExhaustAsync(1);
        Pick(box, "Initiative");
        Press(box, 20);
        await box.Find("button.dice-roll").ClickAsync(new());
        box.WaitForAssertion(
            () => box.Find(".dice-history-text").TextContent.Should().EndWith("Exhaustion 1: disadvantage"), TimeSpan.FromSeconds(10));
        await ExhaustAsync(0);

        box.Do(() => box.Find("button.dice-history-btn").Click());

        box.WaitForAssertion(
            () => box.Find(".dice-history-text").TextContent.Should().EndWith("Exhaustion 1: disadvantage, rerolled"),
            TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task A_scratchpad_automatic_failure_offers_no_reroll()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (_, box) = await OpenScratchAsync();
        box.Render(p => p.Add(c => c.Simulated, new SimulatedHero(new HashSet<Condition> { Condition.Stunned }, 0)));
        Pick(box, "Strength save");
        Press(box, 20);

        await box.Find("button.dice-roll").ClickAsync(new());

        box.WaitForAssertion(() => box.FindAll("li.dice-history-item").Should().HaveCount(1), TimeSpan.FromSeconds(10));
        box.FindAll("button.dice-history-btn").Should().BeEmpty();
    }

    [Fact]
    public async Task Changing_a_choice_on_the_Simulate_tab_shows_what_the_roll_would_be_and_rolls_nothing()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (fight, hero) = await ScratchWorldAsync();
        fight.Announcer.Clear();
        var panel = _ctx.Render<SimulatePanel>(p => p
            .Add(c => c.HeroId, hero).Add(c => c.UserId, PlayerId).Add(c => c.Edition, DndVersion.Edition2014)
            .Add(c => c.Sheet, DuelistSheet())
            .Add(c => c.Now, new HeroNow(10, 10, 0, [], null, [], [], 0, new HeroFeatures([], []))));
        var box = panel.FindComponent<DiceBox>();
        box.WaitForAssertion(() => box.FindAll("select option").Should().Contain(o => o.TextContent.Trim() == $"{Longsword} attack"),
            TimeSpan.FromSeconds(10));
        Pick(box, $"{Longsword} attack");

        panel.Do(() => panel.FindAll(".sim-choices .cond").Single(b => b.TextContent.Trim() == "Poisoned").Click());

        panel.WaitForAssertion(
            () => panel.Find(".sim-preview").TextContent.Should().Contain("disadvantage: Poisoned"), TimeSpan.FromSeconds(10));
        panel.FindAll("li.dice-history-item").Should().BeEmpty();
        fight.Announcer.Items.Should().BeEmpty();
    }

    private async Task<(FightHarness Fight, long Hero)> ScratchWorldAsync()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroAsync(pg, campaign, PlayerId, "Mira", DuelistSheet());
        var weapons = Weapons();
        var fight = _fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(4, 9), weapons: weapons);

        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate));
        _ctx.Services.AddSingleton(weapons);
        _ctx.Services.AddSingleton(fight.Rolls);
        _ctx.Services.AddSingleton<IFightHeroHp>(
            new FightHeroHp(fight.Service, Microsoft.Extensions.Logging.Abstractions.NullLogger<FightHeroHp>.Instance));
        return (fight, hero);
    }

    private async Task<(FightHarness Fight, IRenderedComponent<DiceBox> Box)> OpenScratchAsync()
    {
        var (fight, hero) = await ScratchWorldAsync();
        var box = _ctx.Render<DiceBox>(p => p
            .Add(c => c.Mode, DiceBoxMode.Scratch)
            .Add(c => c.HeroId, hero)
            .Add(c => c.UserId, PlayerId)
            .Add(c => c.CanRoll, true)
            .Add(c => c.Edition, DndVersion.Edition2014));
        box.WaitForAssertion(() => box.FindAll("select option").Should().Contain(o => o.TextContent.Trim() == $"{Longsword} damage"), TimeSpan.FromSeconds(10));
        return (fight, box);
    }

    [Fact]
    public async Task A_scratchpad_roll_shows_in_the_history_and_is_neither_saved_nor_announced()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (fight, box) = await OpenScratchAsync();
        fight.Announcer.Clear();
        box.Find("button[aria-label^='Add a d20']").Click();

        box.Find("button.dice-roll").Click();

        box.WaitForAssertion(() => box.Find(".dice-total").TextContent.Should().Be("4"), TimeSpan.FromSeconds(10));
        box.FindAll("li.dice-history-item").Should().HaveCount(1);
        (await fight.ExecuteScalarAsync("SELECT count(*) FROM \"CampaignLogEntries\"")).Should().Be(0);
        fight.Announcer.Items.Should().BeEmpty();

        // The newest roll can be rolled again with fresh server faces; it replaces that roll.
        box.Find("button.dice-history-btn").Click();
        box.WaitForAssertion(() => box.Find(".dice-total").TextContent.Should().Be("9"), TimeSpan.FromSeconds(10));
        box.FindAll("li.dice-history-item").Should().HaveCount(1);
    }

    private static void Press(IRenderedComponent<DiceBox> box, int size) =>
        box.Do(() => box.Find($".dice-buttons button[aria-label^='Add a d{size},']").Click());

    private static List<string> Picked(IRenderedComponent<DiceBox> box) =>
        box.FindAll(".dice-dock button[aria-label^='Take off']").Select(b => b.TextContent.Trim()).ToList();

    [Fact]
    public async Task A_viewer_has_no_dice_to_press_and_no_roll_button()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (_, campaign, _) = await OpenAsync();

        var box = _ctx.Render<DiceBox>(p => p
            .Add(c => c.CampaignId, campaign).Add(c => c.UserId, PlayerId).Add(c => c.Role, CampaignRole.Viewer));

        box.FindAll(".dice-buttons").Should().BeEmpty();
        box.FindAll(".dice-dock").Should().BeEmpty();
        box.FindAll("ol.dice-history").Should().HaveCount(1);
    }
}