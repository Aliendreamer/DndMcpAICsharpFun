using System.Globalization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.Campaigns.Rests;

public enum RestKind { Short, Long }

public enum RestRefusal
{
    None, NoHitPoints, Dead, InFight, NotOpen, AlreadyOpen, NoDiceLeft, FullHp, WrongDice, Changed, NotAllowed,
    /// <summary>The hero is marked dead; <see cref="Dead"/> is exhaustion 6.</summary>
    MarkedDead,
    WrongSlots,
}

/// <summary>Uses a rest gives back to one counter.</summary>
public sealed record CounterBack(string Key, string Name, int Back);

/// <summary>Charges a long rest gives back to one copy of an item. <see cref="Back"/> is null while the dice of
/// <see cref="Regain"/> are not rolled, as in a preview.</summary>
public sealed record ItemBack(string Name, bool Secret, int Copy, int? Back, string Regain);

/// <summary>What a rest gives. <see cref="Slots"/> holds, per level, the slots given back (as
/// <see cref="SlotsLeft.Left"/>) of the total; <see cref="HitDice"/> the dice given back per size;
/// <see cref="ExtraHp"/> the hit points of the extra die, not part of <see cref="Hp"/>.</summary>
public sealed record RestGains(
    int Hp, int TempHpLost, IReadOnlyList<SlotsLeft> Slots, int PactSlots, IReadOnlyDictionary<int, int> HitDice,
    int Exhaustion, IReadOnlyList<CounterBack> Uses, int ExtraHp)
{
    public IReadOnlyList<ItemBack> Items { get; init; } = [];

    /// <summary>Temporary hit points a Bastion's bonus gives after this rest.</summary>
    public int TempHp { get; init; }

    /// <summary>The names of the boons the Bastion gives.</summary>
    public IReadOnlyList<string> Boons { get; init; } = [];

    public bool Nothing =>
        Hp == 0 && TempHpLost == 0 && Slots.Count == 0 && PactSlots == 0 && HitDice.Values.All(n => n == 0)
        && Exhaustion == 0 && Uses.Count == 0 && ExtraHp == 0 && Items.Count == 0 && TempHp == 0 && Boons.Count == 0;
}

/// <summary>What the player decides at the end of a short rest. <see cref="Slots"/> is, per key of a recovery counter,
/// slot level to number; <see cref="Points"/> the keys of the counters that give points to another.</summary>
public sealed record ShortRestOptions(
    IReadOnlyDictionary<string, IReadOnlyDictionary<int, int>>? Slots = null, IReadOnlyList<string>? Points = null,
    bool ExtraDie = false, bool InBastion = false);

/// <summary>Slots that can be chosen: together at most <see cref="Levels"/> levels, none above <see cref="UpTo"/>.
/// </summary>
public sealed record SlotChoice(string Key, string Name, int Levels, int UpTo);

/// <summary><see cref="Back"/> uses of the counter <see cref="Of"/> that can be taken.</summary>
public sealed record PointChoice(string Key, string Name, string Of, int Back);

/// <summary>A die another feature of the party adds to a short rest.</summary>
public sealed record ExtraDieChoice(string Name, int Size);

/// <summary>What the player decides about a long rest. <see cref="HitDice"/> (size to number) replaces the largest
/// first; <see cref="AteAndDrank"/> counts in 2014 only. <see cref="InBastion"/>: the hero rested in its Bastion.
/// </summary>
public sealed record LongRestOptions(
    bool AteAndDrank = true, IReadOnlyDictionary<int, int>? HitDice = null, bool InBastion = false);

/// <summary>A refused rest has the state as it was and gains nothing.</summary>
public sealed record RestOutcome(HeroState Next, RestGains Gains, RestRefusal Refusal);

/// <summary>The rules of short and long rests, pure. The page's preview and the rest itself are the same call.</summary>
public static class RestRules
{
    private static readonly RestGains NoGains = new(0, 0, [], 0, new Dictionary<int, int>(), 0, [], 0);

