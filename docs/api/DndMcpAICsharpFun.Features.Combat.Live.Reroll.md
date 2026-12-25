# <a id="DndMcpAICsharpFun_Features_Combat_Live_Reroll"></a> Class Reroll

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

A player uses an allowance on their latest roll. Answers `RollReply`.

```csharp
public sealed record Reroll : IRollMessage, IExpiring, ITableMessage, IEquatable<Reroll>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Reroll](DndMcpAICsharpFun.Features.Combat.Live.Reroll.md)

#### Implements

[IRollMessage](DndMcpAICsharpFun.Features.Combat.Live.IRollMessage.md), 
[IExpiring](DndMcpAICsharpFun.Features.Combat.Live.IExpiring.md), 
[ITableMessage](DndMcpAICsharpFun.Features.Combat.Live.ITableMessage.md), 
[IEquatable<Reroll\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Reroll__ctor_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_FightCaller_System_Int64_System_Nullable_System_DateTimeOffset__"></a> Reroll\(long, FightCaller, long, DateTimeOffset?\)

A player uses an allowance on their latest roll. Answers `RollReply`.

```csharp
public Reroll(long CampaignId, FightCaller Caller, long EntryId, DateTimeOffset? Deadline = null)
```

#### Parameters

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Caller` [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

`EntryId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Deadline` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Reroll_Caller"></a> Caller

```csharp
public FightCaller Caller { get; init; }
```

#### Property Value

 [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Reroll_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Reroll_Deadline"></a> Deadline

```csharp
public DateTimeOffset? Deadline { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_Reroll_EntryId"></a> EntryId

```csharp
public long EntryId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

