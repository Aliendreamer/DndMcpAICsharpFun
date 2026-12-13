using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Bastions;

public sealed class BastionTurnTests
{
    private static readonly BastionRules Rules = new(
        [new SlotRow(5, 2), new SlotRow(9, 4)],
        new Dictionary<FacilitySpace, GpDays>(), [],
        new Dictionary<string, GpDays> { ["Uncommon"] = new(200, 10), ["Rare"] = new(2000, 50) },
        [new BastionEvent(1, 50, "All is well", "Nothing happens."), new BastionEvent(51, 100, "Guest", "A guest arrives.")]);

    private static readonly FacilityData Workshop = new(
        "Workshop", FacilityType.Special, 5, [], [FacilitySpace.Roomy], 1, [BastionOrder.Craft, BastionOrder.Trade],
        [
            new OrderOption(BastionOrder.Craft, "Craft Magic Item", null, null, null, "", "Magic Item Crafting", ["Common", "Uncommon"]),
            new OrderOption(BastionOrder.Craft, "Craft Fine Armor", 9, 500, 14, ""),
            new OrderOption(BastionOrder.Craft, "Brew Potion", null, 100, null, ""),
            new OrderOption(BastionOrder.Trade, "Sell Goods", null, null, null, ""),
        ],
        "", "XDMG", 1);

    private static readonly FacilityData Library = new(
        "Library", FacilityType.Special, 5, [new Prerequisite(PrerequisiteKind.Expertise, [], false, "")], [FacilitySpace.Roomy], 1, [BastionOrder.Research],
        [new OrderOption(BastionOrder.Research, "Look Up", null, null, null, "")], "", "XDMG", 1);

    private static readonly IReadOnlyList<FacilityData> Facilities = [Workshop, Library];

    private static Bastion Keep(int level = 5, int day = 0, params SpecialPick[] picks) => new()
    {
        Id = 1, UserId = 1, Name = "Keep", FunLevel = level, TurnDays = 7, Day = day,
        Layout = new BastionLayout { Special = [.. picks] },
    };

    private static BastionPlan PlanOf(Bastion b, int level = 5) =>
        BastionEngine.Plan(b.Layout, [new ContributorFacts(null, "Bastion", level, new HashSet<FocusKind>(), false, false)], Facilities, Rules);

    private static TurnResult Take(Bastion b, BastionTurnRequest r, int level = 5, int rolled = 10, int number = 1) =>
        BastionTurns.Resolve(b, PlanOf(b, level), r, Rules, Facilities, _ => rolled, number);

    private static BastionTurnRequest Orders(params FacilityOrder[] o) => new(o, false, null);

    private static SpecialPick WorkshopPick(int? busy = null) => new SpecialPick("Workshop", null, FacilitySpace.Roomy) { BusyUntilDay = busy };

    [Fact]
    public void Day_AdvancesByTurnDays()
    {
        var b = Keep(5, 14, WorkshopPick());
        b.TurnDays = 10;

        var r = Take(b, Orders(), number: 3);

        r.Error.Should().BeNull();
        r.Updated!.Day.Should().Be(24);
        r.Record!.Day.Should().Be(24);
        r.Record.Number.Should().Be(3);
        b.Day.Should().Be(14, "Resolve does not change its input");
    }

    [Fact]
    public void Order_OnBusyFacility_IsRefused()
    {
        var b = Keep(5, 7, WorkshopPick(busy: 14));

        var r = Take(b, Orders(new FacilityOrder("Workshop", BastionOrder.Craft, "Brew Potion")));

        r.Error.Should().Contain("busy until day 14");
        r.Record.Should().BeNull();
    }

    [Fact]
    public void Order_OnFacilityThatIsFreeAgain_IsAccepted()
    {
        var b = Keep(5, 14, WorkshopPick(busy: 14));

        Take(b, Orders(new FacilityOrder("Workshop", BastionOrder.Craft, "Brew Potion"))).Error.Should().BeNull();
    }

    [Fact]
    public void Order_OnUnqualifiedFacility_IsRefused()
    {
        var b = Keep(5, 0, new SpecialPick("Library", null, FacilitySpace.Roomy));

        var r = Take(b, Orders(new FacilityOrder("Library", BastionOrder.Research, "Look Up")));

        r.Error.Should().Contain("cannot take orders");
    }

