namespace DndMcpAICsharpFun.Domain;

/// <summary>A curated, community-popular character build (multiclass recipe) with a level-by-level progression.</summary>
public sealed class PopularBuild
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string Edition { get; set; } = "";
    public List<string> Classes { get; set; } = [];
    public List<string> Tags { get; set; } = [];

    /// <summary>Ability abbreviations (STR, DEX, CON, INT, WIS, CHA), most important first, 1 to 6, no duplicates; the
    /// standard array is placed by it when a hero is made from the build. Null or empty means no order.</summary>
    public List<string>? AbilityOrder { get; set; }
    public string Summary { get; set; } = "";
    public string HowItWorks { get; set; } = "";
    public string SourceTitle { get; set; } = "";
    public string SourceUrl { get; set; } = "";
    public List<ProgressionStep> Progression { get; set; } = [];
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

/// <summary>One row of a build's progression: at character <paramref name="Level"/> take <paramref name="Class"/> level <paramref name="ClassLevel"/>.</summary>
public sealed record ProgressionStep(int Level, string Class, int ClassLevel, string Gains,
    IReadOnlyList<string>? Subclasses = null, IReadOnlyList<string>? Feats = null);