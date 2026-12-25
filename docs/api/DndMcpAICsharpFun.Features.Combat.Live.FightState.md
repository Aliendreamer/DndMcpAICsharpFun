# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightState"></a> Class FightState

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The whole running fight. The collections do not compare by content under record equality, so compare their contents.
<code class="paramref">RemovedIds</code> remembers removed fighters so a later sync or restart does not bring them back.

```csharp
public sealed record FightState : IEquatable<FightState>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)

#### Implements

[IEquatable<FightState\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightState__ctor_System_Int64_System_Int64_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Int32_System_Nullable_System_Int64__System_Boolean_System_Boolean_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Live_Fighter__System_Collections_Generic_IReadOnlySet_System_Int64__System_Nullable_System_Int64__"></a> FightState\(long, long, string, DndVersion, int, long?, bool, bool, IReadOnlyList<Fighter\>, IReadOnlySet<long\>, long?\)

The whole running fight. The collections do not compare by content under record equality, so compare their contents.
<code class="paramref">RemovedIds</code> remembers removed fighters so a later sync or restart does not bring them back.

```csharp
public FightState(long CombatId, long CampaignId, string Name, DndVersion Edition, int Round, long? CurrentTurnId, bool FirstTurnPassed, bool ShowAll, IReadOnlyList<Fighter> Fighters, IReadOnlySet<long> RemovedIds, long? CampaignEncounterId = null)
```

#### Parameters

`CombatId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`Round` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`CurrentTurnId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`FirstTurnPassed` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ShowAll` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Fighters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)\>

`RemovedIds` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

`CampaignEncounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightState_CampaignEncounterId"></a> CampaignEncounterId

```csharp
public long? CampaignEncounterId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightState_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightState_CombatId"></a> CombatId

```csharp
public long CombatId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightState_CurrentTurnId"></a> CurrentTurnId

```csharp
public long? CurrentTurnId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightState_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightState_Fighters"></a> Fighters

```csharp
public IReadOnlyList<Fighter> Fighters { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightState_FirstTurnPassed"></a> FirstTurnPassed

```csharp
public bool FirstTurnPassed { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightState_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightState_RemovedIds"></a> RemovedIds

```csharp
public IReadOnlySet<long> RemovedIds { get; init; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightState_Round"></a> Round

```csharp
public int Round { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightState_ShowAll"></a> ShowAll

```csharp
public bool ShowAll { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

