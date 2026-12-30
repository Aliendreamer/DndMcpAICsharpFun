using System.Diagnostics.CodeAnalysis;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Embedding;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Entities.CanonicalText;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers;
using DndMcpAICsharpFun.Features.Ingestion.Pdf;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Search;
using DndMcpAICsharpFun.Features.VectorStore;
using DndMcpAICsharpFun.Features.VectorStore.Entities;
using DndMcpAICsharpFun.Infrastructure;
using DndMcpAICsharpFun.Infrastructure.Http;
using DndMcpAICsharpFun.Infrastructure.Ingestion;
using DndMcpAICsharpFun.Infrastructure.Ollama;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Infrastructure.Postgres;
using DndMcpAICsharpFun.Infrastructure.Qdrant;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

using OllamaSharp;

using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

using Polly;

using Qdrant.Client;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Extensions;

[ExcludeFromCodeCoverage]
internal static class ServiceCollectionExtensions
{
    internal static IServiceCollection AddInfrastructureClients(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<QdrantOptions>()
            .BindConfiguration("Qdrant")
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddOptions<OllamaOptions>()
            .BindConfiguration("Ollama")
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddOptions<DndMcpAICsharpFun.Infrastructure.Http.ResilienceOptions>()
            .BindConfiguration(DndMcpAICsharpFun.Infrastructure.Http.ResilienceOptions.Section)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // The one wall clock of the app; tests replace it with a FakeTimeProvider.
        services.AddSingleton(TimeProvider.System);

        services.AddSingleton(static sp =>
        {
            var opts = sp.GetRequiredService<IOptions<QdrantOptions>>().Value;
            // gRPC's own retry policy (D7), not the HTTP resilience handler.
            return QdrantGrpcChannel.CreateClient(opts, sp.GetRequiredService<ILoggerFactory>());
        });

        // A drawing and Ollama share one graphics card: requests that load a model wait while a drawing has it.
        services.TryAddSingleton<GpuTurn>();
        services.AddSingleton<IOllamaModels, OllamaModels>();
        // The client that unloads the models must not wait for the turn, so it has no GpuTurnHandler. The trailing
        // slash keeps a path prefix of the base address.
        services.AddHttpClient(OllamaModels.ClientName, (sp, c) =>
                c.BaseAddress = new Uri(sp.GetRequiredService<IOptions<OllamaOptions>>().Value.BaseUrl.TrimEnd('/') + "/"))
            .AddDndResilience(null);

        // Factory client "ollama": retry + breaker, infinite HttpClient timeout (model cold-start can take
        // minutes) and no per-try timeout; the CancellationToken of each call bounds it instead. The singleton
        // below keeps this one HttpClient for the process lifetime, so its handler is never recycled (as before).
        // GpuTurnHandler comes before AddDndResilience on every Ollama client: the outermost handler.
        services.AddHttpClient("ollama", (sp, c) =>
                c.BaseAddress = new Uri(sp.GetRequiredService<IOptions<OllamaOptions>>().Value.BaseUrl))
            .AddHttpMessageHandler(static sp => new GpuTurnHandler(sp.GetRequiredService<GpuTurn>()))
            .AddDndResilience(null);
        services.AddSingleton(static sp =>
            new OllamaApiClient(sp.GetRequiredService<IHttpClientFactory>().CreateClient("ollama")));

        services.AddSingleton<IOllamaApiClient>(sp => sp.GetRequiredService<OllamaApiClient>());

        // Ingestion and extraction get their own client and breaker, so a bulk failure storm cannot open the
        // breaker that chat-time search embeddings and /health share.
        services.AddHttpClient(OllamaClientKeys.Ingest, (sp, c) =>
                c.BaseAddress = new Uri(sp.GetRequiredService<IOptions<OllamaOptions>>().Value.BaseUrl))
            .AddHttpMessageHandler(static sp => new GpuTurnHandler(sp.GetRequiredService<GpuTurn>()))
            .AddDndResilience(null);
        services.AddKeyedSingleton(OllamaClientKeys.Ingest, static (sp, _) =>
            new OllamaApiClient(sp.GetRequiredService<IHttpClientFactory>().CreateClient(OllamaClientKeys.Ingest)));

        services.AddDbContextFactory<AppDbContext>(static (sp, options) =>
        {
            var pg = sp.GetRequiredService<IOptions<PostgresOptions>>().Value;
            // Runtime login (row-level security applies); the owner login is used only for migrations.
            options.UseNpgsql(pg.AppConnectionString(), o => o.EnableRetryOnFailure())
                .AddInterceptors(new DbSessionInterceptor(sp.GetRequiredService<DbSessionContext>()), new LookOnlyCommandInterceptor(), new LookOnlyInterceptor());
        });
        services.AddSingleton<DbSessionContext>();
        // Scoped AppDbContext (for the ingestion tracker + startup migration) delegates to the factory.
        services.AddScoped<AppDbContext>(sp =>
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext());

        return services;
    }