    /// <summary>The recoveries of slots that still have their use, for a hero with a used slot they reach.</summary>
    public static IReadOnlyList<SlotChoice> SlotChoices(CharacterSheet sheet, HeroState state, HeroBooks books)
    {
        var now = HeroStateRules.Read(sheet, state, books);
        var choices = new List<SlotChoice>();
        foreach (var (use, level) in FeatureUseRules.Applicable(sheet, books.Uses))
        {
            if (Recovery(use) is not { RecoversSlotsUpTo: { } upTo } entry || Ready(now, entry) is not { } counter)
                continue;

            // Half the class level, rounded up.
            var levels = (level + 1) / 2;
            if (now.Slots.Any(s => s.SlotLevel <= Math.Min(upTo, levels) && s.Left < s.Total))
                choices.Add(new SlotChoice(counter.Key, counter.Name, levels, upTo));
        }

        return choices;
    }

    /// <summary>The counters that still have their use and whose target has something to get back, counted after what the
    /// short rest itself gives it.</summary>
    public static IReadOnlyList<PointChoice> PointChoices(CharacterSheet sheet, HeroState state, HeroBooks books)
    {
        var now = HeroStateRules.Read(sheet, state, books);
        var choices = new List<PointChoice>();
        foreach (var (use, level) in FeatureUseRules.Applicable(sheet, books.Uses))
        {
            if (Recovery(use) is not { RecoversHalfLevelOf: { } of } entry || Ready(now, entry) is not { } counter)
                continue;

            if (now.Features.Counters.FirstOrDefault(c => c.Key == of) is not { } target) continue;

            var back = Math.Min(level / 2, Used(target) - ShortBack(target));
            if (back > 0) choices.Add(new PointChoice(counter.Key, counter.Name, target.Name, back));
        }

        return choices;
    }

    /// <summary>The largest die a feature of one of <paramref name="sheets"/> adds to a short rest; null without one.
    /// </summary>
    public static ExtraDieChoice? ExtraDie(IEnumerable<CharacterSheet> sheets, IReadOnlyList<FeatureUse> uses)
    {
        ExtraDieChoice? largest = null;
        foreach (var sheet in sheets)
        {
            foreach (var (use, level) in FeatureUseRules.Applicable(sheet, uses))
            {
                if (use.Use is not { Kind: FeatureUseKind.ShortRestDie, Die: { } die }) continue;

                var reached = die.Keys.Where(l => l <= level).ToList();
                if (reached.Count > 0 && die[reached.Max()] > (largest?.Size ?? 0))
                    largest = new ExtraDieChoice(use.Use.Feature, die[reached.Max()]);
            }
        }

        return largest;
    }

    private static CanonicalFeatureUse? Recovery(FeatureUse use) =>
        use.Use.Kind == FeatureUseKind.Counter ? use.Use : null;

