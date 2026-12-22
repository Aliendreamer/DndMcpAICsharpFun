using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class TableMapRulesTests
{
    [Theory]
    [InlineData(false, null, 5L, false, true)] // a map was put on an empty table
    [InlineData(false, 4L, 5L, false, true)] // another map took its place
    [InlineData(false, 5L, 5L, false, false)] // the same map
    [InlineData(true, 5L, 5L, false, true)] // the mark stays until Map is opened
    [InlineData(false, 4L, 5L, true, false)] // Map is open: seen at once
    [InlineData(true, 4L, 5L, true, false)]
    [InlineData(false, 5L, null, false, false)] // taken off: nothing new to look at
    [InlineData(true, 5L, null, false, false)]
    public void The_map_tab_is_marked_for_another_map_on_the_table_while_it_is_not_open(
        bool marked, long? before, long? after, bool mapOpen, bool expected) =>
        TableMapRules.Marks(marked, before, after, mapOpen).Should().Be(expected);
}
