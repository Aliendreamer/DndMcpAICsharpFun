using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Library;

namespace DndMcpAICsharpFun.Tests.Library;

public sealed class ReaderStartTests
{
    private static int? Phb(int printed) => printed + 1;

    [Fact]
    public void A_valid_requested_page_wins_then_the_saved_one_then_page_one()
    {
        (string? Requested, int? Saved, int? Count, int Expected)[] rows =
        [
            ("249", 120, 320, 250), (null, 120, 320, 120), ("0", 120, 320, 120), ("-3", 120, 320, 120),
            ("abc", 120, 320, 120), ("9999", 120, 320, 120), (null, null, 320, 1), (null, 400, 320, 320),
            (null, 400, null, 400),
        ];

        using var _ = new AssertionScope();
        foreach (var r in rows)
            ReaderStart.Page(r.Requested, r.Saved, r.Count, Phb).Should().Be(r.Expected, $"row {r}");
    }
}
