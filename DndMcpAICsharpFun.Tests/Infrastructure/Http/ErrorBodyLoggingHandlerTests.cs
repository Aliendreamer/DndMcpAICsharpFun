using System.Net;

using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Http;

using Microsoft.Extensions.Logging;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Infrastructure.Http;

public class ErrorBodyLoggingHandlerTests
{
    private sealed class Fixed(HttpStatusCode status, string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });
    }

    private sealed class Recorder : ILogger
    {
        public List<string> Lines { get; } = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) => Lines.Add(formatter(state, exception));
    }

    [Fact]
    public async Task Only_a_failed_response_logs_its_body_and_it_stays_readable()
    {
        await A_failed_response_logs_its_body_and_keeps_it_readable();
        await A_successful_response_logs_nothing();
    }

    private static async Task A_failed_response_logs_its_body_and_keeps_it_readable()
    {
        var log = new Recorder();
        using var http = new HttpClient(new ErrorBodyLoggingHandler(log,
            new Fixed(HttpStatusCode.InternalServerError, "{\"error\":\"tool 'search_entities' not found\"}")));

        var response = await http.PostAsync("http://ollama/api/chat", new StringContent("{}"), TestContext.Current.CancellationToken);

        log.Lines.Should().ContainSingle().Which.Should().Contain("/api/chat").And.Contain("500")
            .And.Contain("tool 'search_entities' not found");
        (await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Be("{\"error\":\"tool 'search_entities' not found\"}");
    }

    private static async Task A_successful_response_logs_nothing()
    {
        var log = new Recorder();
        using var http = new HttpClient(new ErrorBodyLoggingHandler(log, new Fixed(HttpStatusCode.OK, "fine")));

        (await (await http.GetAsync("http://ollama/api/tags", TestContext.Current.CancellationToken)).Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Be("fine");
        log.Lines.Should().BeEmpty();
    }
}