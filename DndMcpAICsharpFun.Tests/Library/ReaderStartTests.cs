using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Library;

namespace DndMcpAICsharpFun.Tests.Library;

public sealed class ReaderStartTests
{
    private static int? Phb(int printed) => printed + 1;

    [Fact]
    public void A_valid_requested_page_wins_over_the_saved_one() =>
        ReaderStart.Page("249", 120, 320, Phb).Should().Be(250);

    [Fact]
    public void The_saved_page_is_used_without_a_request() =>
        ReaderStart.Page(null, 120, 320, Phb).Should().Be(120);

    [Theory]
    [InlineData("0")]
    [InlineData("-3")]
    [InlineData("abc")]
    [InlineData("9999")]
    public void An_invalid_request_falls_back_to_the_saved_page(string requested) =>
        ReaderStart.Page(requested, 120, 320, Phb).Should().Be(120);

    [Fact]
    public void Nothing_at_all_opens_page_one() =>
        ReaderStart.Page(null, null, 320, Phb).Should().Be(1);

    [Fact]
    public void A_saved_page_past_the_end_is_clamped() =>
        ReaderStart.Page(null, 400, 320, Phb).Should().Be(320);

    [Fact]
    public void An_unknown_count_leaves_the_saved_page_alone() =>
        ReaderStart.Page(null, 400, null, Phb).Should().Be(400);
}