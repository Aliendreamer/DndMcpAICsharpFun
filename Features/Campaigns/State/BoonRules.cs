using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.Campaigns.State;

/// <summary>A boon that still holds; <see cref="DaysLeft"/> 0 is its last day, null one that no day ends.</summary>
public sealed record ActiveBoon(Boon Boon, BastionBonus Bonus, int? DaysLeft);

/// <summary>What a rest gave from the Bastion: temporary hit points and the names of new boons.</summary>
public sealed record RestBoons(int TempHp, IReadOnlyList<string> Names);

/// <summary>
/// The rules of the bonuses a Bastion gives, pure. Whether one has ended is worked out from the campaign's day and never
/// stored, so a day set back brings it back.
/// </summary>
public static class BoonRules
{
    /// <summary>How many a hero holds at most.</summary>
    public const int Max = 20;

    /// <summary>For how many days an ended one is kept, for a day set back.</summary>
    public const int KeptDays = 30;

    public static bool Ended(Boon boon, int day) => boon.UntilDay is { } until && day > until;

    /// <summary>The boons that have not ended and have something left.</summary>
    public static IReadOnlyList<ActiveBoon> Active(HeroState state, BastionBonusBook book, int day) =>
    [
        .. state.Boons.Where(b => !Ended(b, day) && b.UsesLeft != 0)
            .Select(b => book.Find(b.Key) is { } bonus ? new ActiveBoon(b, bonus, b.UntilDay - day) : null)
            .OfType<ActiveBoon>(),
    ];

    /// <summary>The state with the boon, or as it was when the hero still holds a rest's, holds <see cref="Max"/>, or
    /// the picks are not what the effect asks for. A turn's boon takes the place of the one held.</summary>
    /// <param name="level">The giver's level.</param>
    public static (HeroState Next, bool Given) Give(
        HeroState state, BastionBonus bonus, int day, int level, IReadOnlyList<string>? picks = null)
    {
        var next = HeroStateRules.Copy(state);
        return Add(next, bonus, day, level, picks ?? []) ? (next, true) : (HeroStateRules.Copy(state), false);
    }

    /// <summary>Whether the die rolled for a bonus gives it.</summary>
    public static bool Gives(BastionBonus bonus, int face) => !bonus.OddRollOnly || face % 2 == 1;

    /// <summary>What the server rolls for the saves of a bonus, one die of the list's size, again on a duplicate.
    /// <paramref name="roll"/> gives a face from 1 to the number it is asked for.</summary>
    public static IReadOnlyList<string> RollPicks(BonusEffect effect, Func<int, int> roll)
    {
        var from = effect.From ?? [];
        var picks = new List<string>();
        while (picks.Count < Math.Min(effect.Count ?? 0, from.Count))
        {
            var pick = from[roll(from.Count) - 1];
            if (!picks.Contains(pick)) picks.Add(pick);
        }

        return picks;
    }

    /// <summary>One use spent. A slot bonus is used through <see cref="HeroStep.UseBoon"/>, which names the slot.
    /// </summary>
    public static (HeroState Next, StepRefusal Refusal) Use(HeroState state, string key, BastionBonusBook book, int day)
    {
        var next = HeroStateRules.Copy(state);
        if (Active(next, book, day).FirstOrDefault(a => a.Boon.Key == key) is not { Boon.UsesLeft: > 0 } held)
            return (next, StepRefusal.NothingLeft);
        Spend(next, held, day);
        return (next, StepRefusal.None);
    }

    public static (HeroState Next, StepRefusal Refusal) Drop(HeroState state, string key)
    {
        var next = HeroStateRules.Copy(state);
        return (next, next.Boons.RemoveAll(b => b.Key == key) > 0 ? StepRefusal.None : StepRefusal.NothingLeft);
    }

    /// <summary>The names of the boons that give advantage on the save.</summary>
    public static IReadOnlyList<string> ForSave(HeroState state, BastionBonusBook book, int day, Ability ability) =>
        Picked(state, book, day, BonusEffectKind.Saves, ability.ToString());

    /// <summary>The names of the boons that make the hero proficient in the skill.</summary>
    public static IReadOnlyList<string> ForSkill(HeroState state, BastionBonusBook book, int day, string skill) =>
        Picked(state, book, day, BonusEffectKind.Skill, skill);

    /// <summary>What a finished rest does to <paramref name="next"/>'s boons, and what it gives. A long rest removes the
    /// used ones that wait for it, and an unused spell slot back, which is not saved up; then the facilities give theirs to a hero that rested there; then the temporary hit
    /// points that hold, the largest only.</summary>
    /// <param name="level">The hero's level now.</param>
    /// <param name="facilities">The names of the facilities of the hero's Bastions in this campaign.</param>
    public static RestBoons AfterRest(
        RestKind kind, HeroState next, BastionBonusBook book, int day, int level, IReadOnlyList<string> facilities,
        bool inBastion)
    {
        if (kind == RestKind.Long)
            next.Boons.RemoveAll(b => book.Find(b.Key) is { BackOnLongRest: true } bonus
                                      && (b.UsesLeft == 0 || bonus.Effect.Kind == BonusEffectKind.Slot));
        next.Boons.RemoveAll(b => LongGone(b, day));

        var names = new List<string>();
        var when = kind == RestKind.Long ? BonusWhen.LongRest : BonusWhen.ShortRest;
        if (inBastion)
        {
            foreach (var bonus in book.For(facilities, when))
                if (Add(next, bonus, day, level, []))
                    names.Add(bonus.Name);
        }

        var tempHp = kind == RestKind.Long
            ? Active(next, book, day)
                .Where(a => a.Bonus.Effect.Kind == BonusEffectKind.TempHp && (inBastion || !a.Bonus.Effect.OnlyInBastion))
                .Select(a => (a.Bonus.Effect.PerLevel ?? 0) * (a.Bonus.Effect.GiversLevel ? a.Boon.Level : level))
                .DefaultIfEmpty(0).Max()
            : 0;
        return new RestBoons(tempHp, names);
    }