    /// <summary>
    /// Embeddings on the MEAI pipeline. The unkeyed <see cref="IEmbeddingService"/> is the bulk one (ingestion: never cached,
    /// traced only when asked); the <see cref="EmbeddingServiceKeys.Query"/> one caches query vectors in FusionCache.
    /// </summary>
    internal static IServiceCollection AddEmbeddings(this IServiceCollection services)
    {
        services.AddOptions<EmbeddingCacheOptions>().BindConfiguration("Embeddings:Cache");

        // Memory only; every entry has size 1, so SizeLimit is the entry cap.
        services.AddKeyedSingleton<Microsoft.Extensions.Caching.Memory.IMemoryCache>(EmbeddingServiceKeys.CacheName, (sp, _) =>
            new Microsoft.Extensions.Caching.Memory.MemoryCache(new Microsoft.Extensions.Caching.Memory.MemoryCacheOptions
            {
                SizeLimit = sp.GetRequiredService<IOptions<EmbeddingCacheOptions>>().Value.MaxEntries,
                TrackStatistics = true,
            }));
        services.AddFusionCache(EmbeddingServiceKeys.CacheName)
            .WithMemoryCache(sp => sp.GetRequiredKeyedService<Microsoft.Extensions.Caching.Memory.IMemoryCache>(EmbeddingServiceKeys.CacheName));

        // Bulk embeddings (ingestion): the MEAI pipeline over the Ollama client, traced only on request, never cached.
        services.AddKeyedSingleton<IEmbeddingGenerator<string, Embedding<float>>>(EmbeddingServiceKeys.Bulk, (sp, _) =>
            EmbeddingPipeline.Build(
                sp.GetRequiredKeyedService<OllamaApiClient>(OllamaClientKeys.Ingest),
                sp.GetService<Microsoft.Extensions.Logging.ILoggerFactory>(),
                sp.GetRequiredService<IConfiguration>().GetSection("OpenTelemetry").Get<OpenTelemetryOptions>() is { Enabled: true, TraceIngestion: true }));
        services.AddKeyedSingleton<IEmbeddingGenerator<string, Embedding<float>>>(EmbeddingServiceKeys.Query, (sp, _) =>
        {
            var cache = sp.GetRequiredService<IOptions<EmbeddingCacheOptions>>().Value;
            var factory = sp.GetService<Microsoft.Extensions.Logging.ILoggerFactory>();
            return EmbeddingPipeline.BuildQuery(
                sp.GetRequiredService<OllamaApiClient>(),
                factory,
                sp.GetRequiredService<ZiggyCreatures.Caching.Fusion.IFusionCacheProvider>().GetCache(EmbeddingServiceKeys.CacheName),
                sp.GetRequiredService<IOptions<OllamaOptions>>().Value.EmbeddingModel,
                cache.Duration,
                (factory ?? Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance).CreateLogger<FusionEmbeddingCache>());
        });
        services.AddScoped<IEmbeddingService>(sp => ActivatorUtilities.CreateInstance<OllamaEmbeddingService>(
            sp, sp.GetRequiredKeyedService<IEmbeddingGenerator<string, Embedding<float>>>(EmbeddingServiceKeys.Bulk)));
        services.AddKeyedScoped<IEmbeddingService>(EmbeddingServiceKeys.Query, (sp, _) => ActivatorUtilities.CreateInstance<OllamaEmbeddingService>(
            sp, sp.GetRequiredKeyedService<IEmbeddingGenerator<string, Embedding<float>>>(EmbeddingServiceKeys.Query)));
        return services;
    }

