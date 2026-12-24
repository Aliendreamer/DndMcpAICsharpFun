using DndMcpAICsharpFun.Tests.Auth;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Components;
using DndMcpAICsharpFun.Tests.Langfuse;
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
        KeycloakCollection.Name, "qdrant", OwnClass<S3MapImageStoreTests>(), // the last two start a container in every run
        DatabaseClass<FightPanelsTests>(), DatabaseClass<RlsPolicyMatrixTests>(), DatabaseClass<RestRepositoryTests>(),
        DatabaseClass<HeroLevelUpServiceTests>(), DatabaseClass<CampaignPageTests>(), DatabaseClass<FightServiceTests>(),
        DatabaseClass<FightActorTests>(), DatabaseClass<MapRepositoryTests>(),
        OwnClass<LevelPlanRecordingTests>(), OwnClass<LangfuseDatasetIdsTests>(), OwnClass<KeycloakDiscoveryCheckTests>(),
    ];

    public IReadOnlyCollection<TTestCollection> OrderTestCollections<TTestCollection>(IReadOnlyCollection<TTestCollection> testCollections)
        where TTestCollection : ITestCollection =>
        [.. testCollections.OrderBy(c => Rank(c.TestCollectionDisplayName))];

    private static string DatabaseClass<T>() => $"{PostgresCollection.Name}: {typeof(T).FullName}";

    /// <summary>The name xunit gives the collection of a class without one, up to its id.</summary>
    private static string OwnClass<T>() => $"Test collection for {typeof(T).FullName} (";

    private static int Rank(string collection)
    {
        var longest = Array.FindIndex(Longest, l => l.EndsWith('(') ? collection.StartsWith(l, StringComparison.Ordinal) : collection == l);
        if (longest >= 0) return longest;
        return collection.StartsWith(PostgresCollection.Name, StringComparison.Ordinal) ? Longest.Length : Longest.Length + 1;
    }
}
