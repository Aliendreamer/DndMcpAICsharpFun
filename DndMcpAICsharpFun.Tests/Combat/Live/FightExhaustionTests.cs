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
        long owner;
        await using (var db = pg.NewContext())
            owner = await db.Heroes.Where(h => h.Id == hero).Select(h => h.UserId).SingleAsync(Ct);
        using var user = fight.AsUser(owner);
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

        public Task<bool> FollowAsync(long campaignId, long heroId, HeroMaxChange change)
        {
            Items.Add((heroId, change.Halved));
            return Task.FromResult(true);
        }
    }

    [Fact]
    public async Task A_hero_at_level_4_joins_with_half_the_maximum()
    {
        // Both ways in: Add party and starting an encounter.
        foreach (var encounter in new[] { false, true })
        {
            var campaign = await CampaignAsync();
            var prepared = await pg.EncounterAsync(campaign, "Ambush");
            await using var fight = await StartAsync(campaign);
            var hero = await HeroAsync(fight, exhaustion: 4);

            if (encounter)
            {
                using var user = fight.AsUser(OwnerId);
                (await fight.Service.StartEncounterAsync(campaign, OwnerId, prepared, DndVersion.Edition2014, false))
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

        // A 2024 hero keeps the maximum.
        var modern = await CampaignAsync();
        await using (var db = pg.NewContext())
        {
            await db.Campaigns.Where(c => c.Id == modern)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.Edition, DndVersion.Edition2024), Ct);
        }

        await using var table = await StartAsync(modern);
        var other = await HeroAsync(table, exhaustion: 4);
        await JoinAsync(table);

        (await FighterAsync(table, other)).MaxHp.Should().Be(44);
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

        // A fighter that missed the new maximum gets it from the same level again.
        await StepAsync(again, hero, new HeroStep.SetExhaustion(4), new Follows());
        (await FighterAsync(again, hero)).MaxHp.Should().Be(44);
        await StepAsync(again, hero, new HeroStep.SetExhaustion(4));
        (await FighterAsync(again, hero)).MaxHp.Should().Be(22);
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
    public async Task A_maximum_the_DM_typed_stays_and_the_page_is_told_whether_it_is_halved()
    {
        var campaign = await CampaignAsync();
        await using var fight = await StartAsync(campaign);
        var hero = await HeroAsync(fight, exhaustion: 4);
        await JoinAsync(fight);
        using (fight.AsUser(PlayerId))
        {
            (await fight.Service.HeroHpAsync(campaign, PlayerId))[hero].MaxHalved.Should().BeTrue();

            var mira = await FighterAsync(fight, hero);
            await fight.DoAsync(FightHarness.Dm, new SetMaxHp(mira.Id, 22));

            (await fight.Service.HeroHpAsync(campaign, PlayerId))[hero].MaxHalved.Should().BeFalse("the DM typed it");
            await fight.DoAsync(FightHarness.Dm, new SetMaxHp(mira.Id, 60));
        }

        await StepAsync(fight, hero, new HeroStep.SetExhaustion(0));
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

    // Two people change one hero's exhaustion at once: the fight is told after each commit, in whatever order that arrives.
    [Fact]
    public async Task Following_ignores_an_older_maximum_and_a_hero_outside_the_fight()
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

        using (fight.AsUser(OwnerId))
            (await fight.Service.AddPartyAsync(campaign, OwnerId)).Should().Be(FightRefusal.None);
        var saved = DateTime.UtcNow;

        // Saved: halved, then no longer. The second arrives first.
        await fight.HeroMax.FollowAsync(campaign, hero, new HeroMaxChange(false, saved));
        await fight.HeroMax.FollowAsync(campaign, hero, new HeroMaxChange(true, saved.AddMilliseconds(-1)));
        (await FighterAsync(fight, hero)).MaxHp.Should().Be(44);

        await fight.HeroMax.FollowAsync(campaign, hero, new HeroMaxChange(true, saved.AddMilliseconds(1)));
        (await FighterAsync(fight, hero)).MaxHp.Should().Be(22);
    }

    [Fact]
    public async Task A_level_the_fight_could_not_be_told_is_saved_and_says_so()
    {
        var campaign = await CampaignAsync();
        await using var fight = await StartAsync(campaign, FightHarness.Quick with { RequestTimeout = TimeSpan.FromSeconds(1) });
        var hero = await HeroAsync(fight, exhaustion: 3);
        await JoinAsync(fight);
        await fight.StopActorsAsync();

        var result = await StepAsync(fight, hero, new HeroStep.RaiseExhaustion());

        result.Refusal.Should().Be(StepRefusal.None);
        result.FightNotTold.Should().BeTrue();
    }

    // Only the DM sets a fighter's maximum: a sheet the player edits during the fight stays out of it.
    // Twice the maximum is the hard case: half of it is what the fighter has.
    [Fact]
    public async Task A_maximum_typed_on_the_sheet_during_the_fight_does_not_come_in_with_exhaustion()
    {
        const int typed = 88;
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