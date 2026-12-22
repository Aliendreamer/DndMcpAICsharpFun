using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Crafting;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

public sealed class CraftingTool : ICompanionTool
{
    public const string Name = "calculate_crafting";

    public const string Description = "Calculate the EXACT time and cost to CRAFT an item. For a NONMAGICAL item pass its " +
        "marketValue (gold) and optionally crafters; for a MAGIC item pass its rarity (common/uncommon/" +
        "rare/very rare/legendary). Supply exactly ONE of marketValue or rarity. If you don't know the " +
        "item's price or rarity, look it up with search_entities FIRST. Returns deterministic numbers " +
        "(materials/gold cost, workweeks, days) and a rule citation — report these numbers and the " +
        "citation EXACTLY as returned; never re-derive the arithmetic or invent numbers. Not tied to any " +
        "campaign or character.";

    public AIFunction Create(CompanionToolContext ctx) => AIFunctionFactory.Create(
        (int? marketValue = null, string? rarity = null, int? crafters = null) =>
            Invoke(ctx, marketValue, rarity, crafters),
        name: Name,
        description: Description);

    public object Invoke(CompanionToolContext ctx, int? marketValue, string? rarity, int? crafters)
    {
        var hasValue = marketValue.HasValue;
        var hasRarity = !string.IsNullOrWhiteSpace(rarity);
        if (hasValue == hasRarity)
        {
            return new { error = "Supply exactly ONE of marketValue (nonmagical item) or rarity (magic item)." };
        }

        if (hasValue)
        {
            if (marketValue!.Value <= 0)
            {
                return new { error = "marketValue must be a positive gold amount." };
            }
            if (ctx.Edition == DndVersion.Edition2024)
            {
                var n24 = CraftingMath.CraftNonmagical2024(marketValue.Value, crafters ?? 1);
                const string nonmagical24Citation = "Player's Handbook (2024) — Crafting Nonmagical Items";
                if ((crafters ?? 1) > 2)
                {
                    return new
                    {
                        kind = "nonmagical",
                        materialsGp = n24.MaterialsGp,
                        days = n24.Days,
                        crafters = n24.Crafters,
                        citation = nonmagical24Citation,
                        note = "Normally only one other character can assist (PHB 2024); the DM may allow more."
                    };
                }
                return new
                {
                    kind = "nonmagical",
                    materialsGp = n24.MaterialsGp,
                    days = n24.Days,
                    crafters = n24.Crafters,
                    citation = nonmagical24Citation
                };
            }
            var n = CraftingMath.CraftNonmagical(marketValue.Value, crafters ?? 1);
            return new
            {
                kind = "nonmagical",
                materialsGp = n.MaterialsGp,
                totalWorkweeks = n.TotalWorkweeks,
                perCrafterWorkweeks = n.PerCrafterWorkweeks,
                days = n.Days,
                crafters = Math.Max(1, crafters ?? 1),
                citation = "Xanathar's Guide to Everything / PHB — Crafting (downtime)"
            };
        }

        var parsed = ParseRarity(rarity);
        if (parsed is null)
        {
            return new { error = "Unknown rarity. Use common, uncommon, rare, very rare, or legendary." };
        }
        if (ctx.Edition == DndVersion.Edition2024)
        {
            var m24 = CraftingMath.CraftMagicItem2024(parsed.Value);
            return new
            {
                kind = "magic-item",
                rarity = m24.Rarity.ToString(),
                days = m24.Days,
                goldCostGp = m24.GoldCostGp,
                citation = "Dungeon Master's Guide (2024) — Crafting Magic Items",
                note = "Consumable items other than Spell Scrolls take half the time and cost (DMG 2024)."
            };
        }
        var m = CraftingMath.CraftMagicItem(parsed.Value);
        return new
        {
            kind = "magic-item",
            rarity = m.Rarity.ToString(),
            workweeks = m.Workweeks,
            goldCostGp = m.GoldCostGp,
            citation = "Xanathar's Guide to Everything — Crafting Magic Items"
        };
    }

    /// <summary>
    /// Parses a caller-supplied rarity string (case-insensitive) into a <see cref="Rarity"/>.
    /// Returns null for unknown/blank input so callers can distinguish "not supplied/unrecognized"
    /// from a valid rarity (unlike <see cref="ToolDifficulty.Parse"/>, which defaults rather than fails).
    /// </summary>
    private static Rarity? ParseRarity(string? rarity) => rarity?.Trim().ToLowerInvariant() switch
    {
        "common" => Rarity.Common,
        "uncommon" => Rarity.Uncommon,
        "rare" => Rarity.Rare,
        "very rare" or "veryrare" or "very-rare" => Rarity.VeryRare,
        "legendary" => Rarity.Legendary,
        _ => null
    };
}
