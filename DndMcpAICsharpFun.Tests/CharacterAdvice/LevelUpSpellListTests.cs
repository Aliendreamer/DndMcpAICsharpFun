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

        public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct)
        {
            if (query.Type != EntityType.Class)
                return Task.FromResult<IList<EntityDiagnosticResult>>([]);
            using var doc = JsonDocument.Parse("""{"hd":{"number":1,"faces":8}}""");
            var result = new EntityDiagnosticResult(
                "phb14.class.x", EntityType.Class, query.QueryText, "PHB", query.Edition ?? "Edition2014", 1,
                [], "point-x", doc.RootElement.Clone(), 1.0f);
            return Task.FromResult<IList<EntityDiagnosticResult>>([result]);
        }
    }

    [Theory]
    [InlineData("Fighter", "Eldritch Knight", 6, "Wizard", 2)]
    [InlineData("Warlock", "", 2, "Warlock", 2)]
    public async Task SpellsChoice_usesSpellAccessListAndLevel(string cls, string subclass, int level, string list, int spellLevel)
    {
        var retrieval = new ListRecordingRetrieval();
        var service = new LevelUpAdviceService(
            new HeroRepository(null!, TimeProvider.System, null!), retrieval, new LevelUpPlanner(), new EntityOptionProvider(retrieval));

        var advice = await service.PlanForClassAsync(
            cls, level, subclass, DndVersion.Edition2014, null, considerDip: false, TestContext.Current.CancellationToken);

        advice.Candidates.Should().ContainSingle().Which.Delta.OpenChoices
            .Should().ContainSingle(c => c.Kind == OpenChoiceKind.Spells);
        var q = retrieval.ListQueries.Should().ContainSingle().Subject;
        q.CastableByClass.Should().Be(list);
        q.SpellLevel.Should().Be(spellLevel);
    }
}