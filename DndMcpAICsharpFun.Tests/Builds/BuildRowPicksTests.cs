using AwesomeAssertions;
using DndMcpAICsharpFun.CompanionUI.Pages;

namespace DndMcpAICsharpFun.Tests.Builds;

public sealed class BuildRowPicksTests
{
    [Fact]
    public void ParsePicks_splits_trims_and_keeps_order()
    {
        BuildRowPicks.ParsePicks("Draconic Bloodline, Wild Magic")
            .Should().Equal("Draconic Bloodline", "Wild Magic");
    }

    [Fact]
    public void ParsePicks_keeps_a_split_asi_entry_whole_and_round_trips()
    {
        var picks = BuildRowPicks.ParsePicks("feat:Alert, CHA+1|CON+1");

        picks.Should().Equal("feat:Alert", "CHA+1|CON+1");
        BuildRowPicks.ParsePicks(BuildRowPicks.FormatPicks(picks)).Should().Equal(picks);
    }

    [Fact]
    public void ParsePicks_drops_blanks()
    {
        BuildRowPicks.ParsePicks(" a ,, b , ").Should().Equal("a", "b");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(" , ,")]
    [InlineData(null)]
    public void ParsePicks_returns_null_when_empty(string? text)
    {
        BuildRowPicks.ParsePicks(text).Should().BeNull();
    }

    [Fact]
    public void FormatPicks_joins_with_comma_space()
    {
        BuildRowPicks.FormatPicks(["a", "b"]).Should().Be("a, b");
    }

    [Fact]
    public void FormatPicks_of_null_or_empty_is_empty_text()
    {
        BuildRowPicks.FormatPicks(null).Should().BeEmpty();
        BuildRowPicks.FormatPicks([]).Should().BeEmpty();
    }
}