    internal static IServiceCollection AddIngestionPipeline(this IServiceCollection services)
    {
        services.AddOptions<IngestionOptions>()
            .BindConfiguration("Ingestion")
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddOptions<DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionOptions>()
            .BindConfiguration("EntityIngestion")
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddScoped<IIngestionTracker, IngestionTracker>();
        services.AddScoped<DndMcpAICsharpFun.Features.Ingestion.RegistryReconcileService>();
        services.AddScoped<DndMcpAICsharpFun.Features.Retrieval.IBm25CorpusStats,
            DndMcpAICsharpFun.Features.Retrieval.Bm25CorpusStatsStore>();
        services.AddEmbeddings();
        services.AddScoped<IVectorStoreService, QdrantVectorStoreService>();
        services.AddScoped<IEntityVectorStore, QdrantEntityVectorStore>();

        services.AddScoped<IBlockIngestionOrchestrator, BlockIngestionOrchestrator>();
        services.AddScoped<IBookDeletionService, BookDeletionService>();

        services.AddSingleton<CanonicalJsonLoader>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Resolution.StructuredFactProjector>();
        services.AddScoped<DndMcpAICsharpFun.Features.Resolution.CharacterResolutionService>(); // reads the scoped class data
        services.AddSingleton<DndMcpAICsharpFun.Features.Resolution.MulticlassSlotTableSeeder>();
        services.AddSingleton<EntityCanonicalTextDispatcher>();
        services.AddSingleton<EntityReferenceResolver>();
        services.AddScoped<IEntityIngestionOrchestrator, EntityIngestionOrchestrator>();
        services.AddScoped<DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsIngestionService>();

        services.AddSingleton<QdrantSparseState>();
        services.AddResiliencePipeline(
            QdrantStartupResilience.PipelineKey,
            b => QdrantStartupResilience.Configure(b, QdrantStartupResilience.RetryDelay));
        services.AddHostedService<QdrantCollectionInitializer>();

        services.AddSingleton<IngestionQueueWorker>();
        services.AddSingleton<IIngestionQueue>(sp => sp.GetRequiredService<IngestionQueueWorker>());
        services.AddHostedService(sp => sp.GetRequiredService<IngestionQueueWorker>());

        // Programmatic (non-LLM) extraction: the Python book-extractor service over HTTP, driven by its own queue.
        services.AddOptions<DndMcpAICsharpFun.Features.Ingestion.Programmatic.BookExtractorOptions>()
            .BindConfiguration("BookExtractor");
        services.AddHttpClient<DndMcpAICsharpFun.Features.Ingestion.Programmatic.IBookExtractorClient,
                DndMcpAICsharpFun.Features.Ingestion.Programmatic.BookExtractorClient>((sp, c) =>
            {
                var o = sp.GetRequiredService<IOptions<DndMcpAICsharpFun.Features.Ingestion.Programmatic.BookExtractorOptions>>().Value;
                c.BaseAddress = new Uri(o.ServiceUrl);
            })
            // Per try 5 min; whole-job time is bounded by BookExtractorOptions.Timeout.
            .AddDndResilience(TimeSpan.FromMinutes(5));
        services.AddScoped<DndMcpAICsharpFun.Features.BookPages.IBookFileLocator, DndMcpAICsharpFun.Features.BookPages.BookFileLocator>();
        services.AddScoped<DndMcpAICsharpFun.Features.Cosmere.ICosmereRecordStore, DndMcpAICsharpFun.Features.Cosmere.CosmereRecordStore>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.Search.ICosmereCatalog, DndMcpAICsharpFun.Features.Cosmere.Search.CosmereCatalog>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.CosmereCampaigns>();
        services.AddOptions<DndMcpAICsharpFun.Features.Cosmere.Heroes.CosmereHeroOptions>().BindConfiguration("CosmereHeroes");
        services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.Heroes.CosmereHeroRepository>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.Heroes.CosmereItemRepository>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.Heroes.CosmereHeroes>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.Heroes.HeroDesk>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.Play.HeroCare>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.Play.TableStakes>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.Fights.CosmereEncounterRepository>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.Fights.CosmereFightService>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.Fights.MapTokens>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.Fights.CosmereLateHeroes>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.Fights.CosmereAttacks>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.Scenes.CosmereSceneRepository>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.Play.CosmereRollService>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.Search.ICosmereVectors, DndMcpAICsharpFun.Features.Cosmere.Search.QdrantCosmereVectors>();
        services.AddScoped<DndMcpAICsharpFun.Features.Cosmere.Search.CosmereIndex>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Ingestion.Programmatic.OverridesStore>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Ingestion.Programmatic.CanonicalBookLocks>();
        services.AddScoped<DndMcpAICsharpFun.Features.Ingestion.Programmatic.IOverridesApplier, DndMcpAICsharpFun.Features.Ingestion.Programmatic.OverridesApplier>();
        services.AddScoped<DndMcpAICsharpFun.Features.Ingestion.Programmatic.IProgrammaticExtractionRunner,
            DndMcpAICsharpFun.Features.Ingestion.Programmatic.ProgrammaticExtractionRunner>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Ingestion.Programmatic.ProgrammaticExtractionQueue>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Ingestion.Programmatic.IProgrammaticExtractionQueue>(
            sp => sp.GetRequiredService<DndMcpAICsharpFun.Features.Ingestion.Programmatic.ProgrammaticExtractionQueue>());
        services.AddHostedService(sp =>
            sp.GetRequiredService<DndMcpAICsharpFun.Features.Ingestion.Programmatic.ProgrammaticExtractionQueue>());

        services.AddSingleton<BookSourceRegistry>();
        services.AddSingleton<IPdfBookmarkReader, PdfPigBookmarkReader>();

        // The book extractor service is the sole PDF structure converter.
        services.AddSingleton<IPdfStructureConverter>(sp =>
            ActivatorUtilities.CreateInstance<BookExtractorStructureConverter>(sp));
        services.AddSingleton<IPdfBlockExtractor, StructureBlockExtractor>();

        return services;
    }

