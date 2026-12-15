using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.Combat;

[Collection("postgres")]
public sealed class CombatRepositoryCombatantTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly CombatRepository _repo = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly UserRepository _users = new(new TestDb(pg), TimeProvider.System);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<(long userId, long campaignId, long combatId)> SeedCombatAsync()
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        var combatId = (await _repo.StartAsync(userId, campaignId, "Fight", DndVersion.Edition2014))!.Value;
        return (userId, campaignId, combatId);
    }

    private static Combatant Monster(string name, int init) =>
        new() { Name = name, IsPlayer = false, InitiativeRoll = init, MaxHp = 7, CurrentHp = 7 };

    [Fact]
    public async Task Add_update_and_read_combatant_persists_hp_and_conditions()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var id = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("Goblin", 12));

        await _repo.AdjustHpAsync(id, combatId, campaignId, userId, -5);
        await _repo.SetInitiativeAsync(id, combatId, campaignId, userId, 15);
        await _repo.ToggleConditionAsync(id, combatId, campaignId, userId, Condition.Poisoned);
        await _repo.ToggleConditionAsync(id, combatId, campaignId, userId, Condition.Prone);

        var combatants = await _repo.GetCombatantsAsync(combatId, campaignId, userId);
        var goblin = combatants.Single();
        goblin.CurrentHp.Should().Be(2);
        goblin.InitiativeRoll.Should().Be(15);
        goblin.Conditions.Select(t => t.Condition).Should().Equal(Condition.Poisoned, Condition.Prone);
    }

    [Fact]
    public async Task Adjusting_hp_changes_the_hp_in_the_database_not_the_hp_on_a_stale_screen()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var id = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("Ogre", 12)); // 7 / 7

        // A second DM already hit it for 3 (the first DM's screen still shows 7).
        await _repo.AdjustHpAsync(id, combatId, campaignId, userId, -3);
        await _repo.AdjustHpAsync(id, combatId, campaignId, userId, -2);

        (await _repo.GetCombatantsAsync(combatId, campaignId, userId)).Single().CurrentHp.Should().Be(2);
    }

    [Fact]
    public async Task Adjusting_hp_stays_between_zero_and_the_maximum()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var id = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("Ogre", 12)); // 7 / 7

        await _repo.AdjustHpAsync(id, combatId, campaignId, userId, 5);
        (await _repo.GetCombatantsAsync(combatId, campaignId, userId)).Single().CurrentHp.Should().Be(7);

        await _repo.AdjustHpAsync(id, combatId, campaignId, userId, -100);
        (await _repo.GetCombatantsAsync(combatId, campaignId, userId)).Single().CurrentHp.Should().Be(0);
    }

    [Fact]
    public async Task Adjusting_hp_without_a_maximum_only_stops_at_zero_and_a_stranger_changes_nothing()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var id = await _repo.AddCombatantAsync(combatId, campaignId, userId,
            new Combatant { Name = "Swarm", IsPlayer = false, InitiativeRoll = 3, MaxHp = 0, CurrentHp = 4 });
        var intruder = await _users.CreateAsync("intruder2", TestContext.Current.CancellationToken);

        await _repo.AdjustHpAsync(id, combatId, campaignId, intruder, -4);
        (await _repo.GetCombatantsAsync(combatId, campaignId, userId)).Single().CurrentHp.Should().Be(4);

        await _repo.AdjustHpAsync(id, combatId, campaignId, userId, 20);
        (await _repo.GetCombatantsAsync(combatId, campaignId, userId)).Single().CurrentHp.Should().Be(24);
    }

    [Fact]
    public async Task Advance_turn_moves_to_next_in_order_and_wraps_incrementing_round()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var idA = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 20));
        var idB = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("B", 10));

        await _repo.AdvanceTurnAsync(combatId, campaignId, userId); // top (A) -> B
        var mid = await _repo.GetByIdAsync(combatId, campaignId, userId);
        mid!.CurrentTurnCombatantId.Should().Be(idB);
        mid.Round.Should().Be(1);

        await _repo.AdvanceTurnAsync(combatId, campaignId, userId); // B -> wrap to A, round 2
        var wrapped = await _repo.GetByIdAsync(combatId, campaignId, userId);
        wrapped!.CurrentTurnCombatantId.Should().Be(idA);
        wrapped.Round.Should().Be(2);
    }

    [Fact]
    public async Task Removing_a_combatant_before_the_current_one_does_not_drift_the_turn()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var idA = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 20));
        var idB = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("B", 15));
        var idC = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("C", 10));

        await _repo.AdvanceTurnAsync(combatId, campaignId, userId); // A -> B
        (await _repo.GetByIdAsync(combatId, campaignId, userId))!.CurrentTurnCombatantId.Should().Be(idB);

        // Remove A (sorted BEFORE current B). Current must STILL be B (identity-tracked, no drift).
        await _repo.RemoveCombatantAsync(idA, combatId, campaignId, userId);
        (await _repo.GetByIdAsync(combatId, campaignId, userId))!.CurrentTurnCombatantId.Should().Be(idB);

        // Advancing now goes B -> C in the reduced order.
        await _repo.AdvanceTurnAsync(combatId, campaignId, userId);
        (await _repo.GetByIdAsync(combatId, campaignId, userId))!.CurrentTurnCombatantId.Should().Be(idC);
    }

    [Fact]
    public async Task Remove_combatant_deletes_only_that_row()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var a = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 20));
        await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("B", 10));

        await _repo.RemoveCombatantAsync(a, combatId, campaignId, userId);

        (await _repo.GetCombatantsAsync(combatId, campaignId, userId)).Should().ContainSingle(c => c.Name == "B");
    }

    [Fact]
    public async Task Deleting_a_combat_removes_its_combatants()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 20));

        await _repo.DeleteAsync(combatId, campaignId, userId);

        (await _repo.GetByIdAsync(combatId, campaignId, userId)).Should().BeNull();
        (await _repo.GetCombatantsAsync(combatId, campaignId, userId)).Should().BeEmpty();
    }

    [Fact]
    public async Task Another_users_combat_cannot_be_mutated()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var combatantId = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 20));
        var intruder = await _users.CreateAsync("intruder", TestContext.Current.CancellationToken);

        // Wrong user on every command → no effect.
        (await _repo.AddCombatantAsync(combatId, campaignId, intruder, Monster("X", 1))).Should().Be(0);
        await _repo.SetInitiativeAsync(combatantId, combatId, campaignId, intruder, 1);
        await _repo.ToggleConditionAsync(combatantId, combatId, campaignId, intruder, Condition.Prone);
        await _repo.AdvanceTurnAsync(combatId, campaignId, intruder);
        await _repo.EndAsync(combatId, campaignId, intruder);
        await _repo.RemoveCombatantAsync(combatantId, combatId, campaignId, intruder);
        await _repo.DeleteAsync(combatId, campaignId, intruder);

        var combat = await _repo.GetByIdAsync(combatId, campaignId, userId);
        combat.Should().NotBeNull();
        combat!.Status.Should().Be(CombatStatus.Active);
        combat.CurrentTurnCombatantId.Should().BeNull();
        var combatants = await _repo.GetCombatantsAsync(combatId, campaignId, userId);
        combatants.Should().ContainSingle(c => c.Id == combatantId && c.CurrentHp == 7);
    }


    [Fact]
    public async Task SetMaxHp_on_a_freshly_drafted_combatant_sets_current_to_full()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        // A drafted monster starts at 0/0 (MonsterRef carries no HP).
        var id = await _repo.AddCombatantAsync(combatId, campaignId, userId,
            new Combatant { Name = "Goblin", IsPlayer = false, MaxHp = 0, CurrentHp = 0 });

        await _repo.SetMaxHpAsync(id, combatId, campaignId, userId, 11);

        var goblin = (await _repo.GetCombatantsAsync(combatId, campaignId, userId)).Single();
        goblin.MaxHp.Should().Be(11);
        goblin.CurrentHp.Should().Be(11);
    }

    [Fact]
    public async Task SetMaxHp_lower_than_current_clamps_current()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var id = await _repo.AddCombatantAsync(combatId, campaignId, userId,
            new Combatant { Name = "Ogre", IsPlayer = false, MaxHp = 20, CurrentHp = 20 });

        await _repo.SetMaxHpAsync(id, combatId, campaignId, userId, 8);

        var ogre = (await _repo.GetCombatantsAsync(combatId, campaignId, userId)).Single();
        ogre.MaxHp.Should().Be(8);
        ogre.CurrentHp.Should().Be(8);
    }

    [Fact]
    public async Task SetMaxHp_on_another_users_combat_is_a_no_op()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var id = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("Goblin", 12));
        var intruder = await _users.CreateAsync("intruder", TestContext.Current.CancellationToken);

        await _repo.SetMaxHpAsync(id, combatId, campaignId, intruder, 999);

        var goblin = (await _repo.GetCombatantsAsync(combatId, campaignId, userId)).Single();
        goblin.MaxHp.Should().Be(7); // Monster("Goblin", 12) helper seeds MaxHp 7, unchanged
    }


    [Fact]
    public async Task Removing_the_current_combatant_moves_the_turn_to_the_next_in_order()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var idA = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 20));
        var idB = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("B", 15));
        var idC = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("C", 10));

        // Advance to B (order A,B,C; null start = A is current, one advance → B).
        await _repo.AdvanceTurnAsync(combatId, campaignId, userId);
        (await _repo.GetByIdAsync(combatId, campaignId, userId))!.CurrentTurnCombatantId.Should().Be(idB);

        await _repo.RemoveCombatantAsync(idB, combatId, campaignId, userId);

        var combat = await _repo.GetByIdAsync(combatId, campaignId, userId);
        combat!.CurrentTurnCombatantId.Should().Be(idC);   // next-in-order, NOT the top (idA)
        combat.Round.Should().Be(1);
    }

    [Fact]
    public async Task Removing_the_current_last_combatant_wraps_to_the_first()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var idA = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 20));
        var idB = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("B", 10));
        await _repo.AdvanceTurnAsync(combatId, campaignId, userId); // A -> B (last)

        await _repo.RemoveCombatantAsync(idB, combatId, campaignId, userId);

        (await _repo.GetByIdAsync(combatId, campaignId, userId))!.CurrentTurnCombatantId.Should().Be(idA);
    }

    [Fact]
    public async Task Removing_the_only_combatant_clears_the_current_turn()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var idA = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 20));
        await _repo.AdvanceTurnAsync(combatId, campaignId, userId); // 1 combatant: wraps, still A current

        await _repo.RemoveCombatantAsync(idA, combatId, campaignId, userId);

        (await _repo.GetByIdAsync(combatId, campaignId, userId))!.CurrentTurnCombatantId.Should().BeNull();
    }

    [Fact]
    public async Task Removing_a_non_current_combatant_leaves_the_turn_untouched()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var idA = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 20));
        var idB = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("B", 10));
        await _repo.AdvanceTurnAsync(combatId, campaignId, userId); // current = B

        await _repo.RemoveCombatantAsync(idA, combatId, campaignId, userId); // remove the NON-current A

        (await _repo.GetByIdAsync(combatId, campaignId, userId))!.CurrentTurnCombatantId.Should().Be(idB);
    }


    private async Task SetConditionsAsync(long combatantId, long combatId, long campaignId, long userId,
        params ConditionTimer[] timers)
    {
        foreach (var t in timers)
        {
            await _repo.ToggleConditionAsync(combatantId, combatId, campaignId, userId, t.Condition);
            if (t.RoundsRemaining is not null)
                await _repo.SetConditionRoundsAsync(combatantId, combatId, campaignId, userId, t.Condition, t.RoundsRemaining);
        }
    }

    [Fact]
    public async Task Round_rollover_ticks_and_expires_timed_conditions_for_all_combatants()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var idA = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 20));
        var idB = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("B", 10));
        await SetConditionsAsync(idA, combatId, campaignId, userId,
            new ConditionTimer(Condition.Paralyzed, 2), new ConditionTimer(Condition.Prone, null));
        await SetConditionsAsync(idB, combatId, campaignId, userId, new ConditionTimer(Condition.Poisoned, 1));

        // 2 combatants: A(current)→B (round 1, no wrap), B→wrap A (round 2, tick).
        await _repo.AdvanceTurnAsync(combatId, campaignId, userId);
        await _repo.AdvanceTurnAsync(combatId, campaignId, userId);

        var combatants = await _repo.GetCombatantsAsync(combatId, campaignId, userId);
        var a = combatants.Single(x => x.Id == idA).Conditions;
        a.Single(t => t.Condition == Condition.Paralyzed).RoundsRemaining.Should().Be(1); // 2 → 1
        a.Should().Contain(t => t.Condition == Condition.Prone && t.RoundsRemaining == null); // untouched
        combatants.Single(x => x.Id == idB).Conditions
            .Should().NotContain(t => t.Condition == Condition.Poisoned); // 1 → 0 → expired
    }

    [Fact]
    public async Task Advancing_within_a_round_does_not_tick_conditions()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var idA = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 20));
        await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("B", 10));
        await SetConditionsAsync(idA, combatId, campaignId, userId, new ConditionTimer(Condition.Poisoned, 3));

        await _repo.AdvanceTurnAsync(combatId, campaignId, userId); // A → B, round stays 1, no tick

        (await _repo.GetCombatantsAsync(combatId, campaignId, userId)).Single(x => x.Id == idA).Conditions
            .Single(t => t.Condition == Condition.Poisoned).RoundsRemaining.Should().Be(3);
    }


    [Fact]
    public async Task Move_up_swaps_two_tied_combatants()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var idA = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 15));
        var idB = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("B", 15)); // tie: same roll/mod/side
        // Initial order (tie broken by AddedOrder): A then B.
        CombatantOrder.Sort(await _repo.GetCombatantsAsync(combatId, campaignId, userId))
            .Select(c => c.Id).Should().Equal(idA, idB);

        await _repo.MoveCombatantAsync(idB, combatId, campaignId, userId, up: true);

        CombatantOrder.Sort(await _repo.GetCombatantsAsync(combatId, campaignId, userId))
            .Select(c => c.Id).Should().Equal(idB, idA); // swapped
    }

    [Fact]
    public async Task Reorder_still_works_after_a_remove_then_add()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var idA = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 15));
        var idB = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("B", 15));
        await _repo.RemoveCombatantAsync(idB, combatId, campaignId, userId);
        // Re-add a tied combatant; its AddedOrder must be DISTINCT from A's (max+1), not a Count collision.
        var idC = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("C", 15));

        // A then C (A added first). Move C up → they swap (would be a silent no-op if AddedOrder collided).
        await _repo.MoveCombatantAsync(idC, combatId, campaignId, userId, up: true);

        CombatantOrder.Sort(await _repo.GetCombatantsAsync(combatId, campaignId, userId))
            .Select(c => c.Id).Should().Equal(idC, idA);
    }

    [Fact]
    public async Task Move_against_a_non_tied_neighbor_is_a_no_op()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var idHi = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("Hi", 20));
        var idLo = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("Lo", 10));

        await _repo.MoveCombatantAsync(idLo, combatId, campaignId, userId, up: true); // Lo(10) can't pass Hi(20)

        CombatantOrder.Sort(await _repo.GetCombatantsAsync(combatId, campaignId, userId))
            .Select(c => c.Id).Should().Equal(idHi, idLo); // unchanged
    }

    [Fact]
    public async Task Move_on_a_foreign_users_combat_is_a_no_op()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var idA = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 15));
        var idB = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("B", 15));
        var intruder = await _users.CreateAsync("intruder", TestContext.Current.CancellationToken);

        await _repo.MoveCombatantAsync(idB, combatId, campaignId, intruder, up: true);

        CombatantOrder.Sort(await _repo.GetCombatantsAsync(combatId, campaignId, userId))
            .Select(c => c.Id).Should().Equal(idA, idB); // unchanged
    }

    [Fact]
    public async Task Reordering_does_not_change_the_current_turn()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var idA = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 15));
        var idB = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("B", 15));
        await _repo.AdvanceTurnAsync(combatId, campaignId, userId); // current = B (top A → next B)
        (await _repo.GetByIdAsync(combatId, campaignId, userId))!.CurrentTurnCombatantId.Should().Be(idB);

        await _repo.MoveCombatantAsync(idB, combatId, campaignId, userId, up: true);

        (await _repo.GetByIdAsync(combatId, campaignId, userId))!.CurrentTurnCombatantId.Should().Be(idB); // unchanged
    }


    [Fact]
    public async Task Move_at_the_edge_is_a_no_op()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var idA = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 15));
        var idB = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("B", 15)); // tie; order A,B

        // Up on the TOP combatant (no neighbor above) → no change.
        await _repo.MoveCombatantAsync(idA, combatId, campaignId, userId, up: true);
        CombatantOrder.Sort(await _repo.GetCombatantsAsync(combatId, campaignId, userId))
            .Select(c => c.Id).Should().Equal(idA, idB);

        // Down on the BOTTOM combatant (no neighbor below) → no change.
        await _repo.MoveCombatantAsync(idB, combatId, campaignId, userId, up: false);
        CombatantOrder.Sort(await _repo.GetCombatantsAsync(combatId, campaignId, userId))
            .Select(c => c.Id).Should().Equal(idA, idB);
    }
}