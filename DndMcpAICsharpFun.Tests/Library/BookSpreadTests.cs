using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Library;

namespace DndMcpAICsharpFun.Tests.Library;

public sealed class BookSpreadTests
{
    [Fact]
    public void Pages_pairs_by_printed_number()
    {
        (int Page, int Count, int Offset, int[] Expected)[] rows =
        [
            (1, 352, 1, [1]), (2, 352, 1, [2]), (249, 352, 1, [249, 250]), (250, 352, 1, [249, 250]),
            (352, 352, 1, [351, 352]), (2, 10, 0, [2, 3]), (3, 10, 0, [2, 3]), (10, 10, 0, [10]),
            (3, 10, -1, [3, 4]), (4, 10, -1, [3, 4]),
        ];

        using var _ = new AssertionScope();
        foreach (var r in rows)
            BookSpread.Pages(r.Page, r.Count, r.Offset).Should().Equal(r.Expected, $"page {r.Page} of {r.Count}, offset {r.Offset}");
    }

    [Fact]
    public void Turn_moves_a_spread_or_a_page()
    {
        (int Page, int Count, int Offset, int Direction, bool Single, int Expected)[] rows =
        [
            (1, 352, 1, 1, false, 2), (249, 352, 1, 1, false, 251), (250, 352, 1, 1, false, 251),
            (251, 352, 1, -1, false, 249), (2, 352, 1, -1, false, 1), (351, 352, 1, 1, false, 351),
            (352, 352, 1, 1, false, 352), (1, 352, 1, -1, false, 1), (5, 352, 1, 1, true, 6),
            (5, 352, 1, -1, true, 4), (352, 352, 1, 1, true, 352), (1, 352, 1, -1, true, 1),
        ];

        using var _ = new AssertionScope();
        foreach (var r in rows)
            BookSpread.Turn(r.Page, r.Count, r.Offset, r.Direction, r.Single).Should().Be(r.Expected, $"row {r}");
    }

    [Fact]
    public void Clamp_keeps_page_in_range()
    {
        using var _ = new AssertionScope();
        foreach (var (page, count, expected) in new[] { (-5, 352, 1), (0, 352, 1), (9999, 352, 352), (40, 352, 40) })
            BookSpread.Clamp(page, count).Should().Be(expected, $"page {page} of {count}");
    }
}
