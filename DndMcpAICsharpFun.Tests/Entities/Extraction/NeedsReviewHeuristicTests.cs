using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities.Extraction;

public class NeedsReviewHeuristicTests
{
    [Fact]
    public void Only_artifact_names_trigger_the_heuristic()
    {
        using var _ = new AssertionScope();
        foreach (var (name, expected) in new (string, bool)[]
        {
            ("Circle of Spores", false),
            ("Fireball", false),
            ("Tasha's Cauldron of Everything", false),
            ("CIRCLE OF SPORES", true),
            ("Path of the Beast f eature", true),
            ("Gons OF YouR WoRLD", true),
            ("Some ..... Thing", true),
        })
            ExtractionNeedsReview.HasOcrArtifacts(name).Should().Be(expected, "{0}", name);
    }

    [Fact]
    public void Review_is_needed_for_a_low_or_medium_confidence_or_an_artifact_name()
    {
        using var _ = new AssertionScope();
        foreach (var (name, confidence, expected) in new (string, string?, bool)[]
        {
            ("Circle of Spores", "low", true),
            ("Fireball", "medium", true),
            ("Circle of Spores", "high", false),
            ("CIRCLE OF SPORES", "high", true),
            ("Circle of Spores", null, false),
        })
            ExtractionNeedsReview.Derive(name, confidence).Should().Be(expected, "{0} at {1}", name, confidence);
    }
}
