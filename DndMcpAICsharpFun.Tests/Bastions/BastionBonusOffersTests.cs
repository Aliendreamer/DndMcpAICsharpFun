using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;

using Xunit;

using static DndMcpAICsharpFun.Tests.Bastions.BastionBonusWorld;

namespace DndMcpAICsharpFun.Tests.Bastions;

public sealed class BastionBonusOffersTests
{
    private const long Hero = 7;

    private static readonly BastionRules Rules = new(
        [new SlotRow(5, 5)], new Dictionary<FacilitySpace, GpDays>(), [], new Dictionary<string, GpDays>(), []);

    /// <summary>A Bastion on day 7 with the facility, busy until <paramref name="busy"/>.</summary>
    private static IEnumerable<string> Offered(
        string facility, string? order = null, bool maintain = false, int? busy = null,
        params BastionTurnRecord[] turns)
    {
        var bastion = new Bastion
        {
            Day = 7,
            TurnDays = 7,
            Layout = new BastionLayout
            {
                Special = [new SpecialPick(facility, Hero, FacilitySpace.Roomy) { BusyUntilDay = busy }],
            },
        };
        var plan = BastionEngine.Plan(
            bastion.Layout, [ContributorFacts.FromTicks(5, new FocusTicks()) with { HeroId = Hero }], Facilities, Rules);
        IReadOnlyList<FacilityOrder> orders = order is null
            ? []
            : [new FacilityOrder(facility, BastionOrder.Empower, order, HeroId: Hero)];
        return BastionBonusOffers.For(bastion, plan, orders, maintain, Facilities, Rules, turns, Book)
            .Select(o => $"{string.Join("|", o.Bonuses.Select(b => b.Key))} for {o.DefaultHeroId?.ToString() ?? "nobody"}");
    }

    private static BastionTurnRecord Ordered(string facility, string option, int ready) =>
        new() { Number = 1, Orders = [new OrderResult(facility, BastionOrder.Empower, option, 0, 14, null, 1, 0, ready, Hero)] };

    [Fact]
    public void What_a_turn_offers()
    {
        using var scope = new AssertionScope();

        Offered("Gym", "Training").Should().Equal(["gym-skills|gym-words for 7"], "an order done now, a choice of one");
        Offered("Gym").Should().BeEmpty("no order");
        Offered("Gym", "Training", maintain: true).Should().BeEmpty("Maintain ignores the orders");
        Offered("Stage", "Show").Should().BeEmpty("the work ends later");
        Offered("Stage", busy: 14, turns: Ordered("Stage", "Show", 14))
            .Should().Equal(["stage-die for nobody"], "the work ends with this turn");
        Offered("Stage", busy: 21, turns: Ordered("Stage", "Show", 21)).Should().BeEmpty("still under way");
        Offered("Stage", busy: 7, turns: Ordered("Stage", "Show", 7)).Should().BeEmpty("it ended on the turn before");
        Offered("Chamber").Should().Equal(["chamber-calm for nobody"], "a stay needs no order");
        Offered("Chamber", maintain: true).Should().Equal(["chamber-calm for nobody"], "also on Maintain");
        Offered("Shed", "Tidy").Should().BeEmpty("a facility without an entry");
    }
}