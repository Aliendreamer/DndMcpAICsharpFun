using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.Auth;

[Collection("postgres")]
public sealed class UserRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly UserRepository _repo = new(new TestDb(pg));

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task CreateAsync_ReturnsNewUserId_MatchingStoredRecord()
    {
        var id = await _repo.CreateAsync("alice", TestContext.Current.CancellationToken);

        var stored = await _repo.FindByUsernameAsync("alice");
        stored.Should().NotBeNull();
        id.Should().Be(stored!.Id);
    }

    [Fact]
    public async Task CreateAsync_ReturnsDistinctIdsForDistinctUsers()
    {
        var first = await _repo.CreateAsync("alice", TestContext.Current.CancellationToken);
        var second = await _repo.CreateAsync("bob", TestContext.Current.CancellationToken);

        second.Should().NotBe(first);
    }

    [Fact]
    public async Task ExistsAsync_ReflectsCreatedUsers()
    {
        (await _repo.ExistsAsync("carol")).Should().BeFalse();
        await _repo.CreateAsync("carol", TestContext.Current.CancellationToken);
        (await _repo.ExistsAsync("carol")).Should().BeTrue();
    }
}