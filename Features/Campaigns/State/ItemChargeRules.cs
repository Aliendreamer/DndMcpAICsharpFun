using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.Campaigns.State;

/// <summary>The counter of one copy of a charged item, as the page shows it.</summary>
/// <param name="Copy">1 is the first copy of the name among the secret, or among the open, items.</param>
/// <param name="Gone">The last charge destroyed or spoiled it: it takes no spend and nothing comes back.</param>
/// <param name="NotAttuned">The item needs attunement and the hero is not attuned to it; this refuses nothing.</param>
public sealed record ItemCounter(
    string Name, bool Secret, int Copy, int Max, int Left, bool Gone, bool NotAttuned, string? Regain)
{
    /// <summary>The copies of this item past <see cref="ItemChargeRules.MostCopies"/>: they have no counter and are
    /// always full.</summary>
    public int Uncounted { get; init; }
}

/// <summary>What happened at a copy's last charge.</summary>
/// <param name="Face">The d20 the server rolled; 0 when the book asks for none.</param>
/// <param name="Outcome">Null when the face brought nothing.</param>
/// <param name="Sentence">The book's own words.</param>
public sealed record ChargeRoll(int Face, ChargeOutcome? Outcome, int Regained, string Sentence);

/// <summary>
/// The rules of item charges, pure. Which copies there are comes from the sheet's lines, what each has used from the
/// state; maximums come from the books and a stored number above one counts as the maximum.
/// </summary>
public static class ItemChargeRules
{
    /// <summary>The most copies of one item that get a counter; a line's quantity can be typed as anything.</summary>
    public const int MostCopies = 20;

    public static IReadOnlyList<ItemCounter> Read(CharacterSheet sheet, HeroState state, HeroBooks books) =>
    [
        .. Items(sheet, books).SelectMany(item => Enumerable.Range(1, item.Count).Select(copy =>
        {
            var used = CopyOf(state, item.Name, item.Secret, copy);
            var max = item.Rule.Max;
            return new ItemCounter(
                item.Name, item.Secret, copy, max, used.Gone ? 0 : max - Math.Clamp(used.Spent, 0, max), used.Gone,
                item.Rule.NeedsAttunement && !sheet.AttunedItems.Any(a => Same(a, item.Name)), item.Rule.Regain)
            { Uncounted = item.Uncounted };
        })),
    ];

    /// <summary>The names of <paramref name="state"/> as the sheet has them: one place a copy, the rest dropped, and no
    /// entry for an item with every copy full. For what stores a state without a new version.</summary>
    internal static List<ItemChargeState> Fit(IEnumerable<ItemChargeState> state, CharacterSheet sheet)
    {
        var fitted = new List<ItemChargeState>();
        foreach (var entry in state)
        {
            var count = Count(sheet, entry.Name, entry.Secret);
            if (count > 0 && !fitted.Any(f => f.Secret == entry.Secret && Same(f.Name, entry.Name)))
                Keep(fitted, entry.Name.Trim(), entry.Secret, Padded(entry.Copies, count));
        }

        return fitted;
    }

    internal static StepRefusal Apply(CharacterSheet sheet, HeroState next, HeroStep step, HeroBooks books) =>
        step switch
        {
            HeroStep.SpendCharge s => Spend(sheet, next, s, books),
            HeroStep.RestoreCharge s => Restore(sheet, next, s, books),
            _ => throw new ArgumentOutOfRangeException(nameof(step), step, "Unknown step."),
        };

    /// <summary>The step with the server's dice in it: the d20 and what it brings back when the spend empties a copy whose
    /// book rule asks for them, else 0.</summary>
    /// <param name="die">One roll of a die of that size.</param>
    public static HeroStep.SpendCharge WithDice(
        CharacterSheet sheet, HeroState state, HeroBooks books, HeroStep.SpendCharge step, Func<int, int> die)
    {
        step = step with { Face = 0, Regained = 0 };
        if (Emptied(sheet, state, books, step) is not { Die: { } size } last) return step;

        var face = die(size);
        var back = last.Outcomes.FirstOrDefault(o => o.On == face) is { Result: ChargeOutcome.Regains, Regain: { } dice }
            ? Roll(dice, die)
            : 0;
        return step with { Face = face, Regained = back };
    }

