# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureRules"></a> Class TreasureRules

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

Rolls, splits and checks an encounter's reward. Pure.

```csharp
public static class TreasureRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TreasureRules](DndMcpAICsharpFun.Features.Encounters.Treasure.TreasureRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureRules_Check_DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_"></a> Check\(EncounterReward\)

Why a reward can't be kept; null when it can.

```csharp
public static string? Check(EncounterReward reward)
```

#### Parameters

`reward` [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureRules_Item_System_String_DndMcpAICsharpFun_Features_Encounters_Treasure_ItemNames_"></a> Item\(string, ItemNames\)

A printed item name as a reward's item, known when it can be given as it is: under the name "Give magic item" offers
it by, when it does, else under the name a treasure table prints. An open one (`Open`) and a name no table
prints are not.

```csharp
public static RewardItem Item(string printed, ItemNames names)
```

#### Parameters

`printed` [string](https://learn.microsoft.com/dotnet/api/system.string)

`names` [ItemNames](DndMcpAICsharpFun.Features.Encounters.Treasure.ItemNames.md)

#### Returns

 [RewardItem](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardItem.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureRules_Key_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_EncounterMonster__"></a> Key\(DndVersion, IReadOnlyList<EncounterMonster\>\)

Stands for the monsters and edition a reward was rolled for; the order of the lines doesn't matter.

```csharp
public static string Key(DndVersion edition, IReadOnlyList<EncounterMonster> monsters)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureRules_Open_System_String_DndMcpAICsharpFun_Features_Encounters_Treasure_ItemNames_"></a> Open\(string, ItemNames\)

The kind and bonus of an item the DM still has to pick ("+1 Weapon"); null for every other name.

```csharp
public static OpenItem? Open(string printed, ItemNames names)
```

#### Parameters

`printed` [string](https://learn.microsoft.com/dotnet/api/system.string)

`names` [ItemNames](DndMcpAICsharpFun.Features.Encounters.Treasure.ItemNames.md)

#### Returns

 [OpenItem](DndMcpAICsharpFun.Features.Encounters.Treasure.OpenItem.md)?

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureRules_Roll_DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureBook_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Features_Encounters_Treasure_RewardKind_System_Nullable_DndMcpAICsharpFun_Domain_Entities_TreasureTheme__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_EncounterMonster__DndMcpAICsharpFun_Features_Encounters_Treasure_ItemNames_DndMcpAICsharpFun_Features_Dice_IRandomSource_"></a> Roll\(TreasureBook, DndVersion, RewardKind, TreasureTheme?, IReadOnlyList<EncounterMonster\>, ItemNames, IRandomSource\)

Rolls a reward on the edition's tables: what each monster carries, or a hoard of the strongest one.

```csharp
public static RewardRoll Roll(TreasureBook book, DndVersion edition, RewardKind kind, TreasureTheme? theme, IReadOnlyList<EncounterMonster> monsters, ItemNames names, IRandomSource random)
```

#### Parameters

`book` [TreasureBook](DndMcpAICsharpFun.Features.Encounters.Treasure.TreasureBook.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`kind` [RewardKind](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardKind.md)

`theme` [TreasureTheme](DndMcpAICsharpFun.Domain.Entities.TreasureTheme.md)?

`monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

`names` [ItemNames](DndMcpAICsharpFun.Features.Encounters.Treasure.ItemNames.md)

`random` [IRandomSource](DndMcpAICsharpFun.Features.Dice.IRandomSource.md)

#### Returns

 [RewardRoll](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardRoll.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureRules_Split_DndMcpAICsharpFun_Domain_Coins_System_Int32_"></a> Split\(Coins, int\)

Each kind of coin split evenly; the left-over pieces go one each to the first heroes.

```csharp
public static IReadOnlyList<Coins> Split(Coins total, int heroes)
```

#### Parameters

`total` [Coins](DndMcpAICsharpFun.Domain.Coins.md)

`heroes` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Coins](DndMcpAICsharpFun.Domain.Coins.md)\>

