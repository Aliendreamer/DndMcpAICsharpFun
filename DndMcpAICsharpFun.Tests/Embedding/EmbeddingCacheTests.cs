using System.Reflection;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Chat.Routing;
using DndMcpAICsharpFun.Features.Embedding;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Infrastructure.Ollama;

using FluentAssertions;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

using OllamaSharp;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Embedding;

public sealed class EmbeddingCacheTests
{
    private static IFusionCache NewCache() =>
        new FusionCache(new FusionCacheOptions { CacheName = "t" });

    private static (IEmbeddingService Service, OllamaEmbeddingServiceTests.EmbedHandler Handler) BuildQuery(
        IFusionCache cache, string model = "nomic-embed-text", ILogger? logger = null, OllamaEmbeddingServiceTests.EmbedHandler? handler = null)
    {
        handler ??= new OllamaEmbeddingServiceTests.EmbedHandler();
        var http = new HttpClient(handler) { BaseAddress = new Uri("http://ollama.test") };
        var generator = EmbeddingPipeline.BuildQuery(
            new OllamaApiClient(http, model), null, cache, model, TimeSpan.FromHours(1), logger ?? NullLogger.Instance);
        var service = new OllamaEmbeddingService(generator,
            Options.Create(new OllamaOptions { EmbeddingModel = model }), NullLogger<OllamaEmbeddingService>.Instance);
        return (service, handler);
    }

    [Fact]
    public async Task Query_cache_hit_skips_model()
    {
        var (sut, handler) = BuildQuery(NewCache());

        var first = await sut.EmbedAsync(["what is a beholder"], TestContext.Current.CancellationToken);
        var second = await sut.EmbedAsync(["what is a beholder"], TestContext.Current.CancellationToken);

        handler.Requests.Should().HaveCount(1, "the second identical query is served from the cache");
        second[0].Should().Equal(first[0]);
    }

    [Fact]
    public async Task Cache_only_sends_the_misses_to_the_model()
    {
        var (sut, handler) = BuildQuery(NewCache());
        await sut.EmbedAsync(["a"], TestContext.Current.CancellationToken);

        var result = await sut.EmbedAsync(["a", "bb"], TestContext.Current.CancellationToken);

        result.Should().HaveCount(2);
        handler.Requests.Should().HaveCount(2);
        handler.Requests[1].GetProperty("input").EnumerateArray().Select(e => e.GetString()).Should().Equal("bb");
    }

    [Fact]
    public async Task Different_model_does_not_hit()
    {
        var cache = NewCache();
        var (a, handlerA) = BuildQuery(cache, model: "model-a");
        var (b, handlerB) = BuildQuery(cache, model: "model-b");

        await a.EmbedAsync(["same text"], TestContext.Current.CancellationToken);
        await b.EmbedAsync(["same text"], TestContext.Current.CancellationToken);

        handlerA.Requests.Should().HaveCount(1);
        handlerB.Requests.Should().HaveCount(1, "another model's vector must never be served");
    }

