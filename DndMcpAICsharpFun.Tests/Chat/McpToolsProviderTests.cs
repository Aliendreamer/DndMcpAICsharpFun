using System.Net;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Infrastructure.Http;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class McpToolsProviderTests
{
    private static IOptions<McpClientOptions> Options() =>
        Microsoft.Extensions.Options.Options.Create(
            new McpClientOptions { Url = "http://localhost/mcp", ApiKey = "test-key" });

    [Fact]
    public async Task FirstCallFails_ReturnsEmptyTools_DoesNotThrow()
    {
        var provider = new McpToolsProvider(
            Options(),
            NullLogger<McpToolsProvider>.Instance,
            NoFactory,
            connect: _ => Task.FromException<(IAsyncDisposable?, IReadOnlyList<AITool>)>(
                new InvalidOperationException("connection refused")));

        var tools = await provider.GetToolsAsync(TestContext.Current.CancellationToken);

        Assert.Empty(tools);
    }

    private static readonly IHttpClientFactory NoFactory = Substitute.For<IHttpClientFactory>();

    [Fact]
    public async Task Connect_failure_returns_no_tools_and_retries_next_turn()
    {
        var callCount = 0;
        var expectedTools = new List<AITool> { AIFunctionFactory.Create(() => "ok", name: "dummy_tool") };
        var provider = new McpToolsProvider(
            Options(),
            NullLogger<McpToolsProvider>.Instance,
            NoFactory,
            connect: _ =>
            {
                callCount++;
                if (callCount == 1)
                {
                    return Task.FromException<(IAsyncDisposable?, IReadOnlyList<AITool>)>(
                        new InvalidOperationException("connection refused"));
                }
                return Task.FromResult<(IAsyncDisposable?, IReadOnlyList<AITool>)>((null, expectedTools));
            });

        var first = await provider.GetToolsAsync(TestContext.Current.CancellationToken);
        var second = await provider.GetToolsAsync(TestContext.Current.CancellationToken);

        first.Should().BeEmpty();
        second.Should().BeSameAs(expectedTools);
        callCount.Should().Be(2);
    }

    /// <summary>Manual clock for the breaker: Polly takes the TimeProvider registered in DI.</summary>
    private sealed class ManualTime : TimeProvider
    {
        private DateTimeOffset _now = DateTimeOffset.UtcNow;
        private long _ticks;
        public override DateTimeOffset GetUtcNow() => _now;
        public override long GetTimestamp() => Interlocked.Read(ref _ticks);
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public void Advance(TimeSpan by)
        {
            _now += by;
            Interlocked.Add(ref _ticks, by.Ticks);
        }
    }

    private sealed class Switchable : HttpMessageHandler
    {
        public int Calls;
        public HttpStatusCode Status = HttpStatusCode.InternalServerError;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Interlocked.Increment(ref Calls);
            return Task.FromResult(new HttpResponseMessage(Status));
        }
    }

    /// <summary>A provider whose connect step calls the real "mcp-loopback" resilient client, like the MCP transport does.</summary>
    private static (McpToolsProvider Provider, Switchable Server, ManualTime Clock) BuildWithBreaker(List<AITool> tools)
    {
        var server = new Switchable();
        var clock = new ManualTime();
        var services = new ServiceCollection();
        services.AddLogging();
        services.Configure<ResilienceOptions>(o =>
        {
            o.MaxRetryAttempts = 0;
            o.MinimumThroughput = 2;
            o.BreakSeconds = 1;
        });
        services.AddSingleton<TimeProvider>(clock);
        services.AddHttpClient("mcp-loopback").ConfigurePrimaryHttpMessageHandler(() => server).AddDndResilience(null);
        var factory = services.BuildServiceProvider().GetRequiredService<IHttpClientFactory>();
        var provider = new McpToolsProvider(
            Options(),
            NullLogger<McpToolsProvider>.Instance,
            factory,
            connect: async ct =>
            {
                using var http = factory.CreateClient("mcp-loopback");
                (await http.PostAsync("http://localhost/mcp", new StringContent("{}"), ct)).EnsureSuccessStatusCode();
                return (null, tools);
            });
        return (provider, server, clock);
    }

    [Fact]
    public async Task Open_breaker_returns_no_tools_immediately()
    {
        var (provider, server, _) = BuildWithBreaker([]);
        var ct = TestContext.Current.CancellationToken;

        await provider.GetToolsAsync(ct);
        await provider.GetToolsAsync(ct); // two failures: the breaker opens
        var callsWhenOpen = server.Calls;
        var tools = await provider.GetToolsAsync(ct);

        tools.Should().BeEmpty();
        server.Calls.Should().Be(callsWhenOpen, "an open breaker must not reach the server");
    }

    [Fact]
    public async Task Tools_return_after_breaker_closes()
    {
        var expectedTools = new List<AITool> { AIFunctionFactory.Create(() => "ok", name: "dummy_tool") };
        var (provider, server, clock) = BuildWithBreaker(expectedTools);
        var ct = TestContext.Current.CancellationToken;
        await provider.GetToolsAsync(ct);
        await provider.GetToolsAsync(ct);
        (await provider.GetToolsAsync(ct)).Should().BeEmpty();

        server.Status = HttpStatusCode.OK;
        clock.Advance(TimeSpan.FromSeconds(2)); // past BreakSeconds: the next call is the half-open probe
        var tools = await provider.GetToolsAsync(ct);

        tools.Should().BeSameAs(expectedTools);
    }

    [Fact]
    public async Task AfterSuccess_SubsequentCalls_ReturnCachedTools_WithoutReconnecting()
    {
        var callCount = 0;
        var expectedTools = new List<AITool> { AIFunctionFactory.Create(() => "ok", name: "dummy_tool") };
        var provider = new McpToolsProvider(
            Options(),
            NullLogger<McpToolsProvider>.Instance,
            NoFactory,
            connect: _ =>
            {
                callCount++;
                return Task.FromResult<(IAsyncDisposable?, IReadOnlyList<AITool>)>((null, expectedTools));
            });

        var first = await provider.GetToolsAsync(TestContext.Current.CancellationToken);
        var second = await provider.GetToolsAsync(TestContext.Current.CancellationToken);

        Assert.Same(expectedTools, first);
        Assert.Same(first, second);
        Assert.Equal(1, callCount);
    }
}