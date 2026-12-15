using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Combat;

[Collection("postgres")]
public sealed class CampaignDeleteCascadesCombatsTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly CombatRepository _combats = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly UserRepository _users = new(new TestDb(pg), TimeProvider.System);
    private readonly TestDb _db = new(pg);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task Deleting_a_campaign_removes_its_combats_and_combatants()
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        var combatId = (await _combats.StartAsync(userId, campaignId, "Fight", DndVersion.Edition2014))!.Value;
        await _combats.AddCombatantAsync(combatId, campaignId, userId,
            new Combatant { Name = "Goblin", MaxHp = 7, CurrentHp = 7 });

        await _campaigns.DeleteAsync(campaignId, userId);

        await using var db = _db.CreateDbContext();
        (await db.Combats.AnyAsync(c => c.CampaignId == campaignId, TestContext.Current.CancellationToken)).Should().BeFalse();
        (await db.Combatants.AnyAsync(x => x.CombatId == combatId, TestContext.Current.CancellationToken)).Should().BeFalse();
    }
}