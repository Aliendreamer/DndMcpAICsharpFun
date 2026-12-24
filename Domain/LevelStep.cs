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

    /// <summary>Background and species grants, filled from the corpus at creation and seeded into the sheet by replay.</summary>
    public List<string> Skills { get; set; } = [];
    public List<string> Languages { get; set; } = [];
    public List<string> Tools { get; set; } = [];
    public List<CharacterFeature> Features { get; set; } = [];
    public bool CustomOrigin { get; set; }

    /// <summary>Walking speed of the species (subrace), 0 = not recorded (30 is used).</summary>
    public int Speed { get; set; }
}

/// <summary>One level taken. Choice keys: subclass, asi, fightingStyle, expertise, invocations, metamagic,
/// maneuvers, skills, cantrips, spells, swapOut, swapIn, epicBoon.</summary>
public sealed class LevelStep
{
    public int Level { get; set; }
    public string Class { get; set; } = "";
    public int ClassLevel { get; set; }
    public Dictionary<string, string> Choices { get; set; } = new();

    /// <summary>The hit die roll of this level (1 to the die size); null = the fixed average. Level 1 of a hero is
    /// always the full die and ignores it.</summary>
    public int? HpRoll { get; set; }

    /// <summary>What the app rolled for this level. It stays while the fixed value is used, so going back to the roll never
    /// rolls again.</summary>
    public int? HpRolled { get; set; }

    /// <summary>The hit die part this level gave (fixed value or roll, before Constitution); written by every replay.</summary>
    public int HpGain { get; set; }
}
