using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Combat;

[Collection("postgres")]
public sealed class CombatRepositoryRoleTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly CombatRepository _repo = new(new TestDb(pg), TimeProvider.System, pg.Gate);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<(long campaign, long combat)> SeedFightAsync(bool archived = false)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        long id;
        using (pg.Session.RunAsUser(OwnerId))
            id = (await _repo.StartAsync(OwnerId, c, "Ambush", DndVersion.Edition2014))!.Value;
        if (archived)
        {
            await using var db = pg.NewContext();
            await db.Campaigns.Where(x => x.Id == c).ExecuteUpdateAsync(s => s.SetProperty(x => x.ArchivedAt, DateTime.UtcNow), Ct);
        }
        return (c, id);
    }

    [Fact]
    public async Task Player_sees_no_combats()
    {
        var (c, combat) = await SeedFightAsync();

        foreach (var user in new[] { PlayerId, ViewerId, StrangerId })
        {
            using var _ = pg.Session.RunAsUser(user);
            (await _repo.GetActiveAsync(c, user)).Should().BeNull();
            (await _repo.GetByIdAsync(combat, c, user)).Should().BeNull();
            (await _repo.GetCombatantsAsync(combat, c, user)).Should().BeEmpty();
            (await _repo.GetHistoryAsync(c, user)).Should().BeEmpty();
            (await _repo.StartAsync(user, c, "Mine", DndVersion.Edition2014)).Should().BeNull();
            (await _repo.AddCombatantAsync(combat, c, user, new Combatant { Name = "Imp", MaxHp = 5, CurrentHp = 5 })).Should().Be(0);
            await _repo.EndAsync(combat, c, user);
            await _repo.DeleteAsync(combat, c, user);
        }

        await using var db = pg.NewContext();
        (await db.Combats.SingleAsync(Ct)).Status.Should().Be(CombatStatus.Active);
        (await db.Combatants.AnyAsync(Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task CoDm_runs_combat_in_owner_campaign()
    {
        var (c, combat) = await SeedFightAsync();
        using var _ = pg.Session.RunAsUser(CoDmId);

        (await _repo.GetActiveAsync(c, CoDmId))!.Id.Should().Be(combat);
        var goblin = await _repo.AddCombatantAsync(combat, c, CoDmId, new Combatant { Name = "Goblin", MaxHp = 7, CurrentHp = 7 });
        goblin.Should().BeGreaterThan(0);
        await _repo.AdvanceTurnAsync(combat, c, CoDmId);
        (await _repo.GetCombatantsAsync(combat, c, CoDmId)).Should().ContainSingle();

        await _repo.EndAsync(combat, c, CoDmId);

        (await _repo.GetActiveAsync(c, CoDmId)).Should().BeNull();
        (await _repo.GetHistoryAsync(c, CoDmId)).Should().ContainSingle();
    }

    [Fact]
    public async Task Archived_combat_commands_change_nothing()
    {
        var (c, combat) = await SeedFightAsync(archived: true);
        using var _ = pg.Session.RunAsUser(OwnerId);

        (await _repo.GetByIdAsync(combat, c, OwnerId)).Should().NotBeNull("an archived campaign stays readable");
        (await _repo.AddCombatantAsync(combat, c, OwnerId, new Combatant { Name = "Goblin", MaxHp = 7, CurrentHp = 7 })).Should().Be(0);
        await _repo.EndAsync(combat, c, OwnerId);
        await _repo.DeleteAsync(combat, c, OwnerId);

        await using var db = pg.NewContext();
        (await db.Combats.SingleAsync(Ct)).Status.Should().Be(CombatStatus.Active);
        (await db.Combatants.AnyAsync(Ct)).Should().BeFalse();
    }
}