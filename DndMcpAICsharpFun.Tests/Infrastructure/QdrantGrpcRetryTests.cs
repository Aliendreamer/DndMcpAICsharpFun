using System.Collections.Concurrent;

using DndMcpAICsharpFun.Infrastructure.Qdrant;

using FluentAssertions;

using Grpc.Core;

using Microsoft.Extensions.Logging;

using Qdrant.Client.Grpc;

namespace DndMcpAICsharpFun.Tests.Infrastructure;

public sealed class QdrantGrpcRetryTests
{
    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        public List<HttpRequestMessage> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request);
            return Task.FromResult(respond(request));
        }
    }

    private sealed class CapturingProvider : ILoggerProvider
    {
        public ConcurrentQueue<(string Category, LogLevel Level, string Message)> Entries { get; } = new();

        public ILogger CreateLogger(string categoryName) => new Capture(categoryName, Entries);

        public void Dispose() { }

        private sealed class Capture(string category, ConcurrentQueue<(string, LogLevel, string)> sink) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
                sink.Enqueue((category, logLevel, formatter(state, exception)));
        }
    }

    private static HttpResponseMessage UnavailableTrailersOnly()
    {
        var response = new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Version = new Version(2, 0), Content = new ByteArrayContent([]) };
        response.Content.Headers.ContentType = new("application/grpc");
        response.Headers.TryAddWithoutValidation("grpc-status", ((int)StatusCode.Unavailable).ToString());
        response.Headers.TryAddWithoutValidation("grpc-message", "down");
        return response;
    }

    [Fact]
    public void Qdrant_channel_has_retry_policy()
    {
        var config = QdrantGrpcChannel.RetryMethodConfig();

        config.Names.Should().ContainSingle().Which.Should().Be(Grpc.Net.Client.Configuration.MethodName.Default);
        var policy = config.RetryPolicy!;
        policy.MaxAttempts.Should().Be(3);
        policy.InitialBackoff.Should().Be(TimeSpan.FromMilliseconds(200));
        policy.BackoffMultiplier.Should().Be(2);
        policy.MaxBackoff.Should().Be(TimeSpan.FromSeconds(2));
        policy.RetryableStatusCodes.Should().Equal(StatusCode.Unavailable);

        using var factory = LoggerFactory.Create(_ => { });
        using var channel = QdrantGrpcChannel.Create(new QdrantOptions { Host = "h", Port = 1 }, factory, new StubHandler(_ => UnavailableTrailersOnly()));
        channel.Target.Should().Be("h:1");
    }

    [Fact]
    public async Task Unavailable_call_is_retried_up_to_three_attempts_and_grpc_logs_each_retry()
    {
        var provider = new CapturingProvider();
        using var factory = LoggerFactory.Create(b => b.SetMinimumLevel(LogLevel.Debug).AddProvider(provider));
        var inner = new StubHandler(_ => UnavailableTrailersOnly());
        using var channel = QdrantGrpcChannel.Create(new QdrantOptions { Host = "h", Port = 1 }, factory, inner);
        var client = new Qdrant.Client.Grpc.Qdrant.QdrantClient(channel);

        var act = async () => await client.HealthCheckAsync(new HealthCheckRequest(), cancellationToken: TestContext.Current.CancellationToken);

        (await act.Should().ThrowAsync<RpcException>()).Which.StatusCode.Should().Be(StatusCode.Unavailable);
        inner.Requests.Should().HaveCount(3);
        var retryLines = provider.Entries
            .Where(e => e.Category == "Grpc.Net.Client.Internal.RetryCall" && e.Level == LogLevel.Debug
                && e.Message.Contains("retry", StringComparison.OrdinalIgnoreCase))
            .ToList();
        retryLines.Should().NotBeEmpty();
        retryLines.Should().Contain(e => e.Message.Contains("Attempt"));
    }
}
