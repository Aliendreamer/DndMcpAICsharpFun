using DndMcpAICsharpFun.Features.Bastions;

namespace DndMcpAICsharpFun.Domain;

/// <summary>
/// A 2024 DMG Bastion: its own record owned by a user (like heroes), optionally tied to one campaign.
/// Facilities and Stores persist as JSON columns; linked heroes live in <see cref="BastionHero"/> rows.
/// </summary>
public sealed class Bastion
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string Name { get; set; } = "";
    public long? CampaignId { get; set; }

    /// <summary>Level used for slots and qualification when the Bastion is not driven by linked heroes.</summary>
    public int FunLevel { get; set; }
    public FocusTicks FunTicks { get; set; } = new();
    /// <summary>Days from one turn to the next. In a campaign only its Owner and Co-DMs change it.</summary>
    public int TurnDays { get; set; } = DefaultTurnDays;

    /// <summary>The book: a turn occurs every 7 days of in-game time.</summary>
    public const int DefaultTurnDays = 7;
    public int Day { get; set; }
    /// <summary>The campaign's day the last turn was counted for; a turn is due <see cref="TurnDays"/> after it.</summary>
    public int LastTurnDay { get; set; } = 1;
    public BastionLayout Layout { get; set; } = new();
    public List<StoreItem> Stores { get; set; } = [];
    public int StoreGold { get; set; }
    public List<BastionChange> History { get; set; } = [];
    public DateTime CreatedAt { get; set; }

    /// <summary>The row's version (PostgreSQL xmin): changes on every write, so a page holding an older one is stale.</summary>
    public uint Version { get; set; }
}

/// <summary>One saved change of the plan, shown on the History tab.</summary>
public sealed record BastionChange(DateTime At, string Summary);

public sealed class BastionLayout
{
    public List<SpecialPick> Special { get; set; } = [];
    public List<BasicPick> Basic { get; set; } = [];

    /// <summary>Multi-turn work whose product reaches the Stores on <see cref="PendingWork.ReadyDay"/>.</summary>
    public List<PendingWork> Pending { get; set; } = [];
}

/// <summary>Work in progress at a facility: the item lands in Stores on the turn whose day reaches <see cref="ReadyDay"/>.</summary>
public sealed record PendingWork(string Facility, string ProduceName, int Quantity, int ReadyDay);

/// <summary>A special facility picked by a contributor (<see cref="HeroId"/> null in fun mode).</summary>
public sealed record SpecialPick(string Facility, long? HeroId, FacilitySpace Space)
{
    /// <summary>Day until which the facility is busy with an order; null when idle.</summary>
    public int? BusyUntilDay { get; init; }
}

/// <summary>A basic facility at its current <see cref="Space"/>; <see cref="BuiltAs"/> is the space it was first built at
/// (null = never enlarged), so the price is the add cost plus the enlarge steps.</summary>
public sealed record BasicPick(string Facility, FacilitySpace Space, bool Free, FacilitySpace? BuiltAs = null);

public sealed record StoreItem(string Name, int Quantity);

public sealed record FocusTicks(
    bool Arcane = false, bool Holy = false, bool Druid = false, bool Tool = false,
    bool Any = false, bool Expertise = false, bool FightingStyle = false);

/// <summary>Link between a Bastion and a contributing hero.</summary>
public sealed record BastionHero(long BastionId, long HeroId);

public sealed class BastionTurn
{
    public long Id { get; set; }
    public long BastionId { get; set; }
    public int Number { get; set; }
    public int Day { get; set; }
    public BastionTurnRecord Record { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

/// <summary>What happened on one turn. Members added after the first version are optional in saved JSON.</summary>
public sealed class BastionTurnRecord
{
    public int Number { get; set; }
    public int Day { get; set; }
    public List<OrderResult> Orders { get; set; } = [];
    public EventResult? Event { get; set; }
    public int GoldIn { get; set; }
    public int GoldOut { get; set; }

    /// <summary>Items that reached the Stores this turn (finished orders and released pending work).</summary>
    public List<StoreItem> Produced { get; set; } = [];
    public List<string> Lines { get; set; } = [];
}

/// <summary>One order taken on a turn. <see cref="ReadyDay"/> is the day the work finishes.</summary>
public sealed record OrderResult(
    string Facility, BastionOrder Order, string Option, int Gp, int? Days, string? ProduceName, int ProduceQuantity,
    int GoldIn, int ReadyDay, long? HeroId = null);

/// <summary>The Bastion event rolled on a Maintain turn.</summary>
public sealed record EventResult(int Roll, string Name, string Text);

public enum LinkResult { Ok, NotFound, WrongEdition, OtherCampaign, Stale, Frozen, NoBastions }