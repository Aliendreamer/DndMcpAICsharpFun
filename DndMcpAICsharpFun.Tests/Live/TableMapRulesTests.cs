using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class TableMapRulesTests
{
    [Fact]
    public void The_map_tab_is_marked_for_another_map_on_the_table_while_it_is_not_open()
    {
        (bool Marked, long? Before, long? After, bool MapOpen, bool Expected)[] rows =
        [
            (false, null, 5L, false, true), // a map was put on an empty table
            (false, 4L, 5L, false, true), // another map took its place
            (false, 5L, 5L, false, false), // the same map
            (true, 5L, 5L, false, true), // the mark stays until Map is opened
            (false, 4L, 5L, true, false), // Map is open: seen at once
            (true, 4L, 5L, true, false),
            (false, 5L, null, false, false), // taken off: nothing new to look at
            (true, 5L, null, false, false),
        ];

        using var _ = new AssertionScope();
        foreach (var (marked, before, after, mapOpen, expected) in rows)
            TableMapRules.Marks(marked, before, after, mapOpen).Should()
                .Be(expected, $"marked {marked}, {before} to {after}, open {mapOpen}");
    }
}
