using System.Collections.Concurrent;

using Xunit;
using Xunit.v3;

[assembly: CollectionBehavior(typeof(DndMcpAICsharpFun.Tests.Persistence.DatabaseCollectionFactory))]

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// Splits the collection "postgres" into one per test class. xUnit runs the classes of a collection one after another and
/// different collections side by side; with its own <see cref="PostgresFixture"/> (a database of its own) no class has to wait.
/// Every other collection is as xUnit makes it.
/// </summary>
public sealed class DatabaseCollectionFactory(IXunitTestAssembly assembly) : IXunitTestCollectionFactory
{
    private readonly CollectionPerClassTestCollectionFactory _standard = new(assembly);
    private readonly ConcurrentDictionary<Type, IXunitTestCollection> _own = new();

    public string DisplayName => "collection-per-class, also for \"postgres\"";

    public IXunitTestCollection Get(Type testClass)
    {
        var standard = _standard.Get(testClass);
        return standard.TestCollectionDisplayName != PostgresCollection.Name
            ? standard
            : _own.GetOrAdd(testClass, t => new XunitTestCollection(
                assembly, standard.CollectionDefinition, standard.DisableParallelization, $"{PostgresCollection.Name}: {t.FullName}"));
    }
}
