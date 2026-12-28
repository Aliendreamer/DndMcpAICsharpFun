namespace DndMcpAICsharpFun.Domain;

/// <summary>
/// A table's campaign. Two properties govern retrieval scope and are deliberately SEPARATE concerns:
/// <see cref="Edition"/> is the RULES CANON (which grappling rule?), while <see cref="AllowedBookKeys"/>
/// is AVAILABILITY (is Ravnica in play?). Collapsing them breaks the common case — a 2024 table playing
/// in a 2014-era setting needs a 2024 edition and 2014-canon books at once, and thirteen of the sixteen
/// books in the corpus will never get a 2024 equivalent.
/// </summary>
public sealed record Campaign(
    long Id,
    long UserId,
    string Name,
    string Description,
    DateTime CreatedAt,
    string? Setting = null,
    DndVersion? Edition = DndVersion.Edition2014,
    IReadOnlyList<string>? AllowedBookKeys = null)
{
    /// <summary>The game it is played in; the database refuses a change. A Cosmere campaign has no <see cref="Edition"/>.</summary>
    public GameSystem Game { get; init; } = GameSystem.Dnd;

    /// <summary>The world of a Cosmere campaign; a D&amp;D campaign has none.</summary>
    public CosmereWorld? World { get; init; }

    /// <summary>The era of a Cosmere campaign whose world has eras.</summary>
    public int? Era { get; init; }

    /// <summary>The books of a Cosmere campaign, by slug.</summary>
    public IReadOnlyList<string> CosmereBookSlugs { get; init; } = [];

    /// <summary>The edition where only a D&amp;D campaign can stand; any other game is a mistake in the code.</summary>
    public DndVersion DndEdition => Edition ?? throw new InvalidOperationException($"Campaign {Id} is no D&D campaign.");

    /// <summary>The columns above as the rules of the campaign's game.</summary>
    public CampaignRules Rules => Game switch
    {
        GameSystem.Dnd when Edition is { } edition => new DndRules(edition, AllowedBookKeys, UsesBastions, UsesEncumbrance),
        GameSystem.Cosmere when World is { } world => new CosmereRules(world, Era, CosmereBookSlugs),
        _ => throw new InvalidOperationException($"Campaign {Id} has no rules for its game {Game}."),
    };

    /// <summary>
    /// The source books available to this campaign, as <c>BookCatalog</c> KEYS — never display names,
    /// which are the fragile identifier this codebase has already been burned by (a display-name
    /// mismatch silently matched zero blocks). Keys are validated against the catalog on write, so an
    /// unknown entry fails loud instead of matching nothing. Empty means no books are in scope.
    /// </summary>
    public IReadOnlyList<string> AllowedBookKeys { get; init; } = AllowedBookKeys ?? [];

    /// <summary>The table plays with 2024 Bastions (only meaningful for a 2024 campaign).</summary>
    public bool UsesBastions { get; init; }

    /// <summary>The table plays with the variant Encumbrance (only meaningful for a 2014 campaign).</summary>
    public bool UsesEncumbrance { get; init; }

    /// <summary>Anyone signed in may read the party, heroes, Bastions and Everyone notes without joining.</summary>
    public bool IsPublic { get; init; }

    /// <summary>The campaign's day, from 1. Only <c>app_campaign_move_day</c> moves it.</summary>
    public int Day { get; init; } = 1;

    /// <summary>Set when the Owner archives the campaign; an archived campaign is read-only.</summary>
    public DateTime? ArchivedAt { get; init; }
}

public sealed record CampaignSummary(long Id, long UserId, string Name, string Description, DateTime CreatedAt, int HeroCount);