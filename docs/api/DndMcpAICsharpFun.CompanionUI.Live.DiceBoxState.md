# <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxState"></a> Class DiceBoxState

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What the box shows (read as the user) next to the picker. `ApplyReload` replaces the first only.

```csharp
public sealed class DiceBoxState
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DiceBoxState](DndMcpAICsharpFun.CompanionUI.Live.DiceBoxState.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxState_AllowableIds"></a> AllowableIds

```csharp
public IReadOnlySet<long> AllowableIds { get; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxState_Allowed"></a> Allowed

```csharp
public IReadOnlySet<long> Allowed { get; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxState_History"></a> History

```csharp
public IReadOnlyList<CampaignLogEntry> History { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxState_Newest"></a> Newest

```csharp
public CampaignLogEntry? Newest { get; }
```

#### Property Value

 [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxState_Picker"></a> Picker

```csharp
public DicePicker Picker { get; }
```

#### Property Value

 [DicePicker](DndMcpAICsharpFun.CompanionUI.Live.DicePicker.md)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxState_ApplyLocal_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_CampaignLogEntry__"></a> ApplyLocal\(IReadOnlyList<CampaignLogEntry\>\)

The rolls made off the table (newest first), kept only in this page; the same play rule as a table read.

```csharp
public bool ApplyLocal(IReadOnlyList<CampaignLogEntry> history)
```

#### Parameters

`history` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_DiceBoxState_ApplyReload_DndMcpAICsharpFun_Features_Dice_TableRolls_"></a> ApplyReload\(TableRolls?\)

Takes a fresh read of the rolls (null: no access). Returns true when the newest roll is new to this page and
should be played; the picker is left exactly as it is.

```csharp
public bool ApplyReload(TableRolls? rolls)
```

#### Parameters

`rolls` [TableRolls](DndMcpAICsharpFun.Features.Dice.TableRolls.md)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

