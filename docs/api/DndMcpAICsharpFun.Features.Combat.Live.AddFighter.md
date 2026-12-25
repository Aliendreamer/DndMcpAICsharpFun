# <a id="DndMcpAICsharpFun_Features_Combat_Live_AddFighter"></a> Class AddFighter

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record AddFighter : IExpiring, ITableMessage, IEquatable<AddFighter>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AddFighter](DndMcpAICsharpFun.Features.Combat.Live.AddFighter.md)

#### Implements

[IExpiring](DndMcpAICsharpFun.Features.Combat.Live.IExpiring.md), 
[ITableMessage](DndMcpAICsharpFun.Features.Combat.Live.ITableMessage.md), 
[IEquatable<AddFighter\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddFighter__ctor_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_FightCaller_System_String_System_Int32_System_Boolean_System_String_System_Boolean_System_Nullable_System_DateTimeOffset__"></a> AddFighter\(long, FightCaller, string, int, bool, string?, bool, DateTimeOffset?\)

```csharp
public AddFighter(long CampaignId, FightCaller Caller, string Name, int MaxHp, bool IsPlayer, string? PlayerName, bool Hidden, DateTimeOffset? Deadline = null)
```

#### Parameters

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Caller` [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`MaxHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`IsPlayer` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`PlayerName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Hidden` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Deadline` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddFighter_Caller"></a> Caller

```csharp
public FightCaller Caller { get; init; }
```

#### Property Value

 [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddFighter_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddFighter_Deadline"></a> Deadline

```csharp
public DateTimeOffset? Deadline { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddFighter_Hidden"></a> Hidden

```csharp
public bool Hidden { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddFighter_IsPlayer"></a> IsPlayer

```csharp
public bool IsPlayer { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddFighter_MaxHp"></a> MaxHp

```csharp
public int MaxHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddFighter_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddFighter_PlayerName"></a> PlayerName

```csharp
public string? PlayerName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

