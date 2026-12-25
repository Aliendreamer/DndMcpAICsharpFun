# <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPanelState"></a> Class EncounterPanelState

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What the encounter panel shows right now, handed to the actions the page puts under the result.

```csharp
public sealed record EncounterPanelState : IEquatable<EncounterPanelState>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EncounterPanelState](DndMcpAICsharpFun.CompanionUI.Live.EncounterPanelState.md)

#### Implements

[IEquatable<EncounterPanelState\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPanelState__ctor_DndMcpAICsharpFun_Features_Encounters_BuiltEncounter_DndMcpAICsharpFun_Features_Encounters_Difficulty_DndMcpAICsharpFun_Domain_DndVersion_System_String_System_Collections_Generic_IReadOnlyList_System_Int64__DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_System_Boolean_"></a> EncounterPanelState\(BuiltEncounter, Difficulty, DndVersion, string?, IReadOnlyList<long\>?, EncounterReward?, bool\)

What the encounter panel shows right now, handed to the actions the page puts under the result.

```csharp
public EncounterPanelState(BuiltEncounter Built, Difficulty Target, DndVersion Edition, string? Theme, IReadOnlyList<long>? PartyHeroIds = null, EncounterReward? Reward = null, bool RewardPending = false)
```

#### Parameters

`Built` [BuiltEncounter](DndMcpAICsharpFun.Features.Encounters.BuiltEncounter.md)

`Target` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`Theme` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`PartyHeroIds` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>?

`Reward` [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)?

`RewardPending` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPanelState_Built"></a> Built

```csharp
public BuiltEncounter Built { get; init; }
```

#### Property Value

 [BuiltEncounter](DndMcpAICsharpFun.Features.Encounters.BuiltEncounter.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPanelState_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPanelState_PartyHeroIds"></a> PartyHeroIds

```csharp
public IReadOnlyList<long>? PartyHeroIds { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPanelState_Reward"></a> Reward

```csharp
public EncounterReward? Reward { get; init; }
```

#### Property Value

 [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPanelState_RewardPending"></a> RewardPending

```csharp
public bool RewardPending { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPanelState_Target"></a> Target

```csharp
public Difficulty Target { get; init; }
```

#### Property Value

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPanelState_Theme"></a> Theme

```csharp
public string? Theme { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncounterPanelState_ToDraft_System_String_"></a> ToDraft\(string\)

The encounter as the library keeps it.

```csharp
public EncounterDraft ToDraft(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [EncounterDraft](DndMcpAICsharpFun.Features.Encounters.EncounterDraft.md)

