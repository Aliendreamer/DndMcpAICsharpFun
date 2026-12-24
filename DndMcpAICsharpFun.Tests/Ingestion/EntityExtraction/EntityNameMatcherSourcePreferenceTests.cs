using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Ingestion.EntityExtraction;

/// <summary>
/// Locks for extraction-roster-recovery-generalization: same-source preference with global fallback.
/// The motivating defect — EGW's race and subrace pages were emitted as Monster candidates because the
/// global first-wins index returns bestiary entries (loaded before races.json) for names like "Orc".
/// </summary>
public sealed class EntityNameMatcherSourcePreferenceTests
{
    private static readonly EntityNameMatcher Matcher =
        new(new EntityNameIndex(TestPaths.RepoFile("5etools")));

    [Fact]
    public void Prefers_the_books_own_entry_and_falls_back_to_the_global_one()
    {
        using var _ = new AssertionScope();
        // Global Match returns the bestiary Orc because bestiary-* loads before races.json.
        Matcher.Match("Orc")!.Value.Type.Should().Be(EntityType.Monster,
            "baseline: the global first-wins lookup is what mis-typed EGW's Orc page");
        Matcher.MatchPreferSource("Orc", "EGW")!.Value.Type.Should().Be(EntityType.Race,
            "EGW's own Orc entry is a Race, and that is what the book's page is about");
        Matcher.MatchPreferSource("Pallid", "EGW")!.Value.Should().Be(("Pallid", EntityType.Subrace));

        // "Aboleth" is not an EGW entity: a reprint is recovered rather than dropped.
        Matcher.MatchPreferSource("Aboleth", "EGW")!.Value.Should().Be(("Aboleth", EntityType.Monster));
        Matcher.MatchPreferSource("Zzyzxqqq Nonexistent Heading", "EGW").Should().BeNull();
        Matcher.MatchPreferSource("Aboleth", null)!.Value.Type.Should().Be(EntityType.Monster);
        Matcher.MatchPreferSource("Aboleth", "NOT_A_SOURCE")!.Value.Type.Should().Be(EntityType.Monster);
    }
}
