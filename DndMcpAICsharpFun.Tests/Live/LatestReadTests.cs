using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class LatestReadTests
{
    [Fact]
    public void The_newer_read_wins_even_when_the_older_finishes_last()
    {
        var reads = new LatestRead();
        var older = reads.Begin();
        var newer = reads.Begin();

        reads.Accept(newer).Should().BeTrue();
        reads.Accept(older).Should().BeFalse();
    }

    [Fact]
    public void Reads_finishing_in_order_are_both_taken()
    {
        var reads = new LatestRead();
        var first = reads.Begin();
        reads.Accept(first).Should().BeTrue();
        var second = reads.Begin();
        reads.Accept(second).Should().BeTrue();
    }

    [Fact]
    public void A_finished_change_makes_every_read_started_before_it_stale()
    {
        var reads = new LatestRead();
        var started = reads.Begin();
        reads.Supersede();

        reads.Accept(started).Should().BeFalse();
        reads.Accept(reads.Begin()).Should().BeTrue();
    }
}
