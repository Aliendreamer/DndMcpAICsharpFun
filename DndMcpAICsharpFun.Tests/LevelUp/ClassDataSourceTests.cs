using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>A retrieval double whose diagnostic search answers from a list of (type, name, edition, fields) entities.</summary>
internal sealed class FakeLevelUpRetrieval : IEntityRetrievalService
{
    public List<EntityDiagnosticResult> Entities { get; } = [];
    public int DiagnosticCalls { get; private set; }

    public void Add(EntityType type, string name, string edition, string fieldsJson, string book = "PHB")
    {
        using var doc = JsonDocument.Parse(fieldsJson);
        Entities.Add(new EntityDiagnosticResult(
            $"{book.ToLowerInvariant()}.{type.ToString().ToLowerInvariant()}.{name.ToLowerInvariant().Replace(' ', '-')}",
            type, name, book, edition, 1, [], "p", doc.RootElement.Clone(), 1f));
    }

    public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) => Task.FromResult<EntityFullResult?>(null);

    public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
        Task.FromResult<IList<EntitySearchResult>>([]);

    public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) =>
        Task.FromResult(new EntitySetResult(0, 0, []));

    public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct)
    {
        DiagnosticCalls++;
        IList<EntityDiagnosticResult> hits = [.. Entities.Where(e =>
            (query.Type is null || e.Type == query.Type) && (query.Edition is null || e.Edition == query.Edition))];
        return Task.FromResult(hits);
    }
}

[Collection("postgres")]
public sealed class ClassDataSourceTests(PostgresFixture pg) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private const string ClassJson = """{"hd":{"number":1,"faces":6}}""";

    private async Task SeedTablesAsync(string sourceKey, string edition, string tableId)
    {
        var dir = TestPaths.RepoFile("5etools");
        var table = new FivetoolsTableProjection().BuildForBook(dir, sourceKey).Single(t => t.Id == tableId);
        var file = new CanonicalJsonFile("1", new CanonicalBookMetadata(sourceKey, edition, "x", sourceKey), [], [table], []);
        await new StructuredFactProjector(new TestDb(pg)).ProjectAsync(file, CancellationToken.None);
    }

    private ClassDataSource Source(FakeLevelUpRetrieval retrieval) =>
        new(retrieval, new TestDb(pg), new FusionCache(new FusionCacheOptions()));

    [Fact]
    public async Task Sorcerer2014_Table_HasCantripsAndSpellsKnown()
    {
        await SeedTablesAsync("PHB", "Edition2014", "phb14.table.sorcerer");
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.Class, "Sorcerer", "Edition2014", ClassJson);

        var data = await Source(fake).GetClassAsync("sorcerer", DndVersion.Edition2014, TestContext.Current.CancellationToken);

        data.Should().NotBeNull();
        data!.Name.Should().Be("Sorcerer");
        data.Table.Should().HaveCount(20);
        var one = data.Table.Single(r => r.Level == 1);
        one.Cantrips.Should().Be(4);
        one.SpellsKnown.Should().Be(2);
        one.Prepared.Should().BeNull();
        one.InvocationsKnown.Should().BeNull();
    }

    [Fact]
    public async Task Sorcerer2024_Table_UsesPreparedColumn()
    {
        await SeedTablesAsync("XPHB", "Edition2024", "phb24.table.sorcerer");
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.Class, "Sorcerer", "Edition2024", ClassJson, "XPHB");

        var data = await Source(fake).GetClassAsync("Sorcerer", DndVersion.Edition2024, TestContext.Current.CancellationToken);

        data.Should().NotBeNull();
        var one = data!.Table.Single(r => r.Level == 1);
        one.Cantrips.Should().Be(4);
        one.Prepared.Should().Be(2);
        one.SpellsKnown.Should().BeNull();
    }

    [Fact]
    public async Task UnknownClass_ReturnsNull()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.Class, "Sorcerer", "Edition2014", ClassJson);

        var source = Source(fake);
        (await source.GetClassAsync("Artificer", DndVersion.Edition2014, TestContext.Current.CancellationToken)).Should().BeNull();
        // right name, wrong edition: also null
        (await source.GetClassAsync("Sorcerer", DndVersion.Edition2024, TestContext.Current.CancellationToken)).Should().BeNull();
    }

    [Fact]
    public async Task SecondCall_IsServedFromCache()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.Class, "Fighter", "Edition2014", ClassJson);
        var source = Source(fake);

        await source.GetClassAsync("Fighter", DndVersion.Edition2014, TestContext.Current.CancellationToken);
        var after = fake.DiagnosticCalls;
        await source.GetClassAsync("Fighter", DndVersion.Edition2014, TestContext.Current.CancellationToken);

        after.Should().Be(1);
        fake.DiagnosticCalls.Should().Be(1);
    }

    [Theory]
    [InlineData("1st", 1)]
    [InlineData("12", 12)]
    [InlineData("—", null)]
    [InlineData("-", null)]
    [InlineData("", null)]
    public void LeadingInt_ParsesCells(string cell, int? expected) =>
        ClassDataSource.LeadingInt(cell).Should().Be(expected);
}
