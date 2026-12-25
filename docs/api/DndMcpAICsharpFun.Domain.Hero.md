# <a id="DndMcpAICsharpFun_Domain_Hero"></a> Class Hero

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record Hero : IEquatable<Hero>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Hero](DndMcpAICsharpFun.Domain.Hero.md)

#### Implements

[IEquatable<Hero\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Hero__ctor_System_Int64_System_Nullable_System_Int64__System_String_System_DateTime_"></a> Hero\(long, long?, string, DateTime\)

```csharp
public Hero(long Id, long? CampaignId, string Name, DateTime CreatedAt)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`CreatedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Hero_BuildId"></a> BuildId

The curated build this hero follows; null when none (cleared if the build is deleted).

```csharp
public int? BuildId { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Hero_CampaignId"></a> CampaignId

```csharp
public long? CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Domain_Hero_CreatedAt"></a> CreatedAt

```csharp
public DateTime CreatedAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Domain_Hero_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_Hero_LatestSnapshot"></a> LatestSnapshot

Latest snapshot, populated by the repository as a projection (not a mapped column).

```csharp
public HeroSnapshot? LatestSnapshot { get; set; }
```

#### Property Value

 [HeroSnapshot](DndMcpAICsharpFun.Domain.HeroSnapshot.md)?

### <a id="DndMcpAICsharpFun_Domain_Hero_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Hero_PracticeEdition"></a> PracticeEdition

Edition of a practice hero (no campaign); null while the hero belongs to a campaign.

```csharp
public DndVersion? PracticeEdition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

### <a id="DndMcpAICsharpFun_Domain_Hero_Standing"></a> Standing

Active, former or dead. The database changes it through checked functions only.

```csharp
public HeroStanding Standing { get; init; }
```

#### Property Value

 [HeroStanding](DndMcpAICsharpFun.Domain.HeroStanding.md)

### <a id="DndMcpAICsharpFun_Domain_Hero_State"></a> State

What the hero has used up now (not mapped either); filled wherever `LatestSnapshot` is.

```csharp
public HeroState? State { get; set; }
```

#### Property Value

 [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)?

### <a id="DndMcpAICsharpFun_Domain_Hero_UserId"></a> UserId

Owner of the hero (campaign-less practice heroes have no campaign to derive it from).

```csharp
public long UserId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

