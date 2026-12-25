# <a id="DndMcpAICsharpFun_Features_Combat_Live_AddSessionHeroes"></a> Class AddSessionHeroes

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

These heroes came into the session: those still in it and not in the running fight join it. No page sends it,
whoever saved the change does, so it checks no caller. It never expires. Answers `FightReply`.

```csharp
public sealed record AddSessionHeroes : ITableMessage, IEquatable<AddSessionHeroes>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AddSessionHeroes](DndMcpAICsharpFun.Features.Combat.Live.AddSessionHeroes.md)

#### Implements

[ITableMessage](DndMcpAICsharpFun.Features.Combat.Live.ITableMessage.md), 
[IEquatable<AddSessionHeroes\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddSessionHeroes__ctor_System_Int64_System_Collections_Generic_IReadOnlyList_System_Int64__"></a> AddSessionHeroes\(long, IReadOnlyList<long\>\)

These heroes came into the session: those still in it and not in the running fight join it. No page sends it,
whoever saved the change does, so it checks no caller. It never expires. Answers `FightReply`.

```csharp
public AddSessionHeroes(long CampaignId, IReadOnlyList<long> HeroIds)
```

#### Parameters

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`HeroIds` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddSessionHeroes_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddSessionHeroes_HeroIds"></a> HeroIds

```csharp
public IReadOnlyList<long> HeroIds { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

