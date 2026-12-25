# <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDraft"></a> Class EncounterDraft

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

What a user hands over to keep an encounter (the panel's built encounter plus how it was asked for).

```csharp
public sealed record EncounterDraft : IEquatable<EncounterDraft>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EncounterDraft](DndMcpAICsharpFun.Features.Encounters.EncounterDraft.md)

#### Implements

[IEquatable<EncounterDraft\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDraft__ctor_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_EncounterMonster__DndMcpAICsharpFun_Features_Encounters_Difficulty_DndMcpAICsharpFun_Features_Encounters_Difficulty_System_Int32_System_Int32_System_String_System_String_System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_System_Int64__DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_"></a> EncounterDraft\(string, DndVersion, IReadOnlyList<EncounterMonster\>, Difficulty, Difficulty, int, int, string?, string?, IReadOnlyList<int\>, IReadOnlyList<long\>?, EncounterReward?\)

What a user hands over to keep an encounter (the panel's built encounter plus how it was asked for).

```csharp
public EncounterDraft(string Name, DndVersion Edition, IReadOnlyList<EncounterMonster> Monsters, Difficulty Target, Difficulty Rated, int TotalXp, int AdjustedXp, string? Environment, string? Theme, IReadOnlyList<int> PartyLevels, IReadOnlyList<long>? PartyHeroIds = null, EncounterReward? Reward = null)
```

#### Parameters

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

`PartyHeroIds` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>?

`Reward` [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDraft_AdjustedXp"></a> AdjustedXp

```csharp
public int AdjustedXp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDraft_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDraft_Environment"></a> Environment

```csharp
public string? Environment { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDraft_Monsters"></a> Monsters

```csharp
public IReadOnlyList<EncounterMonster> Monsters { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDraft_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDraft_PartyHeroIds"></a> PartyHeroIds

```csharp
public IReadOnlyList<long>? PartyHeroIds { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>?

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDraft_PartyLevels"></a> PartyLevels

```csharp
public IReadOnlyList<int> PartyLevels { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDraft_Rated"></a> Rated

```csharp
public Difficulty Rated { get; init; }
```

#### Property Value

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDraft_Reward"></a> Reward

```csharp
public EncounterReward? Reward { get; init; }
```

#### Property Value

 [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)?

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDraft_Target"></a> Target

```csharp
public Difficulty Target { get; init; }
```

#### Property Value

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDraft_Theme"></a> Theme

```csharp
public string? Theme { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterDraft_TotalXp"></a> TotalXp

```csharp
public int TotalXp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

