using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Combat;

/// <summary>
/// What the repository still writes for a fight: adding a fighter, ending and deleting. Every change to a running
/// fighter now goes through the fight actor (see FightRulesTests and FightServiceTests).
/// </summary>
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
    public async Task Added_combatants_are_read_back_in_the_order_they_came()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 20));
        await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("B", 10));

        var combatants = await _repo.GetCombatantsAsync(combatId, campaignId, userId);

        combatants.Select(c => c.Name).Should().Equal("A", "B");
        combatants.Select(c => c.AddedOrder).Should().Equal(0, 1);
    }

    [Fact]
    public async Task Deleting_a_combat_removes_its_combatants()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A", 20));

        await using (var db = pg.NewContext())
            await db.Combats.Where(c => c.Id == combatId).ExecuteDeleteAsync(TestContext.Current.CancellationToken);

        await using (var db = pg.NewContext())
            (await db.Combatants.AnyAsync(x => x.CombatId == combatId, TestContext.Current.CancellationToken)).Should().BeFalse();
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
        await _repo.EndAsync(combatId, campaignId, intruder);

        var combat = await _repo.GetByIdAsync(combatId, campaignId, userId);
        combat.Should().NotBeNull();
        combat!.Status.Should().Be(CombatStatus.Active);
        combat.CurrentTurnCombatantId.Should().BeNull();
        var combatants = await _repo.GetCombatantsAsync(combatId, campaignId, userId);
        combatants.Should().ContainSingle(c => c.Id == combatantId && c.CurrentHp == 7);
    }
}