    internal static IServiceCollection AddRetrieval(this IServiceCollection services)
    {
        services.AddOptions<RetrievalOptions>()
            .BindConfiguration("Retrieval")
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IQdrantSearchClient>(static sp =>
            new QdrantSearchClientAdapter(
                sp.GetRequiredService<QdrantClient>(),
                sp.GetRequiredService<IOptions<QdrantOptions>>()));
        services.AddSingleton<DndMcpAICsharpFun.Features.Retrieval.RerankingService>();
        services.AddScoped<DndMcpAICsharpFun.Features.Retrieval.IFusedRetrievalService, DndMcpAICsharpFun.Features.Retrieval.FusedRetrievalService>();
        services.AddScoped<IRagRetrievalService, RagRetrievalService>();
        // spell-class-join: cached spell↔class index over 5etools/spells/sources.json (loaded once).
        services.AddSingleton<DndMcpAICsharpFun.Features.Retrieval.Entities.SpellClassIndex>(sp =>
            new DndMcpAICsharpFun.Features.Retrieval.Entities.SpellClassIndex(
                sp.GetRequiredService<IConfiguration>()["EntityExtraction:FivetoolsDataDirectory"] ?? "5etools"));
        services.AddSingleton<DndMcpAICsharpFun.Features.Retrieval.Entities.NamedEntityLookup>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Chat.IBookVersions>(sp =>
            sp.GetRequiredService<DndMcpAICsharpFun.Features.Retrieval.Entities.NamedEntityLookup>());
        services.AddSingleton<DndMcpAICsharpFun.Features.Retrieval.Entities.ClassTables>();
        services.AddScoped<DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService, DndMcpAICsharpFun.Features.Retrieval.Entities.EntityRetrievalService>();
        services.AddScoped<DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.IBookTypeLookup, DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.BookTypeLookup>();
        services.AddScoped<DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.EntityDuplicateService>();
        services.AddScoped<DndMcpAICsharpFun.Features.Admin.RetrievalBackfillService>();

        services.AddOptions<RerankerOptions>()
            .BindConfiguration("Reranker")
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddHttpClient("reranker").AddDndResilience(TimeSpan.FromMinutes(10));
        services.AddSingleton<CrossEncoderReranker>(static sp => new CrossEncoderReranker(
            sp.GetRequiredService<IOptions<RerankerOptions>>().Value,
            sp.GetRequiredService<IHttpClientFactory>(),
            sp.GetRequiredService<ILogger<CrossEncoderReranker>>()));
        services.AddSingleton<IReranker>(static sp => sp.GetRequiredService<CrossEncoderReranker>());

        // Registered after AddIngestionPipeline's QdrantCollectionInitializer (Program.cs and
        // FullContainerScopeValidationTests both call AddIngestionPipeline() before AddRetrieval())
        // so hosted-service start order guarantees the collection exists before this guard queries it.
        services.AddHostedService<DndMcpAICsharpFun.Features.Retrieval.ScopeHealthCheck>();

        return services;
    }

