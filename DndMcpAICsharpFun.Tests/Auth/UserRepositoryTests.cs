using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.Auth;

[Collection("postgres")]
public sealed class UserRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly UserRepository _repo = new(new TestDb(pg), TimeProvider.System);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task EnsureServiceUserAsync_CreatesOnceThenReusesRow()
    {
        var ct = TestContext.Current.CancellationToken;
        (await _repo.FindServiceUserAsync("carol", ct)).Should().BeNull();

        var first = await _repo.EnsureServiceUserAsync("carol", ct);
        var second = await _repo.EnsureServiceUserAsync("carol", ct);

        second.Should().Be(first);
    }
}