using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Retrieval;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Retrieval;

public class EditionOrderTests
{
    [Fact]
    public void Parse_AcceptsYearsAndEnumNames_AndNothingElse()
    {
        using var _ = new AssertionScope();
        foreach (var (value, expected) in new (string?, DndVersion?)[]
        {
            ("2014", DndVersion.Edition2014),
            ("2024", DndVersion.Edition2024),
            ("Edition2014", DndVersion.Edition2014),
            ("edition2024", DndVersion.Edition2024),
            ("EDITION2024", DndVersion.Edition2024),
            (null, null),
            ("", null),
            ("2025", null),
            ("both", null),
        })
            EditionOrder.Parse(value).Should().Be(expected, "{0}", value ?? "null");
    }

    private static readonly Func<(string N, DndVersion? E), DndVersion?> Ed = h => h.E;

    private static (string N, DndVersion? E)[] Many(int preferred, int other) =>
    [
        .. Enumerable.Range(1, preferred).Select(i => ($"P{i}", (DndVersion?)DndVersion.Edition2014)),
        .. Enumerable.Range(1, other).Select(i => ($"O{i}", (DndVersion?)DndVersion.Edition2024)),
    ];

    [Fact]
    public void Prefer_PutsThePreferredEditionFirstAndKeepsSlotsForTheOther()
    {
        const DndVersion e14 = DndVersion.Edition2014, e24 = DndVersion.Edition2024;
        using var _ = new AssertionScope();
        foreach (var (row, hits, topK, expected) in new (string, (string N, DndVersion? E)[], int, string[])[]
        {
            ("preferred first, stable", [("Monk24", e24), ("Monk14", e14), ("Fighter24", e24), ("Fighter14", e14)], 10,
                ["Monk14", "Fighter14", "Monk24", "Fighter24"]),
            ("lore slots put the preferred edition first", [("Lore24", e24), ("Lore14", e14), ("Monster14", e14)], 10,
                ["Lore14", "Lore24", "Monster14"]),
            ("lore of unknown edition counts as preferred", [("Lore24", e24), ("LoreUnknown", null), ("Monster14", e14)], 10,
                ["LoreUnknown", "Lore24", "Monster14"]),
            ("lore of one edition is unchanged", [("LoreA", e24), ("Monster14", e14), ("LoreB", e24)], 10,
                ["LoreA", "Monster14", "LoreB"]),
            ("unknown edition counts as preferred", [("A24", e24), ("Unknown1", null), ("B14", e14), ("Unknown2", null)], 10,
                ["Unknown1", "B14", "Unknown2", "A24"]),
            ("topK 6, 8 preferred 3 other", Many(8, 3), 6, ["P1", "P2", "P3", "P4", "O1", "O2"]),
            ("topK 3, 9 candidates", Many(7, 2), 3, ["P1", "P2", "O1"]),
            ("only one other hit", Many(8, 1), 5, ["P1", "P2", "P3", "P4", "O1"]),
            ("lore keeps its position", [("Lore", e24), ("P1", e14), ("P2", e14), ("P3", e14), ("O1", e24), ("O2", e24)], 5,
                ["Lore", "P1", "P2", "P3", "O1"]),
        })
        {
            EditionOrder.Prefer(hits, e14, Ed, h => h.N.StartsWith("Lore"), topK)
                .Select(h => h.N).Should().Equal(expected, "{0}", row);
        }
    }
}
