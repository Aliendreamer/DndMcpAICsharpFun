using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.Campaigns.State;

/// <summary>Slots of one level (1 to 9): how many are left of how many.</summary>
public sealed record SlotsLeft(int SlotLevel, int Left, int Total);

/// <summary>Hit Dice of one size: how many are left of how many.</summary>
public sealed record HitDiceLeft(int Size, int Left, int Total);

/// <summary>A hero as it is now: the sheet's limits with what the state says is used.</summary>
public sealed record HeroNow(
    int CurrentHp, int MaxHp, int TempHp, IReadOnlyList<SlotsLeft> Slots, SlotsLeft? Pact,
    IReadOnlyList<HitDiceLeft> HitDice, IReadOnlyList<string> ClassesWithoutHitDie, int Exhaustion, HeroFeatures Features)
{
    /// <summary>The marked conditions.</summary>
    public IReadOnlyList<Condition> Conditions { get; init; } = [];

    public Coins Coins { get; init; } = new();

    /// <summary>One counter for each copy of each charged item.</summary>
    public IReadOnlyList<ItemCounter> Items { get; init; } = [];

    /// <summary>The Bastion's boons that hold on the campaign's day.</summary>
    public IReadOnlyList<ActiveBoon> Boons { get; init; } = [];
}

/// <summary>
/// The rules of a hero's state, pure. Maximums come from the sheet and are never stored; a stored value above its
/// maximum counts as the maximum.
/// </summary>
public static class HeroStateRules
{
    public const int MaxExhaustion = 6;

    /// <summary>The largest damage, healing or temporary hit points of one step.</summary>
    public const int MaxAmount = 9999;

    public static HeroNow Read(CharacterSheet sheet, HeroState state, HeroBooks books)
    {
        var maxHp = MaxHp(sheet, state, books);
        var pact = PactSlots(sheet);

        var slots = new List<SlotsLeft>();
        for (var level = 1; level <= HeroState.SlotLevels; level++)
        {
            var total = NormalSlots(sheet, pact, level);
            if (total > 0) slots.Add(new SlotsLeft(level, Left(total, UsedAt(state, level)), total));
        }

        var (dice, unknown) = HitDicePools(sheet, books.HitDice);
        return new HeroNow(
            Math.Clamp(state.CurrentHp, 0, maxHp),
            maxHp,
            Math.Max(0, state.TempHp),
            slots,
            pact is { } p ? new SlotsLeft(p.SlotLevel, Left(p.SlotCount, state.UsedPactSlots), p.SlotCount) : null,
            dice.Select(d => new HitDiceLeft(d.Key, Left(d.Value, state.SpentHitDice.GetValueOrDefault(d.Key)), d.Value)).ToList(),
            unknown,
            Math.Clamp(state.Exhaustion, 0, MaxExhaustion),
            FeatureUseRules.Read(sheet, state, books.Uses))
        {
            Conditions = [.. state.Conditions],
            Coins = state.Coins,
            Items = ItemChargeRules.Read(sheet, state, books),
            Boons = BoonRules.Active(state, books.Bonuses ?? BastionBonusBook.Empty, books.Day),
        };
    }

    /// <summary>The state after one step, or why it was not taken (then the state is as it was). Only the value the step
    /// touches is brought within its limit, so nothing else is lost while a maximum is lower.</summary>
    public static (HeroState Next, StepRefusal Refusal) Apply(
        CharacterSheet sheet, HeroState state, HeroStep step, HeroBooks books)
    {
        var next = Copy(state);
        var refusal = Change(sheet, next, step, books);
        return (refusal == StepRefusal.None ? next : Copy(state), refusal);
    }

