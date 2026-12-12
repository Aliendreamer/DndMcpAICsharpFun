namespace DndMcpAICsharpFun.Domain;

/// <summary>What a player added to or removed from the lists the level-up engine rebuilds (features, proficiencies,
/// languages, spells) by hand on the Sheet tab. The replay applies it after rebuilding, so nothing typed is lost.</summary>
public sealed class HandEditedLists
{
    /// <summary>Features the player added (name and description); a feature is matched by name.</summary>
    public List<CharacterFeature> AddedFeatures { get; set; } = [];

    /// <summary>Names of features the engine grants that the player deleted.</summary>
    public List<string> RemovedFeatures { get; set; } = [];

    /// <summary>Items added to a string list, keyed "Spells", "Armor", "Weapons", "Tools", "Skills" or "Languages".</summary>
    public Dictionary<string, List<string>> Added { get; set; } = [];

    /// <summary>Engine-granted items the player deleted from a string list, same keys as <see cref="Added"/>.</summary>
    public Dictionary<string, List<string>> Removed { get; set; } = [];

    public bool IsEmpty =>
        AddedFeatures.Count == 0 && RemovedFeatures.Count == 0
        && Added.Values.All(v => v.Count == 0) && Removed.Values.All(v => v.Count == 0);
}
