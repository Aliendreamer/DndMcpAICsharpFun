using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Mcp;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using Xunit;

namespace DndMcpAICsharpFun.Tests.CharacterAdvice;

/// <summary>Level-up advice from a class and level, with no saved hero (DB-free: the heroless path never loads one).</summary>
public sealed class LevelUpHerolessTests
{
    internal sealed class FighterRetrieval : IEntityRetrievalService
    {
        public List<string> ClassQueries { get; } = [];

        public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) => Task.FromResult<EntityFullResult?>(null);
        public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntitySearchResult>>([]);
        public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) =>
            Task.FromResult(new EntitySetResult(0, 0, []));

        public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
            throw new NotSupportedException("the class lookup is by name, not by embedding");

        public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct)
        {
            if (query.Type != EntityType.Class || query.Name is null)
                return Task.FromResult<IReadOnlyList<EntityEnvelope>>([]);
            ClassQueries.Add(query.Name);
            // Barbarian is also "in the corpus", so a leaked dip would be grounded rather than silently skipped.
            if (query.Name is not ("Fighter" or "Barbarian"))
                return Task.FromResult<IReadOnlyList<EntityEnvelope>>([]);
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
            var edition = query.Edition ?? "Edition2014";
            var result = new EntityEnvelope(
                "phb14.class.fighter", EntityType.Class, query.Name, "PHB", edition, 72,
                new FirstAppearance("PHB", edition, 72), [], [], "", doc.RootElement.Clone());
            return Task.FromResult<IReadOnlyList<EntityEnvelope>>([result]);
        }
    }

    private static LevelUpAdviceService Service() => Service(new FighterRetrieval());

    private static LevelUpAdviceService Service(FighterRetrieval retrieval)
    {
        return new LevelUpAdviceService(
            new HeroRepository(null!, TimeProvider.System, null!), new LevelUpPlanner(), new EntityOptionProvider(retrieval));
    }

    [Fact]
    public async Task Fighter4_2014_plansLevel5_withExtraAttack_pb3_andConNote()
    {
        var advice = await Service().PlanForClassAsync(
            "Fighter", 4, null, DndVersion.Edition2014, null, considerDip: false, TestContext.Current.CancellationToken);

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
        var retrieval = new FighterRetrieval();
        var advice = await Service(retrieval).PlanForClassAsync(
            "Fighter", 4, null, DndVersion.Edition2014, null, considerDip: true, TestContext.Current.CancellationToken);

        advice.Candidates.Should().ContainSingle().Which.ClassName.Should().Be("Fighter");
        advice.Candidates.Should().NotContain(c => c.IsNewClassDip);
        retrieval.ClassQueries.Should().OnlyContain(q => q == "Fighter");   // no dip candidate was even considered
        advice.Notes.Should().Contain(LevelUpAdviceService.HerolessDipNote);
        advice.Notes.Should().Contain(LevelUpAdviceService.HerolessHpNote);
    }

    [Theory]
    [InlineData("Blorbmancer", null, "Blorbmancer")]
    [InlineData("Fighter", "Wizard", "Wizard")]
    public async Task ClassNotGrounded_noCandidates_butNoteNamesTheClass(string className, string? targetClass, string named)
    {
        var advice = await Service().PlanForClassAsync(
            className, 4, null, DndVersion.Edition2014, targetClass, considerDip: false, TestContext.Current.CancellationToken);

        advice.Candidates.Should().BeEmpty();
        advice.Notes.Should().Contain(n => n.Contains($"{named} is not in the 2014 books"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(20)]
    public async Task LevelOutOfRange_throws(int level)
    {
        var act = () => Service().PlanForClassAsync(
            "Fighter", level, null, DndVersion.Edition2014, null, considerDip: false, default);

        await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
    }

    [Fact]
    public async Task Mcp_plan_level_up_withoutHeroOrEdition_isRequiredError()
    {
        var rules = new McpEditionRules(null!, null!);

        var resolution = await rules.ResolveAsync(
            "plan_level_up", new Dictionary<string, JsonElement>
            {
                ["className"] = JsonSerializer.SerializeToElement("Fighter"),
                ["currentLevel"] = JsonSerializer.SerializeToElement(4),
            }, 1, TestContext.Current.CancellationToken);

        resolution.Value.Should().BeOfType<EditionError>().Which.Message.Should().Be(McpEditionRules.RequiredError);
    }

    [Fact]
    public async Task Mcp_plan_level_up_withExplicitEdition_resolves()
    {
        var rules = new McpEditionRules(null!, null!);

        var resolution = await rules.ResolveAsync(
            "plan_level_up", new Dictionary<string, JsonElement>
            {
                ["className"] = JsonSerializer.SerializeToElement("Fighter"),
                ["edition"] = JsonSerializer.SerializeToElement("2014"),
            }, 1, TestContext.Current.CancellationToken);

        resolution.Value.Should().BeOfType<ResolvedEdition>().Which.Edition.Should().Be(DndVersion.Edition2014);
    }
}