using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Bastions;

namespace DndMcpAICsharpFun.Tests.Bastions;

public sealed class BastionDueTests
{
    [Fact]
    public void Turns_fall_due_one_for_each_full_length_since_the_last()
    {
        // day, last turn, length, turns due, day of the next one
        (int Day, int Last, int Length, int Count, int Next)[] cases =
        [
            (10, 10, 7, 0, 17),
            (16, 10, 7, 0, 17),
            (17, 10, 7, 1, 24),
            (31, 10, 7, 3, 38),
            (5, 10, 7, 0, 17), // the DM set the day back
            (13, 10, 1, 3, 14),
        ];

        using var _ = new AssertionScope();
        foreach (var c in cases)
        {
            var due = BastionDue.Of(c.Day, c.Last, c.Length);
            (due.Count, due.NextDay).Should().Be((c.Count, c.Next), "day {0}, last {1}, length {2}", c.Day, c.Last, c.Length);
        }
    }
}