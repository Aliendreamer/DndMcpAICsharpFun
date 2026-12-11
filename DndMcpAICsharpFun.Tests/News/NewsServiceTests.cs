using AwesomeAssertions;

using DndMcpAICsharpFun.Features.News;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.News;

public sealed class NewsServiceTests
{
    private sealed class StubHandler : HttpMessageHandler
    {
        public bool Fail { get; set; }
        public int Calls;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref Calls);
            await Task.Delay(50, cancellationToken);
            return Fail
                ? new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError)
                : new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent(NewsFeedParserTests.Sample) };
        }
    }

    private static (NewsService Service, StubHandler Handler, IFusionCache Cache) Build()
    {
        var handler = new StubHandler();
        var services = new ServiceCollection();
        services.AddHttpClient(NewsService.ClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        var http = services.BuildServiceProvider().GetRequiredService<IHttpClientFactory>();
        IFusionCache cache = new FusionCache(new FusionCacheOptions());
        return (new NewsService(http, cache, "https://www.dndbeyond.com/posts.rss", NullLogger<NewsService>.Instance), handler, cache);
    }

    [Fact]
    public async Task A_good_read_returns_items_that_are_not_stale()
    {
        var (service, _, _) = Build();

        var result = await service.GetAsync(TestContext.Current.CancellationToken);

        result.Stale.Should().BeFalse();
        result.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task A_later_failure_returns_the_last_items_marked_stale()
    {
        var (service, handler, cache) = Build();
        await service.GetAsync(TestContext.Current.CancellationToken);
        await cache.RemoveAsync(NewsService.CacheKey, token: TestContext.Current.CancellationToken);
        handler.Fail = true;

        var result = await service.GetAsync(TestContext.Current.CancellationToken);

        result.Stale.Should().BeTrue();
        result.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task A_failure_with_nothing_cached_returns_empty_and_stale()
    {
        var (service, handler, _) = Build();
        handler.Fail = true;

        var result = await service.GetAsync(TestContext.Current.CancellationToken);

        result.Stale.Should().BeTrue();
        result.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task Parallel_calls_read_the_feed_once()
    {
        var (service, handler, _) = Build();

        await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => service.GetAsync(TestContext.Current.CancellationToken)));

        handler.Calls.Should().Be(1);
    }
}