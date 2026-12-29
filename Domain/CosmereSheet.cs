using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<CosmereAttribute>))]
public enum CosmereAttribute { Strength, Speed, Intellect, Willpower, Awareness, Presence }

/// <summary>What the sheet works out. The names are kept in saved sheets, so none is ever renamed.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CosmereNumber>))]
public enum CosmereNumber
{
    Health, Focus, Investiture, PhysicalDefense, CognitiveDefense, SpiritualDefense, Deflect,
    Movement, Senses, RecoveryDie, Lifting, Carrying,
}

[JsonConverter(typeof(JsonStringEnumConverter<ExpertiseKind>))]
public enum ExpertiseKind { Cultural, Utility, Weapon, Armor, Specialist }

public sealed record CosmereExpertise(ExpertiseKind Kind, string Name);

/// <param name="Id">The talent's record.</param>
/// <param name="Level">The level it was taken at.</param>
/// <param name="Expertises">The expertises the talent let the player choose.</param>
/// <param name="AgreedByGm">The player ticked that the GM agrees to a condition the app can't judge.</param>
public sealed record TakenTalent(
    string Id, int Level, IReadOnlyList<CosmereExpertise>? Expertises = null, bool AgreedByGm = false);

/// <summary>A power the hero chose, or finished the goal of.</summary>
/// <param name="Name">The name of the power's talent tree.</param>
/// <param name="Full">Its goal is reached: the whole power, and its talents can be chosen.</param>
public sealed record CosmerePower(string Name, bool Full = false);

/// <param name="Marks">Progress, 0 to <see cref="Reached"/>.</param>
public sealed record CosmereGoal(string Text, int Marks)
{
    public const int Reached = 3;
}

/// <param name="RecordId">The book's entry; null for an item of the player's own words.</param>
/// <param name="Secret">Only the hero's owner, the campaign's Owner and Co-DMs and admins see it.</param>
public sealed record CosmereItem(
    string Name, int Quantity = 1, bool Carried = true, bool Worn = false, string? RecordId = null, bool Secret = false);

/// <summary>
/// The choices of a Cosmere hero. What follows from them is worked out from the books at every read
/// (<c>CosmereSheetRules</c>), so a corrected book corrects every hero.
/// </summary>
public sealed record CosmereSheet
{
    /// <summary>The stored version is broken and this is an empty one in its place: it is never saved.</summary>
    [JsonIgnore]
    public bool Unreadable { get; init; }

    /// <summary>Read for someone who may not see its secret items, so they are missing: it is never saved.</summary>
    [JsonIgnore]
    public bool Filtered { get; init; }

    public int Level { get; init; } = 1;

    /// <summary>The ancestry's record.</summary>
    public string Ancestry { get; init; } = "";

    /// <summary>The name of the path the hero started with.</summary>
    public string StartingPath { get; init; } = "";

    /// <summary>The points put into each attribute, without what a talent or a form adds.</summary>
    public IReadOnlyDictionary<CosmereAttribute, int> Attributes { get; init; } = new Dictionary<CosmereAttribute, int>();

    /// <summary>The ranks put into each skill, the starting path's free one included, without what a talent adds.</summary>
    public IReadOnlyDictionary<string, int> SkillRanks { get; init; } = new Dictionary<string, int>();

    public IReadOnlyList<TakenTalent> Talents { get; init; } = [];

    /// <summary>The expertises chosen when the hero was made or for its Intellect; a talent's own are with the talent.</summary>
    public IReadOnlyList<CosmereExpertise> Expertises { get; init; } = [];

    /// <summary>The skills that count one rank more, and the expertises that go with them, by a talent that lets them be
    /// chosen anew.</summary>
    public IReadOnlyList<string> StudiedSkills { get; init; } = [];
    public IReadOnlyList<CosmereExpertise> StudiedExpertises { get; init; } = [];

    /// <summary>The record of the form the hero is in; null when its ancestry has none.</summary>
    public string? Form { get; init; }

    /// <summary>What the ancestry let the hero choose at the start, by the ids of the rules list.</summary>
    public IReadOnlyList<string> Gifts { get; init; } = [];

    /// <summary>The record of the starting kit; one of them gives an expertise more.</summary>
    public string? Kit { get; init; }

    /// <summary>The powers chosen for a talent that gives some; of one that gives all, those whose goal is reached.</summary>
    public IReadOnlyList<CosmerePower> Powers { get; init; } = [];

    /// <summary>The records of the talents the player wants later, the most wanted first.</summary>
    public IReadOnlyList<string> Marked { get; init; } = [];

    /// <summary>How many Ideals the hero has spoken.</summary>
    public int Ideals { get; init; }

    public string Purpose { get; init; } = "";
    public string Obstacle { get; init; } = "";
    public IReadOnlyList<CosmereGoal> Goals { get; init; } = [];
    public string Connections { get; init; } = "";
    public string Notes { get; init; } = "";
    public IReadOnlyList<CosmereItem> Equipment { get; init; } = [];

    /// <summary>What was added to or taken from a number by hand.</summary>
    public IReadOnlyDictionary<CosmereNumber, int> Adjustments { get; init; } = new Dictionary<CosmereNumber, int>();
}