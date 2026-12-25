using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Components.ComponentWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>A hero's roll counts its conditions, read by the server from the fight or the stored state, and names them.
/// Simulating takes the page's conditions instead and keeps nothing.</summary>
[Collection("postgres")]
public sealed class ConditionRollTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long Player = CampaignAccessWorld.PlayerId;
    private const long Owner = CampaignAccessWorld.OwnerId;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CharacterSheet Sheet()
    {
        var sheet = PlainSheet();
        sheet.MaxHitPoints = 30;
        sheet.CurrentHitPoints = 30;
        return sheet;
    }

    private async Task<(FightHarness Fight, long Campaign, long Hero)> WorldAsync(
        int[] faces, FightTimings? timings = null, DndVersion edition = DndVersion.Edition2024, CharacterSheet? sheet = null)
    {
        var campaign = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        await using (var db = pg.NewContext())
            await db.Campaigns.Where(c => c.Id == campaign).ExecuteUpdateAsync(s => s.SetProperty(c => c.Edition, edition), Ct);
        var hero = await HeroAsync(pg, campaign, Player, "Mira", sheet ?? Sheet());
        var fight = await FightHarness.StartAsync(pg, campaign, timings, random: new ScriptedRandom(faces));
        return (fight, campaign, hero);
    }

    // As the DM: the database lets nobody else write the column.
    private async Task MarkAsync(FightHarness fight, long hero, params Condition[] conditions)
    {
        var json = JsonSerializer.Serialize(conditions.Select(c => c.ToString()));
        using var _ = fight.AsUser(Owner);
        await using var db = new TestDb(pg).CreateDbContext();
        (await db.Database.ExecuteSqlAsync(
            $"""UPDATE "HeroStates" SET "Conditions" = {json}::jsonb WHERE "HeroId" = {hero}""", Ct)).Should().Be(1);
    }

    private static RollRequest Request(
        long? hero, RollPurposeKind kind, string? name = null, RollMode mode = RollMode.Normal) =>
        new(new Dictionary<int, int> { [20] = 1 }, mode, new RollPurpose(kind, name ?? kind switch
        {
            RollPurposeKind.Skill => "Stealth",
            RollPurposeKind.Save => "Dexterity",
            RollPurposeKind.WeaponAttack or RollPurposeKind.WeaponDamage => "Longsword",
            _ => null,
        }), hero);

    private static RollLogPayload PayloadOf(CampaignLogEntry entry) => JsonSerializer.Deserialize<RollLogPayload>(entry.PayloadJson)!;

    private static async Task<CampaignLogEntry> RollAsync(FightHarness fight, long campaign, RollRequest request)
    {
        using var _ = fight.AsUser(Player);
        var outcome = await fight.Rolls.RollAsync(campaign, Player, request);
        outcome.Refusal.Should().Be(RollRefusal.None);
        var rolls = (await fight.Rolls.GetAsync(campaign, Player))!;
        return rolls.History.Single(e => e.Id == outcome.EntryId);
    }

    private static async Task<long> JoinFightAsync(FightHarness fight, long campaign)
    {
        await fight.StartFightAsync();
        using (fight.AsUser(Owner))
            (await fight.Service.AddPartyAsync(campaign, Owner)).Should().Be(FightRefusal.None);
        return (await fight.FightAsync()).Fighters.Single().Id;
    }

    [Fact]
    public async Task A_poisoned_heros_attack_has_disadvantage_and_its_wisdom_save_does_not()
    {
        var (fight, campaign, hero) = await WorldAsync([15, 4, 15]);
        await using var _f = fight;
        await MarkAsync(fight, hero, Condition.Poisoned);

        var attack = await RollAsync(fight, campaign, Request(hero, RollPurposeKind.WeaponAttack));
        var save = await RollAsync(fight, campaign, Request(hero, RollPurposeKind.Save, "Wisdom"));

        PayloadOf(attack).Mode.Should().Be("Disadvantage");
        PayloadOf(attack).Kept.Should().Equal(4);
        DiceBoxRules.Summary(attack).Should().Contain("disadvantage: Poisoned");
        CampaignLogTexts.Read(attack)!.Line.Should().Contain("disadvantage: Poisoned");
        PayloadOf(save).Mode.Should().Be("Normal");
        PayloadOf(save).DisadvantageFrom.Should().BeNull();
    }

    [Fact]
    public async Task Advantage_and_disadvantage_from_any_source_cancel_to_one_die()
    {
        var (fight, campaign, hero) = await WorldAsync([15, 11]);
        await using var _f = fight;
        await MarkAsync(fight, hero, Condition.Invisible, Condition.Poisoned);
        var conditions = await RollAsync(fight, campaign, Request(hero, RollPurposeKind.WeaponAttack));
        await MarkAsync(fight, hero, Condition.Poisoned);

        var picked = await RollAsync(fight, campaign, Request(hero, RollPurposeKind.Skill, mode: RollMode.Advantage));

        PayloadOf(conditions).Dice.Should().Equal(15);
        DiceBoxRules.Summary(conditions).Should().Contain("advantage: Invisible").And.Contain("disadvantage: Poisoned");
        PayloadOf(picked).Dice.Should().Equal(11);
        PayloadOf(picked).Mode.Should().Be("Normal");
        DiceBoxRules.Summary(picked).Should().Contain("disadvantage: Poisoned");
    }

    [Fact]
    public async Task A_paralyzed_dexterity_save_fails_without_dice_and_cannot_be_rerolled()
    {
        var (fight, campaign, hero) = await WorldAsync([15]);
        await using var _f = fight;
        await MarkAsync(fight, hero, Condition.Paralyzed);
        fight.Announcer.Clear();
        var request = Request(hero, RollPurposeKind.Save) with { Buffs = new HashSet<RollBuff> { RollBuff.Bless } };

        var entry = await RollAsync(fight, campaign, request);

        var payload = PayloadOf(entry);
        payload.Dice.Should().BeEmpty();
        payload.Buffs.Should().BeNull();
        DiceBoxRules.Summary(entry).Should().Be("fails: Paralyzed");
        DiceBoxRules.HistoryLine(entry).Should().Be("Mira · Dexterity save · fails: Paralyzed");
        DiceBoxRules.TotalShown(entry).Should().BeNull();
        fight.Announcer.Items.Should().ContainSingle(i => i.Part == CampaignPart.Rolls);
        using var _ = fight.AsUser(Owner);
        (await fight.Rolls.AllowRerollAsync(campaign, Owner, entry.Id)).Should().Be(RollRefusal.NoReroll);
    }

    [Fact]
    public async Task At_0_hit_points_a_hero_counts_as_unconscious()
    {
        var (fight, campaign, hero) = await WorldAsync([15, 4]);
        await using var _f = fight;
        await using (var db = pg.NewContext())
            await db.HeroStates.Where(s => s.HeroId == hero).ExecuteUpdateAsync(s => s.SetProperty(x => x.CurrentHp, 0), Ct);

        var save = await RollAsync(fight, campaign, Request(hero, RollPurposeKind.Save));
        var attack = await RollAsync(fight, campaign, Request(hero, RollPurposeKind.WeaponAttack));

        PayloadOf(save).FailsFrom.Should().Equal(Condition.Unconscious);
        PayloadOf(attack).DisadvantageFrom.Should().Equal(Condition.Unconscious);
    }

    [Fact]
    public async Task In_a_fight_the_fighters_conditions_count_and_a_hidden_fighter_shows_nothing()
    {
        var (fight, campaign, hero) = await WorldAsync([15, 4, 15, 4]);
        await using var _f = fight;
        await MarkAsync(fight, hero, Condition.Poisoned);
        var mira = await JoinFightAsync(fight, campaign);
        // In the fight the DM takes Poisoned off and marks Restrained; the stored state still says Poisoned.
        await fight.DoAsync(FightHarness.Dm, new ToggleCondition(mira, Condition.Poisoned));
        await fight.DoAsync(FightHarness.Dm, new ToggleCondition(mira, Condition.Restrained));

        var shown = await RollAsync(fight, campaign, Request(hero, RollPurposeKind.WeaponAttack));
        await fight.DoAsync(FightHarness.Dm, new SetHidden(mira, true));
        var hidden = await RollAsync(fight, campaign, Request(hero, RollPurposeKind.WeaponAttack));

        PayloadOf(shown).DisadvantageFrom.Should().Equal(Condition.Restrained);
        PayloadOf(hidden).DisadvantageFrom.Should().Equal(Condition.Poisoned);
    }

    [Fact]
    public async Task A_fight_that_cannot_be_read_leaves_the_conditions_out_and_says_so()
    {
        var (fight, campaign, hero) = await WorldAsync([15]);
        await using var _f = fight;
        await MarkAsync(fight, hero, Condition.Poisoned);
        fight.Probe.RefuseWhen = sql => sql.Contains("FROM \"Combats\"", StringComparison.Ordinal);

        var entry = await RollAsync(fight, campaign, Request(hero, RollPurposeKind.WeaponAttack));

        PayloadOf(entry).ConditionsUnknown.Should().BeTrue();
        PayloadOf(entry).Mode.Should().Be("Normal");
        DiceBoxRules.Summary(entry).Should().Contain("conditions unknown");
    }

    [Fact]
    public async Task A_fight_that_is_silent_still_leaves_time_for_the_roll()
    {
        var timings = FightHarness.Quick with { RequestTimeout = TimeSpan.FromSeconds(3) };
        var (fight, campaign, hero) = await WorldAsync([15], timings);
        await using var _f = fight;
        fight.Probe.SlowTime = TimeSpan.FromSeconds(2);
        fight.Probe.SlowNext(sql => sql.Contains("FROM \"Combats\"", StringComparison.Ordinal));

        var entry = await RollAsync(fight, campaign, Request(hero, RollPurposeKind.WeaponAttack));

        PayloadOf(entry).ConditionsUnknown.Should().BeTrue();
    }

    [Fact]
    public async Task A_reroll_keeps_the_conditions_of_the_first_roll_at_the_table_and_off_it()
    {
        var (fight, campaign, hero) = await WorldAsync([15, 4, 18, 9, 17, 3, 16, 6]);
        await using var _f = fight;
        await MarkAsync(fight, hero, Condition.Poisoned);
        var request = Request(hero, RollPurposeKind.Initiative);
        var first = await RollAsync(fight, campaign, request);
        CampaignLogEntry unsaved;
        using (fight.AsUser(Player))
            unsaved = (await fight.Rolls.RollUnsavedAsync(Player, request, DndVersion.Edition2024)).Entry!;
        await MarkAsync(fight, hero);
        using (fight.AsUser(Owner))
            (await fight.Rolls.AllowRerollAsync(campaign, Owner, first.Id)).Should().Be(RollRefusal.None);
        using var _ = fight.AsUser(Player);

        (await fight.Rolls.RerollAsync(campaign, Player, first.Id)).Refusal.Should().Be(RollRefusal.None);
        var table = (await fight.Rolls.GetAsync(campaign, Player))!.History.Single();
        var off = (await fight.Rolls.RollUnsavedAsync(Player, request, DndVersion.Edition2024, unsaved)).Entry!;

        using var scope = new AssertionScope();
        foreach (var again in new[] { table, off })
        {
            PayloadOf(again).Mode.Should().Be("Disadvantage");
            PayloadOf(again).DisadvantageFrom.Should().Equal(Condition.Poisoned);
        }
    }

    [Fact]
    public async Task Simulating_takes_the_pages_conditions_and_exhaustion_and_changes_nothing()
    {
        var (fight, _, hero) = await WorldAsync([15, 4]);
        await using var _f = fight;
        await MarkAsync(fight, hero, Condition.Poisoned);
        await using (var db = pg.NewContext())
            await db.HeroStates.Where(s => s.HeroId == hero).ExecuteUpdateAsync(s => s.SetProperty(x => x.Exhaustion, 3), Ct);
        var request = Request(hero, RollPurposeKind.Skill);
        var simulated = new SimulatedHero(new HashSet<Condition> { Condition.Frightened }, 1);
        using var user = fight.AsUser(Player);

        var preview = (await fight.Rolls.PreviewAsync(Player, request, DndVersion.Edition2024, simulated))!;
        var rolled = (await fight.Rolls.RollUnsavedAsync(Player, request, DndVersion.Edition2024, simulated: simulated)).Entry!;
        var poisoned = (await fight.Rolls.PreviewAsync(
            Player, request, DndVersion.Edition2024, new SimulatedHero(new HashSet<Condition> { Condition.Poisoned }, 0)))!;

        preview.Mode.Should().Be(RollMode.Normal);
        preview.Exhaustion!.Penalty.Should().Be(2);
        preview.Bonus.Should().NotBeNull();
        preview.Reminders.Should().ContainSingle(r => r.StartsWith("Frightened", StringComparison.Ordinal));
        poisoned.Mode.Should().Be(RollMode.Disadvantage);
        poisoned.Conditions.Disadvantage.Should().Equal(Condition.Poisoned);
        PayloadOf(rolled).Total.Should().Be(15 + preview.Bonus!.Value - 2);
        PayloadOf(rolled).DisadvantageFrom.Should().BeNull();
        (await fight.ExecuteScalarAsync("SELECT count(*) FROM \"CampaignLogEntries\"")).Should().Be(0);
        var state = await pg.HeroStateAsync(hero);
        state.Conditions.Should().Equal(Condition.Poisoned);
        state.Exhaustion.Should().Be(3);
    }

    private static CharacterSheet Paladin()
    {
        var sheet = PaladinSheet();
        sheet.MaxHitPoints = 30;
        sheet.CurrentHitPoints = 30;
        return sheet;
    }

    [Fact]
    public async Task A_paladin_that_is_incapacitated_gives_no_aura_by_its_fighter_or_its_stored_state()
    {
        var (fight, campaign, hero) = await WorldAsync([10, 10, 10, 10, 10]);
        await using var _f = fight;
        var paladin = await HeroAsync(pg, campaign, CampaignAccessWorld.CoDmId, "Pal", Paladin());
        using (fight.AsUser(Owner))
            (await new HeroAuraRepository(new TestDb(pg)).SetAsync(campaign, hero, true, null, Ct)).Should().BeTrue();
        var request = Request(hero, RollPurposeKind.Save, "Wisdom");
        async Task<int> TotalAsync() => PayloadOf(await RollAsync(fight, campaign, request)).Total;
        async Task<int?> PreviewedAsync()
        {
            using var _ = fight.AsUser(Player);
            return (await fight.Rolls.PreviewAsync(Player, request, DndVersion.Edition2024, null))!.Bonus;
        }

        var covered = (await TotalAsync(), await PreviewedAsync());
        await MarkAsync(fight, paladin, Condition.Incapacitated);
        var stored = (await TotalAsync(), await PreviewedAsync());
        await MarkAsync(fight, paladin);

        await fight.StartFightAsync();
        using (fight.AsUser(Owner))
            await fight.Service.AddPartyAsync(campaign, Owner);
        var fighter = (await fight.FightAsync()).Fighters.Single(f => f.HeroId == paladin).Id;
        await fight.DoAsync(FightHarness.Dm, new ToggleCondition(fighter, Condition.Stunned));
        var inFight = (await TotalAsync(), await PreviewedAsync());
        // A hidden fighter's state is not the player's to learn: the stored state counts.
        await fight.DoAsync(FightHarness.Dm, new SetHidden(fighter, true));
        var hidden = (await TotalAsync(), await PreviewedAsync());

        using var scope = new AssertionScope();
        covered.Should().Be((13, (int?)3));
        stored.Should().Be((10, (int?)0));
        inFight.Should().Be((10, (int?)0));
        hidden.Should().Be((13, (int?)3));
    }

    [Fact]
    public async Task Simulate_counts_a_paladins_own_aura_by_the_simulated_conditions()
    {
        var (fight, _, hero) = await WorldAsync([10], sheet: Paladin());
        await using var _f = fight;
        long practice;
        await using (var db = pg.NewContext())
        {
            var solo = new Hero(0, null, "Solo", DateTime.UtcNow) { UserId = Player };
            db.Heroes.Add(solo);
            await db.SaveChangesAsync(Ct);
            db.HeroSnapshots.Add(new HeroSnapshot(0, solo.Id, 0, "Created", 1, DateTime.UtcNow, Paladin()));
            await db.SaveChangesAsync(Ct);
            practice = solo.Id;
        }
        using var user = fight.AsUser(Player);
        async Task<int?> BonusAsync(long id, SimulatedHero? simulated) => (await fight.Rolls.PreviewAsync(
            Player, Request(id, RollPurposeKind.Save, "Wisdom"), DndVersion.Edition2024, simulated))!.Bonus;
        var none = new SimulatedHero(new HashSet<Condition>(), 0);
        var out_ = new SimulatedHero(new HashSet<Condition> { Condition.Unconscious }, 0);

        var rolled = (await fight.Rolls.RollUnsavedAsync(
            Player, Request(hero, RollPurposeKind.Save, "Wisdom"), DndVersion.Edition2024, simulated: none)).Entry!;

        using var scope = new AssertionScope();
        (await BonusAsync(hero, none)).Should().Be(3);
        (await BonusAsync(hero, out_)).Should().Be(0);
        (await BonusAsync(practice, none)).Should().Be(3);
        (await BonusAsync(practice, out_)).Should().Be(0);
        PayloadOf(rolled).Total.Should().Be(13);
    }

    [Fact]
    public async Task Nobody_simulates_someone_elses_hero()
    {
        var (fight, _, hero) = await WorldAsync([15]);
        await using var _f = fight;
        using var _ = fight.AsUser(Owner);
        var simulated = new SimulatedHero(new HashSet<Condition>(), 0);
        var request = Request(hero, RollPurposeKind.Skill);

        (await fight.Rolls.PreviewAsync(Owner, request, DndVersion.Edition2024, simulated)).Should().BeNull();
        (await fight.Rolls.RollUnsavedAsync(Owner, request, DndVersion.Edition2024, simulated: simulated))
            .Refusal.Should().Be(RollRefusal.NotYourHero);
    }
}