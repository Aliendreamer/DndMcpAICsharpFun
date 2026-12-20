using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Admin.Books;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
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
}