    /// <summary>What the last charge did; null when the step does not empty a copy with a rule for it.</summary>
    public static ChargeRoll? LastRoll(
        CharacterSheet sheet, HeroState state, HeroBooks books, HeroStep.SpendCharge step)
    {
        if (Emptied(sheet, state, books, step) is not { } last) return null;

        var outcome = Outcome(last, step.Face);
        var sentences = Items(sheet, books).First(i => i.Secret == step.Secret && Same(i.Name, step.Name)).Rule.Sentences;
        return new ChargeRoll(
            last.Die is null ? 0 : step.Face, outcome?.Result,
            outcome?.Result == ChargeOutcome.Regains ? step.Regained : 0, Sentence(sentences, last, outcome));
    }

    /// <summary>The sum of the dice of <paramref name="text"/>, such as "1d6+1".</summary>
    internal static int Roll(string text, Func<int, int> die)
    {
        if (!DiceExpression.TryParseCharge(text, out var dice))
            throw new FormatException($"'{text}' is not the dice of an item's charges.");
        return Math.Max(0, Enumerable.Range(0, dice.Count).Sum(_ => die(dice.Die)) + dice.Modifier);
    }

    // The book's words for what happened: of a face, the sentence that names it; with no roll, the book's last one.
    private static string Sentence(IReadOnlyList<string> sentences, LastCharge last, ChargeResult? outcome)
    {
        var faces = outcome?.On is { } on ? [on] : last.Outcomes.Select(o => o.On).OfType<int>().ToList();
        var named = sentences
            .Where(s => faces.Any(f => s.Contains($"On a {f},", StringComparison.OrdinalIgnoreCase)))
            .ToList();
        return named.Count > 0 ? string.Join(' ', named) : sentences[^1];
    }

    private static ChargeResult? Outcome(LastCharge last, int face) =>
        last.Die is null ? last.Outcomes[0] : last.Outcomes.FirstOrDefault(o => o.On == face);

    /// <summary>The book's rule for the last charge when the step takes the last one of a copy that may be spent.</summary>
    private static LastCharge? Emptied(
        CharacterSheet sheet, HeroState state, HeroBooks books, HeroStep.SpendCharge step)
    {
        if (Find(sheet, books, step.Name, step.Secret, step.Copy) is not { } item) return null;

        var copy = CopyOf(state, step.Name, step.Secret, step.Copy);
        var left = item.Rule.Max - Math.Clamp(copy.Spent, 0, item.Rule.Max);
        return !Moved(copy, item, step.Left) && !copy.Gone && step.Amount > 0 && step.Amount == left
            ? item.Rule.LastCharge
            : null;
    }

    private static StepRefusal Spend(CharacterSheet sheet, HeroState next, HeroStep.SpendCharge step, HeroBooks books)
    {
        if (!Valid(step.Amount)) return StepRefusal.InvalidAmount;
        // An item the hero does not have, a secret one the caller does not see included.
        if (Find(sheet, books, step.Name, step.Secret, step.Copy) is not { } item) return StepRefusal.NotAllowed;

        var copy = CopyOf(next, step.Name, step.Secret, step.Copy);
        if (Moved(copy, item, step.Left)) return StepRefusal.Changed;
        var max = item.Rule.Max;
        var used = Math.Clamp(copy.Spent, 0, max);
        if (copy.Gone || step.Amount > max - used) return StepRefusal.NothingLeft;

        var after = new CopyCharges(used + step.Amount);
        if (Emptied(sheet, next, books, step) is { } last)
        {
            if (last.Die is { } die && (step.Face < 1 || step.Face > die)) return StepRefusal.InvalidAmount;
            after = Outcome(last, step.Face) switch
            {
                null => after,
                { Result: ChargeOutcome.Regains } => new CopyCharges(max - Math.Clamp(step.Regained, 0, max)),
                _ => after with { Gone = true },
            };
        }

        Store(next, item, step.Copy, after);
        return StepRefusal.None;
    }

