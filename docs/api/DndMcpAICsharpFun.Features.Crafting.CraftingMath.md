# <a id="DndMcpAICsharpFun_Features_Crafting_CraftingMath"></a> Class CraftingMath

Namespace: [DndMcpAICsharpFun.Features.Crafting](DndMcpAICsharpFun.Features.Crafting.md)  
Assembly: DndMcpAICsharpFun.dll  

Pure, table-driven crafting math (mirrors `EncounterMath`): no I/O, no DI,
so it can be unit-tested against the published rules. Nonmagical crafting uses the XGE downtime
formula (materials = half market value; workweeks = market value / 50, workweek = 5 days).
Magic-item crafting is the XGE "Magic Item Crafting Time and Cost" table.

```csharp
public static class CraftingMath
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CraftingMath](DndMcpAICsharpFun.Features.Crafting.CraftingMath.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Crafting_CraftingMath_CraftMagicItem_DndMcpAICsharpFun_Features_Crafting_Rarity_"></a> CraftMagicItem\(Rarity\)

XGE "Magic Item Crafting Time and Cost" table (workweeks, gold). Values are the published XGE
table, encoded here and cited to XGE — the same precedent as EncounterMath's DMG tables.

```csharp
public static MagicItemCraft CraftMagicItem(Rarity rarity)
```

#### Parameters

`rarity` [Rarity](DndMcpAICsharpFun.Features.Crafting.Rarity.md)

#### Returns

 [MagicItemCraft](DndMcpAICsharpFun.Features.Crafting.MagicItemCraft.md)

### <a id="DndMcpAICsharpFun_Features_Crafting_CraftingMath_CraftMagicItem2024_DndMcpAICsharpFun_Features_Crafting_Rarity_"></a> CraftMagicItem2024\(Rarity\)

DMG 2024 "Magic Item Crafting Time and Cost" table (p.221): days and raw-material GP by rarity
(halved for a consumable other than a Spell Scroll; not applied here).

```csharp
public static MagicItemCraft2024 CraftMagicItem2024(Rarity rarity)
```

#### Parameters

`rarity` [Rarity](DndMcpAICsharpFun.Features.Crafting.Rarity.md)

#### Returns

 [MagicItemCraft2024](DndMcpAICsharpFun.Features.Crafting.MagicItemCraft2024.md)

### <a id="DndMcpAICsharpFun_Features_Crafting_CraftingMath_CraftNonmagical_System_Int32_System_Int32_"></a> CraftNonmagical\(int, int\)

XGE nonmagical downtime crafting. Materials cost half the item's market value; total workweeks
are the market value divided by 50, split evenly across crafters; a workweek is 5 days.

```csharp
public static NonmagicalCraft CraftNonmagical(int marketValueGp, int crafters = 1)
```

#### Parameters

`marketValueGp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`crafters` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [NonmagicalCraft](DndMcpAICsharpFun.Features.Crafting.NonmagicalCraft.md)

### <a id="DndMcpAICsharpFun_Features_Crafting_CraftingMath_CraftNonmagical2024_System_Int32_System_Int32_"></a> CraftNonmagical2024\(int, int\)

PHB 2024 "Crafting Equipment" (p.232): raw materials are half the purchase cost (round down); days =
purchase cost in GP / 10 (round a fraction up), divided by the number of characters working on it.
Normally only one other character can assist, so crafters are capped at 2 (the DM may allow more).

```csharp
public static NonmagicalCraft2024 CraftNonmagical2024(int purchaseCostGp, int crafters = 1)
```

#### Parameters

`purchaseCostGp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`crafters` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [NonmagicalCraft2024](DndMcpAICsharpFun.Features.Crafting.NonmagicalCraft2024.md)

