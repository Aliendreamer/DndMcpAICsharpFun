# <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAssessment"></a> Class EncounterAssessment

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

The result of rating a party+monster list encounter: its difficulty, XP totals, the party's
band boundaries (so a caller can say "Deadly starts at N", or in 2024 "up to N XP"), and the monsters assessed.
`XpOverBudget` is set only for a 2024 encounter above the High budget.

```csharp
public sealed record EncounterAssessment : IEquatable<EncounterAssessment>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EncounterAssessment](DndMcpAICsharpFun.Features.Encounters.EncounterAssessment.md)

#### Implements

[IEquatable<EncounterAssessment\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAssessment__ctor_DndMcpAICsharpFun_Features_Encounters_Difficulty_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_BandBoundary__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_MonsterRef__System_Nullable_System_Int32__"></a> EncounterAssessment\(Difficulty, int, int, IReadOnlyList<BandBoundary\>, IReadOnlyList<MonsterRef\>, int?\)

The result of rating a party+monster list encounter: its difficulty, XP totals, the party's
band boundaries (so a caller can say "Deadly starts at N", or in 2024 "up to N XP"), and the monsters assessed.
`XpOverBudget` is set only for a 2024 encounter above the High budget.

```csharp
public EncounterAssessment(Difficulty Difficulty, int TotalMonsterXp, int AdjustedXp, IReadOnlyList<BandBoundary> Boundaries, IReadOnlyList<MonsterRef> Monsters, int? XpOverBudget = null)
```

#### Parameters

`Difficulty` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

`TotalMonsterXp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`AdjustedXp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Boundaries` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BandBoundary](DndMcpAICsharpFun.Features.Encounters.BandBoundary.md)\>

`Monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>

`XpOverBudget` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAssessment_AdjustedXp"></a> AdjustedXp

```csharp
public int AdjustedXp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAssessment_Boundaries"></a> Boundaries

```csharp
public IReadOnlyList<BandBoundary> Boundaries { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BandBoundary](DndMcpAICsharpFun.Features.Encounters.BandBoundary.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAssessment_Difficulty"></a> Difficulty

```csharp
public Difficulty Difficulty { get; init; }
```

#### Property Value

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAssessment_Monsters"></a> Monsters

```csharp
public IReadOnlyList<MonsterRef> Monsters { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAssessment_TotalMonsterXp"></a> TotalMonsterXp

```csharp
public int TotalMonsterXp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAssessment_XpOverBudget"></a> XpOverBudget

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public int? XpOverBudget { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

