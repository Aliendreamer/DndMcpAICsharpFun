namespace DndMcpAICsharpFun.Features.Crafting;

/// <summary>Deterministic nonmagical crafting result (XGE downtime formula).</summary>
public record NonmagicalCraft(int MaterialsGp, double TotalWorkweeks, double PerCrafterWorkweeks, int Days);

/// <summary>Deterministic magic-item crafting result (XGE rarity table).</summary>
public record MagicItemCraft(Rarity Rarity, int Workweeks, int GoldCostGp);


/// <summary>Deterministic 2024 nonmagical crafting result (PHB 2024 "Crafting Equipment").</summary>
public record NonmagicalCraft2024(int MaterialsGp, int Days, int Crafters);

/// <summary>Deterministic 2024 magic-item crafting result (DMG 2024 "Magic Item Crafting Time and Cost").</summary>
public record MagicItemCraft2024(Rarity Rarity, int Days, int GoldCostGp);
