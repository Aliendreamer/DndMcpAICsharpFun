namespace DndMcpAICsharpFun.Features.Dice;

public enum DicePoolError
{
    None,
    Empty,
    UnknownSize,
    TooManyOfOneSize,
    TooManyDice,
    ModeNeedsOneD20,
}

/// <summary>Several die sizes rolled together (1d20 + 2d6 + 1d8), plus a bonus. Build one with <see cref="TryCreate"/>.</summary>
public sealed record DicePool(IReadOnlyDictionary<int, int> Counts, RollMode Mode, int Bonus)
{
    public const int MaxPerSize = 100;

    public const int MaxDice = 100;

    public const int D20 = 20;

    public int DiceCount => Counts.Values.Sum();

    /// <summary>Checks the counts and keeps only the sizes that are used. Advantage or disadvantage needs exactly one d20.</summary>
    public static bool TryCreate(
        IReadOnlyDictionary<int, int> counts, RollMode mode, int bonus, out DicePool pool, out DicePoolError error)
    {
        pool = null!;
        var used = new SortedDictionary<int, int>();
        foreach (var (size, count) in counts)
        {
            if (!DiceExpression.Dice.Contains(size) || count < 0)
                return Fail(DicePoolError.UnknownSize, out error);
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
        if (mode != RollMode.Normal && !(used.TryGetValue(D20, out var d20s) && d20s == 1))
            return Fail(DicePoolError.ModeNeedsOneD20, out error);

        pool = new DicePool(used, mode, bonus);
        error = DicePoolError.None;
        return true;
    }

    private static bool Fail(DicePoolError why, out DicePoolError error)
    {
        error = why;
        return false;
    }
}