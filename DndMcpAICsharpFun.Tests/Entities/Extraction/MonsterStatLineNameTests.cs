using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities.Extraction;

public sealed class MonsterStatLineNameTests
{
    [Fact]
    public void Strip_removes_only_a_trailing_statline_and_never_leaves_nothing()
    {
        using var _ = new AssertionScope();
        foreach (var (name, expected) in new (string, string)[]
        {
            ("ANCIENT BLACK DRAGON Gargantuan dragon, chaotic evil", "ANCIENT BLACK DRAGON"),
            ("ANIMATED ARMOR Medium construct, unaligned", "ANIMATED ARMOR"),
            // the leading size word in the NAME itself is preserved
            ("GIANT APE Huge beast, unaligned", "GIANT APE"),
            ("SWARM OF BATS Medium swarm of Tiny beasts, unaligned", "SWARM OF BATS"),
            ("Dragon Turtle", "Dragon Turtle"),
            ("Giant Ape", "Giant Ape"),
            ("Beholder", "Beholder"),
            ("Aboleth", "Aboleth"),
            ("Swarm of Bats", "Swarm of Bats"),
            // the whole string is a stat line: stripping would leave nothing
            ("Gargantuan dragon", "Gargantuan dragon"),
        })
            MonsterStatLineName.Strip(name).Should().Be(expected, "{0}", name);
    }
}
