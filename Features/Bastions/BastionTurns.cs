using System.Globalization;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Bastions;

/// <summary>One order given to a special facility on a turn. <c>Option</c> names the option of the book's order;
/// <c>TypedGp</c> is the price the user types when the book gives none; <c>Rarity</c> is needed for options priced from
/// the Magic Item Crafting table; <c>ProduceName</c>/<c>ProduceQuantity</c> name what reaches the Stores when the work
/// is done; <c>GoldIn</c> is typed income of an order that earns money; <c>HeroId</c> tells apart facilities of the same
/// name picked by different contributors.</summary>
public sealed record FacilityOrder(
    string Facility, BastionOrder Order, string Option, int? TypedGp = null, string? Rarity = null,
    string? ProduceName = null, int ProduceQuantity = 1, int? GoldIn = null, long? HeroId = null);

/// <summary>A turn the user asks for: orders, or Maintain (which ignores the orders and rolls a Bastion event;
/// <c>EventRoll</c> null = roll for me).</summary>
public sealed record BastionTurnRequest(
    IReadOnlyList<FacilityOrder> Orders, bool Maintain, int? EventRoll, IReadOnlyList<BonusChoice>? Bonuses = null);

/// <summary>The outcome of <see cref="BastionTurns.Resolve"/>: the turn record and the Bastion's new state, or an error
/// (then nothing changed).</summary>
public sealed record TurnResult(BastionTurnRecord? Record, Bastion? Updated, string? Error);

/// <summary>Pure turn resolution: validates the orders, prices them from the book data, releases finished work and
/// advances the day. No database, no clock; the roll is injected.</summary>
public static class BastionTurns
{
    public const string CraftingTable = "Magic Item Crafting";

    public static TurnResult Resolve(
        Bastion bastion,
        BastionPlan plan,
        BastionTurnRequest request,
        BastionRules rules,
        IReadOnlyList<FacilityData> facilities,
        Func<int, int> roll,
        int number = 1)
    {
        var newDay = bastion.Day + bastion.TurnDays;
        var record = new BastionTurnRecord { Number = number, Day = newDay };
        var accepted = new List<(int Index, OrderResult Result)>();

        if (request.Maintain)
        {
            if (request.EventRoll is < 1 or > 100)
                return Fail("The event roll must be a number from 1 to 100.");
            var rolled = request.EventRoll ?? roll(100);
            var row = rules.Events.FirstOrDefault(e => rolled >= e.From && rolled <= e.To);
            record.Event = row is null
                ? new EventResult(rolled, "No event", "")
                : new EventResult(rolled, row.Name, row.Text);
            record.Lines.Add(row is null ? $"Maintain: rolled {rolled}, no event." : $"Maintain: rolled {rolled}, {row.Name}.");
        }
        else
        {
            var used = new HashSet<int>();
            foreach (var o in request.Orders)
            {
                var (result, index, error) = Validate(bastion, plan, o, rules, facilities, newDay);
                if (error is not null) return Fail(error);
                if (!used.Add(index)) return Fail($"{o.Facility} is given more than one order this turn.");
                accepted.Add((index, result!));
            }
        }

        // Everything is valid: apply.
        var special = bastion.Layout.Special.ToList();
        var pending = bastion.Layout.Pending.ToList();
        var stores = bastion.Stores.ToList();

        foreach (var p in pending.Where(p => p.ReadyDay <= newDay).ToList())
        {
            AddStore(stores, p.ProduceName, p.Quantity);
            record.Produced.Add(new StoreItem(p.ProduceName, p.Quantity));
            record.Lines.Add($"{p.Facility}: finished {p.Quantity} x {p.ProduceName}.");
            pending.Remove(p);
        }
        for (var i = 0; i < special.Count; i++)
        {
            if (special[i].BusyUntilDay is { } busy && busy <= newDay)
                special[i] = special[i] with { BusyUntilDay = null };
        }

        // Each order is paid from the Stores' gold while it lasts, in the order given; the heroes pay what the Stores
        // can't cover (the log line says so).
        var gold = bastion.StoreGold;
        foreach (var (index, r) in accepted)
        {
            var done = r.ReadyDay <= newDay;
            var paidBy = "";
            if (gold >= r.Gp) gold -= r.Gp;
            else paidBy = $" - paid by the heroes (Stores had {N(gold)} GP)";
            special[index] = special[index] with { BusyUntilDay = done ? newDay : r.ReadyDay };
            if (r.ProduceName is not null)
            {
                if (done)
                {
                    AddStore(stores, r.ProduceName, r.ProduceQuantity);
                    record.Produced.Add(new StoreItem(r.ProduceName, r.ProduceQuantity));
                }
                else
                {
                    pending.Add(new PendingWork(r.Facility, r.ProduceName, r.ProduceQuantity, r.ReadyDay));
                }
            }
            record.Orders.Add(r);
            record.GoldOut += r.Gp;
            record.GoldIn += r.GoldIn;
            record.Lines.Add(
                $"{r.Facility}: {r.Option} ({N(r.Gp)} GP, " +
                (done ? "done this turn" : $"ready on Bastion day {r.ReadyDay}") + ")" + paidBy);
        }

        gold += record.GoldIn;

        var updated = BastionContext.Clone(bastion);
        updated.Day = newDay;
        updated.Layout = new BastionLayout { Special = special, Basic = [.. bastion.Layout.Basic], Pending = pending };
        updated.Stores = stores;
        updated.StoreGold = gold;
        return new TurnResult(record, updated, null);

        static TurnResult Fail(string error) => new(null, null, error);
    }

