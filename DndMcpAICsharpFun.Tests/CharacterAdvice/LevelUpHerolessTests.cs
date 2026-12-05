using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Mcp;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using FluentAssertions;

using Xunit;

namespace DndMcpAICsharpFun.Tests.CharacterAdvice;

/// <summary>Level-up advice from a class and level, with no saved hero (DB-free: the heroless path never loads one).</summary>
public sealed class LevelUpHerolessTests
{
    private sealed class FighterRetrieval : IEntityRetrievalService
    {
        public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) => Task.FromResult<EntityFullResult?>(null);
        public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntitySearchResult>>([]);
        public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) =>
            Task.FromResult(new EntitySetResult(0, 0, []));

        public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct)
        {
            if (query.Type != EntityType.Class)
                return Task.FromResult<IList<EntityDiagnosticResult>>([]);
            using var doc = JsonDocument.Parse("""
                {
                  "hd": { "number": 1, "faces": 10 },
                  "classFeatures": [
                    "Second Wind|Fighter|PHB|1",
                    "Ability Score Improvement|Fighter|PHB|4",
                    "Extra Attack|Fighter|PHB|5"
                  ],
                  "subclassTitle": "Martial Archetype"
                }
                """);
            var result = new EntityDiagnosticResult(
                "phb14.class.fighter", EntityType.Class, "Fighter", "PHB", query.Edition ?? "Edition2014", 72,
                [], "point-fighter", doc.RootElement.Clone(), 1.0f);
            return Task.FromResult<IList<EntityDiagnosticResult>>([result]);
        }
    }

    private static LevelUpAdviceService Service()
    {
        var retrieval = new FighterRetrieval();
        return new LevelUpAdviceService(
            new HeroRepository(null!), retrieval, new LevelUpPlanner(), new EntityOptionProvider(retrieval));
    }

    [Fact]
    public async Task Fighter4_2014_plansLevel5_withExtraAttack_pb3_andConNote()
    {
        var advice = await Service().PlanForClassAsync(
            "Fighter", 4, null, DndVersion.Edition2014, null, considerDip: false, default);

        advice.HeroSnapshotId.Should().BeNull();
        advice.HeroName.Should().BeEmpty();
        var candidate = advice.Candidates.Should().ContainSingle().Subject;
        candidate.Delta.NewClassLevel.Should().Be(5);
        candidate.Delta.ProficiencyBonusAfter.Should().Be(3);
        candidate.Delta.FeaturesGained.Select(f => f.Name).Should().Contain("Extra Attack");
        advice.Notes.Should().Contain(LevelUpAdviceService.HerolessHpNote);
    }

    [Fact]
    public async Task ConsiderDip_withoutHero_noDips_andNote()
    {
        var advice = await Service().PlanForClassAsync(
            "Fighter", 4, null, DndVersion.Edition2014, null, considerDip: true, default);

        advice.Candidates.Should().NotContain(c => c.IsNewClassDip);
        advice.Notes.Should().Contain(LevelUpAdviceService.HerolessDipNote);
        advice.Notes.Should().Contain(LevelUpAdviceService.HerolessHpNote);
    }

    [Fact]
    public async Task Mcp_plan_level_up_withoutHeroOrEdition_isRequiredError()
    {
        var rules = new McpEditionRules(null!, null!);

        var (edition, error) = await rules.ResolveAsync(
            "plan_level_up", new Dictionary<string, JsonElement>
            {
                ["className"] = JsonSerializer.SerializeToElement("Fighter"),
                ["currentLevel"] = JsonSerializer.SerializeToElement(4),
            }, 1, default);

        edition.Should().BeNull();
        error.Should().Be(McpEditionRules.RequiredError);
    }

    [Fact]
    public async Task Mcp_plan_level_up_withExplicitEdition_resolves()
    {
        var rules = new McpEditionRules(null!, null!);

        var (edition, error) = await rules.ResolveAsync(
            "plan_level_up", new Dictionary<string, JsonElement>
            {
                ["className"] = JsonSerializer.SerializeToElement("Fighter"),
                ["edition"] = JsonSerializer.SerializeToElement("2014"),
            }, 1, default);

        error.Should().BeNull();
        edition.Should().Be(DndVersion.Edition2014);
    }
}
