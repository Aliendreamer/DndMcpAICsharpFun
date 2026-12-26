namespace DndMcpAICsharpFun.Domain;

/// <summary>A bonus a Bastion gave a hero. Whether it has ended is worked out from the campaign's day and never stored.</summary>
/// <param name="Key">The bonus of the book list; a hero has each key at most once.</param>
/// <param name="Level">The giver's level when it was given.</param>
public sealed record Boon(string Key, int FromDay, int? UntilDay, int? UsesLeft, int Level, IReadOnlyList<string> Picks);