namespace DndMcpAICsharpFun.Domain;

/// <summary>What a D&amp;D campaign is played by. <paramref name="Books"/> are <c>BookCatalog</c> keys.</summary>
public sealed record DndRules(DndVersion Edition, IReadOnlyList<string> Books, bool UsesBastions, bool UsesEncumbrance);

/// <summary>What a Cosmere campaign is played by. <paramref name="Books"/> are slugs of registered Cosmere books, and
/// <paramref name="Era"/> is null for a world without eras.</summary>
public sealed record CosmereRules(CosmereWorld World, int? Era, IReadOnlyList<string> Books);

/// <summary>The rules of a campaign, which its game decides: code that needs one game's asks for that case.</summary>
public readonly union CampaignRules(DndRules, CosmereRules);