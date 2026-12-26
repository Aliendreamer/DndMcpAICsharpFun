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
    public async Task The_rounds_of_a_fight_are_read_by_the_DMs_and_never_by_a_player_or_viewer()
    {
        var (c, combat) = await SeedFightAsync();
        var json = FightLineJson.Write([new FightLine(1, 1, FightLineKind.Text, null, null, Text: "12 left", DmOnly: true)]);
        await using (var db = pg.NewContext())
            await db.Combats.Where(x => x.Id == combat).ExecuteUpdateAsync(s => s.SetProperty(x => x.LinesJson, json), Ct);

        foreach (var (user, reads) in new[]
                 { (OwnerId, 1), (CoDmId, 1), (PlayerId, 0), (ViewerId, 0), (StrangerId, 0) })
        {
            using var _ = pg.Session.RunAsUser(user);
            (await _repo.GetLinesAsync(combat, c, user)).Should().HaveCount(reads);
            // The database says the same, whatever the code asks first.
            await using var asUser = new TestDb(pg).CreateDbContext();
            (await asUser.Combats.CountAsync(x => x.LinesJson != null, Ct)).Should().Be(reads);
        }
    }

    [Fact]
    public async Task The_DMs_run_combats_of_a_live_campaign_and_nobody_else_sees_or_changes_them()
    {
        var (c, combat) = await SeedFightAsync();

        foreach (var user in new[] { PlayerId, ViewerId, StrangerId })
        {
            using var asOther = pg.Session.RunAsUser(user);
            (await _repo.GetByIdAsync(combat, c, user)).Should().BeNull();
            (await _repo.GetCombatantsAsync(combat, c, user)).Should().BeEmpty();
            (await _repo.GetHistoryAsync(c, user)).Should().BeEmpty();
            (await _repo.StartAsync(user, c, "Mine", DndVersion.Edition2014)).Should().BeNull();
            (await _repo.AddCombatantAsync(combat, c, user, new Combatant { Name = "Imp", MaxHp = 5, CurrentHp = 5 })).Should().Be(0);
            await _repo.EndAsync(combat, c, user);
        }

        await using (var db = pg.NewContext())
        {
            (await db.Combats.SingleAsync(Ct)).Status.Should().Be(CombatStatus.Active);
            (await db.Combatants.AnyAsync(Ct)).Should().BeFalse();
        }

        using (pg.Session.RunAsUser(CoDmId))
        {
            (await _repo.GetByIdAsync(combat, c, CoDmId))!.Status.Should().Be(CombatStatus.Active);
            var goblin = await _repo.AddCombatantAsync(combat, c, CoDmId, new Combatant { Name = "Goblin", MaxHp = 7, CurrentHp = 7 });
            goblin.Should().BeGreaterThan(0);
            (await _repo.GetCombatantsAsync(combat, c, CoDmId)).Should().ContainSingle();

            await _repo.EndAsync(combat, c, CoDmId);

            (await _repo.GetHistoryAsync(c, CoDmId)).Should().ContainSingle();
        }

        var (old, shut) = await SeedFightAsync(archived: true);
        using var _ = pg.Session.RunAsUser(OwnerId);

        (await _repo.GetByIdAsync(shut, old, OwnerId)).Should().NotBeNull("an archived campaign stays readable");
        (await _repo.AddCombatantAsync(shut, old, OwnerId, new Combatant { Name = "Goblin", MaxHp = 7, CurrentHp = 7 })).Should().Be(0);
        await _repo.EndAsync(shut, old, OwnerId);

        await using var after = pg.NewContext();
        (await after.Combats.SingleAsync(x => x.Id == shut, Ct)).Status.Should().Be(CombatStatus.Active);
        (await after.Combatants.AnyAsync(x => x.CombatId == shut, Ct)).Should().BeFalse();
    }
}