namespace DndMcpAICsharpFun.Features.Dice;

public sealed record RollResult(
    DiceExpression Expression,
    IReadOnlyList<int> Dice,
    IReadOnlyList<int> Kept,
    int Modifier,
    int Total,
    string Breakdown);

/// <summary>One die of a pool roll. <c>Kept</c> is false for the d20 that advantage or disadvantage dropped.</summary>
public sealed record RolledDie(int Size, int Face, bool Kept);

/// <summary>A pool roll: every die rolled (d20 first, then sizes ascending) and the total of the kept ones plus the bonus.</summary>
/// <summary><paramref name="Buffs"/> holds the buff dice of the roll (null for none); <paramref name="Total"/> already includes them.</summary>
public sealed record PoolResult(DicePool Pool, IReadOnlyList<RolledDie> Dice, int Bonus, int Total, IReadOnlyList<BuffRoll>? Buffs = null);