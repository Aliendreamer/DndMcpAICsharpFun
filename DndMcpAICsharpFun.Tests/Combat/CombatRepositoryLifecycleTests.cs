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
    public async Task Start_creates_active_combat_at_round_one()
    {
        var (userId, campaignId) = await SeedAsync();
        using var _ = pg.Session.RunAsUser(userId);

        var id = await _repo.StartAsync(userId, campaignId, "Goblins", DndVersion.Edition2014);

        id.Should().NotBeNull();
        var active = await _repo.GetActiveAsync(campaignId, userId);
        active.Should().NotBeNull();
        active!.Id.Should().Be(id!.Value);
        active.Status.Should().Be(CombatStatus.Active);
        active.Round.Should().Be(1);
        active.Name.Should().Be("Goblins");
    }

    [Fact]
    public async Task Start_rejects_a_second_active_combat()
    {
        var (userId, campaignId) = await SeedAsync();
        using var _ = pg.Session.RunAsUser(userId);
        await _repo.StartAsync(userId, campaignId, "First", DndVersion.Edition2014);

        var second = await _repo.StartAsync(userId, campaignId, "Second", DndVersion.Edition2014);

        second.Should().BeNull();
        (await _repo.GetHistoryAsync(campaignId, userId)).Should().BeEmpty(); // none ended
    }

    [Fact]
    public async Task End_moves_combat_to_history_and_clears_active()
    {
        var (userId, campaignId) = await SeedAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var id = await _repo.StartAsync(userId, campaignId, "Fight", DndVersion.Edition2014);

        await _repo.EndAsync(id!.Value, campaignId, userId);

        (await _repo.GetActiveAsync(campaignId, userId)).Should().BeNull();
        var history = await _repo.GetHistoryAsync(campaignId, userId);
        history.Should().ContainSingle(c => c.Id == id.Value && c.Status == CombatStatus.Ended);
    }

    [Fact]
    public async Task Start_allows_a_new_combat_after_the_previous_one_ended()
    {
        var (userId, campaignId) = await SeedAsync();
        using var _ = pg.Session.RunAsUser(userId);
        var first = await _repo.StartAsync(userId, campaignId, "First", DndVersion.Edition2014);
        await _repo.EndAsync(first!.Value, campaignId, userId);

        var second = await _repo.StartAsync(userId, campaignId, "Second", DndVersion.Edition2014);

        second.Should().NotBeNull();
        (await _repo.GetActiveAsync(campaignId, userId))!.Name.Should().Be("Second");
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

    [Fact]
    public async Task Database_rejects_a_second_active_combat_for_the_same_campaign()
    {
        var (userId, campaignId) = await SeedAsync();
        using var _ = pg.Session.RunAsUser(userId);
        await _repo.StartAsync(userId, campaignId, "First", DndVersion.Edition2014);

        // Bypass StartAsync's pre-check and insert a second Active combat directly:
        // the partial-unique index must reject it.
        await using var db = new TestDb(pg).CreateDbContext();
        db.Combats.Add(new DndMcpAICsharpFun.Features.Combat.Combat
        {
            CampaignId = campaignId,
            UserId = userId,
            Name = "Direct",
            Edition = DndVersion.Edition2014,
            Status = CombatStatus.Active,
            Round = 1,
            CreatedAt = DateTime.UtcNow,
        });

        var act = async () => await db.SaveChangesAsync();
        await act.Should().ThrowAsync<DbUpdateException>();
    }
}