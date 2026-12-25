# <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel"></a> Class RewardEditModel

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

One encounter's reward while the DM looks at it and changes it. It is told the monsters and the edition, and knows
nothing of where they come from. A reward the DM didn't change is rolled again when they change.

```csharp
public sealed class RewardEditModel
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RewardEditModel](DndMcpAICsharpFun.CompanionUI.Live.RewardEditModel.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel__ctor_DndMcpAICsharpFun_Features_Encounters_Treasure_ITreasureSource_DndMcpAICsharpFun_Features_Equipment_IEquipmentCatalog_DndMcpAICsharpFun_Features_Dice_IRandomSource_Microsoft_Extensions_Logging_ILogger_"></a> RewardEditModel\(ITreasureSource, IEquipmentCatalog, IRandomSource, ILogger\)

One encounter's reward while the DM looks at it and changes it. It is told the monsters and the edition, and knows
nothing of where they come from. A reward the DM didn't change is rolled again when they change.

```csharp
public RewardEditModel(ITreasureSource treasure, IEquipmentCatalog catalog, IRandomSource random, ILogger log)
```

#### Parameters

`treasure` [ITreasureSource](DndMcpAICsharpFun.Features.Encounters.Treasure.ITreasureSource.md)

`catalog` [IEquipmentCatalog](DndMcpAICsharpFun.Features.Equipment.IEquipmentCatalog.md)

`random` [IRandomSource](DndMcpAICsharpFun.Features.Dice.IRandomSource.md)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_KeptText"></a> KeptText

```csharp
public const string KeptText = "No new reward could be rolled. The saved one is kept."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_RollFailedText"></a> RollFailedText

```csharp
public const string RollFailedText = "The reward couldn't be rolled. Try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_Edition"></a> Edition

```csharp
public DndVersion Edition { get; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_ForOtherMonsters"></a> ForOtherMonsters

```csharp
public bool ForOtherMonsters { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_HasMonsters"></a> HasMonsters

```csharp
public bool HasMonsters { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_ItemPicker"></a> ItemPicker

```csharp
public RewardItemPicker ItemPicker { get; }
```

#### Property Value

 [RewardItemPicker](DndMcpAICsharpFun.CompanionUI.Live.RewardItemPicker.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_Kind"></a> Kind

```csharp
public RewardKind Kind { get; }
```

#### Property Value

 [RewardKind](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardKind.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_Pending"></a> Pending

```csharp
public bool Pending { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_Picker"></a> Picker

The item list while the DM picks one.

```csharp
public HeroGiftForm? Picker { get; }
```

#### Property Value

 [HeroGiftForm](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroGiftForm.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_Problem"></a> Problem

Why nothing was rolled, or why the items couldn't be read.

```csharp
public string? Problem { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_Reward"></a> Reward

Null when nothing is rolled: no monsters, no tables, or a saved encounter that never had one.

```csharp
public EncounterReward? Reward { get; }
```

#### Property Value

 [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_SavedOneKept"></a> SavedOneKept

Nothing new could be rolled, so a save leaves the stored reward as it was.

```csharp
public bool SavedOneKept { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_Theme"></a> Theme

The theme of a 2024 hoard's items; null is any.

```csharp
public TreasureTheme? Theme { get; }
```

#### Property Value

 [TreasureTheme](DndMcpAICsharpFun.Domain.Entities.TreasureTheme.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_ToSave"></a> ToSave

What a save should carry; null keeps what is stored.

```csharp
public EncounterReward? ToSave { get; }
```

#### Property Value

 [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)?

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_ClosePicker"></a> ClosePicker\(\)

```csharp
public void ClosePicker()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_Detach"></a> Detach\(\)

The builder is no longer tied to a saved encounter, so a save keeps no stored reward.

```csharp
public void Detach()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_Load_DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_EncounterMonster__"></a> Load\(EncounterReward?, DndVersion, IReadOnlyList<EncounterMonster\>\)

A saved encounter's reward, shown as it is.

```csharp
public void Load(EncounterReward? reward, DndVersion edition, IReadOnlyList<EncounterMonster> monsters)
```

#### Parameters

`reward` [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_OpenPickerAsync_System_Nullable_System_Int32__System_Threading_CancellationToken_"></a> OpenPickerAsync\(int?, CancellationToken\)

```csharp
public Task OpenPickerAsync(int? at, CancellationToken ct)
```

#### Parameters

`at` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_RemoveItem_System_Int32_"></a> RemoveItem\(int\)

```csharp
public void RemoveItem(int at)
```

#### Parameters

`at` [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_RemoveValuable_System_Int32_"></a> RemoveValuable\(int\)

```csharp
public void RemoveValuable(int at)
```

#### Parameters

`at` [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_Reset"></a> Reset\(\)

The builder is emptied: nothing of the reward on the page is left. A saved encounter stays tied to it
(Update still works after Clear and Fill), and so does its stored reward.

```csharp
public void Reset()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_RollAsync_System_Threading_CancellationToken_"></a> RollAsync\(CancellationToken\)

Rolls anew, over any edit.

```csharp
public Task RollAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_SetCoins_DndMcpAICsharpFun_Domain_Coin_System_Int32_"></a> SetCoins\(Coin, int\)

```csharp
public void SetCoins(Coin coin, int number)
```

#### Parameters

`coin` [Coin](DndMcpAICsharpFun.Domain.Coin.md)

`number` [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_SetKindAsync_DndMcpAICsharpFun_Features_Encounters_Treasure_RewardKind_System_Threading_CancellationToken_"></a> SetKindAsync\(RewardKind, CancellationToken\)

```csharp
public Task SetKindAsync(RewardKind kind, CancellationToken ct)
```

#### Parameters

`kind` [RewardKind](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardKind.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_SetMonstersAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_EncounterMonster__System_Threading_CancellationToken_"></a> SetMonstersAsync\(DndVersion, IReadOnlyList<EncounterMonster\>, CancellationToken\)

```csharp
public Task SetMonstersAsync(DndVersion edition, IReadOnlyList<EncounterMonster> monsters, CancellationToken ct)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_SetThemeAsync_System_Nullable_DndMcpAICsharpFun_Domain_Entities_TreasureTheme__System_Threading_CancellationToken_"></a> SetThemeAsync\(TreasureTheme?, CancellationToken\)

```csharp
public Task SetThemeAsync(TreasureTheme? theme, CancellationToken ct)
```

#### Parameters

`theme` [TreasureTheme](DndMcpAICsharpFun.Domain.Entities.TreasureTheme.md)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_RewardEditModel_TakePicked"></a> TakePicked\(\)

```csharp
public void TakePicked()
```

