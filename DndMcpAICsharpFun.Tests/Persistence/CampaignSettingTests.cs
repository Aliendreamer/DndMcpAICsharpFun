using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Tests.Persistence;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

[Collection("postgres")]
public sealed class CampaignSettingTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly CampaignRepository _repo = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task SetSettingAsync_updates_owned_campaign_and_ignores_foreign()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.CreateAsync(1, "C", "d");
        await _repo.SetSettingAsync(id, 1, "Eberron");
        (await _repo.GetByIdAsync(id, 1))!.Setting.Should().Be("Eberron");

        await _repo.SetSettingAsync(id, userId: 2, "Ravenloft"); // foreign — no-op
        (await _repo.GetByIdAsync(id, 1))!.Setting.Should().Be("Eberron");
    }
}