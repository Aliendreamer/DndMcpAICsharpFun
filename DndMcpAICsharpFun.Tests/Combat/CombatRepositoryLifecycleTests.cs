using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Combat;

[Collection("postgres")]
public sealed class CombatRepositoryLifecycleTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly CombatRepository _repo = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly UserRepository _users = new(new TestDb(pg), TimeProvider.System);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<(long userId, long campaignId)> SeedAsync()
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        return (userId, campaignId);
    }

    [Fact]
    public async Task StartAsync_lets_a_failure_other_than_the_start_race_propagate()
    {
        var (userId, campaignId) = await SeedAsync();
        using var _ = pg.Session.RunAsUser(userId);

        // A null name is a NOT NULL violation, not a lost race: it must not look like "a fight is already running".
        var act = async () => await _repo.StartAsync(userId, campaignId, null!, DndVersion.Edition2014);

        await act.Should().ThrowAsync<DbUpdateException>();
    }

    [Fact]
    public async Task Concurrent_starts_leave_one_active_combat_and_the_rest_get_null()
    {
        var (userId, campaignId) = await SeedAsync();
        using var _ = pg.Session.RunAsUser(userId);

        var results = await Task.WhenAll(Enumerable.Range(0, 6)
            .Select(i => _repo.StartAsync(userId, campaignId, $"Race {i}", DndVersion.Edition2014)));

        results.Count(r => r is not null).Should().Be(1);
        await using var db = pg.NewContext();
        (await db.Combats.CountAsync(c => c.Status == CombatStatus.Active, TestContext.Current.CancellationToken)).Should().Be(1);
    }
}