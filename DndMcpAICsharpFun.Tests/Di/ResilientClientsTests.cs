using System.Net;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Infrastructure.Http;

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

    [Fact]
    public async Task Every_outgoing_client_is_resilient_and_each_kind_of_work_uses_its_own()
    {
        await Every_outgoing_client_has_the_resilience_pipeline();
        await The_embedding_ollama_client_is_built_from_the_resilient_factory_client();
        await An_open_ingest_breaker_does_not_affect_the_search_ollama_client();
        await Bulk_embeddings_and_extraction_use_the_ingest_client_and_query_embeddings_use_search();
        Chat_client_resolves_reuse_pooled_handler();
        await Chat_path_keeps_error_body_logging();
    }

    private static async Task Every_outgoing_client_has_the_resilience_pipeline()
    {
        using var scope = new AssertionScope();
        foreach (var clientName in new[]
        {
            "ollama", "ollama-ingest", "ollama-chat", "mcp-loopback", "gpu-turn", "reranker", "IBookExtractorClient",
            "SearXNGClient",
        })
        {
            var fake = new Fake(n => new HttpResponseMessage(n == 1 ? HttpStatusCode.InternalServerError : HttpStatusCode.OK));
            using var sp = Build(_ => fake);
            using var client = sp.GetRequiredService<IHttpClientFactory>().CreateClient(clientName);

            var response = await client.GetAsync("http://localhost/x", TestContext.Current.CancellationToken);

            response.StatusCode.Should().Be(HttpStatusCode.OK, $"client {clientName}");
            fake.Calls.Should().Be(2, $"{clientName}: a 500 is retried once and then succeeds");
            client.Timeout.Should().Be(Timeout.InfiniteTimeSpan, $"client {clientName}");
        }
    }

    private static async Task The_embedding_ollama_client_is_built_from_the_resilient_factory_client()
    {
        var fake = new Fake(n => n == 1
            ? new HttpResponseMessage(HttpStatusCode.InternalServerError)
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"models\":[]}") });
        using var sp = Build(_ => fake);

        var models = await sp.GetRequiredService<OllamaApiClient>().ListLocalModelsAsync(TestContext.Current.CancellationToken);

        models.Should().BeEmpty();
        fake.Calls.Should().Be(2);
    }

    private static async Task An_open_ingest_breaker_does_not_affect_the_search_ollama_client()
    {
        var ingest = new Fake(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
        var search = new Fake(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"models\":[]}") });
        using var sp = Build(name => name == "ollama-ingest" ? ingest : search);
        var ct = TestContext.Current.CancellationToken;
        var ingestClient = sp.GetRequiredKeyedService<OllamaApiClient>("ollama-ingest");

        for (var i = 0; i < 4; i++)
            await ((Func<Task>)(() => ingestClient.ListLocalModelsAsync(ct))).Should().ThrowAsync<HttpRequestException>();
        var callsWhenOpen = ingest.Calls;
        await ((Func<Task>)(() => ingestClient.ListLocalModelsAsync(ct))).Should().ThrowAsync<HttpRequestException>();

        ingest.Calls.Should().Be(callsWhenOpen, "the open breaker rejects without sending");
        var models = await sp.GetRequiredService<OllamaApiClient>().ListLocalModelsAsync(ct);
        models.Should().BeEmpty();
        search.Calls.Should().Be(1);
    }

    private static async Task Bulk_embeddings_and_extraction_use_the_ingest_client_and_query_embeddings_use_search()
    {
        var ingest = new Fake(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"models\":[]}") });
        var search = new Fake(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"models\":[]}") });
        using var sp = Build(name => name == "ollama-ingest" ? ingest : search);

        var bulk = sp.GetRequiredKeyedService<IEmbeddingGenerator<string, Embedding<float>>>("bulk");
        var query = sp.GetRequiredKeyedService<IEmbeddingGenerator<string, Embedding<float>>>("query");
        // The fake body is not an embed response, so the call may fail; only which client it reached matters.
        try { await bulk.GenerateAsync(["x"], cancellationToken: TestContext.Current.CancellationToken); } catch (Exception) { }
        ingest.Calls.Should().BeGreaterThan(0);
        search.Calls.Should().Be(0);

        try { await query.GenerateAsync(["x"], cancellationToken: TestContext.Current.CancellationToken); } catch (Exception) { }
        search.Calls.Should().BeGreaterThan(0);
    }

    private static void Chat_client_resolves_reuse_pooled_handler()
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

    private static async Task Chat_path_keeps_error_body_logging()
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