    /// <summary>The counter of a recovery while it has a use left.</summary>
    private static HeroCounter? Ready(HeroNow now, CanonicalFeatureUse entry) =>
        now.Features.Counters.FirstOrDefault(c => c.Key == (entry.Pool ?? entry.Key) && c.Left > 0);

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
        CharacterSheet sheet, HeroState state, HeroBooks books, DndVersion edition)
    {
        var spent = Spent(state, HeroStateRules.HitDicePools(sheet, books.HitDice).Dice).Values.Sum();
        // 2014 counts every level for the half, also those whose die is unknown.
        return edition == DndVersion.Edition2024 ? spent : Math.Min(spent, Math.Max(1, sheet.Level / 2));
    }

    /// <summary>A long rest is the next dawn for the charges of items.</summary>
    /// <param name="roll">The sum of the dice of a text such as "1d6+1". Without it nothing is rolled: what takes dice
    /// is named and not given.</param>
    public static RestOutcome Long(
        CharacterSheet sheet, HeroState state, HeroBooks books, DndVersion edition, LongRestOptions options,
        Func<string, int>? roll = null)
    {
        var now = HeroStateRules.Read(sheet, state, books);
        var refusal = CanStart(RestKind.Long, now, edition);
        if (refusal != RestRefusal.None) return Refused(state, refusal);

        var spent = Spent(state, HeroStateRules.HitDicePools(sheet, books.HitDice).Dice);
        var back = HitDiceBack(sheet, state, books, edition);
        var dice = options.HitDice ?? LargestFirst(spent, back);
        if (dice.Any(d => d.Value < 0 || d.Value > spent.GetValueOrDefault(d.Key)) || dice.Values.Sum() != back)
            return Refused(state, RestRefusal.WrongDice);
        var given = dice.Where(d => d.Value > 0).ToDictionary(d => d.Key, d => d.Value);

        var fed = edition == DndVersion.Edition2024 || options.AteAndDrank;
        var exhaustion = fed && now.Exhaustion > 0 ? 1 : 0;

        // The maximum the hero wakes with: the rest may take away the level that halved it.
        var maxHp = ExhaustionRules.MaxHp(edition, now.Exhaustion - exhaustion, sheet.MaxHitPoints);

        var next = HeroStateRules.Copy(state);
        next.CurrentHp = maxHp;
        next.TempHp = 0;
        next.UsedSlots = new int[HeroState.SlotLevels];
        next.UsedPactSlots = 0;
        foreach (var (size, number) in given) next.SpentHitDice[size] = spent[size] - number;
        next.Exhaustion = now.Exhaustion - exhaustion;
        next.ShortRest = null;
        var uses = new List<CounterBack>();
        LongRestCounters(next, now.Features.Counters, uses);
        var items = ItemsBack(sheet, next, books, roll);
        var bastion = Bastion(RestKind.Long, sheet, next, books, options.InBastion);
        next.TempHp = bastion.TempHp;

        var gains = new RestGains(
            maxHp - now.CurrentHp,
            now.TempHp,
            now.Slots.Where(s => s.Left < s.Total).Select(s => s with { Left = s.Total - s.Left }).ToList(),
            PactUsed(now),
            given,
            exhaustion,
            uses,
            0)
        { Items = items, TempHp = bastion.TempHp, Boons = bastion.Names };
        return new RestOutcome(next, gains, RestRefusal.None);
    }

    /// <summary>Gives every copy that is not destroyed what its book rule says, and lists those copies.</summary>
    private static List<ItemBack> ItemsBack(
        CharacterSheet sheet, HeroState next, HeroBooks books, Func<string, int>? roll)
    {
        var items = new List<ItemBack>();
        foreach (var copy in ItemChargeRules.Read(sheet, next, books))
        {
            var spent = copy.Max - copy.Left;
            if (copy.Gone || spent == 0 || copy.Regain is not { } regain) continue;

            int? back = regain == CanonicalItemCharge.All ? spent
                : int.TryParse(regain, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
                    ? Math.Min(number, spent)
                : roll is null ? null
                : Math.Min(roll(regain), spent);
            if (back is <= 0) continue;

            if (back is { } given)
                ItemChargeRules.Apply(
                    sheet, next, new HeroStep.RestoreCharge(copy.Name, copy.Secret, copy.Copy, given), books);
            items.Add(new ItemBack(copy.Name, copy.Secret, copy.Copy, back, regain));
        }

        return items;
    }

    /// <summary>Spends one die of an open short rest; <paramref name="face"/> is what the server rolled.</summary>
    public static (HeroState Next, RolledHitDie? Roll, RestRefusal Refusal) RollHitDie(
        CharacterSheet sheet, HeroState state, HeroBooks books, DndVersion edition, int size, int face)
    {
        (HeroState, RolledHitDie?, RestRefusal) No(RestRefusal why) => (HeroStateRules.Copy(state), null, why);

        if (state.ShortRest is not { } rest) return No(RestRefusal.NotOpen);
        var now = HeroStateRules.Read(sheet, state, books);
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

    /// <summary>Closes an open short rest. The hit points came with the rolls; Pact Magic slots, counters and what the
    /// player chose come now. A choice that does not hold refuses the whole rest. <paramref name="extraFace"/> is what the
    /// server rolled on the extra die.</summary>
    public static RestOutcome FinishShort(
        CharacterSheet sheet, HeroState state, HeroBooks books, DndVersion edition, ShortRestOptions options,
        int extraDieSize, int extraFace)
    {
        if (state.ShortRest is not { } rest) return Refused(state, RestRefusal.NotOpen);
        var now = HeroStateRules.Read(sheet, state, books);
        if (now.Exhaustion >= HeroStateRules.MaxExhaustion) return Refused(state, RestRefusal.Dead);

        var next = HeroStateRules.Copy(state);
        next.UsedPactSlots = 0;
        next.ShortRest = null;

        // What the choices cost is spent first, so a counter comes back in this rest only by its own rule.
        var slots = new SortedDictionary<int, int>();
        if (!TakeSlots(sheet, state, books, options, now, next, slots)) return Refused(state, RestRefusal.WrongSlots);

        var points = (options.Points ?? []).Distinct().ToList();
        var offered = points.Count == 0 ? [] : PointChoices(sheet, state, books);
        if (points.Any(key => offered.All(c => c.Key != key))) return Refused(state, RestRefusal.WrongSlots);
        foreach (var key in points) Spend(next, now.Features.Counters.First(c => c.Key == key));

        var uses = new List<CounterBack>();
        foreach (var counter in FeatureUseRules.Read(sheet, next, books.Uses).Counters)
            Give(next, counter, ShortBack(counter), uses);
        if (!TakePoints(sheet, books, points, next, uses)) return Refused(state, RestRefusal.WrongSlots);

        var exhaustion = now.Exhaustion > 0 && FeatureUseRules.Applicable(sheet, books.Uses)
            .Any(a => a.Use.Use.Kind == FeatureUseKind.ShortRestExhaustion)
            ? 1
            : 0;
        next.Exhaustion -= exhaustion;

        var extra = 0;
        if (options.ExtraDie && extraDieSize > 0 && rest.Rolls.Count > 0)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(extraFace, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(extraFace, extraDieSize);
            extra = Math.Min(extraFace, now.MaxHp - now.CurrentHp);
            if (extra > 0) next.CurrentHp = now.CurrentHp + extra;
        }

        var bastion = Bastion(RestKind.Short, sheet, next, books, options.InBastion);
        var gains = NoGains with
        {
            Boons = bastion.Names,
            Hp = rest.Rolls.Sum(r => r.Gained),
            Slots = slots.Select(s => new SlotsLeft(s.Key, s.Value, now.Slots.First(n => n.SlotLevel == s.Key).Total))
                .ToList(),
            PactSlots = PactUsed(now),
            Exhaustion = exhaustion,
            Uses = uses,
            ExtraHp = extra,
        };
        return new RestOutcome(next, gains, RestRefusal.None);
    }

    /// <summary>What the Bastion's boons do in a finished rest.</summary>
    private static RestBoons Bastion(
        RestKind kind, CharacterSheet sheet, HeroState next, HeroBooks books, bool inBastion) =>
        BoonRules.AfterRest(
            kind, next, books.Bonuses ?? BastionBonusBook.Empty, books.Day, sheet.Level, books.Facilities, inBastion);

    /// <summary>Gives the chosen slots back and spends each recovery used; false when a choice does not hold.</summary>
    private static bool TakeSlots(
        CharacterSheet sheet, HeroState state, HeroBooks books, ShortRestOptions options, HeroNow now, HeroState next,
        SortedDictionary<int, int> given)
    {
        if (options.Slots is not { Count: > 0 } chosen) return true;

        var offered = SlotChoices(sheet, state, books);
        foreach (var (key, levels) in chosen)
        {
            if (levels.Values.All(n => n == 0)) continue;
            if (offered.FirstOrDefault(c => c.Key == key) is not { } choice) return false;

            var total = 0L;
            foreach (var (level, number) in levels.Where(l => l.Value != 0))
            {
                if (number < 0 || level < 1 || level > choice.UpTo) return false;
                if (now.Slots.FirstOrDefault(s => s.SlotLevel == level) is not { } slot) return false;

                // What an earlier recovery took is no longer used.
                var used = slot.Total - slot.Left - given.GetValueOrDefault(level);
                if (number > used) return false;

                total += (long)level * number;
                given[level] = given.GetValueOrDefault(level) + number;
                next.UsedSlots[level - 1] = used - number;
            }

            if (total > choice.Levels) return false;
            Spend(next, now.Features.Counters.First(c => c.Key == key));
        }

        return true;
    }

    /// <summary>Half the class level, rounded down, to each target; false when nothing is left to give.</summary>
    private static bool TakePoints(
        CharacterSheet sheet, HeroBooks books, IReadOnlyList<string> points, HeroState next, List<CounterBack> uses)
    {
        foreach (var (use, level) in FeatureUseRules.Applicable(sheet, books.Uses))
        {
            if (Recovery(use) is not { RecoversHalfLevelOf: { } of } entry) continue;
            if (!points.Contains(entry.Pool ?? entry.Key)) continue;

            var target = FeatureUseRules.Read(sheet, next, books.Uses).Counters.First(c => c.Key == of);
            var back = Math.Min(level / 2, Used(target));
            if (back <= 0) return false;
            Give(next, target, back, uses);
        }

        return true;
    }

    /// <summary>A wait counts one long rest down and ends full; one in days is ended only by hand. What was spent of a
    /// counter the hero does not have now (a class taken away, a book not loaded) is rested too.</summary>
    private static void LongRestCounters(HeroState next, IReadOnlyList<HeroCounter> counters, List<CounterBack> uses)
    {
        foreach (var key in next.UsedFeatures
                     .Where(u => u.Value is { WaitRests: <= 0, WaitDays: false } && counters.All(c => c.Key != u.Key))
                     .Select(u => u.Key).ToList())
            next.UsedFeatures.Remove(key);

        foreach (var counter in counters)
        {
            if (counter.Max is not { } max || counter.WaitDays is not null) continue;

            if (counter.WaitRests == 0)
                Give(next, counter, Back(counter, counter.LongRest), uses);
            else if (counter.WaitRests == 1)
                Give(next, counter, max, uses);
            else
                next.UsedFeatures[counter.Key] = new FeatureSpent(max, counter.WaitRests - 1);
        }
    }

    private static int Used(HeroCounter counter) => counter.Max is { } max ? max - counter.Left : 0;

    private static int Back(HeroCounter counter, UsesBack rule) =>
        rule.All ? Used(counter) : Math.Min(rule.Number, Used(counter));

    private static int ShortBack(HeroCounter counter) =>
        counter.WaitRests > 0 || counter.WaitDays is not null ? 0 : Back(counter, counter.ShortRest);

    /// <summary>One use of a counter of the books that has one left.</summary>
    private static void Spend(HeroState next, HeroCounter counter) =>
        next.UsedFeatures[counter.Key] = new FeatureSpent(Used(counter) + 1);

    private static void Give(HeroState next, HeroCounter counter, int back, List<CounterBack> uses)
    {
        if (back <= 0) return;

        var used = Used(counter) - back;
        if (counter.Own)
        {
            var at = next.OwnCounters.FindIndex(c => c.Id == counter.Key);
            next.OwnCounters[at] = next.OwnCounters[at] with { Used = used };
        }
        else if (used <= 0)
            next.UsedFeatures.Remove(counter.Key);
        else
            next.UsedFeatures[counter.Key] = new FeatureSpent(used);

        var same = uses.FindIndex(u => u.Key == counter.Key);
        if (same < 0) uses.Add(new CounterBack(counter.Key, counter.Name, back));
        else uses[same] = uses[same] with { Back = uses[same].Back + back };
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