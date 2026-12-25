# <a id="DndMcpAICsharpFun_Features_Combat_Live_GetFight"></a> Class GetFight

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The running fight as it is now. Answers `FightReply`.

```csharp
public sealed record GetFight : ITableMessage, IEquatable<GetFight>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GetFight](DndMcpAICsharpFun.Features.Combat.Live.GetFight.md)

#### Implements

[ITableMessage](DndMcpAICsharpFun.Features.Combat.Live.ITableMessage.md), 
[IEquatable<GetFight\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_GetFight__ctor_System_Int64_"></a> GetFight\(long\)

The running fight as it is now. Answers `FightReply`.

```csharp
public GetFight(long CampaignId)
```

#### Parameters

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_GetFight_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

