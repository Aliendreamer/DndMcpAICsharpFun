using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Mcp;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Features.VectorStore.Entities;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities.Mcp;

file sealed class FakeRagService : IRagRetrievalService
{
    public IList<RetrievalResult> Results { get; set; } = [];
    public Task<IList<RetrievalResult>> SearchAsync(RetrievalQuery query, CancellationToken ct = default)
        => Task.FromResult(Results);
    public Task<IList<RetrievalDiagnosticResult>> SearchDiagnosticAsync(RetrievalQuery query, CancellationToken ct = default)
        => Task.FromResult<IList<RetrievalDiagnosticResult>>([]);
}

file sealed class FakeEntityService : IEntityRetrievalService
{
    public EntityFullResult? GetResult { get; set; }
    public IList<EntitySearchResult> SearchResults { get; set; } = [];
    public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) => Task.FromResult(GetResult);
    public EntitySetResult SetResult { get; set; } = new(0, 0, []);
    public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) => Task.FromResult(SearchResults);
    public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) => Task.FromResult(SetResult);
    public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) => Task.FromResult<IList<EntityDiagnosticResult>>([]);
}

file sealed class RecordingEntityService : IEntityRetrievalService
{
    public List<EntitySearchQuery> Queries { get; } = [];
    public string? EmptyForBook { get; init; }
    public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) => Task.FromResult<EntityFullResult?>(null);
    public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct)
    {
        Queries.Add(query);
        IList<EntitySearchResult> hits = query.SourceBook is not null && query.SourceBook == EmptyForBook
            ? []
            : [new EntitySearchResult("phb.spell.fireball", EntityType.Spell, "Fireball", "PHB", "Edition2014", null, [], "8d6", 0.9f)];
        return Task.FromResult(hits);
    }
    public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) => Task.FromResult(new EntitySetResult(0, 0, []));
    public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) => Task.FromResult<IList<EntityDiagnosticResult>>([]);
}

file sealed class FuncEntityService(Func<EntitySearchQuery, IList<EntitySearchResult>> search) : IEntityRetrievalService
{
    public List<EntitySearchQuery> Queries { get; } = [];
    public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) => Task.FromResult<EntityFullResult?>(null);
    public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct)
    {
        Queries.Add(query);
        return Task.FromResult(search(query));
    }
    public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) => Task.FromResult(new EntitySetResult(0, 0, []));
    public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) => Task.FromResult<IList<EntityDiagnosticResult>>([]);
}

file sealed class FakeFusedService : IFusedRetrievalService
{
    public IReadOnlyList<FusedCandidate> FusedResults { get; set; } = [];

    public Task<IReadOnlyList<FusedCandidate>> SearchAsync(string query, int topK, CancellationToken ct = default)
        => Task.FromResult(FusedResults);
}

file sealed class ByIdEntityService(IEnumerable<EntityEnvelope> all, IList<EntitySearchResult>? search = null) : IEntityRetrievalService
{
    private readonly Dictionary<string, EntityEnvelope> _byId = all.ToDictionary(e => e.Id, StringComparer.Ordinal);
    /// <summary>The id lists of every batched fetch.</summary>
    public List<IReadOnlyList<string>> BatchCalls { get; } = [];
    /// <summary>The ids fetched one at a time.</summary>
    public List<string> SingleCalls { get; } = [];
    public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct)
    {
        SingleCalls.Add(id);
        return Task.FromResult(_byId.TryGetValue(id, out var e) ? new EntityFullResult(e) : null);
    }
    public Task<IReadOnlyDictionary<string, EntityFullResult>> GetByIdsAsync(IReadOnlyList<string> ids, CancellationToken ct)
    {
        BatchCalls.Add(ids);
        return Task.FromResult<IReadOnlyDictionary<string, EntityFullResult>>(
            ids.Where(_byId.ContainsKey).Distinct().ToDictionary(i => i, i => new EntityFullResult(_byId[i])));
    }
    public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) => Task.FromResult(search ?? []);
    public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) => Task.FromResult(new EntitySetResult(0, 0, []));
    public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) => Task.FromResult<IList<EntityDiagnosticResult>>([]);
}

public class DndMcpToolsTests
{
    private static ChunkMetadata Metadata(string sourceBook = "PHB") =>
        new(sourceBook, DndVersion.Edition2014, ContentCategory.Spell, null, "Spells", 150, 0);

    private static DndMcpTools MakeTools(
        IRagRetrievalService? rag = null,
        IEntityRetrievalService? entity = null,
        IFusedRetrievalService? fused = null,
        NamedEntityLookup? lookup = null) =>
        new(rag ?? new FakeRagService(), entity ?? new FakeEntityService(), fused ?? new FakeFusedService(), lookup);

