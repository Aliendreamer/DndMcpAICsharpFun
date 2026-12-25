# <a id="DndMcpAICsharpFun_Features_Crafting"></a> Namespace DndMcpAICsharpFun.Features.Crafting

### Classes

 [CraftingMath](DndMcpAICsharpFun.Features.Crafting.CraftingMath.md)

Pure, table-driven crafting math (mirrors `EncounterMath`): no I/O, no DI,
so it can be unit-tested against the published rules. Nonmagical crafting uses the XGE downtime
formula (materials = half market value; workweeks = market value / 50, workweek = 5 days).
Magic-item crafting is the XGE "Magic Item Crafting Time and Cost" table.

 [MagicItemCraft](DndMcpAICsharpFun.Features.Crafting.MagicItemCraft.md)

Deterministic magic-item crafting result (XGE rarity table).

 [MagicItemCraft2024](DndMcpAICsharpFun.Features.Crafting.MagicItemCraft2024.md)

Deterministic 2024 magic-item crafting result (DMG 2024 "Magic Item Crafting Time and Cost").

 [NonmagicalCraft](DndMcpAICsharpFun.Features.Crafting.NonmagicalCraft.md)

Deterministic nonmagical crafting result (XGE downtime formula).

 [NonmagicalCraft2024](DndMcpAICsharpFun.Features.Crafting.NonmagicalCraft2024.md)

Deterministic 2024 nonmagical crafting result (PHB 2024 "Crafting Equipment").

### Enums

 [Rarity](DndMcpAICsharpFun.Features.Crafting.Rarity.md)

Magic-item rarity tiers used by the XGE crafting table.