    internal static IServiceCollection AddEncounters(this IServiceCollection services)
    {
        services.AddScoped<DndMcpAICsharpFun.Features.Encounters.EncounterAssessor>();
        services.AddScoped<DndMcpAICsharpFun.Features.Encounters.IEncounterMonsterSource,
            DndMcpAICsharpFun.Features.Encounters.EntitySearchMonsterSource>();
        services.AddScoped<DndMcpAICsharpFun.Features.Encounters.EncounterGenerator>();
        services.AddScoped<DndMcpAICsharpFun.Features.Encounters.EncounterDesignService>();
        // The manual picker's monster list per edition (a full entity-store scan, so it is cached) and the model advisor.
        services.AddFusionCache(DndMcpAICsharpFun.Features.Encounters.MonsterCatalog.CacheName)
            .WithDefaultEntryOptions(o => o.Duration = DndMcpAICsharpFun.Features.Encounters.MonsterCatalog.CacheDuration);
        services.AddScoped(sp => new DndMcpAICsharpFun.Features.Encounters.MonsterCatalog(
            sp.GetRequiredService<DndMcpAICsharpFun.Features.Encounters.IEncounterMonsterSource>(),
            sp.GetRequiredService<ZiggyCreatures.Caching.Fusion.IFusionCacheProvider>()
                .GetCache(DndMcpAICsharpFun.Features.Encounters.MonsterCatalog.CacheName)));
        services.AddScoped<DndMcpAICsharpFun.Features.Encounters.EncounterAdvisor>();
        // The real heroes of the Encounter builder's party (and the Game table's hero lines).
        services.AddScoped<DndMcpAICsharpFun.Features.Encounters.PartyService>();

        return services;
    }

    internal static IServiceCollection AddWebSearch(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SearXNGOptions>()
            .BindConfiguration("SearXNG")
            .ValidateDataAnnotations()
            // A value without a scheme parses the host name as one and only fails at the first search.
            .Validate(o => Uri.TryCreate(o.Url, UriKind.Absolute, out var url)
                           && (url.Scheme == Uri.UriSchemeHttp || url.Scheme == Uri.UriSchemeHttps),
                "SearXNG:Url must be an absolute http or https address.")
            .ValidateOnStart();
        services.AddHttpClient<SearXNGClient>((sp, client) =>
        {
            var opts = sp.GetRequiredService<IOptions<SearXNGOptions>>().Value;
            client.BaseAddress = new Uri(opts.Url);
        }).AddDndResilience(TimeSpan.FromSeconds(10));
        return services;
    }

    internal static IServiceCollection AddEntityExtraction(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<EntityExtractionOptions>()
            .BindConfiguration("EntityExtraction")
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddSingleton<EntitySchemaProvider>();
        services.AddSingleton<CanonicalJsonWriter>();
        services.AddSingleton<IReadOnlyDictionary<EntityType, EntityBackfillService>>(sp =>
        {
            var registry = sp.GetRequiredService<BookSourceRegistry>();
            var loader = sp.GetRequiredService<CanonicalJsonLoader>();
            var canonicalDir = sp.GetRequiredService<IOptions<EntityExtractionOptions>>().Value.CanonicalDirectory;
            var fivetoolsDir = configuration["EntityExtraction:FivetoolsDataDirectory"] ?? "5etools";
            IFivetoolsBackfillProvider[] providers =
                {
                    new MonsterBackfillProvider(), new SpellBackfillProvider(), new MagicItemBackfillProvider(), new GodBackfillProvider(),
                    new FeatBackfillProvider(), new BackgroundBackfillProvider(), new ConditionBackfillProvider(),
                    new TrapBackfillProvider(), new DiseasePoisonBackfillProvider(), new VehicleBackfillProvider(),
                    new ItemBackfillProvider(), new WeaponBackfillProvider(), new ArmorBackfillProvider(),
                };
            return providers.ToDictionary(p => p.Type, p => new EntityBackfillService(p, registry, loader, canonicalDir, fivetoolsDir));
        });
        services.AddSingleton(sp =>
        {
            var loader = sp.GetRequiredService<CanonicalJsonLoader>();
            var writer = sp.GetRequiredService<CanonicalJsonWriter>();
            var canonicalDir = sp.GetRequiredService<IOptions<EntityExtractionOptions>>().Value.CanonicalDirectory;
            var fivetoolsDir = configuration["EntityExtraction:FivetoolsDataDirectory"] ?? "5etools";
            return new EntityFieldFillService(loader, writer, canonicalDir, fivetoolsDir,
                sp.GetService<ILogger<EntityFieldFillService>>());
        });
        // Report-only aggregator over the SAME per-type backfill services above; never applies.
        services.AddSingleton(sp =>
        {
            var backfillServices = sp.GetRequiredService<IReadOnlyDictionary<EntityType, EntityBackfillService>>();
            var fivetoolsDir = configuration["EntityExtraction:FivetoolsDataDirectory"] ?? "5etools";
            return new FivetoolsCoverageService(backfillServices, fivetoolsDir);
        });
        // Startup guard (Task 6, surface c): warns per official book below 100% coverage; non-fatal.
        services.AddHostedService<FivetoolsCoverageHealthCheck>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Admin.CanonicalValidationService>();
        services.AddScoped<DndMcpAICsharpFun.Features.Admin.NeedsReviewService>();
        services.AddScoped<DndMcpAICsharpFun.Features.Admin.Review.EntityReviewService>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Admin.Review.ReviewReindexQueue>();
        services.AddHostedService<DndMcpAICsharpFun.Features.Admin.Review.ReviewReindexWorker>();
        services.AddScoped<DndMcpAICsharpFun.Features.Admin.BookRegistrationService>();
        return services;
    }

