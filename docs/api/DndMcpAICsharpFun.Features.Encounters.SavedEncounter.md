# <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter"></a> Class SavedEncounter

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

A user's named encounter. Row-level security: only its owner reads or writes it.

```csharp
public sealed class SavedEncounter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SavedEncounter](DndMcpAICsharpFun.Features.Encounters.SavedEncounter.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter_AdjustedXp"></a> AdjustedXp

```csharp
public int AdjustedXp { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter_CreatedAt"></a> CreatedAt

```csharp
public DateTime CreatedAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter_Edition"></a> Edition

```csharp
public DndVersion Edition { get; set; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter_Environment"></a> Environment

```csharp
public string? Environment { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter_Id"></a> Id

```csharp
public long Id { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter_Monsters"></a> Monsters

```csharp
public List<EncounterMonster> Monsters { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter_Name"></a> Name

```csharp
public string Name { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter_PartyHeroIds"></a> PartyHeroIds

The real heroes the party was made of (their total levels are in `PartyLevels`); empty for a quick party.
Loading restores those the reader can still read.

```csharp
public List<long> PartyHeroIds { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter_PartyLevels"></a> PartyLevels

The party it was rated for: one level per hero.

```csharp
public List<int> PartyLevels { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter_Rated"></a> Rated

The rating of the monsters for the party used, when it was saved.

```csharp
public Difficulty Rated { get; set; }
```

#### Property Value

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter_Reward"></a> Reward

What it gives; null when it never had a reward (an empty one means "No reward").

```csharp
public EncounterReward? Reward { get; set; }
```

#### Property Value

 [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)?

### <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter_Target"></a> Target

The difficulty the builder was asked for.

```csharp
public Difficulty Target { get; set; }
```

#### Property Value

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter_Theme"></a> Theme

```csharp
public string? Theme { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter_TotalXp"></a> TotalXp

```csharp
public int TotalXp { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter_UpdatedAt"></a> UpdatedAt

```csharp
public DateTime UpdatedAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Features_Encounters_SavedEncounter_UserId"></a> UserId

```csharp
public long UserId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

