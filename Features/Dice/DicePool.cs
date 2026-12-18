using System.Collections.Frozen;

namespace DndMcpAICsharpFun.Features.Dice;

public enum DicePoolError
{
    None,
    Empty,
    UnknownSize,
    InvalidCount,
    TooManyOfOneSize,
    TooManyDice,
    InvalidMode,
    ModeNeedsOneD20,
    BonusOutOfRange,
}

/// <summary>Several die sizes rolled together (1d20 + 2d6 + 1d8), plus a bonus. Built only through <see cref="TryCreate"/>,
/// so a pool that exists has passed every check and cannot change afterwards.</summary>
public sealed class DicePool
{
    public const int MaxPerSize = 100;

    public const int MaxDice = 100;

    public const int D20 = 20;

    private DicePool(IReadOnlyDictionary<int, int> counts, RollMode mode, int bonus)
    {
        Counts = counts;
        Mode = mode;
        Bonus = bonus;
    }

    /// <summary>Count per die size; only sizes that are used, all counts above 0.</summary>
    public IReadOnlyDictionary<int, int> Counts { get; }

    public RollMode Mode { get; }

    public int Bonus { get; }

    public int DiceCount => Counts.Values.Sum();

    /// <summary>Checks the counts, the mode and the bonus, and keeps a read-only copy of the sizes that are used.
    /// Advantage or disadvantage needs exactly one d20.</summary>
    public static bool TryCreate(
        IReadOnlyDictionary<int, int> counts, RollMode mode, int bonus, out DicePool pool, out DicePoolError error)
    {
        pool = null!;
        var used = new Dictionary<int, int>();
        foreach (var (size, count) in counts)
        {
            if (!DiceExpression.Dice.Contains(size))
                return Fail(DicePoolError.UnknownSize, out error);
            if (count < 0)
                return Fail(DicePoolError.InvalidCount, out error);
            if (count > MaxPerSize)
                return Fail(DicePoolError.TooManyOfOneSize, out error);
            if (count > 0)
                used[size] = count;
        }

        var total = used.Values.Sum();
        if (total == 0)
            return Fail(DicePoolError.Empty, out error);
        if (total > MaxDice)
            return Fail(DicePoolError.TooManyDice, out error);
        if (!Enum.IsDefined(mode))
            return Fail(DicePoolError.InvalidMode, out error);
        if (mode != RollMode.Normal && !(used.TryGetValue(D20, out var d20s) && d20s == 1))
            return Fail(DicePoolError.ModeNeedsOneD20, out error);
        if (bonus < -DiceExpression.MaxModifier || bonus > DiceExpression.MaxModifier)
            return Fail(DicePoolError.BonusOutOfRange, out error);

        pool = new DicePool(used.ToFrozenDictionary(), mode, bonus);
        error = DicePoolError.None;
        return true;
    }

    private static bool Fail(DicePoolError why, out DicePoolError error)
    {
        error = why;
        return false;
    }
}