    internal static IServiceCollection AddObservability(this IServiceCollection services, IConfiguration configuration)
    {
        var otelOptions = configuration.GetSection("OpenTelemetry").Get<OpenTelemetryOptions>() ?? new OpenTelemetryOptions();
        if (!otelOptions.Enabled)
            return services;

        var otlp = string.IsNullOrWhiteSpace(otelOptions.OtlpEndpoint) ? null : new Uri(otelOptions.OtlpEndpoint);
        var otel = services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService(otelOptions.ServiceName))
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddMeter(AiTelemetry.SourceName)
                    .AddMeter(DndMcpAICsharpFun.Features.Combat.Live.FightMetrics.MeterName)
                    .AddMeter("Polly")
                    .AddFusionCacheInstrumentation()
                    .AddPrometheusExporter();
                if (otlp is not null) metrics.AddOtlpExporter(o => o.Endpoint = otlp);
            })
            .WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation(o => o.Filter = ctx =>
                        !ctx.Request.Path.StartsWithSegments("/health") && !ctx.Request.Path.StartsWithSegments("/ready")
                        && !ctx.Request.Path.StartsWithSegments("/metrics"))
                    .AddHttpClientInstrumentation()
                    .AddSource(AiTelemetry.SourceName)
                    .AddSource(DndMcpAICsharpFun.Infrastructure.Telemetry.TraceGroupingProcessor.QuerySource)
                    .AddProcessor<DndMcpAICsharpFun.Infrastructure.Telemetry.TraceGroupingProcessor>();
                if (otlp is not null) tracing.AddOtlpExporter(o => o.Endpoint = otlp);
            });

        return services;
    }


    internal static IServiceCollection AddDice(this IServiceCollection services)
    {
        services.AddSingleton<IRandomSource, CryptoRandomSource>();
        services.AddScoped<DiceRoller>();

        // AddCombat calls this too: the named cache is added once.
        if (services.All(d => d.ServiceType != typeof(WeaponLookup)))
        {
            services.AddFusionCache(WeaponLookup.CacheName)
                .WithDefaultEntryOptions(o => o.Duration = WeaponLookup.CacheDuration);
            // Scoped: it reads the scoped retrieval service; the cache itself is a shared singleton.
            services.AddScoped(sp => new WeaponLookup(
                sp.GetRequiredService<DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService>(),
                sp.GetRequiredService<ZiggyCreatures.Caching.Fusion.IFusionCacheProvider>().GetCache(WeaponLookup.CacheName),
                logger: sp.GetService<ILogger<WeaponLookup>>()));
        }

        return services;
    }


    internal static IServiceCollection AddCombat(this IServiceCollection services)
    {
        // CombatService depends on the scoped DiceRoller, so pull AddDice in here (idempotent) and
        // register the service scoped. CombatRepository, HeroRepository, and CampaignLogRepository
        // come from AddDatabase (singletons over IDbContextFactory).
        services.AddDice();
        services.AddScoped<DndMcpAICsharpFun.Features.Combat.CombatService>();
        return services;
    }
}