# <a id="DndMcpAICsharpFun_Features_Combat_Live_AllowReroll"></a> Class AllowReroll

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The DM lets a player roll their latest roll again, once. Answers `RollReply`.

```csharp
public sealed record AllowReroll : IRollMessage, IExpiring, ITableMessage, IEquatable<AllowReroll>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AllowReroll](DndMcpAICsharpFun.Features.Combat.Live.AllowReroll.md)

#### Implements

[IRollMessage](DndMcpAICsharpFun.Features.Combat.Live.IRollMessage.md), 
[IExpiring](DndMcpAICsharpFun.Features.Combat.Live.IExpiring.md), 
[ITableMessage](DndMcpAICsharpFun.Features.Combat.Live.ITableMessage.md), 
[IEquatable<AllowReroll\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AllowReroll__ctor_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_FightCaller_System_Int64_System_Nullable_System_DateTimeOffset__"></a> AllowReroll\(long, FightCaller, long, DateTimeOffset?\)

The DM lets a player roll their latest roll again, once. Answers `RollReply`.

```csharp
public AllowReroll(long CampaignId, FightCaller Caller, long EntryId, DateTimeOffset? Deadline = null)
```

#### Parameters

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Caller` [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

`EntryId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Deadline` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AllowReroll_Caller"></a> Caller

```csharp
public FightCaller Caller { get; init; }
```

#### Property Value

 [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AllowReroll_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AllowReroll_Deadline"></a> Deadline

```csharp
public DateTimeOffset? Deadline { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AllowReroll_EntryId"></a> EntryId

```csharp
public long EntryId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

