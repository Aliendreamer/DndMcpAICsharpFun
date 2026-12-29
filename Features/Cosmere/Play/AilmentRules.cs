using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;

namespace DndMcpAICsharpFun.Features.Cosmere.Play;

/// <summary>A condition as a hero has it at a moment.</summary>
/// <param name="Amount">Its number, that of the injuries included; 0 where it has none.</param>
/// <param name="FromInjury">It comes from an injury only, so it goes with that one.</param>
public sealed record ActiveCondition(string Id, int Amount, string? Note, bool FromInjury);

/// <summary>What a hero's conditions and injuries come to on a day of the campaign. Pure.</summary>
public static class AilmentRules
{
    public const int MostAmount = 99;
    public const int LongestNote = 60;
    public const int MostInjuries = 30;

    /// <summary>The injuries that haven't healed. Without a day nothing heals by itself.</summary>
    public static IReadOnlyList<HeroInjury> Injuries(HeroPlay play, int? day) =>
        [.. play.Injuries.Where(i => day is null || HealsOn(i) is not { } healed || day < healed)];

    /// <summary>The day the injury is gone; null when no day ends it.</summary>
    public static int? HealsOn(HeroInjury injury) => injury.Day + injury.Days;

    /// <summary>What the hero's tests lose: what it has gathered and what its injuries add.</summary>
    public static int Exhausted(HeroPlay play, PlayRules rules, int? day) =>
        Conditions(play, rules, day).FirstOrDefault(c => c.Id == rules.Exhausted)?.Amount ?? 0;

    /// <summary>Every condition the hero has, those of its injuries included, each once.</summary>
    public static IReadOnlyList<ActiveCondition> Conditions(HeroPlay play, PlayRules rules, int? day)
    {
        var injured = Injuries(play, day).Where(i => i.Condition is not null).ToList();
        return
        [
            .. play.Conditions.Select(c => c.Id).Concat(injured.Select(i => i.Condition!)).Distinct().Select(id =>
            {
                var own = play.Conditions.FirstOrDefault(c => c.Id == id);
                var amount = id == rules.Exhausted ? (own?.Amount ?? 0) + injured.Where(i => i.Condition == id).Sum(i => i.Amount) : 0;
                return new ActiveCondition(id, amount, own?.Note, own is null);
            }),
        ];
    }

    /// <summary>Gives a condition. The counted one adds up; another one only takes the new note.</summary>
    public static HeroPlay Give(HeroPlay play, PlayRules rules, string condition, int amount, string? note)
    {
        var now = play.Conditions.FirstOrDefault(c => c.Id == condition);
        var next = condition == rules.Exhausted
            ? new HeroCondition(condition, Math.Clamp((now?.Amount ?? 0) + Math.Max(amount, 0), 0, MostAmount))
            : new HeroCondition(condition, 0, string.IsNullOrWhiteSpace(note) ? null : note.Trim());
        return next is { Amount: 0 } && condition == rules.Exhausted ? play : With(play, condition, next);
    }

    /// <summary>Takes a condition away, or that much of the counted one. What an injury gives stays.</summary>
    public static HeroPlay Take(HeroPlay play, PlayRules rules, string condition, int amount)
    {
        var now = play.Conditions.FirstOrDefault(c => c.Id == condition);
        var left = condition == rules.Exhausted ? (now?.Amount ?? 0) - Math.Max(amount, 0) : 0;
        return With(play, condition, left > 0 ? new HeroCondition(condition, left) : null);
    }

    // In its place when the hero has it already, so a list on a page doesn't jump.
    private static HeroPlay With(HeroPlay play, string condition, HeroCondition? next)
    {
        var conditions = play.Conditions.Select(c => c.Id == condition ? next : c).OfType<HeroCondition>().ToList();
        if (next is not null && !conditions.Contains(next)) conditions.Add(next);
        return play with { Conditions = conditions };
    }
}

/// <summary>A condition with its name and the book's words, for a page.</summary>
/// <param name="Name">With its number or its note in brackets.</param>
public sealed record ConditionView(string Id, string Name, string Text, bool FromInjury, bool Counted)
{
    public static IReadOnlyList<ConditionView> Of(HeroPlay play, HeroRulebook book, int? day) =>
    [
        .. AilmentRules.Conditions(play, book.Rules.Play, day).Select(c =>
        {
            var record = book.Records.GetValueOrDefault(c.Id);
            var inBrackets = c.Amount > 0 ? $"−{c.Amount}" : c.Note;
            return new ConditionView(
                c.Id, $"{record?.Name ?? c.Id}{(inBrackets is null ? "" : $" [{inBrackets}]")}", record?.Text ?? "", c.FromInjury,
                c.Id == book.Rules.Play.Exhausted);
        }),
    ];
}