using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;

namespace DndMcpAICsharpFun.Features.Campaigns.Rests;

public enum RestKind { Short, Long }

public enum RestRefusal
{
    None, NoHitPoints, Dead, InFight, NotOpen, AlreadyOpen, NoDiceLeft, FullHp, WrongDice, Changed, NotAllowed,
}

/// <summary>What a rest gives. <see cref="Slots"/> holds, per level, the slots given back (as
/// <see cref="SlotsLeft.Left"/>) of the total; <see cref="HitDice"/> the dice given back per size.</summary>
public sealed record RestGains(
    int Hp, int TempHpLost, IReadOnlyList<SlotsLeft> Slots, int PactSlots, IReadOnlyDictionary<int, int> HitDice,
    int Exhaustion)
{
    public bool Nothing =>
        Hp == 0 && TempHpLost == 0 && Slots.Count == 0 && PactSlots == 0 && HitDice.Values.All(n => n == 0)
        && Exhaustion == 0;
}

/// <summary>What the player decides about a long rest. <see cref="HitDice"/> (size to number) replaces the largest
/// first; <see cref="AteAndDrank"/> counts in 2014 only.</summary>
public sealed record LongRestOptions(bool AteAndDrank = true, IReadOnlyDictionary<int, int>? HitDice = null);

/// <summary>A refused rest has the state as it was and gains nothing.</summary>
public sealed record RestOutcome(HeroState Next, RestGains Gains, RestRefusal Refusal);

/// <summary>The rules of short and long rests, pure. The page's preview and the rest itself are the same call.</summary>
public static class RestRules
{
    private static readonly RestGains NoGains = new(0, 0, [], 0, new Dictionary<int, int>(), 0);

    /// <summary>A 2014 short rest is the only one a hero at 0 hit points may start.</summary>
    public static RestRefusal CanStart(RestKind kind, HeroNow now, DndVersion edition)
    {
        if (now.Exhaustion >= HeroStateRules.MaxExhaustion) return RestRefusal.Dead;
        var needsHp = kind == RestKind.Long || edition == DndVersion.Edition2024;
        return needsHp && now.CurrentHp <= 0 ? RestRefusal.NoHitPoints : RestRefusal.None;
    }

    /// <summary>What a rolled Hit Die adds. A Constitution score of 0 is one nobody filled in.</summary>
    public static int HitDieModifier(CharacterSheet sheet) =>
        sheet.Constitution > 0 ? CharacterSheet.Modifier(sheet.Constitution) : 0;

    /// <summary>How many spent Hit Dice a long rest gives back, all sizes together.</summary>
    public static int HitDiceBack(
        CharacterSheet sheet, HeroState state, IReadOnlyDictionary<string, int?> hitDie, DndVersion edition)
    {
        var spent = Spent(state, HeroStateRules.HitDicePools(sheet, hitDie).Dice).Values.Sum();
        // 2014 counts every level for the half, also those whose die is unknown.
        return edition == DndVersion.Edition2024 ? spent : Math.Min(spent, Math.Max(1, sheet.Level / 2));
    }

    public static RestOutcome Long(
        CharacterSheet sheet, HeroState state, IReadOnlyDictionary<string, int?> hitDie, DndVersion edition,
        LongRestOptions options)
    {
        var now = HeroStateRules.Read(sheet, state, hitDie);
        var refusal = CanStart(RestKind.Long, now, edition);
        if (refusal != RestRefusal.None) return Refused(state, refusal);

        var spent = Spent(state, HeroStateRules.HitDicePools(sheet, hitDie).Dice);
        var back = HitDiceBack(sheet, state, hitDie, edition);
        var dice = options.HitDice ?? LargestFirst(spent, back);
        if (dice.Any(d => d.Value < 0 || d.Value > spent.GetValueOrDefault(d.Key)) || dice.Values.Sum() != back)
            return Refused(state, RestRefusal.WrongDice);
        var given = dice.Where(d => d.Value > 0).ToDictionary(d => d.Key, d => d.Value);

        var fed = edition == DndVersion.Edition2024 || options.AteAndDrank;
        var exhaustion = fed && now.Exhaustion > 0 ? 1 : 0;

        var next = HeroStateRules.Copy(state);
        next.CurrentHp = now.MaxHp;
        next.TempHp = 0;
        next.UsedSlots = new int[HeroState.SlotLevels];
        next.UsedPactSlots = 0;
        foreach (var (size, number) in given) next.SpentHitDice[size] = spent[size] - number;
        next.Exhaustion = now.Exhaustion - exhaustion;
        next.ShortRest = null;

        var gains = new RestGains(
            now.MaxHp - now.CurrentHp,
            now.TempHp,
            now.Slots.Where(s => s.Left < s.Total).Select(s => s with { Left = s.Total - s.Left }).ToList(),
            PactUsed(now),
            given,
            exhaustion);
        return new RestOutcome(next, gains, RestRefusal.None);
    }

