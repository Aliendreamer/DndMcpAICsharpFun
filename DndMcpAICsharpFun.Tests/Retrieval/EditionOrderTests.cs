using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Retrieval;

using FluentAssertions;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Retrieval;

public class EditionOrderTests
{
    [Theory]
    [InlineData("2014", DndVersion.Edition2014)]
    [InlineData("2024", DndVersion.Edition2024)]
    [InlineData("Edition2014", DndVersion.Edition2014)]
    [InlineData("edition2024", DndVersion.Edition2024)]
    [InlineData("EDITION2024", DndVersion.Edition2024)]
    public void Parse_AcceptsYearsAndEnumNames(string value, DndVersion expected) =>
        EditionOrder.Parse(value).Should().Be(expected);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("2025")]
    [InlineData("both")]
    public void Parse_RejectsAnythingElse(string? value) => EditionOrder.Parse(value).Should().BeNull();

    [Fact]
    public void Year_IsTheFourDigitYear()
    {
        EditionOrder.Year(DndVersion.Edition2014).Should().Be("2014");
        EditionOrder.Year(DndVersion.Edition2024).Should().Be("2024");
    }

    private static readonly Func<(string N, DndVersion? E), DndVersion?> Ed = h => h.E;

    private static (string, DndVersion?) H(string n, DndVersion? e) => (n, e);

    private static string[] Names(IReadOnlyList<(string N, DndVersion? E)> hits) => hits.Select(h => h.N).ToArray();

    [Fact]
    public void Prefer_MovesPreferredRulesHitsFirst_Stable()
    {
        (string N, DndVersion? E)[] hits =
            [("Monk24", DndVersion.Edition2024), ("Monk14", DndVersion.Edition2014),
             ("Fighter24", DndVersion.Edition2024), ("Fighter14", DndVersion.Edition2014)];

        Names(EditionOrder.Prefer(hits, DndVersion.Edition2014, Ed, _ => false, 10))
            .Should().Equal("Monk14", "Fighter14", "Monk24", "Fighter24");
    }

    [Fact]
    public void Prefer_KeepsLorePositions()
    {
        (string N, DndVersion? E)[] hits =
            [("Lore24", DndVersion.Edition2024), ("Spell24", DndVersion.Edition2024),
             ("Lore14", DndVersion.Edition2014), ("Spell14", DndVersion.Edition2014)];

        Names(EditionOrder.Prefer(hits, DndVersion.Edition2014, Ed, h => h.N.StartsWith("Lore"), 10))
            .Should().Equal("Lore14", "Spell14", "Lore24", "Spell24");
    }

    [Fact]
    public void Lore_slots_put_preferred_edition_first()
    {
        (string N, DndVersion? E)[] hits =
            [("Lore24", DndVersion.Edition2024), ("Lore14", DndVersion.Edition2014), ("Monster14", DndVersion.Edition2014)];

        Names(EditionOrder.Prefer(hits, DndVersion.Edition2014, Ed, h => h.N.StartsWith("Lore"), 10))
            .Should().Equal("Lore14", "Lore24", "Monster14");
    }

    [Fact]
    public void Lore_with_unknown_edition_counts_as_preferred()
    {
        (string N, DndVersion? E)[] hits =
            [("Lore24", DndVersion.Edition2024), ("LoreUnknown", null), ("Monster14", DndVersion.Edition2014)];

        Names(EditionOrder.Prefer(hits, DndVersion.Edition2014, Ed, h => h.N.StartsWith("Lore"), 10))
            .Should().Equal("LoreUnknown", "Lore24", "Monster14");
    }

    [Fact]
    public void Lore_of_one_edition_is_unchanged()
    {
        (string N, DndVersion? E)[] hits =
            [("LoreA", DndVersion.Edition2024), ("Monster14", DndVersion.Edition2014), ("LoreB", DndVersion.Edition2024)];

        Names(EditionOrder.Prefer(hits, DndVersion.Edition2014, Ed, h => h.N.StartsWith("Lore"), 10))
            .Should().Equal("LoreA", "Monster14", "LoreB");
    }

    [Fact]
    public void Prefer_UnknownEditionCountsAsPreferred()
    {
        (string N, DndVersion? E)[] hits =
            [("A24", DndVersion.Edition2024), ("Unknown1", null), ("B14", DndVersion.Edition2014), ("Unknown2", null)];

        Names(EditionOrder.Prefer(hits, DndVersion.Edition2014, Ed, _ => false, 10))
            .Should().Equal("Unknown1", "B14", "Unknown2", "A24");
    }

    private static (string N, DndVersion? E)[] Many(int preferred, int other) =>
    [
        .. Enumerable.Range(1, preferred).Select(i => ($"P{i}", (DndVersion?)DndVersion.Edition2014)),
        .. Enumerable.Range(1, other).Select(i => ($"O{i}", (DndVersion?)DndVersion.Edition2024)),
    ];

    [Fact]
    public void Prefer_TopK6_With8Preferred3Other_Gives4PreferredThen2Other() =>
        Names(EditionOrder.Prefer(Many(8, 3), DndVersion.Edition2014, Ed, _ => false, 6))
            .Should().Equal("P1", "P2", "P3", "P4", "O1", "O2");

    [Fact]
    public void Prefer_TopK3_With9Candidates_Gives2PreferredThen1Other() =>
        Names(EditionOrder.Prefer(Many(7, 2), DndVersion.Edition2014, Ed, _ => false, 3))
            .Should().Equal("P1", "P2", "O1");

    [Fact]
    public void Prefer_OnlyOneOtherHit_RemainingSlotsGoToPreferred() =>
        Names(EditionOrder.Prefer(Many(8, 1), DndVersion.Edition2014, Ed, _ => false, 5))
            .Should().Equal("P1", "P2", "P3", "P4", "O1");

    [Fact]
    public void Prefer_NoOtherHits_AllPreferred() =>
        Names(EditionOrder.Prefer(Many(8, 0), DndVersion.Edition2014, Ed, _ => false, 4))
            .Should().Equal("P1", "P2", "P3", "P4");

    [Fact]
    public void Prefer_FewerHitsThanTopK_KeepsAll() =>
        Names(EditionOrder.Prefer(Many(1, 3), DndVersion.Edition2014, Ed, _ => false, 10))
            .Should().Equal("P1", "O1", "O2", "O3");

    [Fact]
    public void Prefer_LoreKeepsPositionWhileOtherEditionKeepsSlots()
    {
        (string N, DndVersion? E)[] hits =
            [("Lore", DndVersion.Edition2024), ("P1", DndVersion.Edition2014), ("P2", DndVersion.Edition2014),
             ("P3", DndVersion.Edition2014), ("O1", DndVersion.Edition2024), ("O2", DndVersion.Edition2024)];

        Names(EditionOrder.Prefer(hits, DndVersion.Edition2014, Ed, h => h.N == "Lore", 5))
            .Should().Equal("Lore", "P1", "P2", "P3", "O1");
    }

    [Fact]
    public void Tag_PrefixesYear()
    {
        EditionOrder.Tag(DndVersion.Edition2014, "text").Should().Be("[2014] text");
        EditionOrder.Tag(DndVersion.Edition2024, "text").Should().Be("[2024] text");
    }

    [Fact]
    public void Tag_NullEditionLeavesText() => EditionOrder.Tag(null, "text").Should().Be("text");
}
