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
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>A retrieval double whose diagnostic search answers from a list of (type, name, edition, fields) entities.</summary>
internal sealed class FakeLevelUpRetrieval : IEntityRetrievalService
{
    public List<EntityDiagnosticResult> Entities { get; } = [];
    private const int MaxTopK = 20;
    /// <summary>The canonical text of an entity, by id; empty when none was given.</summary>
    public Dictionary<string, string> Texts { get; } = [];
    /// <summary>Every read of the store so far, embedding searches and payload listings alike.</summary>
    public int DiagnosticCalls => _diagnosticCalls;
    /// <summary>Embedding (ranked) searches so far.</summary>
    public int EmbeddingCalls => _diagnosticCalls - _listCalls;
    public bool Throw { get; set; }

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

    private List<EntityDiagnosticResult> Matching(EntitySearchQuery q) =>
    [.. Entities.Where(e =>
        (q.Type is null || e.Type == q.Type) && (q.Edition is null || e.Edition == q.Edition)
        && (q.Name is null || e.Name == q.Name))];

    public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) =>
        Task.FromResult(new EntitySetResult(Matching(query).Count, 0, []));

    /// <summary>A structured payload listing (type, edition, exact name): no embedding. Counted in <see cref="DiagnosticCalls"/>
    /// too, which counts every read of the store.</summary>
    public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct)
    {
        Interlocked.Increment(ref _diagnosticCalls);
        Interlocked.Increment(ref _listCalls);
        if (Throw) throw new InvalidOperationException("retrieval down");
        return Task.FromResult<IReadOnlyList<EntityEnvelope>>([.. Matching(query).Select(e => new EntityEnvelope(
            e.Id, e.Type, e.Name, e.SourceBook, e.Edition, 1, new FirstAppearance(e.SourceBook, e.Edition, 1), [], [], Texts.GetValueOrDefault(e.Id, ""), e.Fields))]);
    }

    private int _listCalls;
    private int _diagnosticCalls;

    /// <summary>Payload listings (no embedding) so far.</summary>
    public int ListCalls => _listCalls;

    public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct)
    {
        Interlocked.Increment(ref _diagnosticCalls);
        if (Throw) throw new InvalidOperationException("retrieval down");
        IList<EntityDiagnosticResult> hits = [.. Entities.Where(e =>
            (query.Type is null || e.Type == query.Type) && (query.Edition is null || e.Edition == query.Edition))
            .Take(Math.Min(query.TopK, MaxTopK))]; // the real service clamps a ranked search to Retrieval:MaxTopK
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

    [Fact]
    public async Task MissingClass_IsRetriedAfterTheShortDuration()
    {
        var fake = new FakeLevelUpRetrieval();
        var source = new ClassDataSource(fake, new TestDb(pg), new FusionCache(new FusionCacheOptions()), TimeSpan.FromMilliseconds(200));
        var ct = TestContext.Current.CancellationToken;

        (await source.GetClassAsync("Artificer", DndVersion.Edition2014, ct)).Should().BeNull();
        await source.GetClassAsync("Artificer", DndVersion.Edition2014, ct);
        fake.DiagnosticCalls.Should().Be(2); // the exact-name read plus the case-insensitive listing, once

        await Task.Delay(600, ct);
        await source.GetClassAsync("Artificer", DndVersion.Edition2014, ct);
        fake.DiagnosticCalls.Should().Be(4);
    }

    [Fact]
    public async Task RetrievalFailure_IsNotCached()
    {
        var fake = new FakeLevelUpRetrieval { Throw = true };
        fake.Add(EntityType.Class, "Fighter", "Edition2014", ClassJson);
        var source = Source(fake);
        var ct = TestContext.Current.CancellationToken;

        await FluentActions.Awaiting(() => source.GetClassAsync("Fighter", DndVersion.Edition2014, ct)).Should().ThrowAsync<Exception>();
        fake.Throw = false;

        (await source.GetClassAsync("Fighter", DndVersion.Edition2014, ct)).Should().NotBeNull();
    }

    [Fact]
    public async Task SubclassAndClassOfTheSameName_DoNotShareACacheEntry()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.Class, "Fighter", "Edition2014", ClassJson);
        fake.Add(EntityType.Subclass, "Fighter", "Edition2014", """{"className":"Fighter"}""");
        var source = Source(fake);
        var ct = TestContext.Current.CancellationToken;

        (await source.GetClassAsync("Fighter", DndVersion.Edition2014, ct)).Should().NotBeNull();
        (await source.GetSubclassAsync("Fighter", DndVersion.Edition2014, ct)).Should().NotBeNull();
    }

    [Fact]
    public async Task AfterWarmup_TheEnginesFirstRequestsAreAllCacheHits()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.Class, "Wizard", "Edition2014", ClassJson);
        fake.Add(EntityType.Class, "Fighter", "Edition2014", StyleClass("FS:F"));
        fake.Add(EntityType.Feat, "Tough", "Edition2014", """{}""");
        var source = Source(fake);
        var ct = TestContext.Current.CancellationToken;
        var warmup = new ClassDataWarmup(
            new ServiceCollection().BuildServiceProvider().GetRequiredService<IServiceScopeFactory>(),
            NullLogger<ClassDataWarmup>.Instance, TimeSpan.Zero);

        await warmup.WarmAsync(source, ct);
        var warmed = fake.DiagnosticCalls;
        warmed.Should().BeGreaterThan(0);

        // What LevelUpEngine.PlanStepAsync asks for, with the class name it passes (never the warm-up's empty one).
        await source.GetClassAsync("Wizard", DndVersion.Edition2014, ct);
        await source.GetClassAsync("Fighter", DndVersion.Edition2014, ct);
        await source.OptionsAsync(ChoiceListKind.Subclass, "Wizard", 0, DndVersion.Edition2014, ct);
        await source.OptionsAsync(ChoiceListKind.Feat, "Wizard", 0, DndVersion.Edition2014, ct);
        await source.OptionsAsync(ChoiceListKind.Feat, "Fighter", 0, DndVersion.Edition2014, ct);
        await source.OptionsAsync(ChoiceListKind.Cantrip, "Wizard", 0, DndVersion.Edition2014, ct);
        for (var level = 1; level <= 9; level++)
            await source.OptionsAsync(ChoiceListKind.Spell, "Wizard", level, DndVersion.Edition2014, ct);
        await source.OptionsAsync(ChoiceListKind.FightingStyle, "Fighter", 0, DndVersion.Edition2014, ct);
        await source.OptionsAsync(ChoiceListKind.Invocation, "Warlock", 0, DndVersion.Edition2014, ct);
        await source.OptionsAsync(ChoiceListKind.Metamagic, "Sorcerer", 0, DndVersion.Edition2014, ct);
        await source.OptionsAsync(ChoiceListKind.Maneuver, "Fighter", 0, DndVersion.Edition2014, ct);
        await source.OptionsAsync(ChoiceListKind.EpicBoon, "Fighter", 0, DndVersion.Edition2024, ct);

        fake.DiagnosticCalls.Should().Be(warmed);
    }

    [Fact]
    public async Task Invocations_AreAllOffered_PastTheSearchClamp()
    {
        var fake = new FakeLevelUpRetrieval();
        for (var i = 1; i <= 40; i++)
            fake.Add(EntityType.Lore, $"Invocation {i:00}", "Edition2014", """{"category":"Eldritch Invocations"}""");
        fake.Add(EntityType.Lore, "Some Other Lore", "Edition2014", """{"category":"Adventure Types"}""");

        var options = await Source(fake).OptionsAsync(
            ChoiceListKind.Invocation, "Warlock", 0, DndVersion.Edition2014, TestContext.Current.CancellationToken);

        options.Should().HaveCount(40);
        fake.EmbeddingCalls.Should().Be(0);
    }

    [Fact]
    public async Task AnInvocationWhoseTextSaysSo_IsRepeatable()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.Lore, "Agonizing Blast", "Edition2024", """{"category":"Eldritch Invocations"}""", "XPHB");
        fake.Add(EntityType.Lore, "Devil's Sight", "Edition2024", """{"category":"Eldritch Invocations"}""", "XPHB");
        // As books/canonical/phb24.json prints it.
        fake.Texts["xphb.lore.agonizing-blast"] = "Repeatable. You can gain this invocation more than once.";

        var options = await Source(fake).OptionsAsync(
            ChoiceListKind.Invocation, "Warlock", 0, DndVersion.Edition2024, TestContext.Current.CancellationToken);

        options.Single(o => o.Name == "Agonizing Blast").Repeatable.Should().BeTrue();
        options.Single(o => o.Name == "Devil's Sight").Repeatable.Should().BeFalse();
    }

    [Fact]
    public async Task SubclassLookup_IgnoresCase()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.Subclass, "Way of the Open Hand", "Edition2014", """{"className":"Monk"}""");
        var source = Source(fake);
        var ct = TestContext.Current.CancellationToken;

        (await source.GetSubclassAsync("way of the open hand", DndVersion.Edition2014, ct)).Should().NotBeNull();
    }

    [Fact]
    public async Task ClassSubclassAndNamedOptionLookups_UseThePayloadFilter_NotAnEmbeddingSearch()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.Class, "Sorcerer", "Edition2014", ClassJson);
        fake.Add(EntityType.Subclass, "Wild Magic", "Edition2014", """{"className":"Sorcerer"}""");
        fake.Add(EntityType.Lore, "Careful Spell", "Edition2014", """{"category":"Metamagic Options"}""", "TCE");
        var source = Source(fake);
        var ct = TestContext.Current.CancellationToken;

        (await source.GetClassAsync("Sorcerer", DndVersion.Edition2014, ct)).Should().NotBeNull();
        (await source.GetSubclassAsync("Wild Magic", DndVersion.Edition2014, ct)).Should().NotBeNull();
        (await source.OptionsAsync(ChoiceListKind.Metamagic, "Sorcerer", 0, DndVersion.Edition2014, ct))
            .Select(o => o.Name).Should().Equal("Careful Spell");

        fake.EmbeddingCalls.Should().Be(0);
        fake.ListCalls.Should().BeGreaterThan(2);
    }

    [Fact]
    public async Task HpPerLevel_IsReadFromTheHandAddedFieldOfTheEntity()
    {
        var fake = new FakeLevelUpRetrieval();
        // Shapes as hand-added in books/canonical (phb14 Tough, Hill Dwarf subrace, Draconic Bloodline).
        fake.Add(EntityType.Feat, "Tough", "Edition2014", """{"hpPerLevel":{"amount":2,"per":"character"},"_handAddedFields":["hpPerLevel"]}""");
        fake.Add(EntityType.Feat, "Alert", "Edition2014", """{}""");
        fake.Add(EntityType.Subclass, "Draconic Bloodline", "Edition2014", """{"className":"Sorcerer","hpPerLevel":{"amount":1,"per":"class"}}""");
        var source = Source(fake);
        var ct = TestContext.Current.CancellationToken;

        (await source.GetHpPerLevelAsync(EntityType.Feat, "Tough", DndVersion.Edition2014, ct)).Should().Be(new HpPerLevel(2, "character"));
        (await source.GetHpPerLevelAsync(EntityType.Subclass, "Draconic Bloodline", DndVersion.Edition2014, ct)).Should().Be(new HpPerLevel(1, "class"));
        (await source.GetHpPerLevelAsync(EntityType.Feat, "Alert", DndVersion.Edition2014, ct)).Should().BeNull();
        (await source.GetHpPerLevelAsync(EntityType.Feat, "Nothing", DndVersion.Edition2014, ct)).Should().BeNull();
        fake.EmbeddingCalls.Should().Be(0);
    }

    private static string StyleClass(string code) =>
        $$$"""{"hd":{"number":1,"faces":10},"optionalfeatureProgression":[{"name":"Fighting Style","featureType":["{{{code}}}"],"progression":{"1":1}}]}""";

    [Fact]
    public async Task FightingStyle2014_FilteredByTheClassFeatureTypeCode()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.Class, "Fighter", "Edition2014", StyleClass("FS:F"));
        fake.Add(EntityType.Class, "Paladin", "Edition2014", StyleClass("FS:P"));
        fake.Add(EntityType.Class, "Ranger", "Edition2014", StyleClass("FS:R"));
        // featureType values as in 5etools optionalfeatures.json; entity shapes as in books/canonical/tce.json.
        fake.Add(EntityType.Lore, "Superior Technique", "Edition2014", """{"category":"Fighting Style Options","featureType":["FS:F"]}""", "TCE");
        fake.Add(EntityType.Lore, "Blessed Warrior", "Edition2014", """{"category":"Fighting Style Options","featureType":["FS:P"]}""", "TCE");
        fake.Add(EntityType.Lore, "Druidic Warrior", "Edition2014", """{"category":"Fighting Style Options","featureType":["FS:R"]}""", "TCE");
        fake.Add(EntityType.Lore, "Interception", "Edition2014", """{"category":"Fighting Style Options","featureType":["FS:F","FS:P"]}""", "TCE");
        var source = Source(fake);
        var ct = TestContext.Current.CancellationToken;

        async Task<string[]> Styles(string cls) =>
            [.. (await source.OptionsAsync(ChoiceListKind.FightingStyle, cls, 0, DndVersion.Edition2014, ct)).Select(o => o.Name)];

        (await Styles("Fighter")).Should().Equal("Interception", "Superior Technique");
        (await Styles("Paladin")).Should().Equal("Blessed Warrior", "Interception");
        (await Styles("Ranger")).Should().Equal("Druidic Warrior");
    }

    [Fact]
    public async Task FightingStyle2014_NoFeatureType_OrOtherCategory_OrClassWithoutData_IsNotOffered()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.Class, "Fighter", "Edition2014", StyleClass("FS:F"));
        fake.Add(EntityType.Class, "Bard", "Edition2014", ClassJson);
        fake.Add(EntityType.Lore, "Dueling", "Edition2014", """{"category":"Fighting Style Options"}""", "TCE");
        fake.Add(EntityType.Lore, "Protection", "Edition2014", """{"category":"Adventure Types","featureType":["FS:F"]}""", "GGR");
        fake.Add(EntityType.Lore, "Defense", "Edition2014", """{"category":"Fighting Style Options","featureType":["FS:F"]}""", "TCE");
        var source = Source(fake);
        var ct = TestContext.Current.CancellationToken;

        (await source.OptionsAsync(ChoiceListKind.FightingStyle, "Fighter", 0, DndVersion.Edition2014, ct))
            .Select(o => o.Name).Should().Equal("Defense");
        (await source.OptionsAsync(ChoiceListKind.FightingStyle, "Bard", 0, DndVersion.Edition2014, ct)).Should().BeEmpty();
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