    [Fact]
    public void Option_AboveContributorLevel_IsRefused()
    {
        var b = Keep(5, 0, WorkshopPick());

        var r = Take(b, Orders(new FacilityOrder("Workshop", BastionOrder.Craft, "Craft Fine Armor")));

        r.Error.Should().Be("Craft Fine Armor needs level 9.");
    }

    [Fact]
    public void Option_OfAnotherFacility_IsRefused()
    {
        var b = Keep(5, 0, WorkshopPick());

        Take(b, Orders(new FacilityOrder("Workshop", BastionOrder.Research, "Look Up"))).Error.Should().Contain("not an option");
    }

    [Fact]
    public void Craft_Uncommon_CostsFromTable_AndProductLandsWhenDone()
    {
        var b = Keep(5, 0, WorkshopPick());
        b.StoreGold = 500;
        var craft = new FacilityOrder("Workshop", BastionOrder.Craft, "Craft Magic Item", Rarity: "uncommon", ProduceName: "Potion of Healing", ProduceQuantity: 2);

        var first = Take(b, Orders(craft));

        first.Error.Should().BeNull();
        first.Record!.GoldOut.Should().Be(200);
        first.Record.Orders.Single().Days.Should().Be(10);
        first.Updated!.StoreGold.Should().Be(300);
        first.Updated.Stores.Should().BeEmpty("work takes 10 days, turn is 7");
        first.Updated.Layout.Special.Single().BusyUntilDay.Should().Be(10);
        first.Updated.Layout.Pending.Should().ContainSingle().Which.ReadyDay.Should().Be(10);

        // Next turn: still busy for orders, but the work finishes by day 14 and lands in Stores.
        var second = Take(first.Updated, Orders(), number: 2);

        second.Error.Should().BeNull();
        second.Record!.Produced.Should().Equal(new StoreItem("Potion of Healing", 2));
        second.Updated!.Stores.Should().Equal(new StoreItem("Potion of Healing", 2));
        second.Updated.Layout.Pending.Should().BeEmpty();
        second.Updated.Layout.Special.Single().BusyUntilDay.Should().BeNull();
    }

    [Fact]
    public void Craft_WithoutRarity_IsRefused()
    {
        var b = Keep(5, 0, WorkshopPick());

        var r = Take(b, Orders(new FacilityOrder("Workshop", BastionOrder.Craft, "Craft Magic Item")));

        r.Error.Should().Contain("needs a rarity");
    }

    [Fact]
    public void OrderWithNoDays_FinishesThisTurn_AndTradeIncomeIsAdded()
    {
        var b = Keep(5, 0, WorkshopPick());
        b.StoreGold = 50;

        var r = Take(b, Orders(
            new FacilityOrder("Workshop", BastionOrder.Craft, "Brew Potion", ProduceName: "Antitoxin"),
            new FacilityOrder("Workshop", BastionOrder.Trade, "Sell Goods", GoldIn: 80)));

        r.Error.Should().Contain("more than one order", "the same facility can't take two orders");

        var single = Take(b, Orders(new FacilityOrder("Workshop", BastionOrder.Trade, "Sell Goods", TypedGp: 20, GoldIn: 80, ProduceName: "Silk")));
        single.Updated!.StoreGold.Should().Be(110, "50 - 20 spent + 80 earned");
        single.Updated.Stores.Should().Equal(new StoreItem("Silk", 1));
        single.Record!.GoldIn.Should().Be(80);
        single.Record.GoldOut.Should().Be(20);
        single.Updated.Layout.Special.Single().BusyUntilDay.Should().Be(7);
    }

    [Fact]
    public void GoldOut_BeyondStoreGold_IsStillAllowed_AndRecorded()
    {
        var b = Keep(5, 0, WorkshopPick());
        b.StoreGold = 10;

        var r = Take(b, Orders(new FacilityOrder("Workshop", BastionOrder.Craft, "Brew Potion")));

        r.Error.Should().BeNull();
        r.Record!.GoldOut.Should().Be(100);
        r.Updated!.StoreGold.Should().Be(10, "the hero paid, the store gold is untouched");
        r.Record.Lines.Should().ContainSingle(l => l.Contains("paid by the heroes (Stores had 10 GP)"));
    }

