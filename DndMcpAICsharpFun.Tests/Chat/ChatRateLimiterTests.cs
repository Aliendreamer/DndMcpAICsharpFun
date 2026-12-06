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
    public void TryAcquire_under_limit_returns_true()
    {
        var limiter = new ChatRateLimiter(5, TimeProvider.System);

        for (var i = 0; i < 5; i++)
            limiter.TryAcquire("192.168.1.1").Should().BeTrue();
    }

    [Fact]
    public void TryAcquire_over_limit_returns_false()
    {
        var limiter = new ChatRateLimiter(3, TimeProvider.System);

        limiter.TryAcquire("10.0.0.1").Should().BeTrue();
        limiter.TryAcquire("10.0.0.1").Should().BeTrue();
        limiter.TryAcquire("10.0.0.1").Should().BeTrue();
        limiter.TryAcquire("10.0.0.1").Should().BeFalse();
    }

    [Fact]
    public void TryAcquire_different_ips_have_independent_counters()
    {
        var limiter = new ChatRateLimiter(1, TimeProvider.System);

        limiter.TryAcquire("1.1.1.1").Should().BeTrue();
        limiter.TryAcquire("2.2.2.2").Should().BeTrue();
        limiter.TryAcquire("1.1.1.1").Should().BeFalse();
        limiter.TryAcquire("2.2.2.2").Should().BeFalse();
    }

    [Fact]
    public void TryAcquire_counter_resets_after_window_expires()
    {
        var clock = NewClock();
        var limiter = new ChatRateLimiter(1, clock);

        limiter.TryAcquire("127.0.0.1").Should().BeTrue();
        limiter.TryAcquire("127.0.0.1").Should().BeFalse();

        clock.Advance(TimeSpan.FromMinutes(2));

        limiter.TryAcquire("127.0.0.1").Should().BeTrue();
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

        limiter.TryAcquire("9.9.9.9").Should().BeTrue();
        limiter.TryAcquire("9.9.9.9").Should().BeFalse();

        clock.Advance(TimeSpan.FromMinutes(1));

        limiter.TryAcquire("9.9.9.9").Should().BeTrue();
    }

    private static FakeTimeProvider NewClock() => new(DateTimeOffset.Parse("2026-01-02T03:04:05Z"));


    [Fact]
    public async Task TryAcquire_concurrent_access_admits_exactly_the_limit()
    {
        const int limit = 50;
        const int callers = 200;
        var limiter = new ChatRateLimiter(limit, TimeProvider.System);

        var tasks = Enumerable.Range(0, callers)
            .Select(_ => Task.Run(() => limiter.TryAcquire("10.0.0.99")))
            .ToArray();
        var results = await Task.WhenAll(tasks);

        results.Count(admitted => admitted).Should().Be(limit);
    }
}