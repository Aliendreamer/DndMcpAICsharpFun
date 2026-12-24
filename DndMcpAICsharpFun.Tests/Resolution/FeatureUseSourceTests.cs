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
public sealed class FeatureUseSourceTests(PostgresFixture pg) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CanonicalJsonFile Book(string edition, params string[] keys) => new(
        "2", new CanonicalBookMetadata(edition == "Edition2024" ? "XPHB" : "PHB", edition, "h", "PHB"),
        [new EntityEnvelope("tb.feat.lucky", EntityType.Feat, "Lucky", "PHB", edition, 1,
            new FirstAppearance("PHB", edition, 1), [], [], "t", JsonDocument.Parse("{}").RootElement.Clone())],
        [], [],
        [.. keys.Select(key => new CanonicalFeatureUse(key, "tb.feat.lucky", "Lucky", 1, FeatureUseKind.Counter,
            ["You have 3 luck points."], new UseCount(Number: 3), LongRest: new UsesBack(All: true)))]);

    private Task ProjectAsync(CanonicalJsonFile file) =>
        new StructuredFactProjector(new TestDb(pg)).ProjectAsync(file, TestContext.Current.CancellationToken);

    private static async Task<IEnumerable<string>> KeysAsync(IFeatureUseSource source, DndVersion edition) =>
        (await source.ListAsync(edition, TestContext.Current.CancellationToken)).Select(u => u.Use.Key);

    [Fact]
    public async Task Each_edition_is_read_once_and_kept()
    {
        var source = new FeatureUseSource(new TestDb(pg), new FusionCache(new FusionCacheOptions()));
        await ProjectAsync(Book("Edition2014", "lucky.old"));
        await ProjectAsync(Book("Edition2024", "lucky.new"));
        (await KeysAsync(source, DndVersion.Edition2014)).Should().Equal("lucky.old");
        (await KeysAsync(source, DndVersion.Edition2024)).Should().Equal("lucky.new");

        await ProjectAsync(Book("Edition2014"));

        (await KeysAsync(source, DndVersion.Edition2014)).Should().Equal("lucky.old");
    }

    [Fact]
    public async Task An_empty_list_is_kept_for_thirty_seconds_only()
    {
        FeatureUseSource.EmptyDuration.Should().Be(TimeSpan.FromSeconds(30));
        // Zero stands for those seconds having passed.
        var source = new FeatureUseSource(new TestDb(pg), new FusionCache(new FusionCacheOptions()), TimeSpan.Zero);
        (await KeysAsync(source, DndVersion.Edition2014)).Should().BeEmpty();

        await ProjectAsync(Book("Edition2014", "lucky.old"));

        (await KeysAsync(source, DndVersion.Edition2014)).Should().Equal("lucky.old");
    }

    [Fact]
    public async Task The_list_is_read_anew_after_a_projection()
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
        var source = new FeatureUseSource(new TestDb(pg), caches.GetCache(LevelUpServiceCollectionExtensions.CacheName));
        var projector = new StructuredFactProjector(
            new TestDb(pg), [new LevelUpOptionsInvalidator(caches, new BookJobTracker(
            provider.GetRequiredService<IServiceScopeFactory>(), TimeProvider.System, NullLogger<BookJobTracker>.Instance))]);
        await projector.ProjectAsync(Book("Edition2014", "lucky.old"), TestContext.Current.CancellationToken);
        (await KeysAsync(source, DndVersion.Edition2014)).Should().Equal("lucky.old");

        await projector.ProjectAsync(Book("Edition2014", "lucky.new"), TestContext.Current.CancellationToken);

        (await KeysAsync(source, DndVersion.Edition2014)).Should().Equal("lucky.new");
    }
}