    /// <summary>The current hit points once the maximum changes: a hero that had all of them keeps all of them when it is
    /// a practice hero or had no maximum before; otherwise they stay, at most the new maximum.</summary>
    /// <param name="levelUp">The hero gained a level: what the maximum gained is added, also to a hurt hero. One at 0 hit
    /// points stays there, since a level wakes nobody.</param>
    public static int HpAfterNewMaximum(int current, int oldMax, int newMax, bool practice, bool levelUp = false)
    {
        var max = Math.Max(0, newMax);
        if (oldMax <= 0 || (practice && current >= oldMax)) return max;
        var gained = levelUp && current > 0 ? Math.Max(0, max - oldMax) : 0;
        return Math.Clamp(current + gained, 0, max);
    }

    private static StepRefusal Change(CharacterSheet sheet, HeroState next, HeroStep step, HeroBooks books) => step switch
    {
        HeroStep.Damage d => Damage(MaxHp(sheet, next, books), next, d.Amount),
        HeroStep.Heal h => Heal(MaxHp(sheet, next, books), next, h.Amount),
        HeroStep.GainTempHp t => GainTempHp(next, t.Amount),
        HeroStep.SpendSlot s => SpendSlot(sheet, next, s.SlotLevel),
        HeroStep.RestoreSlot s => RestoreSlot(sheet, next, s.SlotLevel),
        HeroStep.SpendPactSlot => SpendPactSlot(sheet, next),
        HeroStep.RestorePactSlot => RestorePactSlot(sheet, next),
        HeroStep.SpendHitDie d => SpendHitDie(sheet, next, d.Size, books.HitDice),
        HeroStep.RestoreHitDie d => RestoreHitDie(sheet, next, d.Size, books.HitDice),
        HeroStep.RaiseExhaustion => RaiseExhaustion(next),
        HeroStep.LowerExhaustion => LowerExhaustion(next),
        HeroStep.SetExhaustion e => SetExhaustion(next, e.Level),
        HeroStep.SetCondition c => SetCondition(next, c.Condition, c.On),
        HeroStep.SpendUse or HeroStep.RestoreUse or HeroStep.StartWait or HeroStep.AddOwnCounter
            or HeroStep.ChangeOwnCounter or HeroStep.RemoveOwnCounter => FeatureUseRules.Apply(sheet, next, step, books.Uses),
        HeroStep.SpendCharge or HeroStep.RestoreCharge => ItemChargeRules.Apply(sheet, next, step, books),
        HeroStep.AddCoins c => AddCoins(next, c.Coin, c.Amount),
        HeroStep.TakeCoins c => TakeCoins(next, c.Coin, c.Amount),
        HeroStep.UseBoon or HeroStep.DropBoon => BoonRules.Apply(sheet, next, step, books),
    };

    private static bool ValidCoins(Coin coin, int amount) => Enum.IsDefined(coin) && amount is > 0 and <= Coins.Max;

    private static StepRefusal AddCoins(HeroState next, Coin coin, int amount)
    {
        if (!ValidCoins(coin, amount) || next.Coins.Of(coin) > Coins.Max - amount) return StepRefusal.InvalidAmount;
        next.Coins = next.Coins.With(coin, next.Coins.Of(coin) + amount);
        return StepRefusal.None;
    }

    private static StepRefusal TakeCoins(HeroState next, Coin coin, int amount)
    {
        if (!ValidCoins(coin, amount)) return StepRefusal.InvalidAmount;
        if (next.Coins.Of(coin) < amount) return StepRefusal.NotEnough;
        next.Coins = next.Coins.With(coin, next.Coins.Of(coin) - amount);
        return StepRefusal.None;
    }

    private static bool Valid(int amount) => amount is > 0 and <= MaxAmount;

    /// <summary>The sheet's maximum as the hero's exhaustion leaves it.</summary>
    private static int MaxHp(CharacterSheet sheet, HeroState state, HeroBooks books) =>
        ExhaustionRules.MaxHp(books.Edition, state.Exhaustion, sheet.MaxHitPoints);

