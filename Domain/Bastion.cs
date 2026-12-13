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
    public int TurnDays { get; set; } = 7;
    public int Day { get; set; }
    public BastionLayout Layout { get; set; } = new();
    public List<StoreItem> Stores { get; set; } = [];
    public int StoreGold { get; set; }
    public List<BastionChange> History { get; set; } = [];
    public DateTime CreatedAt { get; set; }
}

/// <summary>One saved change of the plan, shown on the History tab.</summary>
public sealed record BastionChange(DateTime At, string Summary);

public sealed class BastionLayout
{
    public List<SpecialPick> Special { get; set; } = [];
    public List<BasicPick> Basic { get; set; } = [];
}

/// <summary>A special facility picked by a contributor (<see cref="HeroId"/> null in fun mode).</summary>
public sealed record SpecialPick(string Facility, long? HeroId, string Space)
{
    /// <summary>Day until which the facility is busy with an order; null when idle.</summary>
    public int? BusyUntilDay { get; init; }
}

/// <summary>A basic facility at its current <see cref="Space"/>; <see cref="BuiltAs"/> is the space it was first built at
/// (null = never enlarged), so the price is the add cost plus the enlarge steps.</summary>
public sealed record BasicPick(string Facility, string Space, bool Free, string? BuiltAs = null);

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

/// <summary>What happened on one turn. The turn engine fills and extends this.</summary>
public sealed class BastionTurnRecord
{
    public int GoldIn { get; set; }
    public int GoldOut { get; set; }
    public List<string> Lines { get; set; } = [];
}

public enum LinkResult { Ok, NotFound, WrongEdition, OtherCampaign }
