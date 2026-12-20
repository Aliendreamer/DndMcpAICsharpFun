using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using Xunit;

namespace DndMcpAICsharpFun.Tests.CharacterAdvice;

/// <summary>The Spells choice of a level-up reads the spell list and level from <see cref="SpellAccess"/>.</summary>
public sealed class LevelUpSpellListTests
{
    private sealed class ListRecordingRetrieval : IEntityRetrievalService
    {
        public List<EntitySearchQuery> ListQueries { get; } = [];

        public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) => Task.FromResult<EntityFullResult?>(null);
        public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntitySearchResult>>([]);

        public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct)
        {
            ListQueries.Add(query);
            var row = new EntitySetRow("phb.spell", EntityType.Spell, "Some Spell", "PHB", 1, null, query.SpellLevel, null);
            return Task.FromResult(new EntitySetResult(1, 1, [row]));
        }

        public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
            throw new NotSupportedException("the class lookup is by name, not by embedding");

        public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct)
        {
            if (query.Type != EntityType.Class || query.Name is null)
                return Task.FromResult<IReadOnlyList<EntityEnvelope>>([]);
            using var doc = JsonDocument.Parse("""{"hd":{"number":1,"faces":8}}""");
            var edition = query.Edition ?? "Edition2014";
            var result = new EntityEnvelope(
                "phb14.class.x", EntityType.Class, query.Name, "PHB", edition, 1,
                new FirstAppearance("PHB", edition, 1), [], [], "", doc.RootElement.Clone());
            return Task.FromResult<IReadOnlyList<EntityEnvelope>>([result]);
        }
    }

    [Theory]
    [InlineData("Fighter", "Eldritch Knight", 6, "Wizard", 2)]
    [InlineData("Warlock", "", 2, "Warlock", 2)]
    public async Task SpellsChoice_usesSpellAccessListAndLevel(string cls, string subclass, int level, string list, int spellLevel)
    {
        var retrieval = new ListRecordingRetrieval();
        var service = new LevelUpAdviceService(
            new HeroRepository(null!, TimeProvider.System, null!), new LevelUpPlanner(), new EntityOptionProvider(retrieval));

        var advice = await service.PlanForClassAsync(
            cls, level, subclass, DndVersion.Edition2014, null, considerDip: false, TestContext.Current.CancellationToken);

        advice.Candidates.Should().ContainSingle().Which.Delta.OpenChoices
            .Should().ContainSingle(c => c.Kind == OpenChoiceKind.Spells);
        var q = retrieval.ListQueries.Should().ContainSingle().Subject;
        q.CastableByClass.Should().Be(list);
        q.SpellLevel.Should().Be(spellLevel);
    }
}