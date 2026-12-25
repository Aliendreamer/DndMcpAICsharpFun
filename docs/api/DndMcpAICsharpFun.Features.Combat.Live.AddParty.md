# <a id="DndMcpAICsharpFun_Features_Combat_Live_AddParty"></a> Class AddParty

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Adds the campaign's heroes that are not in the fight yet (DM only). Answers `FightReply`.

```csharp
public sealed record AddParty : IExpiring, ITableMessage, IEquatable<AddParty>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AddParty](DndMcpAICsharpFun.Features.Combat.Live.AddParty.md)

#### Implements

[IExpiring](DndMcpAICsharpFun.Features.Combat.Live.IExpiring.md), 
[ITableMessage](DndMcpAICsharpFun.Features.Combat.Live.ITableMessage.md), 
[IEquatable<AddParty\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddParty__ctor_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_FightCaller_System_Nullable_System_DateTimeOffset__"></a> AddParty\(long, FightCaller, DateTimeOffset?\)

Adds the campaign's heroes that are not in the fight yet (DM only). Answers `FightReply`.

```csharp
public AddParty(long CampaignId, FightCaller Caller, DateTimeOffset? Deadline = null)
```

#### Parameters

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Caller` [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

`Deadline` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddParty_Caller"></a> Caller

```csharp
public FightCaller Caller { get; init; }
```

#### Property Value

 [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddParty_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddParty_Deadline"></a> Deadline

```csharp
public DateTimeOffset? Deadline { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

