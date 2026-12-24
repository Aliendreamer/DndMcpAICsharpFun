using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Components;
using DndMcpAICsharpFun.Tests.LevelUp;
using DndMcpAICsharpFun.Tests.Maps;
using DndMcpAICsharpFun.Tests.Persistence;

using Xunit;
using Xunit.Sdk;
using Xunit.v3;

[assembly: TestCollectionOrderer(typeof(DndMcpAICsharpFun.Tests.Infrastructure.SlowStartFirstOrderer))]

namespace DndMcpAICsharpFun.Tests.Infrastructure;

/// <summary>
/// Only the time a run takes depends on this order: what runs longest goes first, so that nothing long is left alone at the end.
/// </summary>
public sealed class SlowStartFirstOrderer : ITestCollectionOrderer
{
    private static readonly string[] Longest =
    [
        KeycloakCollection.Name, "qdrant", // Qdrant starts anew in every run
        DatabaseClass<FightPanelsTests>(), DatabaseClass<RlsPolicyMatrixTests>(), DatabaseClass<RestRepositoryTests>(),
        DatabaseClass<HeroLevelUpServiceTests>(), DatabaseClass<CampaignPageTests>(), DatabaseClass<FightServiceTests>(),
        DatabaseClass<FightActorTests>(), DatabaseClass<MapRepositoryTests>(),
    ];

    public IReadOnlyCollection<TTestCollection> OrderTestCollections<TTestCollection>(IReadOnlyCollection<TTestCollection> testCollections)
        where TTestCollection : ITestCollection =>
        [.. testCollections.OrderBy(c => Rank(c.TestCollectionDisplayName))];

    private static string DatabaseClass<T>() => $"{PostgresCollection.Name}: {typeof(T).FullName}";

    private static int Rank(string collection)
    {
        var longest = Array.IndexOf(Longest, collection);
        if (longest >= 0) return longest;
        return collection.StartsWith(PostgresCollection.Name, StringComparison.Ordinal) ? Longest.Length : Longest.Length + 1;
    }
}
