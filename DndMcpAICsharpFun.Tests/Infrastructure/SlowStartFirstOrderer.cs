using DndMcpAICsharpFun.Tests.Components;
using DndMcpAICsharpFun.Tests.Persistence;

using Xunit;
using Xunit.Sdk;
using Xunit.v3;

[assembly: TestCollectionOrderer(typeof(DndMcpAICsharpFun.Tests.Infrastructure.SlowStartFirstOrderer))]

namespace DndMcpAICsharpFun.Tests.Infrastructure;

/// <summary>
/// Only the time a run takes depends on this order. Keycloak needs most of a minute to start and the longest test class
/// almost as long to run, so they go first; that class also starts Postgres. The tests without a database follow while the
/// containers start, and the other database classes come last, when their server is ready.
/// </summary>
public sealed class SlowStartFirstOrderer : ITestCollectionOrderer
{
    private static readonly string Longest = $"{PostgresCollection.Name}: {typeof(FightPanelsTests).FullName}";

    public IReadOnlyCollection<TTestCollection> OrderTestCollections<TTestCollection>(IReadOnlyCollection<TTestCollection> testCollections)
        where TTestCollection : ITestCollection =>
        [.. testCollections.OrderBy(c => Rank(c.TestCollectionDisplayName))];

    private static int Rank(string collection) =>
        collection == KeycloakCollection.Name ? 0
        : collection == Longest ? 1
        : collection.StartsWith(PostgresCollection.Name, StringComparison.Ordinal) ? 3
        : 2;
}
