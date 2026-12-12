using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using Xunit;

namespace DndMcpAICsharpFun.Tests.CharacterAdvice;

public sealed class EntityOptionProviderSpellListTests
{
    private sealed class FakeRetrieval : IEntityRetrievalService
    {
        public List<EntitySetRow> Allowed { get; set; } = [];
        public List<EntitySearchResult> SearchHits { get; set; } = [];
        public List<EntityEnvelope> Entities { get; set; } = [];
        public List<EntitySearchQuery> ListQueries { get; } = [];
        public int SearchCalls { get; private set; }

        public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) =>
            Task.FromResult(Entities.FirstOrDefault(e => e.Id == id) is { } e ? new EntityFullResult(e) : null);

        public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct)
        {
            SearchCalls++;
            return Task.FromResult<IList<EntitySearchResult>>(SearchHits);
        }

        public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct)
        {
            ListQueries.Add(query);
            return Task.FromResult(new EntitySetResult(Allowed.Count, Allowed.Count, Allowed));
        }

        public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntityDiagnosticResult>>([]);
    }

    private static EntitySetRow Row(string id, string name, string book = "PHB") =>
        new(id, EntityType.Spell, name, book, 1, null, 1, null);

    private static EntitySearchResult Hit(string id, string name, EntityType type = EntityType.Spell) =>
        new(id, type, name, "PHB", "Edition2014", 1, [], "snippet", 1f);

    private static EntityEnvelope Entity(string id, string name, string book, string className)
    {
        using var doc = JsonDocument.Parse($$"""{"className":"{{className}}"}""");
        return new EntityEnvelope(
            id, EntityType.Subclass, name, book, "Edition2014", 1, new FirstAppearance(book, "Edition2014", 1), [], [], "",
            doc.RootElement.Clone());
    }

    [Fact]
    public async Task NoConcept_returnsClassListSortedDistinct_withoutSearching()
    {
        var fake = new FakeRetrieval
        {
            Allowed =
            [
                Row("phb.zap", "Zap"), Row("phb.alarm", "Alarm"), Row("xge.alarm", "alarm", "XGE"), Row("phb.bless", "Bless"),
            ],
        };

        var options = await new EntityOptionProvider(fake).SpellOptions("Cleric", 1, "Edition2014", TestContext.Current.CancellationToken);

        options.Select(o => o.Name).Should().Equal("Alarm", "Bless", "Zap");
        fake.SearchCalls.Should().Be(0);
        var q = fake.ListQueries.Should().ContainSingle().Subject;
        q.CastableByClass.Should().Be("Cleric");
        q.SpellLevel.Should().Be(1);
        q.Type.Should().Be(EntityType.Spell);
        q.Edition.Should().Be("Edition2014");
    }

    [Fact]
    public async Task Concept_keepsHitOrder_dropsForeignSpellAndNonSpellHits()
    {
        var fake = new FakeRetrieval
        {
            Allowed = [Row("phb.a", "Aid"), Row("phb.b", "Bane")],
            SearchHits =
            [
                Hit("phb.b", "Bane"), Hit("phb.foreign", "Fireball"), Hit("phb.cls", "Cleric", EntityType.Class), Hit("phb.a", "Aid"),
            ],
        };

        var options = await new EntityOptionProvider(fake).SpellOptions("Cleric", 1, "Edition2014", TestContext.Current.CancellationToken, "buff");

        options.Select(o => o.Name).Should().Equal("Bane", "Aid");
    }

    [Fact]
    public async Task Concept_withNoAllowedHit_fallsBackToClassList()
    {
        var fake = new FakeRetrieval
        {
            Allowed = [Row("phb.b", "Bane"), Row("phb.a", "Aid")],
            SearchHits = [Hit("phb.foreign", "Fireball")],
        };

        var options = await new EntityOptionProvider(fake).SpellOptions("Cleric", 1, "Edition2014", TestContext.Current.CancellationToken, "fire");

        options.Select(o => o.Name).Should().Equal("Aid", "Bane");
    }

    [Fact]
    public async Task EmptyClassList_givesNoOptions_andNoSearch()
    {
        var fake = new FakeRetrieval { SearchHits = [Hit("phb.foreign", "Fireball")] };

        var options = await new EntityOptionProvider(fake).SpellOptions("Cleric", 1, "Edition2014", TestContext.Current.CancellationToken, "fire");

        options.Should().BeEmpty();
        fake.SearchCalls.Should().Be(0);
    }

    [Fact]
    public async Task FeatOptions_dropsHitsOfOtherTypes()
    {
        var fake = new FakeRetrieval { SearchHits = [Hit("phb.tough", "Tough", EntityType.Feat), Hit("phb.fighter", "Fighter", EntityType.Class)] };

        var options = await new EntityOptionProvider(fake).FeatOptions("Edition2014", TestContext.Current.CancellationToken);

        options.Select(o => o.Name).Should().Equal("Tough");
    }

    private static EntityEnvelope FeatEntity(string id, string name, string fieldsJson)
    {
        using var doc = JsonDocument.Parse(fieldsJson);
        return new EntityEnvelope(
            id, EntityType.Feat, name, "PHB", "Edition2014", 1, new FirstAppearance("PHB", "Edition2014", 1), [], [], "",
            doc.RootElement.Clone());
    }

    [Fact]
    public async Task FeatOptions_readTheStructuredPrerequisiteAndRepeatableFields()
    {
        var fake = new FakeRetrieval
        {
            SearchHits =
            [
                Hit("phb.grappler", "Grappler", EntityType.Feat), Hit("phb.odd", "Odd One", EntityType.Feat),
                Hit("phb.ea", "Elemental Adept", EntityType.Feat), Hit("phb.tough", "Tough", EntityType.Feat),
            ],
            Entities =
            [
                FeatEntity("phb.grappler", "Grappler", """{"prerequisite":[{"ability":[{"str":13}]}]}"""),
                // a prerequisite whose text holds ". " must not be cut short
                FeatEntity("phb.odd", "Odd One", """{"prerequisite":[{"other":"Level 4. Strength 13"}]}"""),
                FeatEntity("phb.ea", "Elemental Adept", """{"prerequisite":[{"spellcasting":true}],"repeatable":true}"""),
                FeatEntity("phb.tough", "Tough", """{"entries":["More hit points."]}"""),
            ],
        };

        var options = await new EntityOptionProvider(fake).FeatOptions("Edition2014", TestContext.Current.CancellationToken);

        options.Single(o => o.Name == "Grappler").Prerequisite.Should().Contain("Strength 13");
        options.Single(o => o.Name == "Odd One").Prerequisite.Should().Be("Level 4. Strength 13");
        options.Single(o => o.Name == "Elemental Adept").Repeatable.Should().BeTrue();
        options.Single(o => o.Name == "Elemental Adept").Prerequisite.Should().Be("The ability to cast at least one spell");
        options.Single(o => o.Name == "Tough").Should().Match<CitedOption>(o => o.Prerequisite == null && !o.Repeatable);
    }

    [Fact]
    public async Task SubclassOptions_givesEverySubclassOfTheClass_eachNameOnce()
    {
        var fake = new FakeRetrieval
        {
            Entities =
            [
                Entity("phb14.subclass.eldritch-knight", "Eldritch Knight", "PHB", "Fighter"),
                Entity("phb14.subclass.champion", "Champion", "PHB", "Fighter"),
                Entity("xge.subclass.champion", "champion", "XGE", "Fighter"),
                Entity("phb14.subclass.evocation", "School of Evocation", "PHB", "Wizard"),
            ],
        };
        fake.Allowed = [.. fake.Entities.Select(e => Row(e.Id, e.Name, e.SourceBook) with { Type = EntityType.Subclass })];

        var options = await new EntityOptionProvider(fake).SubclassOptions("Fighter", "Edition2014", TestContext.Current.CancellationToken);

        options.Select(o => o.Id).Should().Equal("phb14.subclass.champion", "phb14.subclass.eldritch-knight");
        fake.SearchCalls.Should().Be(0);
        var q = fake.ListQueries.Should().ContainSingle().Subject;
        q.Type.Should().Be(EntityType.Subclass);
        q.Edition.Should().Be("Edition2014");
    }
}