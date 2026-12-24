using System.Net;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Auth;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Options;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Auth;

/// <summary>The startup reachability check only warns; it never throws and names the authority.</summary>
public sealed class KeycloakDiscoveryCheckTests
{
    private const string Authority = "http://keycloak.test/realms/Dnd";

    [Fact]
    public async Task Unreachable_LogsOneWarning_DoesNotThrow()
    {
        using var _ = new AwesomeAssertions.Execution.AssertionScope();
        foreach (var serverError in new[] { true, false })
        {
            var handler = new StubHandler(_ => serverError
                ? new HttpResponseMessage(HttpStatusCode.InternalServerError)
                : throw new HttpRequestException("connection refused"));
            var (check, logger) = Create(handler);

            var act = () => check.StartAsync(TestContext.Current.CancellationToken);

            await act.Should().NotThrowAsync($"server error {serverError}");
            logger.Collector.GetSnapshot().Should().ContainSingle(
                l => l.Level == LogLevel.Warning && l.Message.Contains(Authority), $"server error {serverError}");
        }
    }

    [Fact]
    public async Task Reachable_LogsNothing_AndAsksForTheDiscoveryDocument()
    {
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK));
        var (check, logger) = Create(handler);

        await check.StartAsync(TestContext.Current.CancellationToken);

        logger.Collector.GetSnapshot().Should().BeEmpty();
        handler.Requests.Should().ContainSingle()
            .Which.Should().Be($"{Authority}/.well-known/openid-configuration");
    }

    [Fact]
    public async Task Hanging_ReturnsWithinTheTimeout_AndWarns()
    {
        var handler = new StubHandler(_ => throw new InvalidOperationException("unused")) { Hang = true };
        var (check, logger) = Create(handler);

        await check.StartAsync(TestContext.Current.CancellationToken).WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

        logger.Collector.GetSnapshot().Should().ContainSingle(l => l.Level == LogLevel.Warning);
    }

    private static (KeycloakDiscoveryCheck Check, FakeLogger<KeycloakDiscoveryCheck> Logger) Create(StubHandler handler)
    {
        var logger = new FakeLogger<KeycloakDiscoveryCheck>();
        var factory = new StubFactory(handler);
        var options = Options.Create(new KeycloakOptions { Authority = Authority });
        return (new KeycloakDiscoveryCheck(factory, options, logger), logger);
    }

    private sealed class StubFactory(HttpMessageHandler handler) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new(handler, disposeHandler: false);
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        public List<string> Requests { get; } = [];
        public bool Hang { get; init; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request.RequestUri!.ToString());
            if (Hang)
                await Task.Delay(Timeout.Infinite, cancellationToken);
            return respond(request);
        }
    }
}
