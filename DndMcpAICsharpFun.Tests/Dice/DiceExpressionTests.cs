using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Dice;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Dice;

public sealed class DiceExpressionTests
{
    [Fact]
    public void Bare_die_defaults_count_1_mod_0()
    {
        DiceExpression.TryParse("d20", out var e, out _).Should().BeTrue();
        e.Should().Be(new DiceExpression(1, 20, 0, RollMode.Normal));
    }

    [Fact]
    public void Parses_variants()
    {
        foreach (var (s, c, d, m) in new[] { ("1d20-1", 1, 20, -1), ("4d8", 4, 8, 0), ("1d100+10", 1, 100, 10) })
        {
            DiceExpression.TryParse(s, out var e, out _).Should().BeTrue(s);
            e.Should().Be(new DiceExpression(c, d, m, RollMode.Normal));
        }
    }

    [Fact]
    public void Advantage_on_single_d20_ok()
    {
        DiceExpression.TryParse("d20 adv", out var e, out _).Should().BeTrue();
        e.Mode.Should().Be(RollMode.Advantage);
    }

    [Fact]
    public void Invalid_inputs_are_rejected_without_throwing()
    {
        string[] rows =
        [
            "1d7",       // unsupported die
            "1d3",       // a die only an item's charges have
            "2d20 adv",  // adv on multiple
            "1d6 adv",   // adv on non-d20
            "999d100",   // over MaxCount
            "0d6",       // count < 1
            "hello",     // garbage
            "",          // empty
        ];

        using var _ = new AssertionScope();
        foreach (var s in rows)
        {
            DiceExpression.TryParse(s, out var expression, out var err).Should().BeFalse($"'{s}' is not valid");
            err.Should().NotBeNullOrEmpty($"'{s}' is refused with a reason");
        }
    }


    [Fact]
    public void Oversized_count_is_rejected_without_throwing()
    {
        var result = false;
        string? error = null;
        Action act = () => result = DiceExpression.TryParse("99999999999d6", out _, out error);

        act.Should().NotThrow();
        result.Should().BeFalse();
        error.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Modifier_magnitude_is_capped_at_1000()
    {
        foreach (var s in new[] { "1d6+1001", "1d6-1001" })
        {
            DiceExpression.TryParse(s, out _, out var err).Should().BeFalse(s);
            err.Should().NotBeNullOrEmpty();
        }
        foreach (var (s, modifier) in new[] { ("1d6+1000", 1000), ("1d6-1000", -1000) })
        {
            DiceExpression.TryParse(s, out var e, out var err).Should().BeTrue();
            err.Should().BeNull();
            e.Modifier.Should().Be(modifier);
        }
    }
}