using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Dice;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Dice;

public sealed class DicePoolTests
{
    private sealed class ScriptedRng(params int[] vals) : IRandomSource
    {
        private int _i;
        public int Next(int min, int max) => vals[_i++];
    }

    private static DicePool Pool(RollMode mode, int bonus, params (int Size, int Count)[] counts)
    {
        DicePool.TryCreate(counts.ToDictionary(c => c.Size, c => c.Count), mode, bonus, out var pool, out var error)
            .Should().BeTrue($"the pool should be valid, got {error}");
        return pool;
    }

    private static DicePoolError ErrorOf(RollMode mode, params (int Size, int Count)[] counts)
    {
        DicePool.TryCreate(counts.ToDictionary(c => c.Size, c => c.Count), mode, 0, out _, out var error)
            .Should().BeFalse();
        return error;
    }

    [Fact]
    public void Mixed_sizes_roll_in_one_pool()
    {
        var pool = Pool(RollMode.Normal, 5, (20, 1), (6, 2), (8, 1));

        var result = new DiceRoller(new ScriptedRng(12, 3, 5, 7)).Roll(pool);

        result.Dice.Select(d => (d.Size, d.Face, d.Kept)).Should().Equal(
            (20, 12, true), (6, 3, true), (6, 5, true), (8, 7, true));
        result.Bonus.Should().Be(5);
        result.Total.Should().Be(32);
    }

    [Fact]
    public void Advantage_keeps_the_higher_d20()
    {
        var pool = Pool(RollMode.Advantage, 0, (20, 1));

        var result = new DiceRoller(new ScriptedRng(4, 15)).Roll(pool);

        result.Dice.Select(d => (d.Size, d.Face, d.Kept)).Should().Equal((20, 15, true), (20, 4, false));
        result.Total.Should().Be(15);
    }

    [Fact]
    public void Disadvantage_keeps_the_lower_d20_and_other_dice_still_count()
    {
        var pool = Pool(RollMode.Disadvantage, 2, (20, 1), (4, 1));

        var result = new DiceRoller(new ScriptedRng(4, 15, 3)).Roll(pool);

        result.Dice.Select(d => (d.Size, d.Face, d.Kept)).Should().Equal((20, 4, true), (20, 15, false), (4, 3, true));
        result.Total.Should().Be(9);
    }

    [Fact]
    public void Empty_pool_is_refused() => ErrorOf(RollMode.Normal).Should().Be(DicePoolError.Empty);

    [Fact]
    public void Unknown_size_is_refused() => ErrorOf(RollMode.Normal, (7, 1)).Should().Be(DicePoolError.UnknownSize);

    [Fact]
    public void More_than_100_of_one_size_is_refused() =>
        ErrorOf(RollMode.Normal, (6, 101)).Should().Be(DicePoolError.TooManyOfOneSize);

    [Fact]
    public void More_than_100_dice_in_all_is_refused() =>
        ErrorOf(RollMode.Normal, (6, 60), (4, 41)).Should().Be(DicePoolError.TooManyDice);

    [Fact]
    public void Advantage_with_two_d20_is_refused() =>
        ErrorOf(RollMode.Advantage, (20, 2)).Should().Be(DicePoolError.ModeNeedsOneD20);

    [Fact]
    public void Disadvantage_without_a_d20_is_refused() =>
        ErrorOf(RollMode.Disadvantage, (6, 1)).Should().Be(DicePoolError.ModeNeedsOneD20);

    [Theory, InlineData(-1001), InlineData(1001), InlineData(int.MaxValue), InlineData(int.MinValue)]
    public void Bonus_out_of_range_is_refused(int bonus)
    {
        DicePool.TryCreate(new Dictionary<int, int> { [20] = 1 }, RollMode.Normal, bonus, out _, out var error)
            .Should().BeFalse();
        error.Should().Be(DicePoolError.BonusOutOfRange);
    }

    [Theory, InlineData(-1000), InlineData(1000)]
    public void Bonus_at_the_limit_is_allowed(int bonus)
    {
        var pool = Pool(RollMode.Normal, bonus, (20, 1));

        new DiceRoller(new ScriptedRng(10)).Roll(pool).Total.Should().Be(10 + bonus);
    }

    [Fact]
    public void Negative_count_is_refused() => ErrorOf(RollMode.Normal, (6, -1)).Should().Be(DicePoolError.InvalidCount);

    [Fact]
    public void Undefined_mode_is_refused() => ErrorOf((RollMode)99, (20, 1)).Should().Be(DicePoolError.InvalidMode);

    [Fact]
    public void Exactly_100_of_one_size_is_allowed()
    {
        var pool = Pool(RollMode.Normal, 0, (6, 100));

        pool.DiceCount.Should().Be(100);
    }

    [Fact]
    public void Dice_come_out_d20_first_then_ascending_with_a_tied_advantage_d20()
    {
        var pool = Pool(RollMode.Advantage, 0, (100, 1), (10, 1), (20, 1));

        var result = new DiceRoller(new ScriptedRng(9, 9, 4, 57)).Roll(pool);

        result.Dice.Select(d => (d.Size, d.Face, d.Kept)).Should().Equal(
            (20, 9, true), (20, 9, false), (10, 4, true), (100, 57, true));
        result.Total.Should().Be(70);
    }

    [Fact]
    public void Exactly_100_dice_is_allowed()
    {
        var pool = Pool(RollMode.Normal, 0, (6, 60), (4, 40));

        pool.DiceCount.Should().Be(100);
        new DiceRoller(new CryptoRandomSource()).Roll(pool).Dice.Should().HaveCount(100);
    }
}