    private static StepRefusal Damage(int max, HeroState next, int amount)
    {
        if (!Valid(amount)) return StepRefusal.InvalidAmount;
        var absorbed = Math.Min(Math.Max(0, next.TempHp), amount);
        next.TempHp -= absorbed;
        next.CurrentHp = Math.Max(0, Math.Min(next.CurrentHp, max) - (amount - absorbed));
        return StepRefusal.None;
    }

    private static StepRefusal Heal(int max, HeroState next, int amount)
    {
        if (!Valid(amount)) return StepRefusal.InvalidAmount;
        if (next.CurrentHp >= max) return StepRefusal.AlreadyFull;
        next.CurrentHp = Math.Min(max, next.CurrentHp + amount);
        return StepRefusal.None;
    }

    private static StepRefusal GainTempHp(HeroState next, int amount)
    {
        if (!Valid(amount)) return StepRefusal.InvalidAmount;
        next.TempHp = Math.Max(next.TempHp, amount);
        return StepRefusal.None;
    }

    private static StepRefusal SpendSlot(CharacterSheet sheet, HeroState next, int level)
    {
        var total = NormalSlots(sheet, PactSlots(sheet), level);
        var used = Math.Min(UsedAt(next, level), total);
        if (used >= total) return StepRefusal.NothingLeft;
        next.UsedSlots[level - 1] = used + 1;
        return StepRefusal.None;
    }

    private static StepRefusal RestoreSlot(CharacterSheet sheet, HeroState next, int level)
    {
        var used = Math.Min(UsedAt(next, level), NormalSlots(sheet, PactSlots(sheet), level));
        if (used <= 0) return StepRefusal.AlreadyFull;
        next.UsedSlots[level - 1] = used - 1;
        return StepRefusal.None;
    }

    private static StepRefusal SpendPactSlot(CharacterSheet sheet, HeroState next)
    {
        var total = PactSlots(sheet)?.SlotCount ?? 0;
        var used = Math.Min(next.UsedPactSlots, total);
        if (used >= total) return StepRefusal.NothingLeft;
        next.UsedPactSlots = used + 1;
        return StepRefusal.None;
    }

    private static StepRefusal RestorePactSlot(CharacterSheet sheet, HeroState next)
    {
        var used = Math.Min(next.UsedPactSlots, PactSlots(sheet)?.SlotCount ?? 0);
        if (used <= 0) return StepRefusal.AlreadyFull;
        next.UsedPactSlots = used - 1;
        return StepRefusal.None;
    }

    private static StepRefusal SpendHitDie(
        CharacterSheet sheet, HeroState next, int size, IReadOnlyDictionary<string, int?> hitDieByClass)
    {
        var total = HitDicePools(sheet, hitDieByClass).Dice.GetValueOrDefault(size);
        var spent = Math.Min(next.SpentHitDice.GetValueOrDefault(size), total);
        if (spent >= total) return StepRefusal.NothingLeft;
        next.SpentHitDice[size] = spent + 1;
        return StepRefusal.None;
    }

    private static StepRefusal RestoreHitDie(
        CharacterSheet sheet, HeroState next, int size, IReadOnlyDictionary<string, int?> hitDieByClass)
    {
        var total = HitDicePools(sheet, hitDieByClass).Dice.GetValueOrDefault(size);
        var spent = Math.Min(next.SpentHitDice.GetValueOrDefault(size), total);
        if (spent <= 0) return StepRefusal.AlreadyFull;
        next.SpentHitDice[size] = spent - 1;
        return StepRefusal.None;
    }

    private static StepRefusal SetExhaustion(HeroState next, int level)
    {
        if (level is < 0 or > MaxExhaustion) return StepRefusal.InvalidAmount;
        next.Exhaustion = level;
        return StepRefusal.None;
    }

    private static StepRefusal SetCondition(HeroState next, Condition condition, bool on)
    {
        if (condition == Condition.Exhaustion || !Enum.IsDefined(condition)) return StepRefusal.InvalidAmount;
        next.Conditions = on
            ? [.. next.Conditions.Append(condition).Distinct().Order()]
            : [.. next.Conditions.Where(c => c != condition)];
        return StepRefusal.None;
    }

