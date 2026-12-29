using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Features.Cosmere.Play;

/// <param name="Deflect">Of the armor the hero wears.</param>
/// <param name="Penalty">For the injuries it has already.</param>
/// <param name="Days">Null where no day ends it.</param>
public sealed record InjuryRoll(int Face, int Deflect, int Penalty, InjuryRow Row, int? Days)
{
    public int Total => Face + Deflect - Penalty;

    /// <summary>What everyone at the table reads. The parts of the sum aren't in it, since armor can be a secret item.</summary>
    public string Text => $"{Total}: {Row.Name}{(Days is { } days ? days == 1 ? ", 1 day" : $", {days} days" : "")}";
}

/// <summary>The injury roll by the handbook's table. Pure but for the random source.</summary>
public static class InjuryRolls
{
    /// <param name="injuries">How many the hero has that haven't healed.</param>
    public static InjuryRoll Roll(InjuryRules rules, int injuries, int deflect, IRandomSource random)
    {
        var face = random.Next(1, DicePool.D20 + 1);
        var penalty = injuries * rules.PenaltyEach;
        var total = face + deflect - penalty;
        var row = rules.Rows.Last(r => r.From is null || r.From <= total);
        int? days = row.End == InjuryEnd.Days ? Enumerable.Range(0, row.Dice).Sum(_ => random.Next(1, row.Size + 1)) : null;
        return new(face, deflect, penalty, row, days);
    }

    /// <summary>Only what armor gives: a talent's deflect doesn't count for this roll.</summary>
    public static int WornDeflect(CosmereSheet sheet, HeroRulebook book) => sheet.Equipment
        .Where(i => i.Worn && HeroEditRules.IsArmor(i, book))
        .Select(i => CosmereSheetRules.DeflectOf(book.Records[i.RecordId!])).DefaultIfEmpty(0).Max();
}