    /// <summary>Spends one die of an open short rest; <paramref name="face"/> is what the server rolled.</summary>
    public static (HeroState Next, RolledHitDie? Roll, RestRefusal Refusal) RollHitDie(
        CharacterSheet sheet, HeroState state, IReadOnlyDictionary<string, int?> hitDie, DndVersion edition,
        int size, int face)
    {
        (HeroState, RolledHitDie?, RestRefusal) No(RestRefusal why) => (HeroStateRules.Copy(state), null, why);

        if (state.ShortRest is not { } rest) return No(RestRefusal.NotOpen);
        var now = HeroStateRules.Read(sheet, state, hitDie);
        // A hero brought to 0 during the rest is held to the same rule as one starting it.
        var refusal = CanStart(RestKind.Short, now, edition);
        if (refusal != RestRefusal.None) return No(refusal);

        // Before the hit points: who presses for a die that is gone should hear that, even when it filled them.
        if (now.HitDice.FirstOrDefault(d => d.Size == size) is not { Left: > 0 } pool) return No(RestRefusal.NoDiceLeft);
        ArgumentOutOfRangeException.ThrowIfLessThan(face, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(face, size);
        if (now.CurrentHp >= now.MaxHp) return No(RestRefusal.FullHp);

        var modifier = HitDieModifier(sheet);
        var least = edition == DndVersion.Edition2024 ? 1 : 0;
        var gained = Math.Min(Math.Max(least, face + modifier), now.MaxHp - now.CurrentHp);
        var roll = new RolledHitDie(size, face, gained);

        var next = HeroStateRules.Copy(state);
        next.CurrentHp = now.CurrentHp + gained;
        next.SpentHitDice[size] = pool.Total - pool.Left + 1;
        next.ShortRest = rest with { Rolls = [.. rest.Rolls, roll] };
        return (next, roll, RestRefusal.None);
    }

    /// <summary>Closes an open short rest. The hit points came with the rolls; Pact Magic slots come now.</summary>
    public static RestOutcome FinishShort(
        CharacterSheet sheet, HeroState state, IReadOnlyDictionary<string, int?> hitDie)
    {
        if (state.ShortRest is not { } rest) return Refused(state, RestRefusal.NotOpen);
        var now = HeroStateRules.Read(sheet, state, hitDie);
        if (now.Exhaustion >= HeroStateRules.MaxExhaustion) return Refused(state, RestRefusal.Dead);

        var next = HeroStateRules.Copy(state);
        next.UsedPactSlots = 0;
        next.ShortRest = null;
        var gains = NoGains with { Hp = rest.Rolls.Sum(r => r.Gained), PactSlots = PactUsed(now) };
        return new RestOutcome(next, gains, RestRefusal.None);
    }

    private static RestOutcome Refused(HeroState state, RestRefusal refusal) =>
        new(HeroStateRules.Copy(state), NoGains, refusal);

    private static int PactUsed(HeroNow now) => now.Pact is { } pact ? pact.Total - pact.Left : 0;

    /// <summary>Spent dice of each size the hero has, never more than there are.</summary>
    private static Dictionary<int, int> Spent(HeroState state, SortedDictionary<int, int> pools) =>
        pools.ToDictionary(p => p.Key, p => Math.Clamp(state.SpentHitDice.GetValueOrDefault(p.Key), 0, p.Value));

    private static Dictionary<int, int> LargestFirst(Dictionary<int, int> spent, int back)
    {
        var dice = new Dictionary<int, int>();
        foreach (var (size, number) in spent.OrderByDescending(s => s.Key))
        {
            dice[size] = Math.Min(number, back);
            back -= dice[size];
        }

        return dice;
    }
}
