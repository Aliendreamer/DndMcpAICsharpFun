namespace DndMcpAICsharpFun.Domain;

/// <summary>What one copy of a charged item has used: the spent charges, and whether the last one destroyed or spoiled it.
/// </summary>
public sealed record CopyCharges(int Spent = 0, bool Gone = false);

/// <summary>
/// The used charges of a hero's copies of one item: by name (ignoring case) and by whether the item is secret.
/// <see cref="Copies"/> is positional, the first is copy 1. An entry there is holds one place for each copy of the sheet;
/// an item with every copy full has no entry.
/// </summary>
public sealed record ItemChargeState(string Name, bool Secret, List<CopyCharges> Copies);