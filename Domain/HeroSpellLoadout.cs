namespace DndMcpAICsharpFun.Domain;

/// <summary>A named set of a hero's spells (a prepared list). At most one loadout per hero is active; switching never
/// creates a hero snapshot.</summary>
public sealed class HeroSpellLoadout
{
    public long Id { get; set; }
    public long HeroId { get; set; }
    public string Name { get; set; } = "";
    public List<string> Spells { get; set; } = [];
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
