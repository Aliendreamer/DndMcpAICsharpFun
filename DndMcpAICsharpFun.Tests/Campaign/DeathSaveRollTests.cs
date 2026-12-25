using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Components.ComponentWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>The death save's roll: the fight takes it first, the server rolls it, the fight counts it.</summary>
[Collection("postgres")]
public sealed class DeathSaveRollTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long Player = CampaignAccessWorld.PlayerId;
    private const long Owner = CampaignAccessWorld.OwnerId;
    private const long CoDm = CampaignAccessWorld.CoDmId;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    // A fight with one hero at 0 hit points, whose turn it is.
    private Task<(FightHarness Fight, long Campaign, long Hero, long Fighter)> DyingAsync(params int[] faces) =>
        DyingAsync(PlainSheet(), faces);

    private async Task<(FightHarness Fight, long Campaign, long Hero, long Fighter)> DyingAsync(CharacterSheet sheet, params int[] faces)
    {
        var campaign = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        await using (var db = pg.NewContext())
            await db.Campaigns.Where(c => c.Id == campaign)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.Edition, DndVersion.Edition2024), Ct);
        sheet.MaxHitPoints = 30;
        sheet.CurrentHitPoints = 30;
        var hero = await HeroAsync(pg, campaign, Player, "Mira", sheet);
        var fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(faces));
        await fight.StartFightAsync();
        using (fight.AsUser(Owner))
            await fight.Service.AddPartyAsync(campaign, Owner);
        var mira = (await fight.FightAsync()).Fighters.Single().Id;
        await fight.DoAsync(FightHarness.Dm, new AdjustHp(mira, -30));
        await fight.DoAsync(FightHarness.Dm, new NextTurn());
        return (fight, campaign, hero, mira);
    }

    private static async Task<RollOutcome> SaveAsync(
        FightHarness fight, long campaign, long user, long fighter, params RollBuff[] buffs)
    {
        using var _ = fight.AsUser(user);
        return await fight.Rolls.RollDeathSaveAsync(campaign, user, fighter, buffs.ToHashSet());
    }

    private static async Task<IReadOnlyList<CampaignLogEntry>> HistoryAsync(FightHarness fight, long campaign)
    {
        using var _ = fight.AsUser(Owner);
        return (await fight.Rolls.GetAsync(campaign, Owner))!.History;
    }

    private static RollLogPayload PayloadOf(CampaignLogEntry entry) => JsonSerializer.Deserialize<RollLogPayload>(entry.PayloadJson)!;

    [Fact]
    public async Task A_player_makes_one_death_save_a_turn_with_exhaustion_and_bless()
    {
        var (fight, campaign, hero, mira) = await DyingAsync(10, 3);
        await using var _f = fight;
        await using (var db = pg.NewContext())
            await db.HeroStates.Where(s => s.HeroId == hero).ExecuteUpdateAsync(s => s.SetProperty(x => x.Exhaustion, 1), Ct);

        var outcome = await SaveAsync(fight, campaign, Player, mira, RollBuff.Bless);
        var second = await SaveAsync(fight, campaign, Owner, mira);

        outcome.Refusal.Should().Be(RollRefusal.None);
        second.Should().Be(new RollOutcome(RollRefusal.NotYourTurn, null));
        var entry = (await HistoryAsync(fight, campaign)).Single();
        entry.Id.Should().Be(outcome.EntryId!.Value);
        DiceBoxRules.HistoryLine(entry).Should().Be("Mira · Death save · d20 10 + Bless 1d4: 3 = 11, Exhaustion 1: -2");
        var fighter = (await fight.FightAsync()).Fighters.Single();
        (fighter.DeathSuccesses, fighter.DeathFailures).Should().Be((1, 0));
    }

    [Fact]
    public async Task The_DMs_press_rolls_for_the_hero_and_nobody_rerolls_it_and_another_player_cannot_press()
    {
        var (fight, campaign, hero, mira) = await DyingAsync(20);
        await using var _f = fight;
        var other = await pg.FreePlayerAsync(campaign, Player);

        var stranger = await SaveAsync(fight, campaign, other, mira);
        var rowsAfterRefusal = (await HistoryAsync(fight, campaign)).Count;
        var outcome = await SaveAsync(fight, campaign, CoDm, mira);

        stranger.Refusal.Should().Be(RollRefusal.NotYourHero);
        rowsAfterRefusal.Should().Be(0);
        outcome.Refusal.Should().Be(RollRefusal.None);
        var payload = PayloadOf((await HistoryAsync(fight, campaign)).Single());
        (payload.Roller, payload.HeroId).Should().Be(("Mira", (long?)hero));
        (await fight.FightAsync()).Fighters.Single().CurrentHp.Should().Be(1);
        using var _ = fight.AsUser(Owner);
        (await fight.Rolls.AllowRerollAsync(campaign, Owner, outcome.EntryId!.Value)).Should().Be(RollRefusal.NoReroll);
    }

    [Fact]
    public async Task A_hidden_heros_save_is_only_in_the_DMs_history()
    {
        var (fight, campaign, _, mira) = await DyingAsync(14);
        await using var _f = fight;
        await fight.DoAsync(FightHarness.Dm, new SetHidden(mira, true));

        var outcome = await SaveAsync(fight, campaign, Owner, mira);

        (await HistoryAsync(fight, campaign)).Select(e => e.Id).Should().Equal(outcome.EntryId!.Value);
        using var _ = fight.AsUser(Player);
        (await fight.Rolls.GetAsync(campaign, Player))!.History.Should().BeEmpty();
    }

    [Fact]
    public async Task A_save_the_fight_no_longer_takes_stays_in_the_history_as_not_counted()
    {
        var (fight, campaign, _, mira) = await DyingAsync(14);
        await using var _f = fight;
        fight.Probe.SlowNext(sql => sql.StartsWith("INSERT INTO \"CampaignLogEntries\"", StringComparison.Ordinal));
        var press = SaveAsync(fight, campaign, Player, mira);
        await fight.Probe.Entered.Task.WaitAsync(TimeSpan.FromSeconds(10), Ct);
        // Healed while the roll is being written: there is no death save left to count.
        await fight.DoAsync(FightHarness.Dm, new AdjustHp(mira, 5));

        var outcome = await press;

        outcome.Refusal.Should().Be(RollRefusal.NotCounted);
        (await HistoryAsync(fight, campaign)).Single().Id.Should().Be(outcome.EntryId!.Value);
    }

    [Fact]
    public async Task A_dying_paladin_gets_nothing_from_its_own_aura()
    {
        var (fight, campaign, _, mira) = await DyingAsync(PaladinSheet(), 7);
        await using var _f = fight;

        await SaveAsync(fight, campaign, Player, mira);

        PayloadOf((await HistoryAsync(fight, campaign)).Single()).Total.Should().Be(7);
        var fighter = (await fight.FightAsync()).Fighters.Single();
        (fighter.DeathSuccesses, fighter.DeathFailures).Should().Be((0, 1));
    }

    [Fact]
    public async Task A_save_whose_roll_fails_after_the_fight_took_it_says_so()
    {
        var (fight, campaign, _, mira) = await DyingAsync(14);
        await using var _f = fight;
        fight.Probe.RefuseWhen = sql => sql.StartsWith("INSERT INTO \"CampaignLogEntries\"", StringComparison.Ordinal);

        var outcome = await SaveAsync(fight, campaign, Player, mira);

        outcome.Refusal.Should().Be(RollRefusal.SaveLost);
    }

    [Fact]
    public async Task A_save_cannot_be_asked_for_as_an_ordinary_roll()
    {
        var (fight, campaign, hero, _) = await DyingAsync();
        await using var _f = fight;
        using var _ = fight.AsUser(Player);

        var outcome = await fight.Rolls.RollAsync(campaign, Player, new RollRequest(
            new Dictionary<int, int> { [20] = 1 }, RollMode.Normal, new RollPurpose(RollPurposeKind.DeathSave, null), hero));

        outcome.Refusal.Should().Be(RollRefusal.Invalid);
    }
}