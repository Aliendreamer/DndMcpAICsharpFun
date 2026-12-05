using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Npc;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using FluentAssertions;

using NSubstitute;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Npc;

public sealed class NpcEditionTests
{
    [Fact]
    public void Normalize_maps_2014_names_to_2024_and_is_identity_for_2014()
    {
        NpcArchetypes.Normalize("Veteran", DndVersion.Edition2024).Should().Be("Warrior Veteran");
        NpcArchetypes.Normalize("Thug", DndVersion.Edition2024).Should().Be("Bandit");
        NpcArchetypes.Normalize("Cult Fanatic", DndVersion.Edition2024).Should().Be("Cultist Fanatic");
        NpcArchetypes.Normalize("Acolyte", DndVersion.Edition2024).Should().Be("Priest Acolyte");
        NpcArchetypes.Normalize("Spy", DndVersion.Edition2024).Should().Be("Spy");
        NpcArchetypes.Normalize("Veteran", DndVersion.Edition2014).Should().Be("Veteran");
    }

    [Fact]
    public async Task Query_carries_edition_and_matches_exact_name_across_several_hits()
    {
        EntitySearchQuery? seen = null;
        var s = Substitute.For<IEntityRetrievalService>();
        s.SearchDiagnosticAsync(Arg.Do<EntitySearchQuery>(q => seen = q), Arg.Any<CancellationToken>())
            .Returns(new List<EntityDiagnosticResult>
            {
                Hit("xmm.monster.veteran-captain", "Veteran Captain"),
                Hit("xmm.monster.warrior-veteran", "Warrior Veteran"),
            });
        s.GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((EntityFullResult?)null);

        var npc = await new NpcGenerationService(s)
            .GenerateAsync("a grizzled sergeant", "Veteran", null, DndVersion.Edition2024, CancellationToken.None);

        seen!.Edition.Should().Be("Edition2024");
        seen.TopK.Should().BeGreaterThan(1);
        npc.ArchetypeInCorpus.Should().BeTrue();
        npc.StatBlock!.Name.Should().Be("Warrior Veteran");
    }

    [Fact]
    public async Task Miss_in_2024_offers_the_2024_roster()
    {
        var s = Substitute.For<IEntityRetrievalService>();
        s.SearchDiagnosticAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(new List<EntityDiagnosticResult>());
        var npc = await new NpcGenerationService(s)
            .GenerateAsync("x", "Nope", null, DndVersion.Edition2024, CancellationToken.None);
        npc.AvailableArchetypes.Should().BeEquivalentTo(NpcArchetypes.For(DndVersion.Edition2024));
    }

    [Theory]
    [InlineData("mm14", DndVersion.Edition2014)]
    [InlineData("mm24", DndVersion.Edition2024)]
    public void Rosters_exist_as_monsters_in_the_edition_monster_manual(string slug, DndVersion edition)
    {
        var path = FindCanonical(slug);
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var names = doc.RootElement.GetProperty("entities").EnumerateArray()
            .Where(e => e.GetProperty("type").GetString() == "Monster")
            .Select(e => e.GetProperty("name").GetString()!)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var wanted = NpcArchetypes.For(edition)
            .Concat(NpcPartyTemplates.All.SelectMany(t => NpcPartyTemplates.Resolve(t.Keywords[0], edition).Roster.Select(r => r.Archetype)))
            .Concat(NpcPartyTemplates.Resolve("meadow", edition).Roster.Select(r => r.Archetype))
            .Distinct();

        foreach (var n in wanted)
            names.Should().Contain(n, $"{n} must be a Monster in {slug}.json");
    }

    private static EntityDiagnosticResult Hit(string id, string name) =>
        new(id, EntityType.Monster, name, "XMM", "Edition2024", null, [], "pt",
            JsonDocument.Parse("""{"cr":"3"}""").RootElement, 0.9f);

    private static string FindCanonical(string slug)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var p = Path.Combine(dir.FullName, "books", "canonical", slug + ".json");
            if (File.Exists(p)) return p;
            dir = dir.Parent;
        }
        throw new FileNotFoundException(slug);
    }
}
