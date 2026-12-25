# <a id="DndMcpAICsharpFun_Features_Combat_Live_FollowHeroMaxHp"></a> Class FollowHeroMaxHp

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

A hero's hit point maximum changed outside the fight. Not a `FightCommand`: no page sends it,
whoever saved the change does. It never expires: the change is saved already. Answers `FightReply`.

```csharp
public sealed record FollowHeroMaxHp : ITableMessage, IEquatable<FollowHeroMaxHp>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FollowHeroMaxHp](DndMcpAICsharpFun.Features.Combat.Live.FollowHeroMaxHp.md)

#### Implements

[ITableMessage](DndMcpAICsharpFun.Features.Combat.Live.ITableMessage.md), 
[IEquatable<FollowHeroMaxHp\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FollowHeroMaxHp__ctor_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_HeroMaxChange_"></a> FollowHeroMaxHp\(long, long, HeroMaxChange\)

A hero's hit point maximum changed outside the fight. Not a `FightCommand`: no page sends it,
whoever saved the change does. It never expires: the change is saved already. Answers `FightReply`.

```csharp
public FollowHeroMaxHp(long CampaignId, long HeroId, HeroMaxChange Change)
```

#### Parameters

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Change` [HeroMaxChange](DndMcpAICsharpFun.Features.Combat.Live.HeroMaxChange.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FollowHeroMaxHp_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FollowHeroMaxHp_Change"></a> Change

```csharp
public HeroMaxChange Change { get; init; }
```

#### Property Value

 [HeroMaxChange](DndMcpAICsharpFun.Features.Combat.Live.HeroMaxChange.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FollowHeroMaxHp_HeroId"></a> HeroId

```csharp
public long HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

