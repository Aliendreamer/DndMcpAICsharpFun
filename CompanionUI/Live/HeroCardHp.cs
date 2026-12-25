using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>The hit points on a hero card: the running fight's while the hero is in one, else the hero's own.</summary>
public static class HeroCardHp
{
    public static string Text(Hero hero, DndVersion edition, IReadOnlyDictionary<long, FightHp> fight) =>
        fight.TryGetValue(hero.Id, out var hp)
            ? $"{hp.Current} / {hp.Max}"
            : $"{HeroSummary.CurrentHp(hero, edition)} / {HeroSummary.MaxHp(hero, edition)}";

    /// <summary>The conditions on a hero card: the running fight's while the hero is in one, else the hero's own;
    /// none for a dead hero.</summary>
    public static IReadOnlyList<Condition> Conditions(Hero hero, IReadOnlyDictionary<long, FightHp> fight) =>
        hero.Standing == HeroStanding.Dead ? []
        : fight.TryGetValue(hero.Id, out var now) ? now.Conditions
        : hero.State?.Conditions ?? [];
}