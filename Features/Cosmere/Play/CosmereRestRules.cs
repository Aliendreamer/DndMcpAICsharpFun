using System.Globalization;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Features.Cosmere.Play;

/// <summary>What a rest gave a hero, as counts.</summary>
/// <param name="Injuries">How many injuries it ended.</param>
public sealed record RestGain(int Health, int Focus, int Exhausted = 0, int Injuries = 0);

public sealed record RestResult(HeroValues After, RestGain Gain);

/// <summary>The hero who helps the others at a short rest instead of recovering.</summary>
/// <param name="Bonus">What it adds to each of their rolls.</param>
public sealed record RestHelper(long Id, string Name, int Bonus);

/// <summary>What a short and a long rest give. Pure but for the random source; a page's preview is the same call.</summary>
public static partial class CosmereRestRules
{
    [GeneratedRegex(@"^1d(\d{1,3})$")]
    private static partial Regex OneDie();

    /// <summary>The size of the hero's recovery die; null when the book's row isn't one die.</summary>
    public static int? RecoveryDie(WorkedSheet worked) =>
        worked.Numbers.GetValueOrDefault(CosmereNumber.RecoveryDie) is { } number && OneDie().Match(number.Text) is { Success: true } die
            ? int.Parse(die.Groups[1].Value, CultureInfo.InvariantCulture)
            : null;

    public static OpenRest Roll(int size, RestHelper? helper, IRandomSource random) =>
        new(size, random.Next(1, size + 1), helper?.Bonus ?? 0, helper?.Name, helper?.Id);

    /// <summary>What there is to give out.</summary>
    public static int Total(OpenRest rest) => Math.Max(0, rest.Face + rest.Bonus);

    /// <summary>Gives the rolled number out and ends the rest; null when it is more than there is.</summary>
    public static RestResult? Finish(HeroValues values, WorkedSheet worked, int health, int focus) =>
        values.Play.Rest is { } rest && health >= 0 && focus >= 0 && health + focus <= Total(rest)
            ? Result(values, values with { Health = values.Health + health, Focus = values.Focus + focus }, worked)
            : null;

    /// <summary>All health and focus, one step less of the gathered exhaustion, and no more injuries that last until now.</summary>
    public static RestResult Long(HeroValues values, WorkedSheet worked, PlayRules rules)
    {
        var play = AilmentRules.Take(values.Play, rules, rules.Exhausted, 1);
        var ended = rules.Injuries.Rows.Where(r => r.End == InjuryEnd.LongRest).Select(r => r.Id).ToHashSet(StringComparer.Ordinal);
        var left = play.Injuries.Where(i => !ended.Contains(i.Row)).ToList();
        var result = Result(
            values,
            values with
            {
                Health = Math.Max(values.Health, worked.Numbers[CosmereNumber.Health].Amount ?? 0),
                Focus = Math.Max(values.Focus, worked.Numbers[CosmereNumber.Focus].Amount ?? 0),
                Play = play with { Injuries = left },
            },
            worked);
        return result with
        {
            Gain = result.Gain with
            {
                Exhausted = Gathered(values.Play, rules) - Gathered(play, rules),
                Injuries = play.Injuries.Count - left.Count,
            },
        };
    }

    private static int Gathered(HeroPlay play, PlayRules rules) => play.Conditions.FirstOrDefault(c => c.Id == rules.Exhausted)?.Amount ?? 0;

    private static RestResult Result(HeroValues before, HeroValues after, WorkedSheet worked)
    {
        after = HeroEditRules.Within(after with { Play = after.Play with { Rest = null } }, worked);
        return new(after, new(Math.Max(0, after.Health - before.Health), Math.Max(0, after.Focus - before.Focus)));
    }
}