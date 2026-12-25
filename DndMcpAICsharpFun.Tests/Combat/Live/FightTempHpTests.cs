using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Tests.Encounters;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>A hero's temporary hit points through a running fight: joining it, the rows, and the end.</summary>
[Collection("postgres")]
public sealed class FightTempHpTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private Task<long> CampaignAsync() => SeedCampaignAsync(pg, isPublic: false, archived: false);

    private async Task<long> HeroAsync(FightHarness fight, int temp)
    {
        var hero = await fight.HeroAsync("Mira", 30, 20);
        await using var db = pg.NewContext();
        await db.HeroStates.Where(s => s.HeroId == hero)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.TempHp, temp).SetProperty(x => x.CurrentHp, 20), Ct);
        return hero;
    }

    [Fact]
    public async Task A_hero_brings_temporary_hit_points_into_the_fight_and_takes_what_is_left_back()
    {
        // Both ways in: Add party and starting an encounter.
        foreach (var encounter in new[] { false, true })
        {
        var campaign = await CampaignAsync();
        var prepared = await pg.EncounterAsync(campaign, "Ambush");
        await using var fight = await FightHarness.StartAsync(pg, campaign, FightHarness.Quick);
        var hero = await HeroAsync(fight, 5);
        using (fight.AsUser(OwnerId))
        {
            if (encounter)
            {
                (await fight.Service.StartEncounterAsync(campaign, OwnerId, prepared, DndVersion.Edition2014, false))
                    .Should().Be(FightRefusal.None);
            }
            else
            {
                await fight.StartFightAsync();
                (await fight.Service.AddPartyAsync(campaign, OwnerId)).Should().Be(FightRefusal.None);
            }
        }
        var state = await fight.FightAsync();
        var mira = state.Fighters.Single(f => f.HeroId == hero);
        mira.TempHp.Should().Be(5);

        await fight.DoAsync(FightHarness.Dm, new AdjustHp(mira.Id, -3));

        using var user = fight.AsUser(OwnerId);
        var shown = (await fight.Service.GetForDmAsync(campaign, OwnerId))!.Combatants.Single(c => c.HeroId == hero);
        shown.TempHp.Should().Be(2);
        (await fight.Service.HeroHpAsync(campaign, OwnerId))[hero].Should().Be(new FightHp(20, 30, 2));
        await Wait.UntilAsync(
            async () => (await fight.RowsAsync(state.CombatId)).Single(c => c.Id == mira.Id).TempHp == 2,
            "the row follows the fight");

        // A condition with a round count stays on the hero only because the DM keeps it.
        await fight.DoAsync(FightHarness.Dm, new ToggleCondition(mira.Id, Condition.Poisoned));
        await fight.DoAsync(FightHarness.Dm, new SetConditionRounds(mira.Id, Condition.Poisoned, 3));

        (await fight.Service.EndAsync(campaign, OwnerId, new Dictionary<long, int> { [mira.Id] = 18 }, false,
                new Dictionary<long, IReadOnlyList<Condition>> { [mira.Id] = [Condition.Poisoned] }))
            .Refusal.Should().Be(FightRefusal.None);

        var saved = await pg.HeroStateAsync(hero);
        (saved.CurrentHp, saved.TempHp).Should().Be((18, 2));
        saved.Conditions.Should().Equal(Condition.Poisoned);
        }
    }

    [Fact]
    public async Task A_player_gains_temporary_hit_points_and_they_are_there_after_a_restart()
    {
        var campaign = await CampaignAsync();
        long mira;
        await using (var first = await FightHarness.StartAsync(pg, campaign))
        {
            await HeroAsync(first, 0);
            await first.StartFightAsync();
            using (first.AsUser(OwnerId))
                await first.Service.AddPartyAsync(campaign, OwnerId);
            mira = (await first.FightAsync()).Fighters.Single().Id;
            using (first.AsUser(PlayerId))
                (await first.Service.SendAsync(campaign, PlayerId, new GainTempHp(mira, 7))).Should().Be(FightRefusal.None);
            await first.StopAsync();
        }

        await using var second = await FightHarness.StartAsync(pg, campaign);

        (await second.FightAsync()).Fighters.Single().TempHp.Should().Be(7);
    }
}
