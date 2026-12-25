using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Chat;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public class ChatRateLimiterTests
{
    [Fact]
    public void Each_user_has_their_own_counter()
    {
        var limiter = new ChatRateLimiter(1, TimeProvider.System);

        limiter.TryAcquire(1).Should().BeTrue();
        limiter.TryAcquire(2).Should().BeTrue();
        limiter.TryAcquire(null).Should().BeTrue();
        limiter.TryAcquire(1).Should().BeFalse();
        limiter.TryAcquire(2).Should().BeFalse();
        limiter.TryAcquire(null).Should().BeFalse();
    }

    [Fact]
    public void RateLimiter_ResolvedFromDi_UsesRegisteredTimeProvider()
    {
        var clock = NewClock();
        var services = new ServiceCollection();
        services.AddSingleton<TimeProvider>(clock);
        services.AddDatabase(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["RateLimit:MessagesPerMinute"] = "1" }).Build());
        using var provider = services.BuildServiceProvider();
        var limiter = provider.GetRequiredService<ChatRateLimiter>();

        limiter.TryAcquire(9).Should().BeTrue();
        limiter.TryAcquire(9).Should().BeFalse();

        clock.Advance(TimeSpan.FromMinutes(1));

        limiter.TryAcquire(9).Should().BeTrue();
    }

    private static FakeTimeProvider NewClock() => new(DateTimeOffset.Parse("2026-01-02T03:04:05Z"));


    [Fact]
    public async Task TryAcquire_concurrent_access_admits_exactly_the_limit()
    {
        const int limit = 50;
        const int callers = 200;
        var limiter = new ChatRateLimiter(limit, TimeProvider.System);

        var tasks = Enumerable.Range(0, callers)
            .Select(_ => Task.Run(() => limiter.TryAcquire(99)))
            .ToArray();
        var results = await Task.WhenAll(tasks);

        results.Count(admitted => admitted).Should().Be(limit);
    }
}