    private static NamedEntityLookup LookupOf(params (string Id, string Name, EntityType Type, string Text)[] rows)
    {
        var hits = rows.Select(r => new EntitySearchHit(
            new EntityEnvelope(r.Id, r.Type, r.Name, r.Id.Split('.')[0].ToUpperInvariant(), "Edition2014", null,
                new FirstAppearance("PHB", "Edition2014"), [], [], r.Text, default), 0f, r.Id)).ToList();
        var store = NSubstitute.Substitute.For<DndMcpAICsharpFun.Features.VectorStore.Entities.IEntityVectorStore>();
        store.ScrollAllAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult<IReadOnlyList<EntitySearchHit>>(hits));
        return new NamedEntityLookup(store, Microsoft.Extensions.Logging.Abstractions.NullLogger<NamedEntityLookup>.Instance, TimeProvider.System);
    }

    [Fact]
    public async Task search_lore_returns_json_with_results()
    {
        var fakeRag = new FakeRagService
        {
            Results = [new RetrievalResult("Fireball deals 8d6 fire damage.", Metadata(), 0.95f)]
        };
        var tools = MakeTools(rag: fakeRag);

        var result = await tools.search_lore("fireball", ct: TestContext.Current.CancellationToken);

        result.Should().Contain("Fireball");
        result.Should().Contain("PHB");
    }

    [Fact]
    public async Task search_lore_with_no_results_returns_message()
    {
        var tools = MakeTools();

        var result = await tools.search_lore("xyzzy", ct: TestContext.Current.CancellationToken);

        result.Should().Be("No lore results found.");
    }

    [Theory]
    [InlineData("search_lore")]
    [InlineData("search_entities")]
    [InlineData("list_entities")]
    public void Search_tools_take_no_filter_that_hides_everything(string tool) =>
        // Only 2014 books are indexed and no entity carries an SRD flag: such an argument only ever hid the answer.
        typeof(DndMcpTools).GetMethod(tool)!.GetParameters().Select(p => p.Name)
            .Should().NotContain(["version", "category", "srd", "srd52"]);

    [Fact]
    public async Task search_entities_gives_the_text_unescaped()
    {
        var tools = MakeTools(entity: new FakeEntityService
        {
            SearchResults = [new EntitySearchResult("phb14.feat.healer", EntityType.Feat, "Healer",
                "PHB", "Edition2014", null, [], "restore 1d6 + 4 of the creature’s hit points", 0.9f)]
        });

        (await tools.search_entities("healer", ct: TestContext.Current.CancellationToken)).Should().Contain("\"text\":\"[2014] restore 1d6 + 4 of the creature’s hit points\"");
    }


    [Fact]
    public async Task SearchEntities_TagsText()
    {
        var tools = MakeTools(entity: new FakeEntityService { SearchResults = [Spell("Fireball", "phb14.spell.fireball")] });
        (await tools.search_entities("fireball", ct: TestContext.Current.CancellationToken)).Should().Contain("\"text\":\"[2014] Fireball text\"");
    }

    [Fact]
    public async Task SearchLore_TagsPassageFromDisplayName()
    {
        var rag = new FakeRagService { Results = [new RetrievalResult("Cover rules.", Metadata("Player's Handbook 2024"), 0.9f)] };
        (await MakeTools(rag: rag).search_lore("cover", ct: TestContext.Current.CancellationToken)).Should().Contain("\"text\":\"[2024] Cover rules.\"");
    }

    [Fact]
    public void IsFusedLore_OnlyEntityHitsWithALoreId()
    {
        DndMcpTools.IsFusedLore(new FusedCandidate("entity", "xphb.lore.thay", "Thay", "t", 0.5, "XPHB")).Should().BeTrue();
        DndMcpTools.IsFusedLore(new FusedCandidate("entity", "xphb.spell.fireball", "Fireball", "t", 0.5, "XPHB")).Should().BeFalse();
        DndMcpTools.IsFusedLore(new FusedCandidate("prose", "xphb.lore.thay", "Thay", "t", 0.5, "XPHB")).Should().BeFalse();
    }

    [Fact]
    public async Task SearchLore_WithEdition_PutsPreferredFirstAndKeepsOneOfTheOther()
    {
        var rag = new FakeRagService
        {
            Results =
            [
                new RetrievalResult("new1", Metadata("Player's Handbook 2024"), 0.9f),
                new RetrievalResult("new2", Metadata("Player's Handbook 2024"), 0.8f),
                new RetrievalResult("new3", Metadata("Player's Handbook 2024"), 0.7f),
                new RetrievalResult("old1", Metadata("Player's Handbook"), 0.6f),
                new RetrievalResult("old2", Metadata("Player's Handbook"), 0.5f),
                new RetrievalResult("old3", Metadata("Player's Handbook"), 0.4f),
            ],
        };

        var json = await MakeTools(rag: rag).search_lore("cover", topK: 4, edition: "2014", TestContext.Current.CancellationToken);

        var texts = System.Text.Json.JsonDocument.Parse(json).RootElement.EnumerateArray()
            .Select(e => e.GetProperty("text").GetString()).ToArray();
        texts.Should().Equal("[2014] old1", "[2014] old2", "[2014] old3", "[2024] new1");
    }

    [Fact]
    public async Task SearchDnd_TagsEntityAndProse()
    {
        var fused = new FakeFusedService
        {
            FusedResults =
            [
                new FusedCandidate("entity", "xphb.spell.fireball", "Fireball", "3rd-level.", 0.9, "XPHB"),
                new FusedCandidate("prose", "uuid", "Cover", "Half cover.", 0.8, "PlayerHandbook 2014", 197),
            ]
        };
        var json = await MakeTools(fused: fused).search_dnd("fireball", ct: TestContext.Current.CancellationToken);
        json.Should().Contain("\"text\":\"[2024] 3rd-level.\"").And.Contain("\"text\":\"[2014] Half cover.\"");
    }


    private static IEntityRetrievalService RuleHits(params (string Id, EntityType Type, string Book, string Text, float Score)[] rows) =>
        new FuncEntityService(_ => [.. rows.Select(r => new EntitySearchResult(r.Id, r.Type, r.Id, r.Book, "Edition2014", 182, [], r.Text, r.Score))]);

    private static IFusedRetrievalService LionLeap() => new FakeFusedService
    {
        FusedResults = [new FusedCandidate("prose", "uuid", "Lion", "Running Leap.", 0.25, "Monster Manual 2014", 331)]
    };

    [Fact]
    public async Task SearchDnd_PutsTheBestCoreRuleOfTheChatEditionFirst()
    {
        // The reranker preferred a lion's leap to the PHB Jumping rule ("how far can a character jump").
        var entities = RuleHits(
            ("dmg14.rule.bomb", EntityType.Rule, "DMG", "Bomb.", 0.686f),
            ("phb14.rule.jumping", EntityType.Rule, "PHB", "Jumping. High Jump: 3 + your Strength modifier.", 0.694f),
            ("phb14.spell.jump", EntityType.Spell, "PHB", "Jump spell.", 1f),
            ("phb24.rule.high-jump", EntityType.Rule, "XPHB", "High Jump.", 0.9f));
        using var doc = Parse(await MakeTools(entity: entities, fused: LionLeap()).search_dnd("how far can I jump", edition: "2014", ct: TestContext.Current.CancellationToken));

        var first = doc.RootElement[0];
        first.GetProperty("id").GetString().Should().Be("phb14.rule.jumping");
        first.GetProperty("source").GetString().Should().Be("entity");
        first.GetProperty("text").GetString().Should().Be("[2014] Jumping. High Jump: 3 + your Strength modifier.");
        doc.RootElement.EnumerateArray().Select(e => e.GetProperty("id").GetString()).Should().Contain("uuid");
    }

    [Fact]
    public async Task SearchDnd_AddsNoRuleWithoutAChatEdition()
    {
        var entities = RuleHits(("phb14.rule.jumping", EntityType.Rule, "PHB", "Jumping.", 0.7f));
        using var doc = Parse(await MakeTools(entity: entities, fused: LionLeap()).search_dnd("how far can I jump", ct: TestContext.Current.CancellationToken));

        doc.RootElement.EnumerateArray().Select(e => e.GetProperty("id").GetString()).Should().Equal("uuid");
    }

    [Fact]
    public async Task SearchDnd_AddsOnlyRulesAndConditions_AndNotTwice()
    {
        var onlyItem = RuleHits(("dmg14.magicitem.ioun-stone", EntityType.MagicItem, "DMG", "Ioun stone.", 0.9f));
        using (var doc = Parse(await MakeTools(entity: onlyItem, fused: LionLeap()).search_dnd("jump", edition: "2014", ct: TestContext.Current.CancellationToken)))
            doc.RootElement.EnumerateArray().Select(e => e.GetProperty("id").GetString()).Should().Equal("uuid");

        var already = new FakeFusedService
        {
            FusedResults = [new FusedCandidate("entity", "phb14.rule.jumping", "Jumping", "Jumping.", 0.9, "PHB")]
        };
        var entities = RuleHits(("phb14.rule.jumping", EntityType.Rule, "PHB", "Jumping.", 0.7f));
        using (var doc = Parse(await MakeTools(entity: entities, fused: already).search_dnd("jump", edition: "2014", ct: TestContext.Current.CancellationToken)))
            doc.RootElement.EnumerateArray().Select(e => e.GetProperty("id").GetString()).Should().Equal("phb14.rule.jumping");
    }


    [Fact]
    public async Task SearchDnd_ALowerRankedRuleComesWithItsWholeText()
    {
        // "ritual casting time": unscored name matches (classes that list rituals) fill the top places, in the
        // rule's own book too, so the Rituals rule would come as a 240-character snippet cut before "spell slot".
        const string whole = "Rituals. The ritual version of a spell takes 10 minutes longer to cast than normal. "
            + "It also doesn't expend a spell slot.";
        var entities = NSubstitute.Substitute.For<IEntityRetrievalService>();
        static EntitySearchResult Hit(string id, EntityType type, float score, string text = "x") =>
            new(id, type, id, "PHB", "Edition2014", 201, [], text, score);
        entities.SearchAsync(Arg.Is<EntitySearchQuery>(q => q.Type == null), Arg.Any<CancellationToken>())
            .Returns([Hit("phb14.class.bard", EntityType.Class, 0), Hit("phb14.class.wizard", EntityType.Class, 0),
                Hit("phb14.rule.caasting-time", EntityType.Rule, 0), Hit("phb14.rule.rituals", EntityType.Rule, 0.76f, "Rituals. It al…")]);
        entities.SearchAsync(Arg.Is<EntitySearchQuery>(q => q.Type == EntityType.Rule), Arg.Any<CancellationToken>())
            .Returns([Hit("phb14.rule.caasting-time", EntityType.Rule, 0), Hit("phb14.rule.longer-casting-times", EntityType.Rule, 0)]);
        entities.GetByIdAsync("phb14.rule.rituals", Arg.Any<CancellationToken>())
            .Returns(new EntityFullResult(new EntityEnvelope("phb14.rule.rituals", EntityType.Rule, "Rituals", "PHB", "Edition2014",
                201, new FirstAppearance("PHB", "Edition2014"), [], [], whole, default)));

        using var doc = Parse(await MakeTools(entity: entities, fused: LionLeap()).search_dnd("ritual casting time", edition: "2014", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].GetProperty("text").GetString().Should().Be("[2014] " + whole);
    }

    [Fact]
    public async Task GetEntity_TagsCanonicalText()
    {
        var envelope = new EntityEnvelope("phb.spell.fireball", EntityType.Spell, "Fireball", "PHB", "Edition2014", 241,
            new FirstAppearance("PHB", "Edition2014"), [], [], "A bright streak.", default);
        var tools = MakeTools(entity: new FakeEntityService { GetResult = new EntityFullResult(envelope) });

        (await tools.get_entity("phb.spell.fireball", ct: TestContext.Current.CancellationToken)).Should().Contain("\"canonicalText\":\"[2014] A bright streak.\"");
        (await tools.get_entity("phb.spell.fireball", part: 1, ct: TestContext.Current.CancellationToken)).Should().Contain("\"canonicalText\":\"[2014] ");
    }

    private static DndMcpTools MonkTools()
    {
        const string text = "Monk intro.\nFlurry of Blows\nImmediately after you take the Attack action, you make two strikes.\nStep of the Wind\nYou spend ki to dash.";
        var envelope = new EntityEnvelope("phb.class.monk", EntityType.Class, "Monk", "PHB", "Edition2014", 76,
            new FirstAppearance("PHB", "Edition2014"), [], [], text, default);
        return MakeTools(entity: new FakeEntityService { GetResult = new EntityFullResult(envelope) });
    }

    [Fact]
    public async Task GetEntity_Section_ReturnsOnlyTheFeature()
    {
        var json = await MonkTools().get_entity("phb.class.monk", section: "Flurry of Blows", ct: TestContext.Current.CancellationToken);

        json.Should().Contain("\"id\":\"phb.class.monk\"").And.Contain("\"name\":\"Monk\"")
            .And.Contain("\"book\":").And.Contain("\"page\":").And.Contain("\"edition\":\"Edition2014\"")
            .And.Contain("\"section\":\"Flurry of Blows\"")
            .And.Contain("[2014] Flurry of Blows").And.Contain("two strikes")
            .And.NotContain("Step of the Wind").And.NotContain("Monk intro");
    }

    [Fact]
    public async Task GetEntity_UnknownSection_ReturnsWholeEntry()
    {
        var json = await MonkTools().get_entity("phb.class.monk", section: "Quivering Palm", ct: TestContext.Current.CancellationToken);
        json.Should().Contain("Monk intro").And.Contain("Step of the Wind").And.NotContain("\"section\":");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(" ,. ")]
    public async Task GetEntity_BlankOrPunctuationSection_ReturnsWholeEntry(string? section)
    {
        var json = await MonkTools().get_entity("phb.class.monk", section: section, ct: TestContext.Current.CancellationToken);
        json.Should().Contain("Monk intro").And.Contain("Step of the Wind");
    }

    [Fact]
    public async Task GetEntity_SectionWinsOverPart()
    {
        var json = await MonkTools().get_entity("phb.class.monk", part: 1, section: "Step of the Wind", ct: TestContext.Current.CancellationToken);
        json.Should().Contain("You spend ki to dash").And.NotContain("Flurry of Blows");
    }

    [Fact]
    public async Task ListEntities_TagsName()
    {
        var entity = new FakeEntityService
        {
            SetResult = new EntitySetResult(1, 1, [new EntitySetRow("xmm.monster.a", EntityType.Monster, "Aboleth", "XMM", 10, "10", null, null)])
        };
        (await MakeTools(entity: entity).list_entities(type: "Monster", ct: TestContext.Current.CancellationToken)).Should().Contain("\"name\":\"[2024] Aboleth\"");
    }

    private static EntitySearchResult Hit(string id, string name, string book, string edition, EntityType type = EntityType.Class) =>
        new(id, type, name, book, edition, null, [], name + " text", 0.9f);

    [Fact]
    public async Task SearchEntities_EditionPrefersAndFetchesExtra()
    {
        var hits = new List<EntitySearchResult>
        {
            Hit("xphb.class.a", "A", "XPHB", "Edition2024"), Hit("xphb.class.b", "B", "XPHB", "Edition2024"),
            Hit("xphb.class.c", "C", "XPHB", "Edition2024"), Hit("xphb.class.d", "D", "XPHB", "Edition2024"),
            Hit("phb.class.monk", "Monk", "PHB", "Edition2014"),
            Hit("xphb.class.e", "E", "XPHB", "Edition2024"), Hit("xphb.class.f", "F", "XPHB", "Edition2024"),
            Hit("xphb.class.g", "G", "XPHB", "Edition2024"), Hit("xphb.class.h", "H", "XPHB", "Edition2024"),
        };
        var entities = new FuncEntityService(_ => hits);

        var json = await MakeTools(entity: entities).search_entities("monk", topK: 3, edition: "2014", ct: TestContext.Current.CancellationToken);

        entities.Queries[0].TopK.Should().Be(9);
        using var doc = System.Text.Json.JsonDocument.Parse(json);
        doc.RootElement.GetArrayLength().Should().Be(3);
        doc.RootElement[0].GetProperty("name").GetString().Should().Be("Monk");
    }

    [Fact]
    public async Task SearchEntities_NoEdition_OrderUnchanged()
    {
        var entities = new FuncEntityService(_ =>
            [Hit("xphb.class.a", "A", "XPHB", "Edition2024"), Hit("phb.class.monk", "Monk", "PHB", "Edition2014"),
             Hit("xphb.class.c", "C", "XPHB", "Edition2024")]);

        var json = await MakeTools(entity: entities).search_entities("monk", topK: 3, ct: TestContext.Current.CancellationToken);

        entities.Queries[0].TopK.Should().Be(3);
        using var doc = System.Text.Json.JsonDocument.Parse(json);
        doc.RootElement.EnumerateArray().Select(e => e.GetProperty("name").GetString()).Should().Equal("A", "Monk", "C");
    }

    [Fact]
    public async Task Search_entities_basilisk_in_2014_chat_leads_with_2014()
    {
        var entities = new FuncEntityService(_ =>
            [Hit("xmm.lore.basilisk", "Basilisk", "XMM", "Edition2024", EntityType.Lore),
             Hit("mm.lore.basilisk", "Basilisk", "MM", "Edition2014", EntityType.Lore),
             Hit("mm.monster.basilisk", "Basilisk", "MM", "Edition2014", EntityType.Monster)]);

        var json = await MakeTools(entity: entities).search_entities("basilisk", topK: 3, edition: "2014", ct: TestContext.Current.CancellationToken);

        using var doc = System.Text.Json.JsonDocument.Parse(json);
        // The 2014 edition leads (the 2014 stat block, then its lore), and the 2024 lore trails.
        doc.RootElement[0].GetProperty("id").GetString().Should().Be("mm.monster.basilisk");
        doc.RootElement[1].GetProperty("id").GetString().Should().Be("mm.lore.basilisk");
        doc.RootElement[2].GetProperty("id").GetString().Should().Be("xmm.lore.basilisk");
    }

    private sealed class ClassTextService(
        Func<EntitySearchQuery, IList<EntitySearchResult>> search, Dictionary<string, string> texts) : IEntityRetrievalService
    {
        public List<EntitySearchQuery> Queries { get; } = [];
        public List<string> Fetched { get; } = [];
        public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct)
        {
            Fetched.Add(id);
            if (!texts.TryGetValue(id, out var text)) return Task.FromResult<EntityFullResult?>(null);
            var edition = id.StartsWith("xphb", StringComparison.Ordinal) ? "Edition2024" : "Edition2014";
            var envelope = new EntityEnvelope(id, EntityType.Class, id, id.Split('.')[0].ToUpperInvariant(), edition, 1,
                new FirstAppearance("PHB", edition), [], [], text, default);
            return Task.FromResult<EntityFullResult?>(new EntityFullResult(envelope));
        }
        public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct)
        {
            Queries.Add(query);
            return Task.FromResult(search(query));
        }
        public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) => Task.FromResult(new EntitySetResult(0, 0, []));
        public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) => Task.FromResult<IList<EntityDiagnosticResult>>([]);
    }

    private const string PaladinText = "Paladin intro.\nLevel 6: Aura of Protection\nWhen you or a friendly creature within 10 feet must make a saving throw, it gains a bonus.\nAura of Courage\nYou are immune to fear.";
    private const string MonkFlurry = "Monk intro.\nFlurry of Blows\nImmediately after you take the Attack action, you make two strikes.\nStep of the Wind\nYou spend ki to dash.";

    private static System.Text.Json.JsonDocument Parse(string json) => System.Text.Json.JsonDocument.Parse(json);

    [Fact]
    public async Task SearchEntities_ClassHeadsQueryFeature_SectionFirst()
    {
        var entities = new ClassTextService(
            _ => [Hit("phb.class.fighter", "Fighter", "PHB", "Edition2014"), Hit("phb.class.monk", "Monk", "PHB", "Edition2014"),
                  Hit("phb.class.rogue", "Rogue", "PHB", "Edition2014")],
            new() { ["phb.class.fighter"] = "Fighter intro.\nSecond Wind\nYou heal.", ["phb.class.monk"] = MonkFlurry, ["phb.class.rogue"] = "Rogue." });

        using var doc = Parse(await MakeTools(entity: entities).search_entities("Flurry of Blows monk feature", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].GetProperty("name").GetString().Should().Be("Monk");
        var text = doc.RootElement[0].GetProperty("text").GetString()!;
        text.Should().StartWith("[2014] Flurry of Blows").And.Contain("two strikes").And.NotContain("Step of the Wind");
        doc.RootElement[1].GetProperty("name").GetString().Should().Be("Fighter");
    }

    private static readonly string Flavour = string.Concat(Enumerable.Repeat("Rogues rely on skill and stealth over brute force. ", 50));
    // The rendered form of phb14.class.rogue: a header, then the progression as one line per level, then the features.
    private const string RogueRendered =
        "The Rogue table, by level:\n" +
        "Level 1: proficiency bonus +2; features: Expertise, Sneak Attack, Thieves' Cant; Sneak Attack 1d6\n" +
        "Level 2: proficiency bonus +2; features: Cunning Action; Sneak Attack 1d6\n" +
        "Level 11: proficiency bonus +4; features: Reliable Talent; Sneak Attack 6d6\n" +
        "Level 20: proficiency bonus +6; features: Stroke of Luck; Sneak Attack 10d6\n" +
        "Expertise. At 1st level, choose two skills.\n" +
        "Sneak Attack. Beginning at 1st level, you know how to strike subtly.\n" +
        "Thieves' Cant. You learned thieves' cant.\n" +
        "Cunning Action. Starting at 2nd level, you can dash as a bonus action.";

    [Fact]
    public async Task SearchEntities_PromotedClass_CarriesTheLevelRowsThatMentionTheFeature()
    {
        var entities = new ClassTextService(
            _ => [Hit("phb14.class.rogue", "Rogue", "PHB", "Edition2014")],
            new() { ["phb14.class.rogue"] = Flavour + "\n" + RogueRendered });

        using var doc = Parse(await MakeTools(entity: entities).search_entities("How much Sneak Attack damage does an 11th-level rogue deal?", ct: TestContext.Current.CancellationToken));

        var text = doc.RootElement[0].GetProperty("text").GetString()!;
        text.Should().StartWith("[2014] Level 1: proficiency bonus +2").And.Contain("Level 11: proficiency bonus +4; features: Reliable Talent; Sneak Attack 6d6")
            .And.Contain("Level 20: proficiency bonus +6").And.Contain("\n…\nSneak Attack. Beginning at 1st level")
            .And.NotContain("Rogues rely").And.NotContain("Thieves' Cant. You");
        System.Text.RegularExpressions.Regex.Count(text, "\\[2014\\]").Should().Be(1);
    }

    [Fact]
    public async Task SearchEntities_PromotedClass_OnlyTheRowsNamingTheFeature()
    {
        var entities = new ClassTextService(
            _ => [Hit("phb14.class.rogue", "Rogue", "PHB", "Edition2014")],
            new() { ["phb14.class.rogue"] = RogueRendered + "\nLevel 6: proficiency bonus +3; features: Evasion; spell slots: 1st-level 4" });

        using var doc = Parse(await MakeTools(entity: entities).search_entities("Cunning Action rogue", ct: TestContext.Current.CancellationToken));

        var text = doc.RootElement[0].GetProperty("text").GetString()!;
        text.Should().Contain("Level 2: proficiency bonus +2; features: Cunning Action").And.NotContain("Level 11").And.NotContain("Level 6");
    }

    [Fact]
    public async Task SearchEntities_PromotedClass_NoRowMentionsTheFeature_SectionOnly()
    {
        var entities = new ClassTextService(
            _ => [Hit("xphb.class.rogue", "Rogue", "XPHB", "Edition2024")],
            new() { ["xphb.class.rogue"] = Flavour + "\nLevel 1: Sneak Attack\nYou deal extra damage.\nLevel 2: Cunning Action\nDash." });

        using var doc = Parse(await MakeTools(entity: entities).search_entities("Sneak Attack rogue", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].GetProperty("text").GetString().Should().StartWith("[2024] Level 1: Sneak Attack").And.NotContain("Rogues rely").And.NotContain("…");
    }

    [Fact]
    public async Task SearchEntities_PromotedSubclass_StaysSectionOnly()
    {
        const string sub = "Assassin intro with a table 6d6.\nAssassinate. You are deadly.\nInfiltration Expertise. You blend in.";
        var entities = new ClassTextService(
            _ => [new EntitySearchResult("phb14.subclass.assassin", EntityType.Subclass, "Assassin", "PHB", "Edition2014", 1, [], "", 0.9f)],
            new() { ["phb14.subclass.assassin"] = sub });

        using var doc = Parse(await MakeTools(entity: entities).search_entities("Infiltration Expertise", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].GetProperty("text").GetString().Should().Be("[2014] Infiltration Expertise. You blend in.");
    }

    [Fact]
    public async Task SearchEntities_WrongTypeGuess_SearchesWithoutType()
    {
        var entities = new ClassTextService(
            q => q.Type == EntityType.Spell
                ? [Hit("phb.spell.prot", "Protection from Evil", "PHB", "Edition2014", EntityType.Spell)]
                : [Hit("phb.class.monk", "Monk", "PHB", "Edition2014"), Hit("phb.class.paladin", "Paladin", "PHB", "Edition2014")],
            new() { ["phb.class.monk"] = MonkFlurry, ["phb.class.paladin"] = PaladinText });

        using var doc = Parse(await MakeTools(entity: entities).search_entities("Aura of Protection", type: "Spell", ct: TestContext.Current.CancellationToken));

        entities.Queries.Should().HaveCount(2);
        entities.Queries[1].Type.Should().BeNull();
        doc.RootElement[0].GetProperty("name").GetString().Should().Be("Paladin");
        doc.RootElement[0].GetProperty("text").GetString().Should().Contain("Aura of Protection").And.NotContain("Aura of Courage");
    }

    [Fact]
    public async Task SearchEntities_RightTypeGuess_Kept()
    {
        var entities = new ClassTextService(
            q => q.Type == EntityType.Spell
                ? [Hit("phb.spell.fireball", "Fireball", "PHB", "Edition2014", EntityType.Spell)]
                : [Hit("phb.class.wizard", "Wizard", "PHB", "Edition2014")],
            new());

        using var doc = Parse(await MakeTools(entity: entities).search_entities("Fireball", type: "Spell", ct: TestContext.Current.CancellationToken));

        entities.Queries.Should().HaveCount(1);
        doc.RootElement[0].GetProperty("name").GetString().Should().Be("Fireball");
    }

    [Fact]
    public async Task SearchEntities_NoClassHits_NoExtraLookups()
    {
        var entities = new ClassTextService(
            _ => [Hit("phb.spell.fireball", "Fireball", "PHB", "Edition2014", EntityType.Spell)], new());

        await MakeTools(entity: entities).search_entities("Aura of Protection", ct: TestContext.Current.CancellationToken);

        entities.Fetched.Should().BeEmpty();
    }

    private const string Paladin14Stored =
        "Paladin intro.\nDivine Smite. Starting at 2nd level, you smite with radiant damage.\nAura of Protection. Starting at 6th level, you add your Charisma.\nAura of Courage. You are immune to fear.\n" +
        "Improved Divine Smite. By 11th level, you smite more.";
    private const string Paladin24Text = "Paladin intro.\nLevel 6: Aura of Protection\nYou radiate an aura.\nLevel 7: Aura of Devotion\nYou are charming.";

    [Fact]
    public async Task SearchEntities_WrongTypeAndLevel_LookupAddsTheClassThatHeadsTheFeature()
    {
        // "Divine Smite" is a 2024 spell, a 2014 paladin feature: the typed search finds only the spell.
        var entities = new ClassTextService(
            _ => [new EntitySearchResult("xphb.spell.divine-smite", EntityType.Spell, "Divine Smite", "XPHB", "Edition2024", null, [], "Spell text.", 0.9f)],
            new() { ["phb14.class.paladin"] = Paladin14Stored });
        var lookup = LookupOf(
            ("phb14.class.paladin", "Paladin", EntityType.Class, Paladin14Stored),
            ("xphb.spell.divine-smite", "Divine Smite", EntityType.Spell, "Spell text."));

        using var doc = Parse(await MakeTools(entity: entities, lookup: lookup)
            .search_entities("Divine Smite", type: "Spell", spellLevel: 2, edition: "2014", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].GetProperty("id").GetString().Should().Be("phb14.class.paladin");
        var text = doc.RootElement[0].GetProperty("text").GetString()!;
        text.Should().StartWith("[2014] Divine Smite. Starting at 2nd level").And.NotContain("Aura of");
        // The section ends at the next feature; Improved Divine Smite, which names it, follows as a later change.
        text.Split("\n…\n")[0].Should().NotContain("Improved");
        text.Should().Contain("\n…\nImproved Divine Smite");
        doc.RootElement.EnumerateArray().Select(e => e.GetProperty("id").GetString()).Should().Contain("xphb.spell.divine-smite");
    }

    [Fact]
    public async Task SearchEntities_OnlyTheOtherEditionsClassFound_LookupAddsTheChatEditionsClass()
    {
        var entities = new ClassTextService(
            _ => [Hit("xphb.class.paladin", "Paladin", "XPHB", "Edition2024")],
            new() { ["xphb.class.paladin"] = Paladin24Text, ["phb14.class.paladin"] = Paladin14Stored });
        var lookup = LookupOf(
            ("phb14.class.paladin", "Paladin", EntityType.Class, Paladin14Stored),
            ("xphb.class.paladin", "Paladin", EntityType.Class, Paladin24Text));

        using var doc = Parse(await MakeTools(entity: entities, lookup: lookup).search_entities("Aura of Protection", edition: "2014", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].GetProperty("id").GetString().Should().Be("phb14.class.paladin");
        doc.RootElement[0].GetProperty("text").GetString().Should().StartWith("[2014] Aura of Protection. Starting")
            .And.NotContain("Aura of Courage");
        doc.RootElement[1].GetProperty("id").GetString().Should().Be("xphb.class.paladin");
    }

    [Fact]
    public async Task SearchEntities_FragmentPhraseDoesNotPromoteASubclass_LongestPhraseFirst()
    {
        const string mercy = "Level 3: Hand of Harm\nYou strike.\nLevel 11: Flurry Of Healing and Harm\nYou heal.";
        var entities = new ClassTextService(
            _ => [Hit("xphb.subclass.mercy", "Warrior of Mercy", "XPHB", "Edition2024", EntityType.Subclass), Hit("phb.class.monk", "Monk", "PHB", "Edition2014")],
            new() { ["xphb.subclass.mercy"] = mercy, ["phb.class.monk"] = MonkFlurry });

        using var doc = Parse(await MakeTools(entity: entities).search_entities("Flurry of Blows", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].GetProperty("name").GetString().Should().Be("Monk");
        doc.RootElement[1].GetProperty("text").GetString().Should().NotContain("Healing and Harm");
    }

    [Fact]
    public async Task SearchEntities_EditionPreferenceStillApplies()
    {
        const string text2024 = "Monk intro.\nFlurry of Blows. You can make two Unarmed Strikes.\nStep of the Wind. You dash.";
        var entities = new ClassTextService(
            _ => [Hit("phb.class.monk", "Monk", "PHB", "Edition2014"), Hit("xphb.class.monk", "Monk", "XPHB", "Edition2024")],
            new() { ["phb.class.monk"] = MonkFlurry, ["xphb.class.monk"] = text2024 });

        using var doc = Parse(await MakeTools(entity: entities).search_entities("Flurry of Blows", edition: "2024", ct: TestContext.Current.CancellationToken));
        doc.RootElement[0].GetProperty("id").GetString().Should().Be("xphb.class.monk");
        doc.RootElement[0].GetProperty("text").GetString().Should().StartWith("[2024] Flurry of Blows");

        using var doc14 = Parse(await MakeTools(entity: entities).search_entities("Flurry of Blows", edition: "2014", ct: TestContext.Current.CancellationToken));
        doc14.RootElement[0].GetProperty("id").GetString().Should().Be("phb.class.monk");
    }

    private static NamedEntityLookup BookLookup(params (string Id, string Name, EntityType Type, string Book)[] rows)
    {
        var hits = rows.Select(r => new EntitySearchHit(
            new EntityEnvelope(r.Id, r.Type, r.Name, r.Book, "Edition2014", null,
                new FirstAppearance(r.Book, "Edition2014"), [], [], "text", default), 0f, r.Id)).ToList();
        var store = NSubstitute.Substitute.For<DndMcpAICsharpFun.Features.VectorStore.Entities.IEntityVectorStore>();
        store.ScrollAllAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult<IReadOnlyList<EntitySearchHit>>(hits));
        return new NamedEntityLookup(store, Microsoft.Extensions.Logging.Abstractions.NullLogger<NamedEntityLookup>.Instance, TimeProvider.System);
    }

    private const string SorcererQuery =
        "What does a sorcerer pay to quicken a spell, and what does it cost to twin a 3rd-level spell?";

    private static readonly NamedEntityLookup SorcererLookup = BookLookup(
        ("phb14.class.sorcerer", "Sorcerer", EntityType.Class, "PHB"),
        ("xphb.class.sorcerer", "Sorcerer", EntityType.Class, "XPHB"),
        ("phb14.spell.haste", "Haste", EntityType.Spell, "PHB"),
        ("xphb.spell.haste", "Haste", EntityType.Spell, "XPHB"));

    private static EntitySearchResult LoreHit(string id) =>
        new(id, EntityType.Lore, id, "XPHB", "Edition2024", null, [], "lore", 0.5f);

    // The rendered phb14.class.sorcerer: the progression and features first, the metamagic options (scanned small caps) after.
    private static readonly string Sorcerer14Rendered =
        "The Sorcerer table, by level:\nLevel 1: proficiency bonus +2; features: Spellcasting, Sorcerous Origin\n" +
        string.Concat(Enumerable.Repeat("Sorcerers draw on inborn magic. ", 55)) +
        "\nMetamagic At 3rd level, you gain the ability to twist your spells. " +
        "Careful SPell When you cast a spell that forces others to make a saving throw, you can spend 1 sorcery point. " +
        "Quickened SPell When you cast a spell that has a casting time of 1 action, you can spend 2 sorcery points to change the casting time to 1 bonus action. " +
        "TwInned SPEll When you cast a spell that targets only one creature, you can spend a number of sorcery points equal to the spell's level." +
        string.Concat(Enumerable.Repeat(" Sorcerers wield chaotic power.", 60));

    [Fact]
    public async Task SearchEntities_ChatEditionCounterpartReplacesTheOtherEditionsHit()
    {
        var entities = new ClassTextService(
            _ => [Hit("xphb.class.sorcerer", "Sorcerer", "XPHB", "Edition2024"),
                  Hit("xphb.spell.haste", "Haste", "XPHB", "Edition2024", EntityType.Spell),
                  LoreHit("l1"), LoreHit("l2"), LoreHit("l3"), LoreHit("l4")],
            new() { ["phb14.class.sorcerer"] = Sorcerer14Rendered, ["xphb.class.sorcerer"] = "2024 sorcerer" });

        using var doc = Parse(await MakeTools(entity: entities, lookup: SorcererLookup)
            .search_entities(SorcererQuery, topK: 6, edition: "2014", ct: TestContext.Current.CancellationToken));

        var ids = doc.RootElement.EnumerateArray().Select(e => e.GetProperty("id").GetString()).ToList();
        ids.Should().HaveCount(6);
        ids.IndexOf("phb14.class.sorcerer").Should().BeGreaterThanOrEqualTo(0)
            .And.BeLessThan(ids.IndexOf("xphb.class.sorcerer"));
        ids.Should().NotContain("xphb.spell.haste").And.Contain(["l1", "l2", "l3", "l4"]);
    }

    [Fact]
    public async Task SearchEntities_NoEdition_NoCounterpart()
    {
        var entities = new ClassTextService(
            _ => [Hit("xphb.class.sorcerer", "Sorcerer", "XPHB", "Edition2024")],
            new() { ["phb14.class.sorcerer"] = Sorcerer14Rendered });

        using var doc = Parse(await MakeTools(entity: entities, lookup: SorcererLookup).search_entities(SorcererQuery, ct: TestContext.Current.CancellationToken));

        doc.RootElement.GetArrayLength().Should().Be(1);
        entities.Fetched.Should().NotContain("phb14.class.sorcerer");
    }

    [Fact]
    public async Task SearchEntities_CounterpartAlreadyPresent_IsNotFetched()
    {
        var entities = new ClassTextService(
            _ => [Hit("xphb.spell.haste", "Haste", "XPHB", "Edition2024", EntityType.Spell),
                  Hit("phb14.spell.haste", "Haste", "PHB", "Edition2014", EntityType.Spell)],
            new() { ["phb14.spell.haste"] = "haste" });

        using var doc = Parse(await MakeTools(entity: entities, lookup: SorcererLookup).search_entities("haste", edition: "2014", ct: TestContext.Current.CancellationToken));

        entities.Fetched.Should().BeEmpty();
        doc.RootElement.GetArrayLength().Should().Be(2);
    }

    [Fact]
    public async Task SearchEntities_LoreHitIsNeverReplacedByACounterpart()
    {
        var lookup = BookLookup(("phb14.lore.haste", "Haste", EntityType.Lore, "PHB"), ("xphb.lore.haste", "Haste", EntityType.Lore, "XPHB"));
        var entities = new ClassTextService(
            _ => [new EntitySearchResult("xphb.lore.haste", EntityType.Lore, "Haste", "XPHB", "Edition2024", null, [], "lore", 0.5f)],
            new() { ["phb14.lore.haste"] = "old lore" });

        using var doc = Parse(await MakeTools(entity: entities, lookup: lookup).search_entities("haste", edition: "2014", ct: TestContext.Current.CancellationToken));

        doc.RootElement.GetArrayLength().Should().Be(1);
        doc.RootElement[0].GetProperty("id").GetString().Should().Be("xphb.lore.haste");
    }

    [Fact]
    public async Task SearchEntities_CounterpartClass_ShowsThePieceTheQuestionAsksAbout()
    {
        Sorcerer14Rendered.Length.Should().BeGreaterThan(3000);
        var entities = new ClassTextService(
            _ => [Hit("xphb.class.sorcerer", "Sorcerer", "XPHB", "Edition2024")],
            new() { ["phb14.class.sorcerer"] = Sorcerer14Rendered });

        using var doc = Parse(await MakeTools(entity: entities, lookup: SorcererLookup).search_entities(SorcererQuery, edition: "2014", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].GetProperty("id").GetString().Should().Be("phb14.class.sorcerer");
        var text = doc.RootElement[0].GetProperty("text").GetString()!;
        text.Should().StartWith("[2014] ").And.Contain("Quickened SPell").And.Contain("2 sorcery points")
            .And.NotContain("Level 1: proficiency");
        text.Split("[2014]").Length.Should().Be(2);
    }

    // The served sorcerer: common words (sorcerer, spell, level) in every piece, the two telling options in pieces apart.
    private static string Pad(int chars) =>
        string.Concat(Enumerable.Repeat("The sorcerer picks a spell of that level. ", chars / 42 + 1))[..chars];

    [Fact]
    public async Task SearchEntities_CounterpartClass_RareWordsOutvoteCommonOnes_AndPiecesApartBothShow()
    {
        var served = Pad(2600) + " Quickened SPell When you cast a spell, spend 2 sorcery points. " + Pad(2200)
            + " TwInned SPEll When you cast a spell, spend sorcery points equal to the spell's level. " + Pad(2600);
        var entities = new ClassTextService(
            _ => [Hit("xphb.class.sorcerer", "Sorcerer", "XPHB", "Edition2024")],
            new() { ["phb14.class.sorcerer"] = served });

        using var doc = Parse(await MakeTools(entity: entities, lookup: SorcererLookup).search_entities(SorcererQuery, edition: "2014", ct: TestContext.Current.CancellationToken));

        var text = doc.RootElement[0].GetProperty("text").GetString()!;
        text.Should().StartWith("[2014] ").And.Contain("Quickened SPell").And.Contain("TwInned SPEll");
        text.Split("[2014]").Length.Should().Be(2);
    }

    [Fact]
    public async Task SearchEntities_QueryMatchingFewerThanTwoWords_LeavesTheCounterpartTextUnchanged()
    {
        var entities = new ClassTextService(
            _ => [Hit("xphb.class.sorcerer", "Sorcerer", "XPHB", "Edition2024")],
            new() { ["phb14.class.sorcerer"] = Sorcerer14Rendered });

        using var doc = Parse(await MakeTools(entity: entities, lookup: SorcererLookup)
            .search_entities("tell me about zebras and quicken", edition: "2014", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].GetProperty("id").GetString().Should().Be("phb14.class.sorcerer");
        doc.RootElement[0].GetProperty("text").GetString().Should().Be("[2014] " + Sorcerer14Rendered[..240] + "…");
    }

    [Fact]
    public async Task SearchEntities_TwoOtherEditionHitsWithCounterparts_BothInserted_NoCrash_CountKept()
    {
        var entities = new ClassTextService(
            _ => [Hit("xphb.class.sorcerer", "Sorcerer", "XPHB", "Edition2024"),
                  Hit("xphb.spell.haste", "Haste", "XPHB", "Edition2024", EntityType.Spell),
                  LoreHit("l1"), LoreHit("l2"), LoreHit("l3"), LoreHit("l4")],
            new() { ["phb14.class.sorcerer"] = Sorcerer14Rendered, ["phb14.spell.haste"] = "Haste 2014 text" });

        using var doc = Parse(await MakeTools(entity: entities, lookup: SorcererLookup)
            .search_entities(SorcererQuery, topK: 6, edition: "2014", ct: TestContext.Current.CancellationToken));

        var ids = doc.RootElement.EnumerateArray().Select(e => e.GetProperty("id").GetString()).ToList();
        ids.Should().HaveCount(6).And.OnlyHaveUniqueItems();
        ids.Should().Contain(["phb14.class.sorcerer", "l1", "l2", "l3", "l4"]);
        ids.IndexOf("phb14.class.sorcerer").Should().Be(0);
    }

    [Fact]
    public async Task SearchEntities_NoOtherEditionHitToDrop_TheCounterpartReplacesTheHit_CountKept()
    {
        var entities = new ClassTextService(
            _ => [Hit("xphb.class.sorcerer", "Sorcerer", "XPHB", "Edition2024"), LoreHit("l1"), LoreHit("l2")],
            new() { ["phb14.class.sorcerer"] = Sorcerer14Rendered });

        using var doc = Parse(await MakeTools(entity: entities, lookup: SorcererLookup)
            .search_entities(SorcererQuery, topK: 3, edition: "2014", ct: TestContext.Current.CancellationToken));

        doc.RootElement.EnumerateArray().Select(e => e.GetProperty("id").GetString())
            .Should().Equal("phb14.class.sorcerer", "l1", "l2");
    }

    [Fact]
    public async Task SearchEntities_NonClassCounterpart_HasTaggedNonEmptyText()
    {
        var entities = new ClassTextService(
            _ => [Hit("xphb.spell.haste", "Haste", "XPHB", "Edition2024", EntityType.Spell)],
            new() { ["phb14.spell.haste"] = "Choose a willing creature that you can see within range." });

        using var doc = Parse(await MakeTools(entity: entities, lookup: SorcererLookup).search_entities("haste", edition: "2014", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].GetProperty("id").GetString().Should().Be("phb14.spell.haste");
        doc.RootElement[0].GetProperty("text").GetString().Should().Be("[2014] Choose a willing creature that you can see within range.");
    }

    [Fact]
    public async Task SearchEntities_FailedCounterpartFetches_CountTowardTheCap()
    {
        var lookup = BookLookup(
            ("phb14.spell.a", "A", EntityType.Spell, "PHB"), ("xphb.spell.a", "A", EntityType.Spell, "XPHB"),
            ("phb14.spell.b", "B", EntityType.Spell, "PHB"), ("xphb.spell.b", "B", EntityType.Spell, "XPHB"),
            ("phb14.spell.c", "C", EntityType.Spell, "PHB"), ("xphb.spell.c", "C", EntityType.Spell, "XPHB"));
        var entities = new ClassTextService(
            _ => [Hit("xphb.spell.a", "A", "XPHB", "Edition2024", EntityType.Spell),
                  Hit("xphb.spell.b", "B", "XPHB", "Edition2024", EntityType.Spell),
                  Hit("xphb.spell.c", "C", "XPHB", "Edition2024", EntityType.Spell)],
            new());

        await MakeTools(entity: entities, lookup: lookup).search_entities("spells", edition: "2014", ct: TestContext.Current.CancellationToken);

        entities.Fetched.Count(id => id.StartsWith("phb14", StringComparison.Ordinal)).Should().Be(2);
    }

    [Fact]
    public async Task SearchEntities_VectorReturnedClassHit_KeepsItsText()
    {
        var entities = new ClassTextService(
            _ => [Hit("phb14.class.sorcerer", "Sorcerer", "PHB", "Edition2014")],
            new() { ["phb14.class.sorcerer"] = Sorcerer14Rendered });

        using var doc = Parse(await MakeTools(entity: entities).search_entities(SorcererQuery, edition: "2014", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].GetProperty("text").GetString().Should().Be("[2014] Sorcerer text");
    }

    [Fact]
    public async Task SearchEntities_HeadingPromotedClass_KeepsItsSectionNotAPiece()
    {
        var entities = new ClassTextService(
            _ => [Hit("phb14.class.rogue", "Rogue", "PHB", "Edition2014")],
            new() { ["phb14.class.rogue"] = Flavour + "\n" + RogueRendered });

        using var doc = Parse(await MakeTools(entity: entities)
            .search_entities("Sneak Attack damage for rogues who rely on skill and stealth", edition: "2014", ct: TestContext.Current.CancellationToken));

        var text = doc.RootElement[0].GetProperty("text").GetString()!;
        text.Should().StartWith("[2014] ").And.Contain("Sneak Attack. Beginning at 1st level");
    }

    [Fact]
    public async Task search_entities_gives_the_printed_page_and_omits_an_unknown_one()
    {
        var tools = MakeTools(entity: new FakeEntityService
        {
            SearchResults =
            [
                new EntitySearchResult("phb14.rule.concentration", EntityType.Rule, "Concentration",
                    "PHB", "Edition2014", 204, [], "text", 0.9f),
                new EntitySearchResult("srd.race.age", EntityType.Race, "Age",
                    "System Reference Document", "Edition2014", 3, [], "text", 0.8f),
            ]
        });

        var json = await tools.search_entities("concentration", ct: TestContext.Current.CancellationToken);

        json.Should().Contain("\"page\":203");
        System.Text.RegularExpressions.Regex.Count(json, "\"page\"").Should().Be(1);
    }

    [Fact]
    public async Task search_dnd_gives_book_and_printed_page()
    {
        var tools = MakeTools(fused: (IFusedRetrievalService)new FakeFusedService
        {
            FusedResults = [new FusedCandidate("prose", "uuid", "Cover", "text", 0.9, "PlayerHandbook 2014", 197)]
        });

        (await tools.search_dnd("cover", ct: TestContext.Current.CancellationToken)).Should()
            .Contain("\"sourceBook\":\"PlayerHandbook 2014\"").And.Contain("\"page\":196");
    }

    [Fact]
    public async Task search_entities_returns_json_with_results()
    {
        var fakeEntity = new FakeEntityService
        {
            SearchResults =
            [
                new EntitySearchResult("phb.spell.fireball", EntityType.Spell, "Fireball",
                    "PHB", "Edition2014", null, [], "8d6 fire damage", 0.97f)
            ]
        };
        var tools = MakeTools(entity: fakeEntity);

        var result = await tools.search_entities("fireball", ct: TestContext.Current.CancellationToken);

        result.Should().Contain("phb.spell.fireball");
        result.Should().Contain("Fireball");
        result.Should().Contain("Spell");
    }

    [Fact]
    public async Task search_entities_with_no_results_returns_message()
    {
        var tools = MakeTools();

        var result = await tools.search_entities("xyzzy", ct: TestContext.Current.CancellationToken);

        result.Should().Be("No entities found.");
    }

    [Fact]
    public async Task search_entities_with_unknown_type_returns_gracefully()
    {
        var tools = MakeTools();

        var result = await tools.search_entities("fireball", type: "NotARealType", ct: TestContext.Current.CancellationToken);

        result.Should().Be("No entities found.");
    }


    [Fact]
    public async Task search_entities_filters_on_the_book_the_model_names()
    {
        var entities = new RecordingEntityService();
        var tools = MakeTools(entity: entities);

        await tools.search_entities("Demogorgon", type: "Monster", sourceBook: "Mordenkainen's Tome of Foes", ct: TestContext.Current.CancellationToken);

        entities.Queries[0].SourceBook.Should().Be("MTF");
    }

    private static EntitySearchResult Spell(string name, string id) =>
        new(id, EntityType.Spell, name, "PHB", "Edition2014", null, [], name + " text", 0.9f);

    [Fact]
    public async Task search_entities_drops_a_guessed_filter_that_hides_the_entity_the_query_names()
    {
        // The model guessed Disintegrate is 7th level; it is 6th.
        var entities = new FuncEntityService(q => q.SpellLevel == 7
            ? [Spell("Sequester", "phb14.spell.sequester")]
            : [Spell("Disintegrate", "phb14.spell.disintegrate")]);
        var tools = MakeTools(entity: entities);

        var json = await tools.search_entities("disintegrate spell", spellLevel: 7, sourceBook: "XGE", ct: TestContext.Current.CancellationToken);

        json.Should().Contain("phb14.spell.disintegrate").And.NotContain("sequester");
        entities.Queries.Select(q => (q.SpellLevel, q.SourceBook)).Should().Equal((7, "XGE"), (null, null));
    }

    [Fact]
    public async Task search_entities_keeps_the_filters_when_their_results_name_the_entity_or_nothing_named_is_found()
    {
        var named = new FuncEntityService(_ => [Spell("Fireball", "phb14.spell.fireball")]);
        await MakeTools(entity: named).search_entities("Fireball", spellLevel: 3, ct: TestContext.Current.CancellationToken);
        named.Queries.Should().ContainSingle();

        // Nothing named either way: the model's filters stand ("fire spells of 3rd level").
        var unnamed = new FuncEntityService(q => q.SpellLevel == 3 ? [Spell("Fireball", "phb14.spell.fireball")] : [Spell("Wish", "phb14.spell.wish")]);
        var json = await MakeTools(entity: unnamed).search_entities("fire damage", spellLevel: 3, ct: TestContext.Current.CancellationToken);
        json.Should().Contain("fireball").And.NotContain("wish");
    }

    [Fact]
    public async Task search_entities_returns_at_least_three_results()
    {
        var entities = new RecordingEntityService();
        await MakeTools(entity: entities).search_entities("Niv-Mizzet", topK: 1, ct: TestContext.Current.CancellationToken);
        entities.Queries[0].TopK.Should().Be(3);
    }

    [Fact]
    public async Task search_entities_searches_every_book_when_the_named_book_has_no_match()
    {
        var entities = new RecordingEntityService { EmptyForBook = "MTF" };
        var tools = MakeTools(entity: entities);

        var json = await tools.search_entities("Fireball", sourceBook: "MTF", ct: TestContext.Current.CancellationToken);

        entities.Queries.Select(q => q.SourceBook).Should().Equal("MTF", null);
        json.Should().Contain("fireball");
    }

    [Fact]
    public async Task search_entities_ignores_a_book_it_does_not_know()
    {
        var entities = new RecordingEntityService();
        var tools = MakeTools(entity: entities);

        await tools.search_entities("Demogorgon", sourceBook: "Some Homebrew", ct: TestContext.Current.CancellationToken);

        entities.Queries.Should().ContainSingle().Which.SourceBook.Should().BeNull();
    }

    [Fact]
    public async Task list_entities_returns_complete_set_with_total_and_truncation_note()
    {
        var entity = new FakeEntityService
        {
            SetResult = new EntitySetResult(
                Total: 137, Returned: 2,
                Rows:
                [
                    new EntitySetRow("mm.monster.a", EntityType.Monster, "A", "MM", 10, "5", null, null),
                    new EntitySetRow("mm.monster.b", EntityType.Monster, "B", "MM", 12, "5", null, null),
                ]),
        };
        var tools = MakeTools(entity: entity);

        var json = await tools.list_entities(type: "Monster", crMin: 5, crMax: 5, limit: 2, ct: TestContext.Current.CancellationToken);

        using var doc = System.Text.Json.JsonDocument.Parse(json);
        var root = doc.RootElement;
        root.GetProperty("total").GetInt32().Should().Be(137);
        root.GetProperty("returned").GetInt32().Should().Be(2);
        root.GetProperty("truncated").GetBoolean().Should().BeTrue();      // total > returned
        root.GetProperty("rows").GetArrayLength().Should().Be(2);
        root.GetProperty("rows")[0].GetProperty("id").GetString().Should().Be("mm.monster.a");
        root.GetProperty("rows")[0].GetProperty("type").GetString().Should().Be("Monster");
    }

    [Fact]
    public async Task get_entity_returns_json_for_known_id()
    {
        var envelope = new EntityEnvelope(
            Id: "phb.spell.fireball",
            Type: EntityType.Spell,
            Name: "Fireball",
            SourceBook: "PHB",
            Edition: "Edition2014",
            Page: 241,
            FirstAppearedIn: new FirstAppearance("PHB", "Edition2014"),
            RevisedIn: [],
            SettingTags: [],
            CanonicalText: "A bright streak flashes from your pointing finger...",
            Fields: default);

        var fakeEntity = new FakeEntityService { GetResult = new EntityFullResult(envelope) };
        var tools = MakeTools(entity: fakeEntity);

        var result = await tools.get_entity("phb.spell.fireball", ct: TestContext.Current.CancellationToken);

        result.Should().Contain("phb.spell.fireball");
        result.Should().Contain("Fireball");
        result.Should().Contain("A bright streak");
    }

    [Fact]
    public async Task get_entity_returns_not_found_message_for_unknown_id()
    {
        var tools = MakeTools();

        var result = await tools.get_entity("fake.id.does-not-exist", ct: TestContext.Current.CancellationToken);

        result.Should().Be("Entity not found: fake.id.does-not-exist");
    }

    // ── search_dnd (Task 5.3) ────────────────────────────────────────────────

    [Fact]
    public async Task search_dnd_returns_mixed_source_tagged_results()
    {
        var fakeFused = new FakeFusedService
        {
            FusedResults = new[]
            {
                new FusedCandidate("entity", "phb.spell.fireball", "Fireball",
                    "3rd-level evocation.", 0.92),
                new FusedCandidate("prose", "uuid-prose-1", "Evocation Spells",
                    "Fireball deals 8d6 fire damage.", 0.85),
            }
        };
        var tools = MakeTools(fused: (IFusedRetrievalService)fakeFused);

        var result = await tools.search_dnd("fireball", ct: TestContext.Current.CancellationToken);

        result.Should().Contain("\"source\":\"entity\"");
        result.Should().Contain("\"source\":\"prose\"");
        result.Should().Contain("phb.spell.fireball");
        result.Should().Contain("Fireball");
    }

    [Fact]
    public async Task search_dnd_with_no_results_returns_message()
    {
        var tools = MakeTools();

        var result = await tools.search_dnd("xyzzy-nonexistent", ct: TestContext.Current.CancellationToken);

        result.Should().Be("No results found.");
    }

    [Fact]
    public async Task search_dnd_empty_query_returns_error()
    {
        var tools = MakeTools();

        var result = await tools.search_dnd("", ct: TestContext.Current.CancellationToken);

        result.Should().Be("Error: query must not be empty.");
    }

    // Stored page 84 of the MM is printed page 83 (the book's offset is 1).
    private static EntityEnvelope MonsterEnvelope(string text, IReadOnlyList<string>? lore) =>
        new("mm14.monster.doppelganger", EntityType.Monster, "Doppelganger", "MM", "Edition2014", 84,
            new FirstAppearance("MM", "Edition2014"), [], [], text, default, RelatedLore: lore);

    private static EntityEnvelope LoreEnvelope(string id, string name, string text, int stored = 84) =>
        new(id, EntityType.Lore, name, "MM", "Edition2014", stored,
            new FirstAppearance("MM", "Edition2014"), [], [], text, default);

    [Fact]
    public async Task Get_entity_offers_lore_line()
    {
        var tools = MakeTools(entity: new ByIdEntityService([
            MonsterEnvelope("Stat block.", ["mm14.lore.doppelganger"]),
            LoreEnvelope("mm14.lore.doppelganger", "Doppelganger", "They mimic folk.")]));

        var json = await tools.get_entity("mm14.monster.doppelganger", ct: TestContext.Current.CancellationToken);

        json.Should().Contain("\"lore\":\"Lore available: Doppelganger (p.83)\"");
        json.Should().NotContain("They mimic folk.");
    }

    [Fact]
    public async Task Get_entity_includeLore_appends_lore_with_header()
    {
        var tools = MakeTools(entity: new ByIdEntityService([
            MonsterEnvelope("Stat block.", ["mm14.lore.doppelganger"]),
            LoreEnvelope("mm14.lore.doppelganger", "Doppelganger", "They mimic folk.")]));

        using var doc = Parse(await tools.get_entity("mm14.monster.doppelganger", includeLore: true, ct: TestContext.Current.CancellationToken));

        doc.RootElement.GetProperty("lore").GetString().Should().Be("[Lore: Doppelganger, p.83]\nThey mimic folk.");
        doc.RootElement.GetProperty("canonicalText").GetString().Should().Contain("Stat block.");
        var source = doc.RootElement.GetProperty("loreSources")[0];
        source.GetProperty("sourceBook").GetString().Should().Be("MM");
        source.GetProperty("page").GetInt32().Should().Be(83);
    }

    [Fact]
    public async Task IncludeLore_with_no_links_is_plain()
    {
        var tools = MakeTools(entity: new ByIdEntityService([MonsterEnvelope("Stat block.", [])]));

        using var doc = Parse(await tools.get_entity("mm14.monster.doppelganger", includeLore: true, ct: TestContext.Current.CancellationToken));

        doc.RootElement.TryGetProperty("lore", out _).Should().BeFalse();
        doc.RootElement.TryGetProperty("loreSources", out _).Should().BeFalse();
    }

    [Fact]
    public async Task IncludeLore_respects_budget_entity_first()
    {
        // The stat block would travel twice (text and fields); the whole serialized result must stay in budget.
        var entityText = new string('e', 8000);
        var envelope = MonsterEnvelope(entityText, ["mm14.lore.doppelganger"]) with
        {
            Fields = System.Text.Json.JsonSerializer.SerializeToElement(new { blob = new string('f', 4000) }),
        };
        var tools = MakeTools(entity: new ByIdEntityService([
            envelope,
            LoreEnvelope("mm14.lore.doppelganger", "Doppelganger", new string('l', 8000))]));

        var json = await tools.get_entity("mm14.monster.doppelganger", includeLore: true, ct: TestContext.Current.CancellationToken);
        using var doc = Parse(json);

        var entity = doc.RootElement.GetProperty("canonicalText").GetString()!;
        entity.Should().EndWith(entityText);
        var lore = doc.RootElement.GetProperty("lore").GetString()!;
        lore.Should().StartWith("[Lore: Doppelganger, p.83]").And.EndWith("…");
        doc.RootElement.TryGetProperty("fields", out _).Should().BeFalse();
        json.Length.Should().BeLessThanOrEqualTo(14000);
    }

    [Fact]
    public async Task IncludeLore_with_no_room_still_offers_the_lore()
    {
        var tools = MakeTools(entity: new ByIdEntityService([
            MonsterEnvelope(new string('e', 14500), ["mm14.lore.doppelganger"]),
            LoreEnvelope("mm14.lore.doppelganger", "Doppelganger", "They mimic folk.")]));

        using var doc = Parse(await tools.get_entity("mm14.monster.doppelganger", includeLore: true, ct: TestContext.Current.CancellationToken));

        doc.RootElement.GetProperty("lore").GetString().Should().StartWith("Lore available: Doppelganger (p.83)");
        doc.RootElement.TryGetProperty("loreSources", out _).Should().BeFalse();
    }

    [Fact]
    public async Task Search_entities_fetches_all_lore_in_one_batch()
    {
        EntityEnvelope[] ents = [
            MonsterEnvelope("a", ["mm14.lore.a"]), LoreEnvelope("mm14.lore.a", "A", "ta"),
            LoreEnvelope("mm14.lore.b", "B", "tb"), LoreEnvelope("mm14.lore.c", "C", "tc")];
        static EntitySearchResult Row(string id, string lore) => new(id, EntityType.Monster, id, "MM",
            "Edition2014", 84, [], "x", 0.9f, RelatedLore: [lore]);
        var svc = new ByIdEntityService(ents, [Row("m1", "mm14.lore.a"), Row("m2", "mm14.lore.b"), Row("m3", "mm14.lore.c")]);
        var tools = MakeTools(entity: svc);

        using var doc = Parse(await tools.search_entities("monsters", ct: TestContext.Current.CancellationToken));

        svc.BatchCalls.Should().ContainSingle().Which.Should().BeEquivalentTo(["mm14.lore.a", "mm14.lore.b", "mm14.lore.c"]);
        svc.SingleCalls.Should().BeEmpty();
        doc.RootElement.GetArrayLength().Should().Be(3);
        doc.RootElement[2].GetProperty("lore").GetString().Should().Contain("C");
    }

    [Fact]
    public async Task Search_entities_rows_carry_offer_line()
    {
        var hit = new EntitySearchResult("mm14.monster.doppelganger", EntityType.Monster, "Doppelganger", "MM",
            "Edition2014", 84, [], "Stat block.", 0.9f, RelatedLore: ["mm14.lore.doppelganger"]);
        var tools = MakeTools(entity: new ByIdEntityService([
            MonsterEnvelope("Stat block.", ["mm14.lore.doppelganger"]),
            LoreEnvelope("mm14.lore.doppelganger", "Doppelganger", "They mimic folk.")], [hit]));

        using var doc = Parse(await tools.search_entities("doppelganger", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].GetProperty("lore").GetString().Should().Be("Lore available: Doppelganger (p.83)");
    }

    [Fact]
    public async Task Search_dnd_entity_hits_carry_offer_line_with_one_lore_batch()
    {
        var svc = new ByIdEntityService([
            LoreEnvelope("mm14.lore.doppelganger", "Doppelganger", "They mimic folk.")]);
        var fused = new FakeFusedService
        {
            FusedResults =
            [
                new FusedCandidate("entity", "mm14.monster.doppelganger", "Doppelganger", "Stat block.", 0.9, "MM", 84,
                    ["mm14.lore.doppelganger"]),
                new FusedCandidate("entity", "mm14.monster.goblin", "Goblin", "Stat block.", 0.8, "MM", 166),
                new FusedCandidate("prose", "uuid", "Cover", "Half cover.", 0.7, "PlayerHandbook 2014", 197),
            ]
        };

        using var doc = Parse(await MakeTools(entity: svc, fused: fused).search_dnd("doppelganger", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].GetProperty("lore").GetString().Should().Be("Lore available: Doppelganger (p.83)");
        doc.RootElement[1].TryGetProperty("lore", out _).Should().BeFalse();
        doc.RootElement[2].TryGetProperty("lore", out _).Should().BeFalse();
        svc.BatchCalls.Should().ContainSingle().Which.Should().Equal("mm14.lore.doppelganger");
        svc.SingleCalls.Should().BeEmpty();
    }

    [Fact]
    public async Task Search_dnd_without_lore_links_makes_no_lore_fetch()
    {
        var svc = new ByIdEntityService([]);
        var fused = new FakeFusedService
        {
            FusedResults = [new FusedCandidate("entity", "phb.spell.fireball", "Fireball", "3rd-level.", 0.9, "PHB")]
        };

        using var doc = Parse(await MakeTools(entity: svc, fused: fused).search_dnd("fireball", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].TryGetProperty("lore", out _).Should().BeFalse();
        svc.BatchCalls.Should().BeEmpty();
    }

    [Fact]
    public async Task Missing_lore_id_is_skipped()
    {
        var tools = MakeTools(entity: new ByIdEntityService([
            MonsterEnvelope("Stat block.", ["mm14.lore.gone", "mm14.lore.doppelganger"]),
            LoreEnvelope("mm14.lore.doppelganger", "Doppelganger", "They mimic folk.")]));

        (await tools.get_entity("mm14.monster.doppelganger", ct: TestContext.Current.CancellationToken)).Should().Contain("Lore available: Doppelganger (p.83)\"");
        using var doc = Parse(await tools.get_entity("mm14.monster.doppelganger", includeLore: true, ct: TestContext.Current.CancellationToken));
        doc.RootElement.GetProperty("lore").GetString().Should().Be("[Lore: Doppelganger, p.83]\nThey mimic folk.");
    }

    private static EntityEnvelope BasiliskEnvelope(string id, EntityType type, string text) =>
        new(id, type, "Basilisk", "MM", "Edition2014", 24,
            new FirstAppearance("MM", "Edition2014"), [], [], text, default);

    private static EntitySearchResult Snip(string id, EntityType type, string name, string text) =>
        new(id, type, name, "MM", "Edition2014", 24, [], text, 0.9f);

    private const string PetrifyingGaze = "Petrifying Gaze DC 12 Constitution saving throw";

    [Fact]
    public async Task Named_entry_moves_before_same_named_lore_with_full_text()
    {
        var full = new string('x', 300) + " " + PetrifyingGaze;
        var entities = new ByIdEntityService(
            [BasiliskEnvelope("mm.lore.basilisk", EntityType.Lore, "Basilisk lore"),
             BasiliskEnvelope("mm.monster.basilisk", EntityType.Monster, full)],
            [Snip("mm.lore.basilisk", EntityType.Lore, "Basilisk", "Basilisk lore wide"),
             Snip("mm.monster.other", EntityType.Monster, "Other", "other"),
             Snip("mm.monster.basilisk", EntityType.Monster, "Basilisk", full[..240] + "…")]);

        using var doc = Parse(await MakeTools(entity: entities).search_entities("basilisk", topK: 3, edition: "2014", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].GetProperty("id").GetString().Should().Be("mm.monster.basilisk");
        doc.RootElement[0].GetProperty("text").GetString().Should().Contain(PetrifyingGaze);
        doc.RootElement[1].GetProperty("id").GetString().Should().Be("mm.lore.basilisk");
        doc.RootElement[2].GetProperty("id").GetString().Should().Be("mm.monster.other");
    }

    [Fact]
    public async Task Not_exact_name_keeps_order()
    {
        var entities = new ByIdEntityService(
            [BasiliskEnvelope("mm.monster.basilisk", EntityType.Monster, new string('x', 300) + PetrifyingGaze)],
            [Snip("mm.lore.basilisk", EntityType.Lore, "Basilisk", "lore"),
             Snip("mm.monster.basilisk", EntityType.Monster, "Basilisk", "snippet")]);

        using var doc = Parse(await MakeTools(entity: entities).search_entities("basilisk eyes", topK: 3, edition: "2014", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].GetProperty("id").GetString().Should().Be("mm.lore.basilisk");
        doc.RootElement[1].GetProperty("text").GetString().Should().NotContain(PetrifyingGaze);
    }

    [Fact]
    public async Task Lore_only_name_unchanged()
    {
        var entities = new ByIdEntityService([],
            [Snip("mm.lore.basilisk", EntityType.Lore, "Basilisk", "lore"),
             Snip("mm.monster.cockatrice", EntityType.Monster, "Cockatrice", "c")]);

        using var doc = Parse(await MakeTools(entity: entities).search_entities("basilisk", topK: 3, edition: "2014", ct: TestContext.Current.CancellationToken));

        doc.RootElement[0].GetProperty("id").GetString().Should().Be("mm.lore.basilisk");
        doc.RootElement[1].GetProperty("id").GetString().Should().Be("mm.monster.cockatrice");
    }
}