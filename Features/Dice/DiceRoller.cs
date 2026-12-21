namespace DndMcpAICsharpFun.Features.Dice;

public sealed class DiceRoller(IRandomSource rng)
{
    public RollResult Roll(DiceExpression e)
    {
        if (e.Mode == RollMode.Normal)
        {
            var dice = new int[e.Count];
            for (var i = 0; i < e.Count; i++)
                dice[i] = rng.Next(1, e.Die + 1);

            var total = dice.Sum() + e.Modifier;
            var modStr = FormatModifier(e.Modifier);
            var prefix = e.Count == 1 ? $"d{e.Die}" : $"{e.Count}d{e.Die}";
            var breakdown = $"{prefix}{modStr} → [{string.Join(",", dice)}]{modStr} = {total}";

            return new RollResult(e, dice, dice, e.Modifier, total, breakdown);
        }

        var a = rng.Next(1, e.Die + 1);
        var b = rng.Next(1, e.Die + 1);
        var kept = e.Mode == RollMode.Advantage ? Math.Max(a, b) : Math.Min(a, b);
        var advOrDis = e.Mode == RollMode.Advantage ? "adv" : "dis";
        var total2 = kept + e.Modifier;
        var tail = e.Modifier == 0 ? $"{kept}" : $"{kept}{FormatModifier(e.Modifier)} = {total2}";
        var breakdown2 = $"d{e.Die} ({advOrDis}) → [{a},{b}] → {tail}";

        return new RollResult(e, new[] { a, b }, new[] { kept }, e.Modifier, total2, breakdown2);
    }

    public PoolResult Roll(DicePool pool, IReadOnlyList<RollBuff>? buffs = null)
    {
        var dice = new List<RolledDie>(pool.DiceCount + 1);
        foreach (var (size, count) in pool.Counts.OrderBy(c => c.Key != DicePool.D20).ThenBy(c => c.Key))
        {
            if (size == DicePool.D20 && pool.Mode != RollMode.Normal)
            {
                var first = rng.Next(1, size + 1);
                var second = rng.Next(1, size + 1);
                var kept = pool.Mode == RollMode.Advantage ? Math.Max(first, second) : Math.Min(first, second);
                dice.Add(new RolledDie(size, kept, true));
                dice.Add(new RolledDie(size, first + second - kept, false));
                continue;
            }

            for (var i = 0; i < count; i++)
                dice.Add(new RolledDie(size, rng.Next(1, size + 1), true));
        }

        var total = dice.Where(d => d.Kept).Sum(d => d.Face) + pool.Bonus;
        if (buffs is not { Count: > 0 }) return new PoolResult(pool, dice, pool.Bonus, total);

        // The buff dice come after the pool's, one each, and advantage never doubles them.
        var rolled = new List<BuffRoll>(buffs.Count);
        foreach (var buff in buffs)
        {
            var (size, sign) = RollBuffs.Die(buff);
            var face = rng.Next(1, size + 1);
            rolled.Add(new BuffRoll(buff, face));
            total += sign * face;
        }
        return new PoolResult(pool, dice, pool.Bonus, total, rolled);
    }

    private static string FormatModifier(int modifier) =>
        modifier switch
        {
            0 => string.Empty,
            > 0 => $"+{modifier}",
            _ => modifier.ToString(),
        };
}