    [Fact]
    public async Task Cache_key_is_model_plus_sha256_of_the_text()
    {
        var cache = NewCache();
        var (sut, _) = BuildQuery(cache);
        await sut.EmbedAsync(["abc"], TestContext.Current.CancellationToken);

        var key = "emb:nomic-embed-text:" + Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData("abc"u8));
        (await cache.TryGetAsync<Embedding<float>>(key, token: TestContext.Current.CancellationToken)).HasValue.Should().BeTrue();
    }

    [Fact]
    public async Task Cache_failure_falls_back_to_model()
    {
        var cache = Substitute.For<IFusionCache>();
        cache.TryGetAsync<Embedding<float>>(default!, default, TestContext.Current.CancellationToken).ReturnsForAnyArgs<ValueTask<MaybeValue<Embedding<float>>>>(
            _ => throw new InvalidOperationException("cache down"));
        cache.SetAsync<Embedding<float>>(default!, default!, default(FusionCacheEntryOptions), default, TestContext.Current.CancellationToken).ReturnsForAnyArgs<ValueTask>(
            _ => throw new InvalidOperationException("cache down"));
        var logger = new CapturingLogger();
        var (sut, handler) = BuildQuery(cache, logger: logger);

        var result = await sut.EmbedAsync(["hello"], TestContext.Current.CancellationToken);

        result.Should().HaveCount(1);
        handler.Requests.Should().HaveCount(1);
        logger.Warnings.Should().NotBeEmpty("a cache failure is logged, not thrown");
    }

    private sealed class CapturingLogger : ILogger
    {
        public List<string> Warnings { get; } = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (logLevel == LogLevel.Warning) Warnings.Add(formatter(state, exception));
        }
    }

    private static ServiceProvider BuildDi(OllamaEmbeddingServiceTests.EmbedHandler handler)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
        services.AddSingleton(new OllamaApiClient(
            new HttpClient(handler) { BaseAddress = new Uri("http://ollama.test") }, "nomic-embed-text"));
        // Bulk embeddings resolve the ingest-keyed client; here both keys share one fake handler.
        services.AddKeyedSingleton(DndMcpAICsharpFun.Infrastructure.Ollama.OllamaClientKeys.Ingest,
            (sp, _) => sp.GetRequiredService<OllamaApiClient>());
        services.AddOptions<OllamaOptions>().Configure(o => o.EmbeddingModel = "nomic-embed-text");
        services.AddEmbeddings();
        return services.BuildServiceProvider(validateScopes: true);
    }

    [Fact]
    public async Task Bulk_embedding_does_not_fill_cache()
    {
        var handler = new OllamaEmbeddingServiceTests.EmbedHandler();
        await using var sp = BuildDi(handler);
        await using var scope = sp.CreateAsyncScope();

        await scope.ServiceProvider.GetRequiredService<IEmbeddingService>().EmbedAsync(["ingest me", "and me"], TestContext.Current.CancellationToken);
        await scope.ServiceProvider.GetRequiredService<IEmbeddingService>().EmbedAsync(["ingest me", "and me"], TestContext.Current.CancellationToken);

        handler.Requests.Should().HaveCount(2, "bulk embeds are never served from the cache");
        EntryCount(sp).Should().Be(0);

        await scope.ServiceProvider.GetRequiredKeyedService<IEmbeddingService>("query").EmbedAsync(["a query"], TestContext.Current.CancellationToken);
        EntryCount(sp).Should().Be(1, "the query path fills the cache");
    }

    private static long EntryCount(IServiceProvider sp)
    {
        sp.GetRequiredService<IFusionCacheProvider>().GetCache("embeddings"); // the named cache exists and is built
        return ((MemoryCache)sp.GetRequiredKeyedService<IMemoryCache>("embeddings")).GetCurrentStatistics()!.CurrentEntryCount;
    }

    [Fact]
    public void Cache_options_have_documented_defaults()
    {
        var o = new EmbeddingCacheOptions();

        o.MaxEntries.Should().Be(20000);
        o.Duration.Should().Be(TimeSpan.FromHours(24));
    }

    [Fact]
    public void Query_consumers_get_cached_service_and_ingestion_gets_bulk()
    {
        static string? KeyOf(Type t) => t.GetConstructors().Single().GetParameters()
            .Single(p => p.ParameterType == typeof(IEmbeddingService))
            .GetCustomAttribute<FromKeyedServicesAttribute>()?.Key as string;

        foreach (var query in new[]
        {
            typeof(FusedRetrievalService), typeof(RagRetrievalService), typeof(EntityRetrievalService), typeof(QueryRouter),
        })
            KeyOf(query).Should().Be("query", query.Name);

        foreach (var bulk in new[]
        {
            typeof(BlockIngestionOrchestrator), typeof(EntityIngestionOrchestrator), typeof(FivetoolsIngestionService),
            typeof(RegroundService), typeof(Tier1EmbeddingGrounding),
        })
            KeyOf(bulk).Should().BeNull(bulk.Name);
    }
}
