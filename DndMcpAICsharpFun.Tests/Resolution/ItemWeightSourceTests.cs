using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Admin.Books;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Resolution;

[Collection("postgres")]
public sealed class ItemWeightSourceTests(PostgresFixture pg) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CanonicalJsonFile Book(int pounds) => new(
        "2", new CanonicalBookMetadata("PHB", "Edition2014", "h", "PHB"),
        [new EntityEnvelope("tb.item.rope", EntityType.Item, "Rope", "PHB", "Edition2014", 1,
            new FirstAppearance("PHB", "Edition2014", 1), [], [], "t",
            JsonDocument.Parse($$"""{"weight":{{pounds}}}""").RootElement.Clone())]);

    [Fact]
    public async Task The_weights_are_kept_until_the_rule_tables_are_rebuilt()
    {
        var services = new ServiceCollection();
        foreach (var name in new[]
                 {
                     EntityOptionProvider.CacheName, LevelUpServiceCollectionExtensions.CacheName,
                     BastionServiceCollectionExtensions.CacheName, WeaponLookup.CacheName, MonsterCatalog.CacheName,
                 })
            services.AddFusionCache(name);
        await using var provider = services.BuildServiceProvider();
        var caches = provider.GetRequiredService<IFusionCacheProvider>();
        var source = new ItemWeightSource(new TestDb(pg), caches.GetCache(LevelUpServiceCollectionExtensions.CacheName));
        var projector = new StructuredFactProjector(
            new TestDb(pg), [new LevelUpOptionsInvalidator(caches, new BookJobTracker(
                provider.GetRequiredService<IServiceScopeFactory>(), TimeProvider.System, NullLogger<BookJobTracker>.Instance))]);
        async Task<decimal?> RopeAsync() =>
            (await source.GetAsync(TestContext.Current.CancellationToken)).Of("Rope", DndVersion.Edition2014);

        await projector.ProjectAsync(Book(10), TestContext.Current.CancellationToken);
        (await RopeAsync()).Should().Be(10);

        // Written past the invalidator: the list read before still stands.
        await new StructuredFactProjector(new TestDb(pg)).ProjectAsync(Book(7), TestContext.Current.CancellationToken);
        (await RopeAsync()).Should().Be(10);

        await projector.ProjectAsync(Book(5), TestContext.Current.CancellationToken);
        (await RopeAsync()).Should().Be(5);
    }
}
