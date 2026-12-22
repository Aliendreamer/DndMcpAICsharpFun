namespace DndMcpAICsharpFun.Features.Crafting;

/// <summary>
/// Pure, table-driven crafting math (mirrors <see cref="Encounters.EncounterMath"/>): no I/O, no DI,
/// so it can be unit-tested against the published rules. Nonmagical crafting uses the XGE downtime
/// formula (materials = half market value; workweeks = market value / 50, workweek = 5 days).
/// Magic-item crafting is the XGE "Magic Item Crafting Time and Cost" table.
/// </summary>
public static class CraftingMath
{
    /// <summary>
    /// XGE nonmagical downtime crafting. Materials cost half the item's market value; total workweeks
    /// are the market value divided by 50, split evenly across crafters; a workweek is 5 days.
    /// </summary>
    public static NonmagicalCraft CraftNonmagical(int marketValueGp, int crafters = 1)
    {
        if (marketValueGp <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(marketValueGp), marketValueGp,
                "Market value must be positive.");
        }

        var effectiveCrafters = Math.Max(1, crafters);
        var materials = marketValueGp / 2;
        var totalWorkweeks = marketValueGp / 50.0;
        var perCrafter = totalWorkweeks / effectiveCrafters;
        var days = (int)Math.Ceiling(perCrafter * 5);
        return new NonmagicalCraft(materials, totalWorkweeks, perCrafter, days);
    }

    /// <summary>
    /// XGE "Magic Item Crafting Time and Cost" table (workweeks, gold). Values are the published XGE
    /// table; the table cells do not survive Marker's PDF table rendering, so they are encoded here and
    /// cited to XGE — the same precedent as EncounterMath's DMG tables.
    /// </summary>
    public static MagicItemCraft CraftMagicItem(Rarity rarity)
    {
        var (workweeks, gold) = rarity switch
        {
            Rarity.Common => (1, 50),
            Rarity.Uncommon => (2, 200),
            Rarity.Rare => (10, 2000),
            Rarity.VeryRare => (25, 20000),
            Rarity.Legendary => (50, 100000),
            _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Unknown rarity.")
        };
        return new MagicItemCraft(rarity, workweeks, gold);
    }

    /// <summary>
    /// PHB 2024 "Crafting Equipment" (p.232): raw materials are half the purchase cost (round down); days =
    /// purchase cost in GP / 10 (round a fraction up), divided by the number of characters working on it.
    /// Normally only one other character can assist, so crafters are capped at 2 (the DM may allow more).
    /// </summary>
    public static NonmagicalCraft2024 CraftNonmagical2024(int purchaseCostGp, int crafters = 1)
    {
        if (purchaseCostGp <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(purchaseCostGp), purchaseCostGp,
                "Purchase cost must be positive.");
        }

        var effectiveCrafters = Math.Clamp(crafters, 1, 2);
        var totalDays = purchaseCostGp / 10 + (purchaseCostGp % 10 > 0 ? 1 : 0); // no "+ 9": that overflows
        var days = (totalDays + effectiveCrafters - 1) / effectiveCrafters;
        return new NonmagicalCraft2024(purchaseCostGp / 2, days, effectiveCrafters);
    }

    /// <summary>
    /// DMG 2024 "Magic Item Crafting Time and Cost" table (p.221): days and raw-material GP by rarity
    /// (halved for a consumable other than a Spell Scroll; not applied here).
    /// </summary>
    public static MagicItemCraft2024 CraftMagicItem2024(Rarity rarity)
    {
        var (days, gold) = rarity switch
        {
            Rarity.Common => (5, 50),
            Rarity.Uncommon => (10, 200),
            Rarity.Rare => (50, 2000),
            Rarity.VeryRare => (125, 20000),
            Rarity.Legendary => (250, 100000),
            _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Unknown rarity.")
        };
        return new MagicItemCraft2024(rarity, days, gold);
    }
}