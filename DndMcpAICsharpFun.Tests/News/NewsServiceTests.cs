using AwesomeAssertions;

using DndMcpAICsharpFun.Features.News;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using NSubstitute;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.News;

public sealed class NewsServiceTests
{
    private sealed class StubHandler : HttpMessageHandler
    {
        public HashSet<string> FailHosts { get; } = [];
        public int Calls;
        public readonly Dictionary<string, int> CallsByHost = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref Calls);
            var host = request.RequestUri!.Host;
            lock (CallsByHost)
            {
                CallsByHost[host] = CallsByHost.GetValueOrDefault(host) + 1;
            }

            await Task.Delay(50, cancellationToken);
            if (FailHosts.Contains(host))
            {
                return new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError);
            }

            var body = host switch
            {
                "www.enworld.org" => NewsFeedParserTests.EnWorldSample,
                "www.belloflostsouls.net" => NewsFeedParserTests.BolsSample,
                "www.polygon.com" => NewsFeedParserTests.AtomSample,
                _ => NewsFeedParserTests.Sample.Replace("www.dndbeyond.com", host, StringComparison.Ordinal),
            };
            return new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent(body) };
        }
    }

    private static (NewsService Service, StubHandler Handler, IFusionCache Cache) Build()
    {
        var handler = new StubHandler();
        var services = new ServiceCollection();
        services.AddHttpClient(NewsService.ClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        var http = services.BuildServiceProvider().GetRequiredService<IHttpClientFactory>();
        IFusionCache cache = new FusionCache(new FusionCacheOptions());
        return (new NewsService(http, cache, NewsSource.Defaults, NullLogger<NewsService>.Instance), handler, cache);
    }

    [Fact]
    public async Task Every_source_is_returned_in_order_and_not_stale()
    {
        var (service, _, _) = Build();

        var all = await service.GetAllAsync(TestContext.Current.CancellationToken);

        all.Select(s => s.Source.Name).Should().Equal(NewsSource.Defaults.Select(s => s.Name));
        all.Should().OnlyContain(s => !s.Stale && s.Items.Count > 0);
    }

    [Fact]
    public async Task One_failing_source_is_empty_and_stale_while_the_others_are_fine()
    {
        var (service, handler, _) = Build();
        handler.FailHosts.Add("www.enworld.org");

        var all = await service.GetAllAsync(TestContext.Current.CancellationToken);

        var broken = all.Single(s => s.Source.Name == "EN World");
        broken.Stale.Should().BeTrue();
        broken.Items.Should().BeEmpty();
        all.Where(s => s != broken).Should().OnlyContain(s => !s.Stale && s.Items.Count > 0);
    }

    [Fact]
    public async Task A_later_failure_returns_that_sources_last_items_marked_stale()
    {
        var (service, handler, cache) = Build();
        await service.GetAllAsync(TestContext.Current.CancellationToken);
        await cache.RemoveAsync($"{NewsService.CacheKeyPrefix}Wargamer", token: TestContext.Current.CancellationToken);
        handler.FailHosts.Add("www.wargamer.com");

        var all = await service.GetAllAsync(TestContext.Current.CancellationToken);

        var wargamer = all.Single(s => s.Source.Name == "Wargamer");
        wargamer.Stale.Should().BeTrue();
        wargamer.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task A_cache_error_outside_the_read_isolates_to_that_source()
    {
        var handler = new StubHandler();
        var services = new ServiceCollection();
        services.AddHttpClient(NewsService.ClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        var http = services.BuildServiceProvider().GetRequiredService<IHttpClientFactory>();
        IFusionCache real = new FusionCache(new FusionCacheOptions());
        var cache = Substitute.For<IFusionCache>();
        cache.GetOrSetAsync<SourceNews>(
                Arg.Any<string>(),
                Arg.Any<Func<FusionCacheFactoryExecutionContext<SourceNews>, CancellationToken, Task<SourceNews>>>(),
                Arg.Any<MaybeValue<SourceNews>>(),
                Arg.Any<FusionCacheEntryOptions?>(),
                Arg.Any<IEnumerable<string>?>(),
                Arg.Any<CancellationToken>())
            .Returns(ci => ((string)ci[0]).EndsWith("Polygon", StringComparison.Ordinal)
                ? ValueTask.FromException<SourceNews>(new InvalidOperationException("cache down"))
                : real.GetOrSetAsync(
                    (string)ci[0],
                    ci.Arg<Func<FusionCacheFactoryExecutionContext<SourceNews>, CancellationToken, Task<SourceNews>>>(),
                    ci.Arg<MaybeValue<SourceNews>>(),
                    ci.Arg<FusionCacheEntryOptions?>(),
                    ci.Arg<IEnumerable<string>?>(),
                    ci.Arg<CancellationToken>()));
        var service = new NewsService(http, cache, NewsSource.Defaults, NullLogger<NewsService>.Instance);

        var all = await service.GetAllAsync(TestContext.Current.CancellationToken);

        var polygon = all.Single(s => s.Source.Name == "Polygon");
        polygon.Stale.Should().BeTrue();
        polygon.Items.Should().BeEmpty();
        all.Where(s => s != polygon).Should().OnlyContain(s => !s.Stale && s.Items.Count > 0);
    }

    [Fact]
    public async Task Parallel_calls_read_each_source_once()
    {
        var (service, handler, _) = Build();

        await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => service.GetAllAsync(TestContext.Current.CancellationToken)));

        handler.Calls.Should().Be(NewsSource.Defaults.Count);
        handler.CallsByHost.Values.Should().OnlyContain(c => c == 1);
    }
}