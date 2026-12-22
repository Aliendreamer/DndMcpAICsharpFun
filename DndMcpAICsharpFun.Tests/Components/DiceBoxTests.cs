using System.Text.Json;

using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Persistence;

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

    private static bool AsksOneWeapon(IRenderedComponent<DiceBox> box) =>
        box.FindAll("label.dice-check").Any(l => l.TextContent.Contains(DiceBoxRules.OneWeaponText));

    [Theory]
    [InlineData(Longsword, true)]
    [InlineData(Greatsword, false)]
    [InlineData(Longbow, false)]
    public async Task The_one_weapon_question_is_asked_only_for_a_one_handed_melee_weapon(string weapon, bool asked)
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (_, _, box) = await OpenAsync();

        AsksOneWeapon(box).Should().BeFalse("no weapon damage is picked yet");
        Pick(box, $"{weapon} damage");

        if (asked) box.WaitForAssertion(() => AsksOneWeapon(box).Should().BeTrue(), TimeSpan.FromSeconds(10));
        else AsksOneWeapon(box).Should().BeFalse();
    }

    [Fact]
    public async Task The_one_weapon_box_is_ticked_by_default()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (_, _, box) = await OpenAsync();

        Pick(box, $"{Longsword} damage");

        box.WaitForAssertion(() => AsksOneWeapon(box).Should().BeTrue(), TimeSpan.FromSeconds(10));
        box.Find("label.dice-check input[type=checkbox]").HasAttribute("checked").Should().BeTrue();
    }

    [Theory]
    [InlineData(true, 2)]
    [InlineData(false, 0)]
    public async Task A_damage_roll_carries_dueling_only_when_one_weapon_is_in_hand(bool ticked, int bonus)
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (fight, campaign, box) = await OpenAsync();
        Pick(box, $"{Longsword} damage");
        box.WaitForAssertion(() => AsksOneWeapon(box).Should().BeTrue(), TimeSpan.FromSeconds(10));
        if (!ticked) box.Find("label.dice-check input[type=checkbox]").Change(false);
        box.Find("button[aria-label^='Add one d20']").Click();

        box.Find("button.dice-roll").Click();

        box.WaitForAssertion(() => box.Find(".dice-total").TextContent.Should().Be((4 + bonus).ToString()), TimeSpan.FromSeconds(10));
        var rolls = (await fight.Rolls.GetAsync(campaign, PlayerId))!;
        var payload = JsonSerializer.Deserialize<RollLogPayload>(rolls.History.Single().PayloadJson)!;
        payload.Bonus.Should().Be(bonus);
        payload.BonusUnknown.Should().BeFalse();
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

    private static void AddD20(IRenderedComponent<DiceBox> box) => box.Find("button[aria-label^='Add one d20']").Click();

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
    public async Task Buff_boxes_show_only_for_a_purpose_they_apply_to()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (_, _, box) = await OpenAsync();

        box.FindAll(".dice-buffs").Should().BeEmpty("a free roll takes no buff");
        Pick(box, "Initiative");
        box.FindAll(".dice-buffs").Should().BeEmpty();

        var save = box.FindAll("select option").First(o => o.TextContent.Trim().EndsWith(" save")).TextContent.Trim();
        Pick(box, save);
        box.WaitForAssertion(() =>
        {
            HasBuff(box, RollBuff.Bless).Should().BeTrue();
            HasBuff(box, RollBuff.Bane).Should().BeTrue();
            HasBuff(box, RollBuff.Hex).Should().BeFalse();
            HasBuff(box, RollBuff.HuntersMark).Should().BeFalse();
        }, TimeSpan.FromSeconds(10));

        Pick(box, $"{Longsword} damage");
        box.WaitForAssertion(() =>
        {
            HasBuff(box, RollBuff.Hex).Should().BeTrue();
            HasBuff(box, RollBuff.HuntersMark).Should().BeTrue();
            HasBuff(box, RollBuff.Bless).Should().BeFalse();
        }, TimeSpan.FromSeconds(10));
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

        box.Find("button[aria-label^='Add one d20']").Click();
        box.Find("button.dice-roll").Click();

        box.WaitForAssertion(() => box.Find(".dice-total").Should().NotBeNull(), TimeSpan.FromSeconds(10));
        var rolls = (await fight.Rolls.GetAsync(campaign, PlayerId))!;
        var payload = JsonSerializer.Deserialize<RollLogPayload>(rolls.History.Single().PayloadJson)!;
        payload.Buffs!.Select(b => b.Buff).Should().Equal(RollBuff.Bless);
    }

    [Fact]
    public async Task A_live_reload_keeps_the_ticked_buffs()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (_, _, box) = await OpenAsync();
        Pick(box, $"{Longsword} damage");
        box.WaitForAssertion(() => HasBuff(box, RollBuff.Hex).Should().BeTrue(), TimeSpan.FromSeconds(10));
        Tick(box, RollBuff.Hex, true);

        await box.InvokeAsync(() => box.Instance.ReloadFromLiveAsync(true));

        box.WaitForAssertion(() => IsTicked(box, RollBuff.Hex).Should().BeTrue(), TimeSpan.FromSeconds(10));
    }

    private async Task<(FightHarness Fight, IRenderedComponent<DiceBox> Box)> OpenScratchAsync()
    {
        // The user has a hero in a campaign and a second one in another; the box lists both, no campaign is involved.
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await HeroAsync(pg, campaign, PlayerId, "Mira", DuelistSheet());
        var other = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await HeroAsync(pg, other, PlayerId, "Tolk", PlainSheet());
        var weapons = Weapons();
        var fight = _fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(4, 9), weapons: weapons);

        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate));
        _ctx.Services.AddSingleton(weapons);
        _ctx.Services.AddSingleton(fight.Rolls);

        var box = _ctx.Render<DiceBox>(p => p
            .Add(c => c.Mode, DiceBoxMode.Scratch)
            .Add(c => c.UserId, PlayerId)
            .Add(c => c.CanRoll, true)
            .Add(c => c.Edition, DndVersion.Edition2014));
        box.WaitForAssertion(() => box.FindAll("select option").Should().Contain(o => o.TextContent.Trim() == $"{Longsword} damage"), TimeSpan.FromSeconds(10));
        return (fight, box);
    }

    [Fact]
    public async Task The_scratchpad_box_lists_the_users_own_heroes_and_the_edition()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (_, box) = await OpenScratchAsync();

        var labels = box.FindAll("select option").Select(o => o.TextContent.Trim()).ToList();
        labels.Should().Contain(l => l.StartsWith("Mira")).And.Contain(l => l.StartsWith("Tolk")).And.Contain("2014").And.Contain("2024");
    }

    [Fact]
    public async Task A_scratchpad_roll_shows_in_the_history_and_is_neither_saved_nor_announced()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (fight, box) = await OpenScratchAsync();
        fight.Announcer.Clear();
        box.Find("button[aria-label^='Add one d20']").Click();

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

    [Fact]
    public async Task Two_scratchpad_rolls_both_show_and_clear_dice_still_works()
    {
        using var user = pg.Session.RunAsUser(PlayerId);
        var (_, box) = await OpenScratchAsync();
        box.Find("button[aria-label^='Add one d20']").Click();

        box.Find("button.dice-roll").Click();
        box.WaitForAssertion(() => box.FindAll("li.dice-history-item").Should().HaveCount(1), TimeSpan.FromSeconds(10));
        box.Find("button.dice-roll").Click();

        // Unsaved rolls carry their own ids: a second roll must not crash the history's keyed list.
        box.WaitForAssertion(() => box.FindAll("li.dice-history-item").Should().HaveCount(2), TimeSpan.FromSeconds(10));
        box.FindAll("button").Single(b => b.TextContent == "Clear dice").Click();
        // The click can be queued behind the roll that is finishing, so the cleared box is waited for.
        box.WaitForAssertion(
            () => box.Find("input[aria-label='Number of d20']").GetAttribute("value").Should().Be("0"), TimeSpan.FromSeconds(10));
    }
}
