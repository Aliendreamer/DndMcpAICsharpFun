using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Live;

/// <summary>What the pages make of what is typed, and how a load slows and hinders.</summary>
public sealed class CarriedRulesTests
{
    [Fact]
    public void A_typed_quantity_or_weight_out_of_range_is_corrected_or_refused_and_said()
    {
        static (int, bool) Quantity(string? typed)
        {
            var (value, message) = CarriedRules.TypedQuantity(typed, 3);
            return (value, message is not null);
        }

        static (decimal?, bool) Weight(string? typed)
        {
            var (value, message) = CarriedRules.TypedWeight(typed, 2m);
            return (value, message is not null);
        }

        using var scope = new AssertionScope();
        Quantity("7").Should().Be((7, false));
        Quantity("0").Should().Be((1, true));
        Quantity("-4").Should().Be((1, true));
        Quantity("10000").Should().Be((9999, true));
        Quantity("").Should().Be((3, true));
        Quantity("2.5").Should().Be((3, true));
        Quantity("99999999999999").Should().Be((3, true));
        Weight("0.25").Should().Be((0.25m, false));
        Weight("0").Should().Be((0m, false));
        Weight("").Should().Be(((decimal?)null, false), "empty means the book's weight");
        Weight(null).Should().Be(((decimal?)null, false));
        Weight("-1").Should().Be((2m, true));
        Weight("100001").Should().Be((2m, true));
        Weight("heavy").Should().Be((2m, true));
    }

    [Fact]
    public void Speed_names_every_reason_that_took_something_off()
    {
        static CarriedLoad Load(LoadBand band, bool variant) => new(0, 150, [], band, variant);
        static (int, string?) Speed(int exhaustion, CarriedLoad? load, params Condition[] marked) =>
            HeroNowPanelRules.Speed(DndVersion.Edition2014, 30, exhaustion, marked, atZeroHp: false, load);

        using var scope = new AssertionScope();
        Speed(0, null).Should().Be((30, null));
        Speed(0, Load(LoadBand.Free, true)).Should().Be((30, null));
        Speed(0, Load(LoadBand.Encumbered, true)).Should().Be((20, "Encumbered"));
        Speed(0, Load(LoadBand.HeavilyEncumbered, true)).Should().Be((10, "Heavily encumbered"));
        Speed(0, Load(LoadBand.OverLimit, false)).Should().Be((5, "Over the carrying limit"));
        Speed(2, Load(LoadBand.Encumbered, true)).Should().Be((10, "Exhaustion 2, Encumbered"));
        Speed(2, Load(LoadBand.Free, true)).Should().Be((15, "Exhaustion 2"));
        Speed(5, Load(LoadBand.OverLimit, false)).Should().Be((0, "Exhaustion 5"), "the weight took nothing more");
        Speed(0, Load(LoadBand.OverLimit, false), Condition.Grappled).Should().Be((0, "Grappled"), "the condition wins");
    }

    [Fact]
    public void Over_the_limit_the_reason_says_all_that_the_weight_does()
    {
        static string? Reason(LoadBand band, bool variant) => CarriedRules.Reason(new CarriedLoad(400, 150, [], band, variant));

        using var scope = new AssertionScope();
        Reason(LoadBand.OverLimit, variant: false).Should().Contain("5 ft").And.NotContain("disadvantage");
        Reason(LoadBand.OverLimit, variant: true).Should().Contain("5 ft").And.Contain("disadvantage");
        Reason(LoadBand.OverDrag, variant: false).Should().Contain("5 ft").And.Contain("drag").And.NotContain("disadvantage");
        Reason(LoadBand.OverDrag, variant: true).Should().Contain("5 ft").And.Contain("drag").And.Contain("disadvantage");
    }

    [Fact]
    public void The_dice_box_names_a_heavy_load_only_when_it_hinders_the_picked_roll()
    {
        var heavy = new CarriedLoad(110, 150, [], LoadBand.HeavilyEncumbered, Variant: true);
        var picker = new DicePicker();
        picker.ChooseHero(1);
        picker.Add(20, 1);

        using var scope = new AssertionScope();
        DiceBoxRules.HeavyLine(heavy, Ability.Dexterity, picker).Should().NotBeNull();
        DiceBoxRules.HeavyLine(heavy, Ability.Wisdom, picker).Should().BeNull();
        DiceBoxRules.HeavyLine(heavy, null, picker).Should().BeNull();
        DiceBoxRules.HeavyLine(heavy with { Band = LoadBand.Encumbered }, Ability.Dexterity, picker).Should().BeNull();
        DiceBoxRules.HeavyLine(null, Ability.Dexterity, picker).Should().BeNull();
        picker.Add(20, 1);
        DiceBoxRules.HeavyLine(heavy, Ability.Dexterity, picker).Should().BeNull("the dice are not one d20");
    }
}