    private static StepRefusal RaiseExhaustion(HeroState next)
    {
        if (next.Exhaustion >= MaxExhaustion) return StepRefusal.AlreadyFull;
        next.Exhaustion++;
        return StepRefusal.None;
    }

    private static StepRefusal LowerExhaustion(HeroState next)
    {
        if (next.Exhaustion <= 0) return StepRefusal.NothingLeft;
        next.Exhaustion--;
        return StepRefusal.None;
    }

    /// <summary>The Pact Magic part of the sheet's slot array; null when there is none. An imported sheet may hold fewer
    /// slots of that level than Pact Magic gives.</summary>
    private static MulticlassSpellcasting.PactMagic? PactSlots(CharacterSheet sheet)
    {
        if (MulticlassSpellcasting.WarlockPact(sheet.Classes) is not { } pact) return null;
        var count = Math.Min(pact.SlotCount, SheetSlots(sheet, pact.SlotLevel));
        return count > 0 ? pact with { SlotCount = count } : null;
    }

    private static int SheetSlots(CharacterSheet sheet, int level) =>
        level >= 1 && level <= (sheet.SpellSlots?.Length ?? 0) ? Math.Max(0, sheet.SpellSlots![level - 1]) : 0;

    private static int NormalSlots(CharacterSheet sheet, MulticlassSpellcasting.PactMagic? pact, int level) =>
        SheetSlots(sheet, level) - (pact?.SlotLevel == level ? pact.SlotCount : 0);

    private static int UsedAt(HeroState state, int level) =>
        level >= 1 && level <= state.UsedSlots.Length ? state.UsedSlots[level - 1] : 0;

    private static int Left(int total, int used) => total - Math.Clamp(used, 0, total);

    /// <summary>One die per class level; a size of the same number is one pool, the largest size first.</summary>
    internal static (SortedDictionary<int, int> Dice, List<string> Unknown) HitDicePools(
        CharacterSheet sheet, IReadOnlyDictionary<string, int?> hitDieByClass)
    {
        var dice = new SortedDictionary<int, int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));
        var unknown = new List<string>();
        foreach (var c in sheet.Classes.Where(c => c.Level > 0 && !string.IsNullOrWhiteSpace(c.Class)))
        {
            var die = hitDieByClass.FirstOrDefault(k => string.Equals(k.Key, c.Class, StringComparison.OrdinalIgnoreCase)).Value;
            if (die is > 0) dice[die.Value] = dice.GetValueOrDefault(die.Value) + c.Level;
            else if (!unknown.Contains(c.Class, StringComparer.OrdinalIgnoreCase)) unknown.Add(c.Class);
        }

        return (dice, unknown);
    }

    internal static HeroState Copy(HeroState s)
    {
        var slots = new int[HeroState.SlotLevels];
        Array.Copy(s.UsedSlots, slots, Math.Min(s.UsedSlots.Length, slots.Length));
        return new HeroState
        {
            HeroId = s.HeroId,
            CurrentHp = s.CurrentHp,
            TempHp = s.TempHp,
            UsedSlots = slots,
            UsedPactSlots = s.UsedPactSlots,
            SpentHitDice = new Dictionary<int, int>(s.SpentHitDice),
            Exhaustion = s.Exhaustion,
            Conditions = [.. s.Conditions],
            UpdatedAt = s.UpdatedAt,
            UsedFeatures = new Dictionary<string, FeatureSpent>(s.UsedFeatures),
            OwnCounters = [.. s.OwnCounters],
            Coins = s.Coins,
            ItemCharges = [.. s.ItemCharges.Select(i => i with { Copies = [.. i.Copies] })],
            Boons = [.. s.Boons],
            // Both are never changed in place, so they can be shared.
            ShortRest = s.ShortRest,
            LastLongRestAt = s.LastLongRestAt,
        };
    }
}