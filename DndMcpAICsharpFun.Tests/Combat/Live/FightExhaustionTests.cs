using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Encounters;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>A hero's exhaustion and the running fight: joining it, and a maximum that changes while it runs.</summary>
[Collection("postgres")]
public sealed class FightExhaustionTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private Task<long> CampaignAsync() => SeedCampaignAsync(pg, isPublic: false, archived: false);

    private Task<FightHarness> StartAsync(long campaign, FightTimings? timings = null) =>
        FightHarness.StartAsync(pg, campaign, timings ?? FightHarness.Quick);

    private async Task<long> HeroAsync(FightHarness fight, string name = "Mira", int exhaustion = 0)
    {
        var hero = await fight.HeroAsync(name, 44, 44);
        await using var db = pg.NewContext();
        await db.HeroStates.Where(s => s.HeroId == hero).ExecuteUpdateAsync(
            s => s.SetProperty(x => x.Exhaustion, exhaustion).SetProperty(x => x.CurrentHp, 44), Ct);
        return hero;
    }

    private HeroStateRepository States(IFightHeroMax follow) => new(
        new TestDb(pg), Substitute.For<IClassDataSource>(), new FixedFeatureUses(), new CryptoRandomSource(),
        TimeProvider.System, fights: follow);

    private async Task<HeroStepResult> StepAsync(FightHarness fight, long hero, HeroStep step, IFightHeroMax? follow = null)
    {
        using var user = fight.AsUser(PlayerId);
        return await States(follow ?? fight.HeroMax).StepAsync(hero, step, Ct);
    }

    private static async Task JoinAsync(FightHarness fight)
    {
        await fight.StartFightAsync();
        using var user = fight.AsUser(OwnerId);
        (await fight.Service.AddPartyAsync(fight.CampaignId, OwnerId)).Should().Be(FightRefusal.None);
    }

    private static async Task<Fighter> FighterAsync(FightHarness fight, long hero) =>
        (await fight.FightAsync()).Fighters.Single(f => f.HeroId == hero);

    private sealed class Follows : IFightHeroMax
    {
        public List<(long Hero, bool Halved)> Items { get; } = [];

        public Task FollowAsync(long campaignId, long heroId, HeroMaxChange change)
        {
            Items.Add((heroId, change.Halved));
            return Task.CompletedTask;
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_hero_at_level_4_joins_with_half_the_maximum(bool encounter)
    {
        var campaign = await CampaignAsync();
        var prepared = await pg.EncounterAsync(campaign, "Ambush");
        await using var fight = await StartAsync(campaign);
        var hero = await HeroAsync(fight, exhaustion: 4);

        if (encounter)
        {
            using var user = fight.AsUser(OwnerId);
            (await fight.Service.StartEncounterAsync(campaign, OwnerId, prepared, DndVersion.Edition2014, false, false))
                .Should().Be(FightRefusal.None);
        }
        else
        {
            await JoinAsync(fight);
        }

        var mira = await FighterAsync(fight, hero);
        (mira.CurrentHp, mira.MaxHp).Should().Be((22, 22));
        (await pg.HeroStateAsync(hero)).CurrentHp.Should().Be(44, "joining rewrites nothing of the hero");
    }

    [Fact]
    public async Task The_fighter_follows_the_maximum_when_level_4_is_reached_and_left_and_keeps_it_after_a_restart()
    {
        var campaign = await CampaignAsync();
        await using var fight = await StartAsync(campaign);
        var hero = await HeroAsync(fight, exhaustion: 3);
        await JoinAsync(fight);
        fight.Announcer.Clear();

        (await StepAsync(fight, hero, new HeroStep.RaiseExhaustion())).Refusal.Should().Be(StepRefusal.None);

        var mira = await FighterAsync(fight, hero);
        (mira.CurrentHp, mira.MaxHp).Should().Be((22, 22));
        fight.Announcer.Items.Select(i => i.Part).Should().Contain(CampaignPart.Combat);
        var combat = (await fight.FightAsync()).CombatId;
        await Wait.UntilAsync(
            async () => (await fight.RowsAsync(combat)).Single(c => c.HeroId == hero).MaxHp == 22,
            "the row follows the fight");

        await fight.StopAsync();
        await using var again = await StartAsync(campaign);
        (await FighterAsync(again, hero)).MaxHp.Should().Be(22);

        await StepAsync(again, hero, new HeroStep.SetExhaustion(0));

        var back = await FighterAsync(again, hero);
        (back.CurrentHp, back.MaxHp).Should().Be((22, 44));
    }

    [Fact]
    public async Task A_fight_that_no_actor_holds_follows_too()
    {
        var campaign = await CampaignAsync();
        await using (var fight = await StartAsync(campaign))
        {
            await HeroAsync(fight);
            await JoinAsync(fight);
        }

        await using var again = await StartAsync(campaign);
        await using var db = pg.NewContext();
        var hero = await db.Heroes.Where(h => h.CampaignId == campaign).Select(h => h.Id).SingleAsync(Ct);

        await StepAsync(again, hero, new HeroStep.SetExhaustion(4));

        var mira = await FighterAsync(again, hero);
        (mira.CurrentHp, mira.MaxHp).Should().Be((22, 22));
    }

    [Fact]
    public async Task A_maximum_the_DM_typed_stays()
    {
        var campaign = await CampaignAsync();
        await using var fight = await StartAsync(campaign);
        var hero = await HeroAsync(fight, exhaustion: 1);
        await JoinAsync(fight);
        var mira = await FighterAsync(fight, hero);
        await fight.DoAsync(FightHarness.Dm, new SetMaxHp(mira.Id, 60));

        await StepAsync(fight, hero, new HeroStep.RaiseExhaustion());
        await StepAsync(fight, hero, new HeroStep.SetExhaustion(4));

        (await FighterAsync(fight, hero)).MaxHp.Should().Be(60);
    }

    [Fact]
    public async Task Every_exhaustion_step_of_a_hero_in_the_fight_is_told_also_when_the_maximum_is_the_same()
    {
        var campaign = await CampaignAsync();
        await using var fight = await StartAsync(campaign);
        var follows = new Follows();
        var outside = await HeroAsync(fight, "Out", exhaustion: 3);

        await StepAsync(fight, outside, new HeroStep.RaiseExhaustion(), follows);   // no fight
        await StepAsync(fight, outside, new HeroStep.LowerExhaustion(), follows);
        await fight.StartFightAsync();
        await StepAsync(fight, outside, new HeroStep.RaiseExhaustion(), follows);   // a fight without the hero
        follows.Items.Should().BeEmpty();

        var hero = await HeroAsync(fight, exhaustion: 1);
        using (fight.AsUser(OwnerId))
            (await fight.Service.AddPartyAsync(campaign, OwnerId)).Should().Be(FightRefusal.None);
        await StepAsync(fight, hero, new HeroStep.RaiseExhaustion(), follows);      // 2: same maximum
        await StepAsync(fight, hero, new HeroStep.SetExhaustion(9), follows);       // refused
        await StepAsync(fight, hero, new HeroStep.SpendSlot(1), follows);           // not exhaustion
        await StepAsync(fight, hero, new HeroStep.SetExhaustion(4), follows);
        await StepAsync(fight, hero, new HeroStep.SetExhaustion(4), follows);       // nothing saved

        follows.Items.Should().Equal((hero, false), (hero, true), (hero, true));
    }

    // A fight that did not answer in time, or a commit whose answer was lost: picking the level again repairs it.
    [Fact]
    public async Task A_fighter_that_missed_the_new_maximum_gets_it_from_the_same_level_again()
    {
        var campaign = await CampaignAsync();
        await using var fight = await StartAsync(campaign);
        var hero = await HeroAsync(fight, exhaustion: 3);
        await JoinAsync(fight);
        await StepAsync(fight, hero, new HeroStep.SetExhaustion(4), new Follows());
        (await FighterAsync(fight, hero)).MaxHp.Should().Be(44);

        await StepAsync(fight, hero, new HeroStep.SetExhaustion(4));

        var mira = await FighterAsync(fight, hero);
        (mira.CurrentHp, mira.MaxHp).Should().Be((22, 22));
    }

    [Fact]
    public async Task The_heros_page_is_told_whether_the_fighters_maximum_is_halved()
    {
        var campaign = await CampaignAsync();
        await using var fight = await StartAsync(campaign);
        var hero = await HeroAsync(fight, exhaustion: 4);
        await JoinAsync(fight);
        using var user = fight.AsUser(PlayerId);

        (await fight.Service.HeroHpAsync(campaign, PlayerId))[hero].MaxHalved.Should().BeTrue();

        var mira = await FighterAsync(fight, hero);
        await fight.DoAsync(FightHarness.Dm, new SetMaxHp(mira.Id, 22));

        (await fight.Service.HeroHpAsync(campaign, PlayerId))[hero].MaxHalved.Should().BeFalse("the DM typed it");
    }

    // The journal as a fight from before the change wrote it: its fighters have no TempHp and no HeroMaxHp.
    [Fact]
    public async Task A_fight_journaled_before_the_change_comes_back_and_exhaustion_4_leaves_it_alone()
    {
        var campaign = await CampaignAsync();
        long hero, combat;
        await using (var first = await StartAsync(campaign))
        {
            hero = await HeroAsync(first);
            await JoinAsync(first);
            combat = (await first.FightAsync()).CombatId;
            await first.StopAsync();
        }

        await using var fight = await StartAsync(campaign);
        var id = $"fight-{combat}";
        await fight.ExecuteAsync($$"""
            UPDATE akka.journal SET message = convert_to(regexp_replace(
                convert_from(message, 'UTF8'), ',"(TempHp|HeroMaxHp)":(null|-?[0-9]+)', '', 'g'), 'UTF8')
             WHERE persistence_id = '{{id}}'
            """);
        (await fight.ExecuteScalarAsync($"""
            SELECT count(*) FROM akka.journal WHERE persistence_id = '{id}'
               AND convert_from(message, 'UTF8') ~ 'TempHp|HeroMaxHp'
            """)).Should().Be(0);
        (await fight.ExecuteScalarAsync($"""
            SELECT count(*) FROM akka.journal WHERE persistence_id = '{id}'
               AND convert_from(message, 'UTF8') LIKE '%"HeroId":{hero},%'
            """)).Should().BeGreaterThan(0);
        // The rows must not be what the fight comes back from.
        await fight.ExecuteAsync($"""UPDATE "Combatants" SET "TempHp" = 9, "HeroMaxHp" = 44 WHERE "CombatId" = {combat}""");

        var back = await FighterAsync(fight, hero);
        (back.TempHp, back.HeroMaxHp, back.CurrentHp, back.MaxHp).Should().Be((0, (int?)null, 44, 44));

        (await StepAsync(fight, hero, new HeroStep.SetExhaustion(4))).Refusal.Should().Be(StepRefusal.None);

        var after = await FighterAsync(fight, hero);
        (after.CurrentHp, after.MaxHp, after.HeroMaxHp).Should().Be((44, 44, (int?)null));
        fight.Logs.Items.Should().NotContain(l => l.Level >= Microsoft.Extensions.Logging.LogLevel.Warning);
    }

    [Fact]
    public async Task A_2024_hero_keeps_the_maximum()
    {
        var campaign = await CampaignAsync();
        await using (var db = pg.NewContext())
        {
            await db.Campaigns.Where(c => c.Id == campaign)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.Edition, DndVersion.Edition2024), Ct);
        }

        await using var fight = await StartAsync(campaign);
        var hero = await HeroAsync(fight, exhaustion: 4);
        await JoinAsync(fight);

        (await FighterAsync(fight, hero)).MaxHp.Should().Be(44);
    }

    // Two people change one hero's exhaustion at once: the fight is told after each commit, in whatever order that arrives.
    [Fact]
    public async Task A_maximum_saved_earlier_does_not_replace_a_later_one()
    {
        var campaign = await CampaignAsync();
        await using var fight = await StartAsync(campaign);
        var hero = await HeroAsync(fight);
        await JoinAsync(fight);
        var saved = DateTime.UtcNow;

        // Saved: halved, then no longer. The second arrives first.
        await fight.HeroMax.FollowAsync(campaign, hero, new HeroMaxChange(false, saved));
        await fight.HeroMax.FollowAsync(campaign, hero, new HeroMaxChange(true, saved.AddMilliseconds(-1)));
        (await FighterAsync(fight, hero)).MaxHp.Should().Be(44);

        await fight.HeroMax.FollowAsync(campaign, hero, new HeroMaxChange(true, saved.AddMilliseconds(1)));
        (await FighterAsync(fight, hero)).MaxHp.Should().Be(22);
    }

    // Only the DM sets a fighter's maximum: a sheet the player edits during the fight stays out of it.
    // Twice the maximum is the hard case: half of it is what the fighter has.
    [Theory]
    [InlineData(88)]
    [InlineData(9000)]
    public async Task A_maximum_typed_on_the_sheet_during_the_fight_does_not_come_in_with_exhaustion(int typed)
    {
        var campaign = await CampaignAsync();
        await using var fight = await StartAsync(campaign);
        var hero = await HeroAsync(fight);
        await JoinAsync(fight);
        await using (var db = pg.NewContext())
        {
            db.HeroSnapshots.Add(new HeroSnapshot(0, hero, 0, "Edited", 1, DateTime.UtcNow.AddMinutes(1),
                new CharacterSheet { MaxHitPoints = typed, CurrentHitPoints = typed }));
            await db.SaveChangesAsync(Ct);
        }

        (await StepAsync(fight, hero, new HeroStep.SetExhaustion(4))).Now!.MaxHp.Should().Be(typed / 2);
        (await FighterAsync(fight, hero)).MaxHp.Should().Be(22);
        await StepAsync(fight, hero, new HeroStep.SetExhaustion(0));

        (await FighterAsync(fight, hero)).MaxHp.Should().Be(44);
    }

    [Fact]
    public async Task Following_does_nothing_without_a_fight_or_for_a_hero_outside_it()
    {
        var campaign = await CampaignAsync();
        await using var fight = await StartAsync(campaign);
        var hero = await HeroAsync(fight);

        await fight.HeroMax.FollowAsync(campaign, hero, new HeroMaxChange(true, DateTime.UtcNow));
        (await fight.GetAsync()).Refusal.Should().Be(FightRefusal.NoFight);

        await fight.StartFightAsync();
        await fight.AddFighterAsync("Goblin", 7);
        fight.Announcer.Clear();
        await fight.HeroMax.FollowAsync(campaign, hero, new HeroMaxChange(true, DateTime.UtcNow));

        (await fight.FightAsync()).Fighters.Should().ContainSingle().Which.MaxHp.Should().Be(7);
        fight.Announcer.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task A_fight_that_cannot_be_told_does_not_fail_the_step()
    {
        var campaign = await CampaignAsync();
        await using (var first = await StartAsync(campaign))
        {
            await HeroAsync(first);
            await JoinAsync(first);
        }

        await using var fight = await StartAsync(campaign);
        await using var db = pg.NewContext();
        var hero = await db.Heroes.Where(h => h.CampaignId == campaign).Select(h => h.Id).SingleAsync(Ct);
        fight.Probe.RefuseWhen = sql => sql.Contains("\"Combats\"");

        var result = await StepAsync(fight, hero, new HeroStep.SetExhaustion(4));

        result.Refusal.Should().Be(StepRefusal.None);
        (await pg.HeroStateAsync(hero)).Exhaustion.Should().Be(4);
        fight.Logs.Items.Should().Contain(l => l.Message.Contains($"hero {hero}"));
    }
}
