using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Admin.Books;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.CharacterAdvice;

/// <summary>The level-up planner looks a class up by its exact name (no embedding) and reads its option listings once while cached.</summary>
public sealed class LevelUpOptionsCacheTests : IDisposable
{
    /// <summary>A store with a Ranger class. Its semantic search throws; the payload listing answers by name, type and edition.</summary>
    private sealed class RangerStore : IEntityRetrievalService
    {
        public List<EntitySearchQuery> FullListQueries { get; } = [];

        public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) => Task.FromResult<EntityFullResult?>(null);

        public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
            throw new InvalidOperationException("no embedding search expected");

        public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
            throw new InvalidOperationException("no embedding search expected");

        public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) =>
            Task.FromResult(new EntitySetResult(0, 0, []));

        public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct)
        {
            lock (FullListQueries) FullListQueries.Add(query);
            if (query.Type != EntityType.Class || query.Name != "Ranger")
                return Task.FromResult<IReadOnlyList<EntityEnvelope>>([]);
            using var doc = JsonDocument.Parse("""{"hd":{"number":1,"faces":10},"subclassTitle":"Ranger Archetype"}""");
            IReadOnlyList<EntityEnvelope> found =
            [
                new EntityEnvelope("phb14.class.ranger", EntityType.Class, "Ranger", "PHB", query.Edition ?? "Edition2014", 89,
                    new FirstAppearance("PHB", query.Edition ?? "Edition2014", 89), [], [], "", doc.RootElement.Clone()),
            ];
            return Task.FromResult(found);
        }
    }

    private readonly ServiceProvider _sp;
    private readonly IFusionCache _cache;
    private readonly BookJobTracker _jobs;
    private readonly LevelUpOptionsInvalidator _invalidator;

    public LevelUpOptionsCacheTests()
    {
        var services = new ServiceCollection();
        services.AddFusionCache(EntityOptionProvider.CacheName);
        services.AddFusionCache(LevelUpServiceCollectionExtensions.CacheName);
        services.AddFusionCache(DndMcpAICsharpFun.Features.Bastions.BastionServiceCollectionExtensions.CacheName);
        services.AddFusionCache(DndMcpAICsharpFun.Features.Dice.WeaponLookup.CacheName);
        services.AddFusionCache(DndMcpAICsharpFun.Features.Encounters.MonsterCatalog.CacheName);
        _sp = services.BuildServiceProvider();
        _cache = _sp.GetRequiredService<IFusionCacheProvider>().GetCache(EntityOptionProvider.CacheName);
        _jobs = new BookJobTracker(_sp.GetRequiredService<IServiceScopeFactory>(), TimeProvider.System,
            NullLogger<BookJobTracker>.Instance);
        _invalidator = new LevelUpOptionsInvalidator(_sp.GetRequiredService<IFusionCacheProvider>(), _jobs);
    }

    public void Dispose() => _sp.Dispose();

    private LevelUpAdviceService Service(RangerStore store) => new(
        new HeroRepository(null!, TimeProvider.System, null!), new LevelUpPlanner(), new EntityOptionProvider(store, _cache));

    private static Task<LevelUpAdvice> PlanRanger(LevelUpAdviceService service) => service.PlanForClassAsync(
        "Ranger", 2, null, DndVersion.Edition2014, null, considerDip: false, TestContext.Current.CancellationToken);

    [Fact]
    public async Task Class_lookup_does_not_use_semantic_search()
    {
        var advice = await PlanRanger(Service(new RangerStore()));

        var ranger = advice.Candidates.Should().ContainSingle(c => c.ClassName == "Ranger").Subject;
        ranger.Delta.NewClassLevel.Should().Be(3);
    }

    [Fact]
    public async Task Option_listing_is_read_once_while_cached()
    {
        var store = new RangerStore();
        var service = Service(store);

        await PlanRanger(service);
        await PlanRanger(service);

        store.FullListQueries.Should().NotBeEmpty();
        store.FullListQueries.GroupBy(q => (q.Type, q.Name, q.Edition, q.QueryText)).Should().OnlyContain(g => g.Count() == 1);
    }

    [Fact]
    public async Task Book_change_clears_option_cache()
    {
        var store = new RangerStore();
        var service = Service(store);
        await PlanRanger(service);
        var firstRead = store.FullListQueries.Count;

        _invalidator.Invalidate();
        await PlanRanger(service);

        store.FullListQueries.Count.Should().Be(firstRead * 2);
    }

    /// <summary>Lists nothing; for a Subclass type listing without a name filter it returns a subclass stored in lower case.</summary>
    private sealed class FallbackStore : IEntityRetrievalService
    {
        public List<EntitySearchQuery> FullListQueries { get; } = [];

        public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) => Task.FromResult<EntityFullResult?>(null);

        public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
            throw new InvalidOperationException("no embedding search expected");

        public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
            throw new InvalidOperationException("no embedding search expected");

        public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) =>
            Task.FromResult(new EntitySetResult(0, 0, []));

        public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct)
        {
            lock (FullListQueries) FullListQueries.Add(query);
            if (query.Type != EntityType.Subclass || query.Name is not null)
                return Task.FromResult<IReadOnlyList<EntityEnvelope>>([]);
            using var doc = JsonDocument.Parse("""{"className":"Ranger"}""");
            IReadOnlyList<EntityEnvelope> found =
            [
                new EntityEnvelope("phb14.subclass.hunter", EntityType.Subclass, "hunter", "PHB", query.Edition ?? "Edition2014", 93,
                    new FirstAppearance("PHB", query.Edition ?? "Edition2014", 93), [], [], "", doc.RootElement.Clone()),
            ];
            return Task.FromResult(found);
        }
    }

    [Fact]
    public async Task Book_change_clears_class_data_cache()
    {
        var store = new FallbackStore();
        var levelUpCache = _sp.GetRequiredService<IFusionCacheProvider>().GetCache(LevelUpServiceCollectionExtensions.CacheName);
        var source = new ClassDataSource(store, null!, levelUpCache);
        var ct = TestContext.Current.CancellationToken;

        (await source.GetClassAsync("Zzz", DndVersion.Edition2014, ct)).Should().BeNull();
        var firstRead = store.FullListQueries.Count;
        await source.GetClassAsync("Zzz", DndVersion.Edition2014, ct);
        store.FullListQueries.Count.Should().Be(firstRead);

        _invalidator.Invalidate();
        await source.GetClassAsync("Zzz", DndVersion.Edition2014, ct);

        store.FullListQueries.Count.Should().Be(firstRead * 2);
    }

    [Theory]
    [InlineData(DndMcpAICsharpFun.Features.Bastions.BastionServiceCollectionExtensions.CacheName)]
    [InlineData(DndMcpAICsharpFun.Features.Dice.WeaponLookup.CacheName)]
    public async Task Book_change_clears_the_bastion_and_weapon_caches(string cacheName)
    {
        var ct = TestContext.Current.CancellationToken;
        var cache = _sp.GetRequiredService<IFusionCacheProvider>().GetCache(cacheName);
        await cache.SetAsync("k", 1, token: ct);

        _invalidator.Invalidate();

        (await cache.TryGetAsync<int>("k", token: ct)).HasValue.Should().BeFalse();
    }

    [Fact]
    public async Task Book_change_starts_the_class_data_warm_up_again()
    {
        var warmed = new TaskCompletionSource();
        var services = new ServiceCollection();
        services.AddScoped<IClassDataSource>(_ => new WarmSignalSource(warmed));
        using var sp = services.BuildServiceProvider();
        var warmup = new ClassDataWarmup(sp.GetRequiredService<IServiceScopeFactory>(), NullLogger<ClassDataWarmup>.Instance);
        var invalidator = new LevelUpOptionsInvalidator(_sp.GetRequiredService<IFusionCacheProvider>(), _jobs, warmup);

        invalidator.Invalidate();

        await warmed.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Book_change_makes_the_monster_list_read_its_source_again()
    {
        var ct = TestContext.Current.CancellationToken;
        var source = Substitute.For<DndMcpAICsharpFun.Features.Encounters.IEncounterMonsterSource>();
        source.ListAllAsync(Arg.Any<DndVersion>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<DndMcpAICsharpFun.Features.Encounters.MonsterRef>>([]));
        var catalog = new DndMcpAICsharpFun.Features.Encounters.MonsterCatalog(source,
            _sp.GetRequiredService<IFusionCacheProvider>().GetCache(DndMcpAICsharpFun.Features.Encounters.MonsterCatalog.CacheName));

        await catalog.GetAsync(DndVersion.Edition2014, ct);
        _invalidator.Invalidate();
        await catalog.GetAsync(DndVersion.Edition2014, ct);

        await source.Received(2).ListAllAsync(DndVersion.Edition2014, Arg.Any<CancellationToken>());
    }

    private sealed class WarmSignalSource(TaskCompletionSource signal) : IClassDataSource
    {
        public Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct)
        {
            signal.TrySetResult();
            return Task.FromResult<ClassData?>(null);
        }

        public Task<DndMcpAICsharpFun.Domain.Entities.Fields.SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<DndMcpAICsharpFun.Domain.Entities.Fields.SubclassFields?>(null);

        public Task<IReadOnlyList<CitedOption>> OptionsAsync(ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<CitedOption>>([]);
    }

    [Fact]
    public async Task Names_that_fall_through_share_one_whole_type_listing()
    {
        var store = new FallbackStore();
        var provider = new EntityOptionProvider(store, _cache);
        var ct = TestContext.Current.CancellationToken;

        await provider.FindExactAsync(EntityType.Subclass, "foo", "Edition2014", ct);
        await provider.FindExactAsync(EntityType.Subclass, "bar", "Edition2014", ct);

        store.FullListQueries.Count(q => q.Name is null).Should().Be(1);
    }

    [Fact]
    public async Task Lower_case_class_name_finds_the_class()
    {
        var advice = await PlanForClass(Service(new RangerStore()), "ranger");

        advice.Candidates.Should().ContainSingle(c => string.Equals(c.ClassName, "Ranger", StringComparison.OrdinalIgnoreCase))
            .Which.Delta.NewClassLevel.Should().Be(3);
    }

    [Fact]
    public async Task Lower_case_stored_subclass_name_is_found_by_the_fallback()
    {
        var provider = new EntityOptionProvider(new FallbackStore(), _cache);

        var hit = await provider.FindExactAsync(EntityType.Subclass, "Hunter", "Edition2014", TestContext.Current.CancellationToken);

        hit.Should().NotBeNull();
        hit!.Id.Should().Be("phb14.subclass.hunter");
    }

    private static Task<LevelUpAdvice> PlanForClass(LevelUpAdviceService service, string className) => service.PlanForClassAsync(
        className, 2, null, DndVersion.Edition2014, null, considerDip: false, TestContext.Current.CancellationToken);
}