    /// <summary>The day the work of an order given on this turn is done: the turn's own day for one without days.
    /// </summary>
    public static int ReadyDay(Bastion bastion, OrderOption option, string? rarity, BastionRules rules)
    {
        var days = CraftingTable.Equals(option.CostFrom, StringComparison.OrdinalIgnoreCase)
            ? rules.Crafting.FirstOrDefault(c => Rarity.Same(c.Key, rarity ?? "")).Value?.Days
            : option.Days;
        return days is > 0 ? bastion.Day + days.Value : bastion.Day + bastion.TurnDays;
    }

    private static (OrderResult? Result, int Index, string? Error) Validate(
        Bastion bastion, BastionPlan plan, FacilityOrder o, BastionRules rules,
        IReadOnlyList<FacilityData> facilities, int newDay)
    {
        if (o.HeroId is null
            && bastion.Layout.Special.Count(p => p.Facility.Equals(o.Facility, StringComparison.OrdinalIgnoreCase)) > 1)
            return Err($"Choose whose {o.Facility} this order is for.");
        var index = bastion.Layout.Special.FindIndex(p =>
            p.Facility.Equals(o.Facility, StringComparison.OrdinalIgnoreCase) && (o.HeroId is null || p.HeroId == o.HeroId));
        if (index < 0)
            return Err($"{o.Facility} is not a special facility of this Bastion.");
        var pick = bastion.Layout.Special[index];

        var status = plan.Picks.FirstOrDefault(s =>
            s.Special && s.Facility.Equals(pick.Facility, StringComparison.OrdinalIgnoreCase) && s.HeroId == pick.HeroId);
        if (status is { Unqualified: true })
            return Err($"{pick.Facility} cannot take orders: {status.Reason}");
        if (pick.BusyUntilDay is { } busy && busy > bastion.Day)
            return Err($"{pick.Facility} is busy until day {busy}.");

        var data = facilities.FirstOrDefault(f => f.Name.Equals(pick.Facility, StringComparison.OrdinalIgnoreCase));
        if (data is null)
            return Err($"{pick.Facility} is not in the book data.");
        var option = data.Options.FirstOrDefault(x =>
            x.Name.Equals(o.Option, StringComparison.OrdinalIgnoreCase) && x.Order == o.Order);
        if (option is null)
            return Err($"{o.Option} is not an option of {pick.Facility}.");

        var level = plan.Slots.FirstOrDefault(s => s.HeroId == pick.HeroId)?.Level ?? 0;
        if (option.MinLevel is { } min && min > level)
            return Err($"{option.Name} needs level {min}.");

        int gp;
        int? days = option.Days;
        if (CraftingTable.Equals(option.CostFrom, StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(o.Rarity))
                return Err($"{option.Name} needs a rarity (the Magic Item Crafting table sets its price).");
            var crafting = rules.Crafting.FirstOrDefault(c => Rarity.Same(c.Key, o.Rarity));
            if (crafting.Key is null)
                return Err($"No crafting price for rarity {o.Rarity} in the data.");
            if (option.Rarities is { Count: > 0 } allowed && !allowed.Any(a => Rarity.Same(a, crafting.Key)))
                return Err($"{pick.Facility} can only craft {JoinOr(allowed)} items");
            gp = crafting.Value.Gp;
            days = crafting.Value.Days;
        }
        else
        {
            gp = option.CostGp ?? o.TypedGp ?? 0;
        }

        if (gp < 0 || o.GoldIn is < 0 || o.ProduceQuantity < 1)
            return Err("Gold and quantity can't be negative.");
        if (o.ProduceName is { } pn && string.IsNullOrWhiteSpace(pn))
            o = o with { ProduceName = null };

        var ready = ReadyDay(bastion, option, o.Rarity, rules);
        var result = new OrderResult(
            pick.Facility, option.Order, option.Name, gp, days, o.ProduceName?.Trim(), o.ProduceQuantity,
            o.GoldIn ?? 0, ready, pick.HeroId);
        return (result, index, null);

        static (OrderResult?, int, string?) Err(string e) => (null, -1, e);
    }

    private static void AddStore(List<StoreItem> stores, string name, int quantity)
    {
        var i = stores.FindIndex(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (i < 0) stores.Add(new StoreItem(name, quantity));
        else stores[i] = stores[i] with { Quantity = stores[i].Quantity + quantity };
    }

    /// <summary>"Common", "Common or Uncommon", "A, B or C".</summary>
    public static string JoinOr(IReadOnlyList<string> items) =>
        items.Count <= 1 ? string.Concat(items) : string.Join(", ", items.Take(items.Count - 1)) + " or " + items[^1];

    private static string N(int value) => value.ToString("N0", CultureInfo.InvariantCulture);
}