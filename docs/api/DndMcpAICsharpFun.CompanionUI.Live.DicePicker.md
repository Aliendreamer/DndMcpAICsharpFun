# <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker"></a> Class DicePicker

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The picker's choices. Component state: a live reload never replaces it.

```csharp
public sealed class DicePicker
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DicePicker](DndMcpAICsharpFun.CompanionUI.Live.DicePicker.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_BuffChoices"></a> BuffChoices

The buffs the current purpose can take, in a fixed order; empty without a hero.

```csharp
public IReadOnlyList<RollBuff> BuffChoices { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_CanUseMode"></a> CanUseMode

```csharp
public bool CanUseMode { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_DmText"></a> DmText

The DM's free text, cut at the longest purpose the server takes.

```csharp
public string DmText { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_HeroId"></a> HeroId

```csharp
public long? HeroId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_Mode"></a> Mode

```csharp
public RollMode Mode { get; }
```

#### Property Value

 [RollMode](DndMcpAICsharpFun.Features.Dice.RollMode.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_OneWeaponInHand"></a> OneWeaponInHand

The "One weapon in hand" choice for the current hero: ticked until unticked, kept per hero on this page only.

```csharp
public bool OneWeaponInHand { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_Purpose"></a> Purpose

```csharp
public RollPurpose Purpose { get; set; }
```

#### Property Value

 [RollPurpose](DndMcpAICsharpFun.Features.Dice.RollPurpose.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_TotalDice"></a> TotalDice

```csharp
public int TotalDice { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_Add_System_Int32_System_Int32_"></a> Add\(int, int\)

Adds or removes dice of one size: never below 0, never above 100 of a size or 100 in all.

```csharp
public void Add(int size, int delta)
```

#### Parameters

`size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`delta` [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_CanSubmit_System_Boolean_"></a> CanSubmit\(bool\)

```csharp
public bool CanSubmit(bool busy)
```

#### Parameters

`busy` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_ChooseHero_System_Nullable_System_Int64__"></a> ChooseHero\(long?\)

A new hero has other skills and weapons: back to a free roll.

```csharp
public void ChooseHero(long? heroId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_Clear"></a> Clear\(\)

```csharp
public void Clear()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_Count_System_Int32_"></a> Count\(int\)

```csharp
public int Count(int size)
```

#### Parameters

`size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_IsBuffOn_DndMcpAICsharpFun_Features_Dice_RollBuff_"></a> IsBuffOn\(RollBuff\)

```csharp
public bool IsBuffOn(RollBuff buff)
```

#### Parameters

`buff` [RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_KeepOnlyHeroes_System_Collections_Generic_IReadOnlyList_System_Int64__"></a> KeepOnlyHeroes\(IReadOnlyList<long\>\)

After the player's heroes were read again: a hero that is gone is dropped, and the first one stands in.

```csharp
public void KeepOnlyHeroes(IReadOnlyList<long> heroIds)
```

#### Parameters

`heroIds` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_SetBuff_DndMcpAICsharpFun_Features_Dice_RollBuff_System_Boolean_"></a> SetBuff\(RollBuff, bool\)

Remembered per hero on this page only, whatever the purpose; only applicable ones are sent.

```csharp
public void SetBuff(RollBuff buff, bool on)
```

#### Parameters

`buff` [RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)

`on` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_SetMode_DndMcpAICsharpFun_Features_Dice_RollMode_"></a> SetMode\(RollMode\)

```csharp
public void SetMode(RollMode mode)
```

#### Parameters

`mode` [RollMode](DndMcpAICsharpFun.Features.Dice.RollMode.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DicePicker_ToRequest_System_Boolean_System_Boolean_"></a> ToRequest\(bool, bool\)

The server rolls; this carries only counts, mode, hero and purpose. The DM has no hero and a free text.

```csharp
public RollRequest ToRequest(bool isDm, bool asksDueling = false)
```

#### Parameters

`isDm` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`asksDueling` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [RollRequest](DndMcpAICsharpFun.Features.Dice.RollRequest.md)

