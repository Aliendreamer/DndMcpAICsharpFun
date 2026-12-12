namespace DndMcpAICsharpFun.Domain;

public sealed record AbilityScores(int Str, int Dex, int Con, int Int, int Wis, int Cha);

public sealed class HeroOrigin
{
    public string Species { get; set; } = "";
    public string Background { get; set; } = "";

    /// <summary>"array", "pointbuy" or "manual".</summary>
    public string ScoreMethod { get; set; } = "array";

    /// <summary>Origin ability increases keyed by "STR", "DEX", "CON", "INT", "WIS", "CHA".</summary>
    public Dictionary<string, int> Increases { get; set; } = new();

    public string? OriginFeat { get; set; }
    public bool CustomOrigin { get; set; }
}

/// <summary>One level taken. Choice keys: subclass, asi, fightingStyle, expertise, invocations, metamagic,
/// maneuvers, skills, cantrips, spells, swapOut, swapIn, epicBoon.</summary>
public sealed class LevelStep
{
    public int Level { get; set; }
    public string Class { get; set; } = "";
    public int ClassLevel { get; set; }
    public Dictionary<string, string> Choices { get; set; } = new();
}
