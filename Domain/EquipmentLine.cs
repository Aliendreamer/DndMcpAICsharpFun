namespace DndMcpAICsharpFun.Domain;

/// <summary>One line of a hero's equipment: what it is, how many, whether the hero carries it, and the weight in pounds
/// typed for it (null = none typed).</summary>
/// <param name="Secret">Only the hero's owner and the campaign's DMs see it (and an admin).</param>
public sealed record EquipmentLine(
    string Name, int Quantity = 1, bool Carried = true, decimal? Weight = null, bool Secret = false)
{
    public const int MaxQuantity = 9999;
    public const decimal MaxWeight = 100000;

    public static implicit operator EquipmentLine(string name) => new(name);
}

public static class EquipmentLines
{
    /// <summary>Raises the first carried line of that name without an own weight, else adds one. A line never holds more
    /// than <see cref="EquipmentLine.MaxQuantity"/>. A secret item never joins an open line, nor an open one a secret line.
    /// </summary>
    public static void Add(List<EquipmentLine> lines, string name, int quantity = 1, bool secret = false)
    {
        var item = name.Trim();
        if (item.Length == 0 || quantity < 1) return;
        var more = Math.Min(quantity, EquipmentLine.MaxQuantity);
        var at = lines.FindIndex(l => l.Carried && l.Weight is null && l.Secret == secret
            && string.Equals(l.Name.Trim(), item, StringComparison.OrdinalIgnoreCase));
        if (at < 0) lines.Add(new EquipmentLine(item, more, Secret: secret));
        else lines[at] = lines[at] with { Quantity = Math.Min(lines[at].Quantity + more, EquipmentLine.MaxQuantity) };
    }
}