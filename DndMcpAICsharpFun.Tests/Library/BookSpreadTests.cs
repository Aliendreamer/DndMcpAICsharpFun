using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Library;

namespace DndMcpAICsharpFun.Tests.Library;

public sealed class BookSpreadTests
{
    [Theory]
    [InlineData(1, 352, 1, new[] { 1 })]
    [InlineData(2, 352, 1, new[] { 2 })]
    [InlineData(249, 352, 1, new[] { 249, 250 })]
    [InlineData(250, 352, 1, new[] { 249, 250 })]
    [InlineData(352, 352, 1, new[] { 351, 352 })]
    [InlineData(2, 10, 0, new[] { 2, 3 })]
    [InlineData(3, 10, 0, new[] { 2, 3 })]
    [InlineData(10, 10, 0, new[] { 10 })]
    [InlineData(3, 10, -1, new[] { 3, 4 })]
    [InlineData(4, 10, -1, new[] { 3, 4 })]
    public void Pages_pairs_by_printed_number(int page, int count, int offset, int[] expected) =>
        BookSpread.Pages(page, count, offset).Should().Equal(expected);

    [Theory]
    [InlineData(1, 352, 1, 1, false, 2)]
    [InlineData(249, 352, 1, 1, false, 251)]
    [InlineData(250, 352, 1, 1, false, 251)]
    [InlineData(251, 352, 1, -1, false, 249)]
    [InlineData(2, 352, 1, -1, false, 1)]
    [InlineData(351, 352, 1, 1, false, 351)]
    [InlineData(352, 352, 1, 1, false, 352)]
    [InlineData(1, 352, 1, -1, false, 1)]
    [InlineData(5, 352, 1, 1, true, 6)]
    [InlineData(5, 352, 1, -1, true, 4)]
    [InlineData(352, 352, 1, 1, true, 352)]
    [InlineData(1, 352, 1, -1, true, 1)]
    public void Turn_moves_a_spread_or_a_page(int page, int count, int offset, int direction, bool single, int expected) =>
        BookSpread.Turn(page, count, offset, direction, single).Should().Be(expected);

    [Theory]
    [InlineData(-5, 352, 1)]
    [InlineData(0, 352, 1)]
    [InlineData(9999, 352, 352)]
    [InlineData(40, 352, 40)]
    public void Clamp_keeps_page_in_range(int page, int count, int expected) =>
        BookSpread.Clamp(page, count).Should().Be(expected);
}