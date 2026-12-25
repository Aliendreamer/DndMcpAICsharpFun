# <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView"></a> Class CampaignEncounterView

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

One encounter kept in a campaign. `SourceEncounterId` is null when the source was deleted.

```csharp
public sealed record CampaignEncounterView : IEquatable<CampaignEncounterView>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignEncounterView](DndMcpAICsharpFun.Features.Encounters.CampaignEncounterView.md)

#### Implements

[IEquatable<CampaignEncounterView\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView__ctor_System_Int64_System_Int64_System_Nullable_System_Int64__System_String_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_EncounterMonster__DndMcpAICsharpFun_Features_Encounters_Difficulty_DndMcpAICsharpFun_Features_Encounters_Difficulty_System_Int32_System_Int32_System_String_System_String_System_Collections_Generic_IReadOnlyList_System_Int32__System_String_System_DateTime_System_Boolean_DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_System_Nullable_System_DateTime__System_Boolean_"></a> CampaignEncounterView\(long, long, long?, string?, string, DndVersion, IReadOnlyList<EncounterMonster\>, Difficulty, Difficulty, int, int, string?, string?, IReadOnlyList<int\>, string?, DateTime, bool, EncounterReward?, DateTime?, bool\)

One encounter kept in a campaign. `SourceEncounterId` is null when the source was deleted.

```csharp
public CampaignEncounterView(long Id, long CampaignId, long? SourceEncounterId, string? SourceName, string Name, DndVersion Edition, IReadOnlyList<EncounterMonster> Monsters, Difficulty Target, Difficulty Rated, int TotalXp, int AdjustedXp, string? Environment, string? Theme, IReadOnlyList<int> PartyLevels, string? AddedBy, DateTime AddedAt, bool Defeated = false, EncounterReward? Reward = null, DateTime? RewardGivenAt = null, bool Fighting = false)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`SourceEncounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`SourceName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`Monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

`Target` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

`Rated` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

`TotalXp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`AdjustedXp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Environment` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Theme` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`PartyLevels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`AddedBy` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`AddedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`Defeated` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Reward` [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)?

`RewardGivenAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

`Fighting` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_AddedAt"></a> AddedAt

```csharp
public DateTime AddedAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_AddedBy"></a> AddedBy

```csharp
public string? AddedBy { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_AdjustedXp"></a> AdjustedXp

```csharp
public int AdjustedXp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_Defeated"></a> Defeated

```csharp
public bool Defeated { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_Environment"></a> Environment

```csharp
public string? Environment { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_Fighting"></a> Fighting

```csharp
public bool Fighting { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_Monsters"></a> Monsters

```csharp
public IReadOnlyList<EncounterMonster> Monsters { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_PartyLevels"></a> PartyLevels

```csharp
public IReadOnlyList<int> PartyLevels { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_Rated"></a> Rated

```csharp
public Difficulty Rated { get; init; }
```

#### Property Value

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_Reward"></a> Reward

```csharp
public EncounterReward? Reward { get; init; }
```

#### Property Value

 [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)?

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_RewardGivenAt"></a> RewardGivenAt

```csharp
public DateTime? RewardGivenAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_SourceEncounterId"></a> SourceEncounterId

```csharp
public long? SourceEncounterId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_SourceName"></a> SourceName

```csharp
public string? SourceName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_Target"></a> Target

```csharp
public Difficulty Target { get; init; }
```

#### Property Value

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_Theme"></a> Theme

```csharp
public string? Theme { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_TotalXp"></a> TotalXp

```csharp
public int TotalXp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

