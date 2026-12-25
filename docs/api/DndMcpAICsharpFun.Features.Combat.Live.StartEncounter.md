# <a id="DndMcpAICsharpFun_Features_Combat_Live_StartEncounter"></a> Class StartEncounter

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Starts a fight from a campaign encounter with its monsters and the party, all of it or nothing (DM only). Answers
`FightReply`: `AlreadyRunning` (nothing is added) or `EncounterGone`.

```csharp
public sealed record StartEncounter : IExpiring, ITableMessage, IEquatable<StartEncounter>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StartEncounter](DndMcpAICsharpFun.Features.Combat.Live.StartEncounter.md)

#### Implements

[IExpiring](DndMcpAICsharpFun.Features.Combat.Live.IExpiring.md), 
[ITableMessage](DndMcpAICsharpFun.Features.Combat.Live.ITableMessage.md), 
[IEquatable<StartEncounter\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_StartEncounter__ctor_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_FightCaller_System_Int64_System_Boolean_DndMcpAICsharpFun_Domain_DndVersion_System_Nullable_System_DateTimeOffset__"></a> StartEncounter\(long, FightCaller, long, bool, DndVersion, DateTimeOffset?\)

Starts a fight from a campaign encounter with its monsters and the party, all of it or nothing (DM only). Answers
`FightReply`: `AlreadyRunning` (nothing is added) or `EncounterGone`.

```csharp
public StartEncounter(long CampaignId, FightCaller Caller, long EncounterId, bool Hidden, DndVersion Edition, DateTimeOffset? Deadline = null)
```

#### Parameters

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Caller` [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

`EncounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Hidden` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`Deadline` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_StartEncounter_Caller"></a> Caller

```csharp
public FightCaller Caller { get; init; }
```

#### Property Value

 [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_StartEncounter_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_StartEncounter_Deadline"></a> Deadline

```csharp
public DateTimeOffset? Deadline { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_StartEncounter_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_StartEncounter_EncounterId"></a> EncounterId

```csharp
public long EncounterId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_StartEncounter_Hidden"></a> Hidden

```csharp
public bool Hidden { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

