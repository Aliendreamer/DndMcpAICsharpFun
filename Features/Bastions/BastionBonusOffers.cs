using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.Bastions;

/// <summary>What one facility can give on a turn: a choice of one of <see cref="Bonuses"/>.</summary>
/// <param name="FacilityHeroId">Whose facility it is.</param>
/// <param name="DefaultHeroId">Who is filled in; null when nobody is.</param>
/// <param name="Level">The level of the facility's hero.</param>
public sealed record BonusOffer(
    string Facility, long? FacilityHeroId, BonusWhen When, IReadOnlyList<BastionBonus> Bonuses, long? DefaultHeroId,
    int Level)
{
    /// <summary>Each hero who took part gets it, not one.</summary>
    public bool EveryHero => Bonuses is [{ Effect.EveryHero: true }];
}

/// <summary>The user's choice for one offer: which bonus, for which hero, with which picks. Nobody is no choice at
/// all; an offer for <see cref="BonusOffer.EveryHero"/> has one choice per hero.</summary>
public sealed record BonusChoice(
    string Facility, long? FacilityHeroId, string Key, long HeroId, IReadOnlyList<string> Picks);

/// <summary>A bonus to write on a hero with the turn.</summary>
public sealed record BoonGift(
    string Facility, long HeroId, BastionBonus Bonus, int Level, IReadOnlyList<string> Picks, int? Rolled);

/// <summary>
/// Which bonuses a turn offers, pure. An order's bonus is offered on the turn on which the order's work ends; a stay's
/// on every turn, for who spent these days there.
/// </summary>
public static class BastionBonusOffers
{
    /// <param name="orders">The orders of this turn; Maintain ignores them.</param>
    /// <param name="turns">The turns taken before: they say which order a busy facility works on.</param>
    public static IReadOnlyList<BonusOffer> For(
        Bastion bastion, BastionPlan plan, IReadOnlyList<FacilityOrder> orders, bool maintain,
        IReadOnlyList<FacilityData> facilities, BastionRules rules, IReadOnlyList<BastionTurnRecord> turns,
        BastionBonusBook book)
    {
        var newDay = bastion.Day + bastion.TurnDays;
        var offers = new List<BonusOffer>();
        foreach (var pick in bastion.Layout.Special)
        {
            var level = plan.Slots.FirstOrDefault(s => s.HeroId == pick.HeroId)?.Level ?? 0;

            void Offer(BonusWhen when, string? option, long? hero)
            {
                var bonuses = book.For([pick.Facility], when)
                    .Where(b => when == BonusWhen.Stay || string.Equals(b.Option, option, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                if (bonuses.Count > 0) offers.Add(new BonusOffer(pick.Facility, pick.HeroId, when, bonuses, hero, level));
            }

            if (pick.BusyUntilDay is { } busy && busy > bastion.Day)
            {
                // A longer order: its work ends with this turn. Who was there for it is not known.
                if (busy <= newDay && Ordered(turns, pick, busy) is { } earlier) Offer(BonusWhen.Order, earlier, null);
            }
            else if (!maintain && orders.FirstOrDefault(o => Is(pick, o.Facility, o.HeroId)) is { } order
                     && Option(facilities, order) is { } option
                     && BastionTurns.ReadyDay(bastion, option, order.Rarity, rules) <= newDay)
            {
                Offer(BonusWhen.Order, option.Name, pick.HeroId);
            }

            var unqualified = plan.Picks.Any(s => s.Special && s.Unqualified && Is(pick, s.Facility, s.HeroId));
            if (!unqualified) Offer(BonusWhen.Stay, null, null);
        }

        return offers;
    }

    private static bool Is(SpecialPick pick, string facility, long? heroId) =>
        pick.Facility.Equals(facility, StringComparison.OrdinalIgnoreCase) && (heroId is null || pick.HeroId == heroId);

    // The option of the newest order of this facility whose work ends on that day.
    private static string? Ordered(IReadOnlyList<BastionTurnRecord> turns, SpecialPick pick, int readyDay) =>
        turns.OrderByDescending(t => t.Number)
            .SelectMany(t => t.Orders)
            .FirstOrDefault(o => o.ReadyDay == readyDay && Is(pick, o.Facility, o.HeroId))?.Option;

    private static OrderOption? Option(IReadOnlyList<FacilityData> facilities, FacilityOrder order) =>
        facilities.FirstOrDefault(f => f.Name.Equals(order.Facility, StringComparison.OrdinalIgnoreCase))?.Options
            .FirstOrDefault(o => o.Order == order.Order && o.Name.Equals(order.Option, StringComparison.OrdinalIgnoreCase));
}