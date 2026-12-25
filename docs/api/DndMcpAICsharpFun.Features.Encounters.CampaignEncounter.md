# <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter"></a> Class CampaignEncounter

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

A copy of an encounter kept in a campaign: editing or deleting the source later never changes it. Visible to the
campaign's Owner and Co-DMs only.

```csharp
public sealed class CampaignEncounter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignEncounter](DndMcpAICsharpFun.Features.Encounters.CampaignEncounter.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_AddedAt"></a> AddedAt

```csharp
public DateTime AddedAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_AddedByUserId"></a> AddedByUserId

Who added it; null once that account is gone.

```csharp
public long? AddedByUserId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_AdjustedXp"></a> AdjustedXp

```csharp
public int AdjustedXp { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_Edition"></a> Edition

```csharp
public DndVersion Edition { get; set; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_Environment"></a> Environment

```csharp
public string? Environment { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_Id"></a> Id

```csharp
public long Id { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_Monsters"></a> Monsters

```csharp
public List<EncounterMonster> Monsters { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_Name"></a> Name

```csharp
public string Name { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_PartyLevels"></a> PartyLevels

```csharp
public List<int> PartyLevels { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_Rated"></a> Rated

```csharp
public Difficulty Rated { get; set; }
```

#### Property Value

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_Reward"></a> Reward

The copy's own reward; see `Reward`.

```csharp
public EncounterReward? Reward { get; set; }
```

#### Property Value

 [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)?

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_RewardGivenAt"></a> RewardGivenAt

When the reward was given to the party; once set, the reward is neither changed nor given again.

```csharp
public DateTime? RewardGivenAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_SourceEncounterId"></a> SourceEncounterId

The encounter it was copied from; null once that encounter is deleted.

```csharp
public long? SourceEncounterId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_Target"></a> Target

```csharp
public Difficulty Target { get; set; }
```

#### Property Value

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_Theme"></a> Theme

```csharp
public string? Theme { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_CampaignEncounter_TotalXp"></a> TotalXp

```csharp
public int TotalXp { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

