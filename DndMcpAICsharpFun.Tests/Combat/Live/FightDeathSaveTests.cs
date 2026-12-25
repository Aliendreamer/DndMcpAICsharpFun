using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Tests.Persistence;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>Death saves through a running fight: the journal, the rows, and what a hero's page is told.</summary>
[Collection("postgres")]
public sealed class FightDeathSaveTests(PostgresFixture pg) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task The_counts_reach_the_rows_and_are_there_after_a_restart()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        long hero, mira, combat;
        await using (var first = await FightHarness.StartAsync(pg, campaign, FightHarness.Quick))
        {
            hero = await first.HeroAsync("Mira", 30, 20);
            await first.StartFightAsync();
            using (first.AsUser(OwnerId))
                await first.Service.AddPartyAsync(campaign, OwnerId);
            var state = await first.FightAsync();
            (mira, combat) = (state.Fighters.Single().Id, state.CombatId);

            await first.DoAsync(FightHarness.Dm, new AdjustHp(mira, -25));
            // Only the server's roll takes and counts a save.
            using (first.AsUser(PlayerId))
            {
                (await first.Service.SendAsync(campaign, PlayerId, new TakeDeathSave(mira)))
                    .Should().Be(FightRefusal.NotAllowed);
            }
            (await first.DoAsync(FightHarness.Player, new TakeDeathSave(mira))).Refusal.Should().Be(FightRefusal.None);
            using (first.AsUser(PlayerId))
            {
                (await first.Service.SendAsync(campaign, PlayerId, new CountDeathSave(mira, 20, 20)))
                    .Should().Be(FightRefusal.NotAllowed);
            }
            (await first.DoAsync(FightHarness.Player, new CountDeathSave(mira, 14, 14))).Refusal.Should().Be(FightRefusal.None);
            // Exhaustion is a level on the hero, not a condition a page shows.
            await first.DoAsync(FightHarness.Dm, new ToggleCondition(mira, Condition.Exhaustion));
            await first.DoAsync(FightHarness.Dm, new AdjustHp(mira, -1));
            await first.DoAsync(FightHarness.Dm, new AdjustHp(mira, -1));

            using (first.AsUser(OwnerId))
            {
                var shown = (await first.Service.GetForDmAsync(campaign, OwnerId))!.Combatants.Single();
                (shown.DeathSuccesses, shown.DeathFailures, shown.DeathSaveRound).Should().Be((1, 2, 1));
                (await first.Service.HeroHpAsync(campaign, OwnerId))[hero].Conditions.Should().Equal(Condition.Prone);
            }

            await Wait.UntilAsync(
                async () => (await first.RowsAsync(combat)).Single() is
                { DeathSuccesses: 1, DeathFailures: 2, DeathSaveRound: 1 },
                "the row follows the fight");
            await first.StopAsync();
        }

        // From the journal.
        await using (var second = await FightHarness.StartAsync(pg, campaign, FightHarness.Quick))
        {
            var back = (await second.FightAsync()).Fighters.Single();
            (back.DeathSuccesses, back.DeathFailures, back.DeathSaveRound).Should().Be((1, 2, 1));
            await second.StopAsync();
            await second.ExecuteAsync("DELETE FROM akka.journal");
            await second.ExecuteAsync("DELETE FROM akka.snapshot");
        }

        // From the rows.
        await using var third = await FightHarness.StartAsync(pg, campaign, FightHarness.Quick);
        var loaded = (await third.FightAsync()).Fighters.Single();
        (loaded.DeathSuccesses, loaded.DeathFailures, loaded.DeathSaveRound).Should().Be((1, 2, 1));
    }
}