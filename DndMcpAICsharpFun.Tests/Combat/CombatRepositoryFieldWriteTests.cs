using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.Combat;

/// <summary>
/// Each fighter field has its own write: a change made from an old copy of the fighter never undoes what another DM
/// changed in the meantime, and nothing changes once the fight has ended.
/// </summary>
[Collection("postgres")]
public sealed class CombatRepositoryFieldWriteTests(PostgresFixture pg) : IAsyncLifetime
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

    private static Combatant Monster(string name) =>
        new() { Name = name, IsPlayer = false, InitiativeRoll = 10, MaxHp = 20, CurrentHp = 20 };

    private async Task<Combatant> ReadAsync(long id, long combatId, long campaignId, long userId) =>
        (await _repo.GetCombatantsAsync(combatId, campaignId, userId)).Single(c => c.Id == id);

    [Fact]
    public async Task A_condition_change_from_an_old_copy_keeps_the_other_dms_hp_initiative_and_conditions()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var id = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("Ogre"));
        var oldCopy = await ReadAsync(id, combatId, campaignId, userId); // 20 HP, roll 10, no conditions

        // The other DM changes everything after the first DM's screen was drawn.
        await _repo.AdjustHpAsync(id, combatId, campaignId, userId, -8);
        await _repo.SetInitiativeAsync(id, combatId, campaignId, userId, 17);
        await _repo.ToggleConditionAsync(id, combatId, campaignId, userId, Condition.Poisoned);

        // The first DM, still holding the old copy, adds Prone.
        oldCopy.CurrentHp.Should().Be(20);
        await _repo.ToggleConditionAsync(oldCopy.Id, combatId, campaignId, userId, Condition.Prone);

        var now = await ReadAsync(id, combatId, campaignId, userId);
        now.CurrentHp.Should().Be(12);
        now.InitiativeRoll.Should().Be(17);
        now.Conditions.Select(t => t.Condition).Should().BeEquivalentTo([Condition.Poisoned, Condition.Prone]);
    }

    [Fact]
    public async Task An_initiative_change_from_an_old_copy_keeps_the_other_dms_hp_and_conditions()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var id = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("Ogre"));
        var oldCopy = await ReadAsync(id, combatId, campaignId, userId);

        await _repo.AdjustHpAsync(id, combatId, campaignId, userId, -8);
        await _repo.ToggleConditionAsync(id, combatId, campaignId, userId, Condition.Poisoned);
        await _repo.SetConditionRoundsAsync(id, combatId, campaignId, userId, Condition.Poisoned, 4);

        await _repo.SetInitiativeAsync(oldCopy.Id, combatId, campaignId, userId, 3);

        var now = await ReadAsync(id, combatId, campaignId, userId);
        now.InitiativeRoll.Should().Be(3);
        now.CurrentHp.Should().Be(12);
        now.Conditions.Should().Equal(new ConditionTimer(Condition.Poisoned, 4));
    }

    [Fact]
    public async Task Setting_the_rounds_of_a_condition_changes_only_that_condition()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var id = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("Ogre"));
        await _repo.ToggleConditionAsync(id, combatId, campaignId, userId, Condition.Poisoned);
        await _repo.ToggleConditionAsync(id, combatId, campaignId, userId, Condition.Prone);

        await _repo.SetConditionRoundsAsync(id, combatId, campaignId, userId, Condition.Prone, 2);
        // Another DM took Poisoned off meanwhile: setting rounds on it again does not bring it back.
        await _repo.ToggleConditionAsync(id, combatId, campaignId, userId, Condition.Poisoned);
        await _repo.SetConditionRoundsAsync(id, combatId, campaignId, userId, Condition.Poisoned, 5);

        (await ReadAsync(id, combatId, campaignId, userId)).Conditions
            .Should().Equal(new ConditionTimer(Condition.Prone, 2));
    }

    [Fact]
    public async Task Concurrent_condition_changes_all_land()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var id = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("Ogre"));
        Condition[] all = [Condition.Poisoned, Condition.Prone, Condition.Blinded, Condition.Charmed, Condition.Deafened, Condition.Frightened];

        await Task.WhenAll(all.Select(c => Task.Run(
            () => _repo.ToggleConditionAsync(id, combatId, campaignId, userId, c), TestContext.Current.CancellationToken)));

        (await ReadAsync(id, combatId, campaignId, userId)).Conditions.Select(t => t.Condition)
            .Should().BeEquivalentTo(all);
    }

    [Fact]
    public async Task A_concurrent_condition_change_and_hit_both_land()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var id = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("Ogre"));

        await Task.WhenAll(
            Task.Run(() => _repo.ToggleConditionAsync(id, combatId, campaignId, userId, Condition.Prone), TestContext.Current.CancellationToken),
            Task.Run(() => _repo.AdjustHpAsync(id, combatId, campaignId, userId, -5), TestContext.Current.CancellationToken),
            Task.Run(() => _repo.SetInitiativeAsync(id, combatId, campaignId, userId, 19), TestContext.Current.CancellationToken));

        var now = await ReadAsync(id, combatId, campaignId, userId);
        now.CurrentHp.Should().Be(15);
        now.InitiativeRoll.Should().Be(19);
        now.Conditions.Select(t => t.Condition).Should().Equal(Condition.Prone);
    }

    [Fact]
    public async Task Clearing_the_initiative_writes_no_roll()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var id = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("Ogre"));

        await _repo.SetInitiativeAsync(id, combatId, campaignId, userId, null);

        (await ReadAsync(id, combatId, campaignId, userId)).InitiativeRoll.Should().BeNull();
    }

    [Fact]
    public async Task Fighter_edits_do_nothing_once_the_fight_has_ended()
    {
        var (userId, campaignId, combatId) = await SeedCombatAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var a = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("A"));
        var b = await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("B"));
        await _repo.EndAsync(combatId, campaignId, userId);

        (await _repo.AddCombatantAsync(combatId, campaignId, userId, Monster("C"))).Should().Be(0);
        await _repo.AdjustHpAsync(a, combatId, campaignId, userId, -5);
        await _repo.SetMaxHpAsync(a, combatId, campaignId, userId, 3);
        await _repo.SetInitiativeAsync(a, combatId, campaignId, userId, 1);
        await _repo.ToggleConditionAsync(a, combatId, campaignId, userId, Condition.Prone);
        await _repo.SetConditionRoundsAsync(a, combatId, campaignId, userId, Condition.Prone, 2);
        await _repo.MoveCombatantAsync(b, combatId, campaignId, userId, up: true);
        await _repo.RemoveCombatantAsync(b, combatId, campaignId, userId);

        var all = await _repo.GetCombatantsAsync(combatId, campaignId, userId);
        all.Should().HaveCount(2);
        var first = all.Single(c => c.Id == a);
        first.CurrentHp.Should().Be(20);
        first.MaxHp.Should().Be(20);
        first.InitiativeRoll.Should().Be(10);
        first.Conditions.Should().BeEmpty();
    }
}
