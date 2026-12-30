namespace DndMcpAICsharpFun.Domain;

public sealed record Hero(long Id, long? CampaignId, string Name, DateTime CreatedAt)
{
    /// <summary>Owner of the hero (campaign-less practice heroes have no campaign to derive it from).</summary>
    public long UserId { get; init; }

    /// <summary>The game the hero is made for; it never changes. Reads of <c>AppDbContext.Heroes</c> give D&amp;D's only.</summary>
    public GameSystem Game { get; init; }

    /// <summary>The world, and in a world with eras the era, a Cosmere hero is made for; its campaign has the same.</summary>
    public CosmereWorld? World { get; init; }
    public int? Era { get; init; }

    /// <summary>Edition of a practice hero (no campaign); null while the hero belongs to a campaign.</summary>
    public DndVersion? PracticeEdition { get; init; }

    /// <summary>Active, former or dead. The database changes it through checked functions only.</summary>
    public HeroStanding Standing { get; init; }

    /// <summary>The curated build this hero follows; null when none (cleared if the build is deleted).</summary>
    public int? BuildId { get; init; }

    /// <summary>Latest snapshot, populated by the repository as a projection (not a mapped column).</summary>
    public HeroSnapshot? LatestSnapshot { get; set; }

    /// <summary>What the hero has used up now (not mapped either); filled wherever <see cref="LatestSnapshot"/> is.</summary>
    public HeroState? State { get; set; }
}

public sealed record HeroSnapshot(long Id, long HeroId, int SessionNumber, string SessionLabel, int Level, DateTime CreatedAt, CharacterSheet Sheet);

public sealed record HeroSnapshotMeta(long Id, long HeroId, int SessionNumber, string SessionLabel, int Level, DateTime CreatedAt);

public sealed record HeroWithCampaign(Hero Hero, string? CampaignName, DndVersion? Edition = null);