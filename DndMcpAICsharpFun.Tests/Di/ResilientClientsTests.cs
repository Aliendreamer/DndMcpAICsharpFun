using System.Net;

using DndMcpAICsharpFun.Infrastructure.Http;

using FluentAssertions;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Logging;

using OllamaSharp;

namespace DndMcpAICsharpFun.Tests.Di;

/// <summary>Every outgoing HTTP client of the real container carries the shared retry and breaker pipeline.</summary>
public sealed class ResilientClientsTests
{
    private sealed class Fake(Func<int, HttpResponseMessage> respond) : HttpMessageHandler
    {
        private int _calls;
        public int Calls => _calls;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(respond(Interlocked.Increment(ref _calls)));
    }

    private sealed class LogCapture : ILoggerProvider
    {
        public List<(string Category, string Message)> Entries { get; } = [];
        public ILogger CreateLogger(string categoryName) => new L(this, categoryName);
        public void Dispose() { }

        private sealed class L(LogCapture owner, string category) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => true;
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
                Func<TState, Exception?, string> formatter)
            {
                lock (owner.Entries) owner.Entries.Add((category, formatter(state, exception)));
            }
        }
    }

    /// <summary>The full container, with <paramref name="primary"/> as the primary handler of every named client.</summary>
    private static ServiceProvider Build(Func<string, HttpMessageHandler> primary, LogCapture? logs = null)
    {
        var config = new ConfigurationBuilder()
            .AddConfiguration(FullContainerScopeValidationTests.BuildMinimalConfig())
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Resilience:BaseDelayMilliseconds"] = "0",
                ["BookExtractor:ServiceUrl"] = "http://localhost:9000",
                ["McpClient:Url"] = "http://localhost/mcp",
            })
            .Build();
        var services = FullContainerScopeValidationTests.BuildServiceCollection(config);
        services.AddSingleton<IConfiguration>(config);
        if (logs is not null) services.AddLogging(b => b.AddProvider(logs));
        services.ConfigureAll<HttpClientFactoryOptions>(o =>
            o.HttpMessageHandlerBuilderActions.Add(b => b.PrimaryHandler = primary(b.Name!)));
        return services.BuildServiceProvider();
    }

    [Theory]
    [InlineData("ollama")]
    [InlineData("ollama-chat")]
    [InlineData("mcp-loopback")]
    [InlineData("reranker")]
    [InlineData("MinerUPdfConverter")]
    [InlineData("IBookExtractorClient")]
    [InlineData("SearXNGClient")]
    public async Task Every_outgoing_client_has_the_resilience_pipeline(string clientName)
    {
        var fake = new Fake(n => new HttpResponseMessage(n == 1 ? HttpStatusCode.InternalServerError : HttpStatusCode.OK));
        using var sp = Build(_ => fake);
        using var client = sp.GetRequiredService<IHttpClientFactory>().CreateClient(clientName);

        var response = await client.GetAsync("http://localhost/x", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        fake.Calls.Should().Be(2, "a 500 is retried once and then succeeds");
        client.Timeout.Should().Be(Timeout.InfiniteTimeSpan);
    }

    [Fact]
    public async Task The_embedding_ollama_client_is_built_from_the_resilient_factory_client()
    {
        var fake = new Fake(n => n == 1
            ? new HttpResponseMessage(HttpStatusCode.InternalServerError)
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"models\":[]}") });
        using var sp = Build(_ => fake);

        var models = await sp.GetRequiredService<OllamaApiClient>().ListLocalModelsAsync(TestContext.Current.CancellationToken);

        models.Should().BeEmpty();
        fake.Calls.Should().Be(2);
    }

    [Fact]
    public void Chat_client_resolves_reuse_pooled_handler()
    {
        var handlersCreated = 0;
        using var sp = Build(name =>
        {
            if (name == "ollama-chat") Interlocked.Increment(ref handlersCreated);
            return new Fake(_ => new HttpResponseMessage(HttpStatusCode.OK));
        });

        for (var i = 0; i < 5; i++) _ = sp.GetRequiredService<IChatClient>();

        handlersCreated.Should().Be(1, "the factory pools the handler; a resolve must not build a new one");
    }

    [Fact]
    public async Task Chat_path_keeps_error_body_logging()
    {
        var fake = new Fake(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError)
        {
            Content = new StringContent("{\"error\":\"tool 'x' not found\"}"),
        });
        var logs = new LogCapture();
        using var sp = Build(_ => fake, logs);
        var chat = sp.GetRequiredService<IChatClient>();

        var act = () => chat.GetResponseAsync([new ChatMessage(ChatRole.User, "hi")], cancellationToken: TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<Exception>();
        fake.Calls.Should().Be(3, "a 500 is retried twice");
        logs.Entries.Where(e => e.Category.EndsWith(nameof(ErrorBodyLoggingHandler)) && e.Message.Contains("tool 'x' not found"))
            .Should().HaveCount(3, "the body is logged once per try");
    }
}
