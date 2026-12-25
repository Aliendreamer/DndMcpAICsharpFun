# <a id="DndMcpAICsharpFun_Features_Combat_Live_EndFight"></a> Class EndFight

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Saves the fight to the tables, ends it and forgets its journal (DM only). Answers `FightEnded`.

```csharp
public sealed record EndFight : IExpiring, ITableMessage, IEquatable<EndFight>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EndFight](DndMcpAICsharpFun.Features.Combat.Live.EndFight.md)

#### Implements

[IExpiring](DndMcpAICsharpFun.Features.Combat.Live.IExpiring.md), 
[ITableMessage](DndMcpAICsharpFun.Features.Combat.Live.ITableMessage.md), 
[IEquatable<EndFight\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_EndFight__ctor_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_FightCaller_System_Collections_Generic_IReadOnlyDictionary_System_Int64_System_Int32__System_Nullable_System_DateTimeOffset__System_Boolean_System_Collections_Generic_IReadOnlyDictionary_System_Int64_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Condition___"></a> EndFight\(long, FightCaller, IReadOnlyDictionary<long, int\>, DateTimeOffset?, bool, IReadOnlyDictionary<long, IReadOnlyList<Condition\>\>?\)

Saves the fight to the tables, ends it and forgets its journal (DM only). Answers `FightEnded`.

```csharp
public EndFight(long CampaignId, FightCaller Caller, IReadOnlyDictionary<long, int> ApprovedHp, DateTimeOffset? Deadline = null, bool Defeated = false, IReadOnlyDictionary<long, IReadOnlyList<Condition>>? KeptConditions = null)
```

#### Parameters

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Caller` [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

`ApprovedHp` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`Deadline` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

`Defeated` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`KeptConditions` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>\>?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_EndFight_ApprovedHp"></a> ApprovedHp

```csharp
public IReadOnlyDictionary<long, int> ApprovedHp { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_EndFight_Caller"></a> Caller

```csharp
public FightCaller Caller { get; init; }
```

#### Property Value

 [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_EndFight_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_EndFight_Deadline"></a> Deadline

```csharp
public DateTimeOffset? Deadline { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_EndFight_Defeated"></a> Defeated

```csharp
public bool Defeated { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_EndFight_KeptConditions"></a> KeptConditions

```csharp
public IReadOnlyDictionary<long, IReadOnlyList<Condition>>? KeptConditions { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>\>?

