namespace DndMcpAICsharpFun.Domain;

/// <summary>A fight the DMs of a Cosmere campaign have prepared; it can be started more than once. Only they read it.</summary>
public sealed class CosmereEncounter
{
    public long Id { get; set; }
    public long CampaignId { get; set; }
    public string Name { get; set; } = "";
    public List<EncounterFoe> Foes { get; set; } = [];
    public DateTime UpdatedAt { get; set; }
}

/// <param name="Record">The stat block's record in the books.</param>
/// <param name="Name">Its name when it was picked: for a DM who may not see the book, and for a record that is gone.</param>
public sealed record EncounterFoe(string Record, string Name, int Count);