    [Fact]
    public void Craft_OfARarityTheOptionDoesNotAllow_IsRefused()
    {
        var b = Keep(5, 0, WorkshopPick());

        var r = Take(b, Orders(new FacilityOrder("Workshop", BastionOrder.Craft, "Craft Magic Item", Rarity: "Rare")));

        r.Error.Should().Be("Workshop can only craft Common or Uncommon items");
        BastionTurns.JoinOr(["A"]).Should().Be("A");
        BastionTurns.JoinOr(["A", "B", "C"]).Should().Be("A, B or C");
    }

    [Fact]
    public void Maintain_RollOf47_GivesThatRowsEvent_AndIgnoresOrders()
    {
        var b = Keep(5, 0, WorkshopPick());

        var r = Take(b, new BastionTurnRequest([new FacilityOrder("Workshop", BastionOrder.Craft, "Brew Potion")], true, 47));

        r.Record!.Event.Should().Be(new EventResult(47, "All is well", "Nothing happens."));
        r.Record.Orders.Should().BeEmpty();
        r.Updated!.Layout.Special.Single().BusyUntilDay.Should().BeNull();
    }

    [Fact]
    public void Maintain_WithoutTypedRoll_UsesTheInjectedRoll()
    {
        var b = Keep(5, 0, WorkshopPick());

        Take(b, new BastionTurnRequest([], true, null), rolled: 77).Record!.Event!.Name.Should().Be("Guest");
    }

    [Fact]
    public void Maintain_RollWithNoMatchingRow_RecordsNoEvent()
    {
        var b = Keep(5, 0, WorkshopPick());
        var gap = Rules with { Events = [new BastionEvent(1, 10, "Rare", "x")] };

        var r = BastionTurns.Resolve(b, PlanOf(b), new BastionTurnRequest([], true, 55), gap, Facilities, _ => 1);

        r.Record!.Event.Should().Be(new EventResult(55, "No event", ""));
    }

    [Fact]
    public void Maintain_StillReleasesReadyPendingWork()
    {
        var b = Keep(5, 0, WorkshopPick(busy: 5));
        b.Layout.Pending.Add(new PendingWork("Workshop", "Sword", 1, 5));

        var r = Take(b, new BastionTurnRequest([], true, 10));

        r.Record!.Produced.Should().Equal(new StoreItem("Sword", 1));
        r.Updated!.Stores.Should().Equal(new StoreItem("Sword", 1));
        r.Updated.Layout.Pending.Should().BeEmpty();
    }

    [Fact]
    public void Order_ForAFacilityPickedTwice_WithoutHero_AsksWhose()
    {
        var b = Keep(5, 0, new SpecialPick("Workshop", 1, FacilitySpace.Roomy), new SpecialPick("Workshop", 2, FacilitySpace.Roomy));

        var r = Take(b, Orders(new FacilityOrder("Workshop", BastionOrder.Craft, "Brew Potion")));

        r.Error.Should().Be("Choose whose Workshop this order is for.");
    }

    [Fact]
    public void OldJson_WithoutTheNewMembers_DeserialisesWithDefaults()
    {
        var record = System.Text.Json.JsonSerializer.Deserialize<BastionTurnRecord>("""{"GoldIn":5,"GoldOut":1,"Lines":["x"]}""")!;
        var layout = System.Text.Json.JsonSerializer.Deserialize<BastionLayout>("""{"Special":[{"Facility":"A","HeroId":null,"Space":"Roomy"}],"Basic":[]}""")!;

        record.GoldIn.Should().Be(5);
        record.Orders.Should().BeEmpty();
        record.Event.Should().BeNull();
        record.Produced.Should().BeEmpty();
        layout.Pending.Should().BeEmpty();
        layout.Special.Single().BusyUntilDay.Should().BeNull();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    [InlineData(-5)]
    public void Maintain_RollOutsideRange_IsRefused(int typed)
    {
        var b = Keep(5, 0, WorkshopPick());

        var r = Take(b, new BastionTurnRequest([], true, typed));

        r.Error.Should().Contain("1 to 100");
        r.Updated.Should().BeNull();
    }
}