    /// <summary>Whether resting in the Bastion would give this hero anything a rest elsewhere would not.</summary>
    public static bool RestingThereMatters(
        RestKind kind, HeroState state, BastionBonusBook book, int day, int level, IReadOnlyList<string> facilities)
    {
        var there = AfterRest(kind, HeroStateRules.Copy(state), book, day, level, facilities, true);
        var away = AfterRest(kind, HeroStateRules.Copy(state), book, day, level, facilities, false);
        return there.Names.Count > 0 || there.TempHp != away.TempHp;
    }

    /// <summary>The two steps of a boon on the hero's state.</summary>
    internal static StepRefusal Apply(CharacterSheet sheet, HeroState next, HeroStep step, HeroBooks books)
    {
        if (step is HeroStep.DropBoon drop)
            return next.Boons.RemoveAll(b => b.Key == drop.Key) > 0 ? StepRefusal.None : StepRefusal.NothingLeft;

        var use = (HeroStep.UseBoon)step;
        var book = books.Bonuses ?? BastionBonusBook.Empty;
        if (Active(next, book, books.Day).FirstOrDefault(a => a.Boon.Key == use.Key) is not { Boon.UsesLeft: > 0 } held)
            return StepRefusal.NothingLeft;

        if (held.Bonus.Effect.Kind == BonusEffectKind.Slot)
        {
            if (use.SlotLevel < 1 || use.SlotLevel > held.Bonus.Effect.MaxSlotLevel) return StepRefusal.InvalidAmount;
            var back = HeroStateRules.Apply(
                sheet, next, use.Pact ? new HeroStep.RestorePactSlot() : new HeroStep.RestoreSlot(use.SlotLevel), books);
            if (back.Refusal != StepRefusal.None) return back.Refusal;
            if (use.Pact && HeroStateRules.Read(sheet, next, books).Pact?.SlotLevel != use.SlotLevel)
                return StepRefusal.InvalidAmount;
            next.UsedSlots = back.Next.UsedSlots;
            next.UsedPactSlots = back.Next.UsedPactSlots;
        }

        Spend(next, held, books.Day);
        return StepRefusal.None;
    }

    private static bool LongGone(Boon boon, int day) => boon.UntilDay is { } until && day - until > KeptDays;

    private static bool Add(
        HeroState next, BastionBonus bonus, int day, int level, IReadOnlyList<string> picks)
    {
        // Only a rest's is not had again while it is held. A turn's takes the old one's place: a weekly order's work ends
        // on the last day of the week before.
        var once = bonus.When is BonusWhen.LongRest or BonusWhen.ShortRest;
        if ((once && next.Boons.Any(b => b.Key == bonus.Key && !Ended(b, day))) || !Fits(bonus.Effect, picks)) return false;

        next.Boons.RemoveAll(b => b.Key == bonus.Key || LongGone(b, day));
        // The ended ones are only kept for a day set back; they make room first.
        if (next.Boons.Count >= Max && next.Boons.Where(b => Ended(b, day)).MinBy(b => b.UntilDay) is { } oldest)
            next.Boons.Remove(oldest);
        if (next.Boons.Count >= Max) return false;

        next.Boons.Add(new Boon(bonus.Key, day, day + bonus.Days, bonus.Uses, level, [.. picks]));
        return true;
    }

    private static bool Fits(BonusEffect effect, IReadOnlyList<string> picks) =>
        effect.Kind is BonusEffectKind.Saves or BonusEffectKind.Skill
            ? picks.Count == effect.Count && picks.Distinct().Count() == picks.Count
              && picks.All(p => effect.From?.Contains(p) == true)
            : picks.Count == 0;

    private static void Spend(HeroState next, ActiveBoon held, int day)
    {
        var at = next.Boons.FindIndex(b => b.Key == held.Boon.Key);
        var left = held.Boon.UsesLeft!.Value - 1;
        if (left > 0 || held.Bonus.BackOnLongRest) next.Boons[at] = held.Boon with { UsesLeft = left };
        else next.Boons.RemoveAt(at);
        next.Boons.RemoveAll(b => LongGone(b, day));
    }

    private static IReadOnlyList<string> Picked(
        HeroState state, BastionBonusBook book, int day, BonusEffectKind kind, string pick) =>
    [
        .. Active(state, book, day)
            .Where(a => a.Bonus.Effect.Kind == kind && a.Boon.Picks.Contains(pick, StringComparer.OrdinalIgnoreCase))
            .Select(a => a.Bonus.Name),
    ];
}