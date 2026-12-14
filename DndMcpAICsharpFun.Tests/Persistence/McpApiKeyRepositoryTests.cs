using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Mcp;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Persistence;

[Collection("postgres")]
public sealed class McpApiKeyRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly FakeTimeProvider _clock = new(DateTimeOffset.Parse("2026-01-02T03:04:05Z"));
    private McpApiKeyRepository _repo = null!;
    private long _userA;
    private long _userB;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _repo = new McpApiKeyRepository(new TestDb(pg), _clock, pg.Session);
        var users = new UserRepository(new TestDb(pg), TimeProvider.System);
        _userA = await users.CreateAsync("alice");
        _userB = await users.CreateAsync("bob");
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task CreateAsync_ReturnsPlaintext_StoresOnlyHash()
    {
        using var asA = pg.Session.RunAsUser(_userA);
        var (key, plaintext) = await _repo.CreateAsync(_userA, "laptop");

        plaintext.Should().StartWith("dndmcp_");
        key.KeyHash.Should().Be(McpApiKeyRepository.Hash(plaintext));
        key.KeyHash.Should().NotContain(plaintext);
        key.Prefix.Should().Be(plaintext[..12]);

        await using var db = pg.NewContext();
        var stored = await db.McpApiKeys.SingleAsync(TestContext.Current.CancellationToken);
        stored.KeyHash.Should().Be(McpApiKeyRepository.Hash(plaintext));
        stored.Name.Should().Be("laptop");
        stored.UserId.Should().Be(_userA);
        (stored.KeyHash + stored.Prefix + stored.Name).Should().NotContain(plaintext);
    }

    [Fact]
    public async Task FindActiveByPlaintextAsync_FindsKey_ThenNullAfterRevoke()
    {
        using var asA = pg.Session.RunAsUser(_userA);
        var (key, plaintext) = await _repo.CreateAsync(_userA, "k");

        (await _repo.FindActiveByPlaintextAsync(plaintext))!.Id.Should().Be(key.Id);

        (await _repo.RevokeAsync(key.Id, _userA)).Should().BeTrue();
        (await _repo.FindActiveByPlaintextAsync(plaintext)).Should().BeNull();
        (await _repo.RevokeAsync(key.Id, _userA)).Should().BeFalse();
    }

    [Fact]
    public async Task RevokeAsync_OtherUser_ReturnsFalse_KeyStaysActive()
    {
        using var asA = pg.Session.RunAsUser(_userA);
        var (key, plaintext) = await _repo.CreateAsync(_userA, "k");

        using (pg.Session.RunAsUser(_userB))
            (await _repo.RevokeAsync(key.Id, _userB)).Should().BeFalse();

        (await _repo.FindActiveByPlaintextAsync(plaintext)).Should().NotBeNull();
    }

    [Fact]
    public async Task ListAsync_OnlyOwnKeys_NewestFirst_IncludesRevoked()
    {
        using var asA = pg.Session.RunAsUser(_userA);
        var (first, _) = await _repo.CreateAsync(_userA, "first");
        using (pg.Session.RunAsUser(_userB))
            await _repo.CreateAsync(_userB, "other");
        var (second, _) = await _repo.CreateAsync(_userA, "second");
        await _repo.RevokeAsync(first.Id, _userA);

        var list = await _repo.ListAsync(_userA);

        list.Select(k => k.Name).Should().Equal("second", "first");
        list.Single(k => k.Id == first.Id).RevokedAt.Should().NotBeNull();
        second.RevokedAt.Should().BeNull();
    }

    [Fact]
    public async Task TouchAsync_TwiceWithinAMinute_WritesOnce()
    {
        using var asA = pg.Session.RunAsUser(_userA);
        var (key, _) = await _repo.CreateAsync(_userA, "k");

        await _repo.TouchAsync(key.Id);
        var first = (await _repo.ListAsync(_userA)).Single().LastUsedAt;
        first.Should().NotBeNull();

        await Task.Delay(20, TestContext.Current.CancellationToken);
        await _repo.TouchAsync(key.Id);
        var second = (await _repo.ListAsync(_userA)).Single().LastUsedAt;

        second.Should().Be(first);
    }

    [Fact]
    public async Task TouchAsync_WhenOlderThanAMinute_Updates()
    {
        using var asA = pg.Session.RunAsUser(_userA);
        var (key, _) = await _repo.CreateAsync(_userA, "k");
        await using (var db = pg.NewContext())
        {
            var stale = _clock.GetUtcNow().AddMinutes(-5);
            await db.McpApiKeys.Where(k => k.Id == key.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(k => k.LastUsedAt, stale), TestContext.Current.CancellationToken);
        }

        await _repo.TouchAsync(key.Id);

        (await _repo.ListAsync(_userA)).Single().LastUsedAt!.Value.Should().Be(_clock.GetUtcNow());
    }

    [Fact]
    public async Task Touch_WithinInterval_DoesNotRewrite()
    {
        using var asA = pg.Session.RunAsUser(_userA);
        var (key, _) = await _repo.CreateAsync(_userA, "k");
        await _repo.TouchAsync(key.Id);
        var first = _clock.GetUtcNow();

        _clock.Advance(McpApiKeyRepository.TouchInterval - TimeSpan.FromSeconds(1));
        await _repo.TouchAsync(key.Id);

        (await _repo.ListAsync(_userA)).Single().LastUsedAt.Should().Be(first);
    }

    [Fact]
    public async Task Touch_AtExactlyInterval_Rewrites()
    {
        using var asA = pg.Session.RunAsUser(_userA);
        var (key, _) = await _repo.CreateAsync(_userA, "k");
        await _repo.TouchAsync(key.Id);

        _clock.Advance(McpApiKeyRepository.TouchInterval);
        await _repo.TouchAsync(key.Id);

        (await _repo.ListAsync(_userA)).Single().LastUsedAt.Should().Be(_clock.GetUtcNow());
    }

    [Fact]
    public async Task CreateKey_CreatedAtIsClockNow()
    {
        using var asA = pg.Session.RunAsUser(_userA);
        var (key, _) = await _repo.CreateAsync(_userA, "k");

        key.CreatedAt.Should().Be(_clock.GetUtcNow());
        (await _repo.ListAsync(_userA)).Single().CreatedAt.Should().Be(_clock.GetUtcNow());
    }

    [Fact]
    public async Task RevokeKey_RevokedAtIsClockNow()
    {
        using var asA = pg.Session.RunAsUser(_userA);
        var (key, _) = await _repo.CreateAsync(_userA, "k");
        _clock.Advance(TimeSpan.FromHours(2));

        await _repo.RevokeAsync(key.Id, _userA);

        (await _repo.ListAsync(_userA)).Single().RevokedAt.Should().Be(_clock.GetUtcNow());
    }
}