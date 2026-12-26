using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.Bastions;

/// <summary>What a turn says about a bonus, and why one can't be given.</summary>
public static class BastionBonusTexts
{
    public static string Given(BoonGift gift, string hero, int? untilDay)
    {
        var until = untilDay is { } day ? $" until day {day}" : "";
        var what = gift.Bonus.Effect.Kind switch
        {
            BonusEffectKind.Saves => $"has advantage on {Join(gift.Picks)} saving throws",
            BonusEffectKind.Skill => $"is proficient in {Join(gift.Picks)}",
            _ => $"has {gift.Bonus.Name}",
        };
        var rolled = gift.Rolled is { } face ? $"rolled {face}, " : "";
        return $"{gift.Facility}: {rolled}{hero} {what}{until}.";
    }

    public static string Nothing(string facility, int face) => $"{facility}: rolled {face}, nothing gained.";

    public static string AlreadyHas(string hero, BastionBonus bonus) => $"{hero} already has {bonus.Name}.";

    public static string Full(string hero, int max) => $"{hero} already holds {max} bonuses.";

    public static string CantGet(string hero) => $"{hero} can't get a bonus from this Bastion.";

    public static string NotOffered(string facility) => $"{facility} does not give that bonus on this turn.";

    public static string ChooseBonus(string facility) => $"Choose which bonus {facility} gives.";

    public static string OnlyOne(string facility) => $"{facility} gives only one of these bonuses.";

    public static string ChooseSkill(BastionBonus bonus) => $"Choose the skill for {bonus.Name}.";

    private static string Join(IReadOnlyList<string> items) =>
        items.Count <= 1 ? string.Concat(items) : string.Join(", ", items.Take(items.Count - 1)) + " and " + items[^1];
}