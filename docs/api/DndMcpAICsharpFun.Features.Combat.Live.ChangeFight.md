# <a id="DndMcpAICsharpFun_Features_Combat_Live_ChangeFight"></a> Class ChangeFight

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

One change to the running fight. Answers `FightReply`.

```csharp
public sealed record ChangeFight : IExpiring, ITableMessage, IEquatable<ChangeFight>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ChangeFight](DndMcpAICsharpFun.Features.Combat.Live.ChangeFight.md)

#### Implements

[IExpiring](DndMcpAICsharpFun.Features.Combat.Live.IExpiring.md), 
[ITableMessage](DndMcpAICsharpFun.Features.Combat.Live.ITableMessage.md), 
[IEquatable<ChangeFight\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_ChangeFight__ctor_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_FightCaller_DndMcpAICsharpFun_Features_Combat_Live_FightCommand_System_Nullable_System_DateTimeOffset__"></a> ChangeFight\(long, FightCaller, FightCommand, DateTimeOffset?\)

One change to the running fight. Answers `FightReply`.

```csharp
public ChangeFight(long CampaignId, FightCaller Caller, FightCommand Command, DateTimeOffset? Deadline = null)
```

#### Parameters

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Caller` [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

`Command` [FightCommand](DndMcpAICsharpFun.Features.Combat.Live.FightCommand.md)

`Deadline` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_ChangeFight_Caller"></a> Caller

```csharp
public FightCaller Caller { get; init; }
```

#### Property Value

 [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_ChangeFight_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_ChangeFight_Command"></a> Command

```csharp
public FightCommand Command { get; init; }
```

#### Property Value

 [FightCommand](DndMcpAICsharpFun.Features.Combat.Live.FightCommand.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_ChangeFight_Deadline"></a> Deadline

```csharp
public DateTimeOffset? Deadline { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

