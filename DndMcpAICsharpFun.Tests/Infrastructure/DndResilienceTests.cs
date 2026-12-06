using System.Net;

using DndMcpAICsharpFun.Infrastructure.Http;

using FluentAssertions;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using Polly.CircuitBreaker;
using Polly.Timeout;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Infrastructure;

public class DndResilienceTests
{
    private const string ClientName = "test-client";

    private sealed class Scripted(Func<int, HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> script) : HttpMessageHandler
    {
        private int _calls;
        public int Calls => _calls;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            script(Interlocked.Increment(ref _calls), request, ct);
    }

    private sealed class LogCapture : ILoggerProvider
    {
        public List<(string Category, LogLevel Level, string Message)> Entries { get; } = [];
        public ILogger CreateLogger(string categoryName) => new L(this, categoryName);
        public void Dispose() { }

        private sealed class L(LogCapture owner, string category) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => true;
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
                Func<TState, Exception?, string> formatter)
            {
                lock (owner.Entries) owner.Entries.Add((category, logLevel, formatter(state, exception)));
            }
        }
    }

    private static HttpResponseMessage Status(HttpStatusCode code) => new(code);

    private static HttpClient Build(Scripted handler, TimeSpan? perTry = null, Action<ResilienceOptions>? configure = null,
        LogCapture? logs = null)
    {
        var services = new ServiceCollection();
        services.AddLogging(b =>
        {
            if (logs is not null) b.AddProvider(logs);
        });
        services.Configure<ResilienceOptions>(o =>
        {
            o.BaseDelayMilliseconds = 0;
            configure?.Invoke(o);
        });
        services.AddHttpClient(ClientName)
            .ConfigurePrimaryHttpMessageHandler(() => handler)
            .AddDndResilience(perTry);
        return services.BuildServiceProvider().GetRequiredService<IHttpClientFactory>().CreateClient(ClientName);
    }

    private static Task<HttpResponseMessage> Respond(HttpResponseMessage r) => Task.FromResult(r);

    [Fact]
    public async Task Retries_500_then_succeeds()
    {
        var handler = new Scripted((n, _, _) => Respond(Status(n == 1 ? HttpStatusCode.InternalServerError : HttpStatusCode.OK)));
        var client = Build(handler);

        var response = await client.GetAsync("http://x/a", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        handler.Calls.Should().Be(2);
    }

    [Fact]
    public async Task Gives_up_after_three_tries()
    {
        var handler = new Scripted((_, _, _) => Respond(Status(HttpStatusCode.ServiceUnavailable)));
        var client = Build(handler);

        var response = await client.GetAsync("http://x/a", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
        handler.Calls.Should().Be(3);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.NotFound)]
    public async Task Does_not_retry_400_or_404(HttpStatusCode code)
    {
        var handler = new Scripted((_, _, _) => Respond(Status(code)));
        var client = Build(handler);

        var response = await client.GetAsync("http://x/a", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(code);
        handler.Calls.Should().Be(1);
    }

    [Fact]
    public async Task Retries_connection_error()
    {
        var handler = new Scripted((n, _, _) =>
            n == 1 ? throw new HttpRequestException("connection refused") : Respond(Status(HttpStatusCode.OK)));
        var client = Build(handler);

        var response = await client.GetAsync("http://x/a", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        handler.Calls.Should().Be(2);
    }

    [Fact]
    public async Task Post_body_is_resent_on_retry()
    {
        var bodies = new List<string>();
        var handler = new Scripted(async (n, req, ct) =>
        {
            bodies.Add(await req.Content!.ReadAsStringAsync(ct));
            return Status(n == 1 ? HttpStatusCode.BadGateway : HttpStatusCode.OK);
        });
        var client = Build(handler);

        var response = await client.PostAsync("http://x/a", new StringContent("{\"q\":1}"), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        bodies.Should().Equal("{\"q\":1}", "{\"q\":1}");
    }

    [Fact]
    public async Task Breaker_opens_after_half_of_five_fail_and_gives_503()
    {
        var handler = new Scripted((_, _, _) => Respond(Status(HttpStatusCode.InternalServerError)));
        var client = Build(handler, configure: o => o.MaxRetryAttempts = 0);

        for (var i = 0; i < 5; i++)
            (await client.GetAsync("http://x/a", TestContext.Current.CancellationToken)).StatusCode
                .Should().Be(HttpStatusCode.InternalServerError);
        var callsBefore = handler.Calls;

        var act = () => client.GetAsync("http://x/a", TestContext.Current.CancellationToken);

        var thrown = await act.Should().ThrowAsync<HttpRequestException>();
        thrown.Which.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
        thrown.Which.InnerException.Should().BeOfType<BrokenCircuitException>();
        handler.Calls.Should().Be(callsBefore);
    }

    [Fact]
    public async Task Breaker_counts_per_try_timeouts()
    {
        var handler = new Scripted(async (_, _, ct) =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, ct);
            return Status(HttpStatusCode.OK);
        });
        var client = Build(handler, perTry: TimeSpan.FromMilliseconds(50), configure: o => o.MaxRetryAttempts = 0);

        for (var i = 0; i < 5; i++)
        {
            var timedOut = () => client.GetAsync("http://x/a", TestContext.Current.CancellationToken);
            await timedOut.Should().ThrowAsync<TimeoutRejectedException>();
        }
        var callsBefore = handler.Calls;

        var act = () => client.GetAsync("http://x/a", TestContext.Current.CancellationToken);

        var thrown = await act.Should().ThrowAsync<HttpRequestException>();
        thrown.Which.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
        handler.Calls.Should().Be(callsBefore, "the open breaker rejects without reaching the handler");
    }

    [Fact]
    public async Task Per_try_timeout_is_not_retried()
    {
        var handler = new Scripted(async (_, _, ct) =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, ct);
            return Status(HttpStatusCode.OK);
        });
        var client = Build(handler, perTry: TimeSpan.FromMilliseconds(200));

        var act = () => client.GetAsync("http://x/a", TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<TimeoutRejectedException>();
        handler.Calls.Should().Be(1);
    }

    [Fact]
    public async Task Timeout_surfaces_as_TimeoutRejectedException()
    {
        var handler = new Scripted(async (_, _, ct) =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, ct);
            return Status(HttpStatusCode.OK);
        });
        var client = Build(handler, perTry: TimeSpan.FromMilliseconds(100), configure: o => o.MaxRetryAttempts = 0);

        var act = () => client.GetAsync("http://x/a", TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<TimeoutRejectedException>();
    }

    [Fact]
    public async Task Caller_cancellation_is_not_retried()
    {
        using var cts = new CancellationTokenSource();
        var handler = new Scripted(async (_, _, ct) =>
        {
            await cts.CancelAsync();
            await Task.Delay(Timeout.InfiniteTimeSpan, ct);
            return Status(HttpStatusCode.OK);
        });
        var client = Build(handler, perTry: TimeSpan.FromSeconds(30));

        var act = () => client.GetAsync("http://x/a", cts.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
        handler.Calls.Should().Be(1);
    }

    [Fact]
    public async Task Logs_warning_per_retry_without_query()
    {
        var logs = new LogCapture();
        var handler = new Scripted((_, _, _) => Respond(Status(HttpStatusCode.InternalServerError)));
        var client = Build(handler, logs: logs);

        await client.GetAsync("http://x/a?token=SECRETVALUE", TestContext.Current.CancellationToken);

        var warnings = logs.Entries
            .Where(e => e.Category == "DndMcpAICsharpFun.Infrastructure.Http.Resilience" && e.Level == LogLevel.Warning).ToList();
        warnings.Should().HaveCount(2);
        warnings.Should().OnlyContain(w => w.Message.Contains(ClientName) && w.Message.Contains("500"));
        logs.Entries.Should().NotContain(e => e.Message.Contains("SECRETVALUE") || e.Message.Contains("token="));
    }

    [Fact]
    public async Task Logs_warning_when_breaker_opens()
    {
        var logs = new LogCapture();
        var handler = new Scripted((_, _, _) => Respond(Status(HttpStatusCode.InternalServerError)));
        var client = Build(handler, configure: o => o.MaxRetryAttempts = 0, logs: logs);

        for (var i = 0; i < 5; i++)
            await client.GetAsync("http://x/a?token=SECRETVALUE", TestContext.Current.CancellationToken);

        var opened = logs.Entries
            .Where(e => e.Category == "DndMcpAICsharpFun.Infrastructure.Http.Resilience" && e.Level == LogLevel.Warning
                && e.Message.Contains("circuit opened"))
            .ToList();
        opened.Should().ContainSingle().Which.Message.Should().Contain(ClientName).And.NotContain("SECRETVALUE");
    }

    [Fact]
    public async Task Caller_cancellation_is_not_counted_by_breaker()
    {
        CancellationTokenSource? current = null;
        var handler = new Scripted(async (_, _, ct) =>
        {
            if (current is { } cts)
            {
                await cts.CancelAsync();
                await Task.Delay(Timeout.InfiniteTimeSpan, ct);
            }
            return Status(HttpStatusCode.OK);
        });
        var client = Build(handler, configure: o => o.MaxRetryAttempts = 0);

        for (var i = 0; i < 5; i++)
        {
            using var cts = current = new CancellationTokenSource();
            var act = () => client.GetAsync("http://x/a", cts.Token);
            await act.Should().ThrowAsync<OperationCanceledException>();
        }
        handler.Calls.Should().Be(5);
        current = null;

        var response = await client.GetAsync("http://x/a", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        handler.Calls.Should().Be(6);
    }

    [Fact]
    public void Defaults_apply_without_config()
    {
        var services = new ServiceCollection();
        services.AddOptions<ResilienceOptions>();
        var options = services.BuildServiceProvider().GetRequiredService<IOptions<ResilienceOptions>>().Value;

        options.MaxRetryAttempts.Should().Be(2);
        options.BaseDelayMilliseconds.Should().Be(200);
        options.FailureRatio.Should().Be(0.5);
        options.MinimumThroughput.Should().Be(5);
        options.SamplingSeconds.Should().Be(30);
        options.BreakSeconds.Should().Be(30);
        ResilienceOptions.Section.Should().Be("Resilience");
    }
}
