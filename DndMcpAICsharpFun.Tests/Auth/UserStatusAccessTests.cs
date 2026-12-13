using System.Security.Claims;

using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Auth;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Auth;

[Collection("postgres")]
public sealed class UserStatusAccessTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly UserRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private UserStatusCache _cache = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _cache = new UserStatusCache(_repo, new FusionCache(new FusionCacheOptions()));
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task IsActive_TrueForActive_FalseForDisabledDeletedAndMissing()
    {
        var active = await _repo.CreateLinkedAsync("s1", "a", null, Ct);
        var disabled = await _repo.CreateLinkedAsync("s2", "b", null, Ct);
        var deleted = await _repo.CreateLinkedAsync("s3", "c", null, Ct);
        await _repo.SetStatusAsync(disabled, UserStatus.Disabled, null, null, Ct);
        await _repo.SetStatusAsync(deleted, UserStatus.Deleted, null, null, Ct);

        (await _cache.IsActiveAsync(active, Ct)).Should().BeTrue();
        (await _cache.IsActiveAsync(disabled, Ct)).Should().BeFalse();
        (await _cache.IsActiveAsync(deleted, Ct)).Should().BeFalse();
        (await _cache.IsActiveAsync(424242, Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task Evict_MakesStatusChangeVisibleAtOnce()
    {
        var id = await _repo.CreateLinkedAsync("s1", "a", null, Ct);
        (await _cache.IsActiveAsync(id, Ct)).Should().BeTrue();

        await _repo.SetStatusAsync(id, UserStatus.Disabled, null, null, Ct);
        (await _cache.IsActiveAsync(id, Ct)).Should().BeTrue("the answer is cached for a minute");

        _cache.Evict(id);

        (await _cache.IsActiveAsync(id, Ct)).Should().BeFalse();
    }

    [Theory]
    [InlineData(UserStatus.Active, true)]
    [InlineData(UserStatus.Disabled, false)]
    [InlineData(UserStatus.Deleted, false)]
    public async Task Revalidation_FollowsStatus(UserStatus status, bool expected)
    {
        var id = await _repo.CreateLinkedAsync("s1", "a", null, Ct);
        await _repo.SetStatusAsync(id, status, null, null, Ct);
        var provider = Provider();

        var state = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, id.ToString())], "Cookies")));

        (await provider.Validate(state, Ct)).Should().Be(expected);
    }

    [Fact]
    public async Task Revalidation_AnonymousStaysValid_AndBadIdIsInvalid()
    {
        var provider = Provider();

        (await provider.Validate(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())), Ct)).Should().BeTrue();
        (await provider.Validate(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "not-a-number")], "Cookies"))), Ct)).Should().BeFalse();
    }

    private ExposedProvider Provider()
    {
        var services = new ServiceCollection();
        services.AddSingleton(_cache);
        return new ExposedProvider(services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>());
    }

    private sealed class ExposedProvider(IServiceScopeFactory scopes)
        : UserStatusRevalidatingStateProvider(NullLoggerFactory.Instance, scopes)
    {
        public Task<bool> Validate(AuthenticationState state, CancellationToken ct) => ValidateAuthenticationStateAsync(state, ct);
    }
}