    private static StepRefusal Restore(
        CharacterSheet sheet, HeroState next, HeroStep.RestoreCharge step, HeroBooks books)
    {
        if (!Valid(step.Amount)) return StepRefusal.InvalidAmount;
        if (Find(sheet, books, step.Name, step.Secret, step.Copy) is not { } item) return StepRefusal.NotAllowed;

        var copy = CopyOf(next, step.Name, step.Secret, step.Copy);
        if (Moved(copy, item, step.Left)) return StepRefusal.Changed;
        if (copy.Gone) return StepRefusal.NothingLeft;
        var used = Math.Clamp(copy.Spent, 0, item.Rule.Max);
        if (used == 0) return StepRefusal.AlreadyFull;

        Store(next, item, step.Copy, new CopyCharges(Math.Max(0, used - step.Amount)));
        return StepRefusal.None;
    }

    /// <summary>Whether the copy of that number holds another number of charges than the page showed.</summary>
    private static bool Moved(CopyCharges copy, Item item, int? shown) =>
        shown is { } left && left != (copy.Gone ? 0 : item.Rule.Max - Math.Clamp(copy.Spent, 0, item.Rule.Max));

    private static bool Valid(int amount) => amount is > 0 and <= HeroStateRules.MaxAmount;

    /// <summary>A charged item of the sheet: the lines of one name, all secret or all open.</summary>
    private sealed record Item(string Name, bool Secret, int Count, ItemCharge Rule, int Uncounted);

    private static IEnumerable<Item> Items(CharacterSheet sheet, HeroBooks books)
    {
        if (books.Items is not { } book) yield break;
        foreach (var lines in sheet.Equipment.GroupBy(l => (Name: l.Name.Trim().ToUpperInvariant(), l.Secret)))
        {
            var name = lines.First().Name.Trim();
            if (book.Find(name, books.Edition) is { } rule)
            {
                var all = lines.Sum(l => (long)l.Quantity);
                yield return new Item(
                    name, lines.Key.Secret, Counted(lines), rule,
                    (int)Math.Clamp(all - MostCopies, 0, int.MaxValue - MostCopies));
            }
        }
    }

    private static Item? Find(CharacterSheet sheet, HeroBooks books, string name, bool secret, int copy)
    {
        var item = Items(sheet, books).FirstOrDefault(i => i.Secret == secret && Same(i.Name, name));
        return item is not null && copy >= 1 && copy <= item.Count ? item : null;
    }

    private static CopyCharges CopyOf(HeroState state, string name, bool secret, int copy) =>
        state.ItemCharges.FirstOrDefault(e => e.Secret == secret && Same(e.Name, name)) is { } entry
        && copy <= entry.Copies.Count
            ? entry.Copies[copy - 1]
            : new CopyCharges();

    private static void Store(HeroState state, Item item, int copy, CopyCharges value)
    {
        var at = state.ItemCharges.FindIndex(e => e.Secret == item.Secret && Same(e.Name, item.Name));
        var copies = Padded(at < 0 ? [] : state.ItemCharges[at].Copies, item.Count);
        copies[copy - 1] = value;
        if (at >= 0) state.ItemCharges.RemoveAt(at);
        Keep(state.ItemCharges, item.Name, item.Secret, copies);
    }

    private static List<CopyCharges> Padded(List<CopyCharges> copies, int count) =>
        [.. copies.Take(count), .. Enumerable.Repeat(new CopyCharges(), Math.Max(0, count - copies.Count))];

    private static void Keep(List<ItemChargeState> items, string name, bool secret, List<CopyCharges> copies)
    {
        if (copies.Any(c => c.Spent > 0 || c.Gone)) items.Add(new ItemChargeState(name, secret, copies));
    }

    private static int Count(CharacterSheet sheet, string name, bool secret) =>
        Counted(sheet.Equipment.Where(l => l.Secret == secret && Same(l.Name, name)));

    /// <summary>The copies of those lines that have a counter. <c>app_sheet_item_counts</c> counts the same way.</summary>
    private static int Counted(IEnumerable<EquipmentLine> lines) =>
        (int)Math.Clamp(lines.Sum(l => (long)l.Quantity), 0, MostCopies);

    private static bool Same(string written, string name) =>
        string.Equals(written.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase);
}