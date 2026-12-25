# <a id="DndMcpAICsharpFun_Features_Encounters_LiveRating"></a> Class LiveRating

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

The rating of the encounter being built, recomputed on every change: the XP totals, the 2014 group multiplier
(1.0 in 2024), the band, the party's band boundaries and the room left to the target band. Every number comes from
`EncounterMath` through `EncounterAssessor`.

```csharp
public sealed record LiveRating : IEquatable<LiveRating>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LiveRating](DndMcpAICsharpFun.Features.Encounters.LiveRating.md)

#### Implements

[IEquatable<LiveRating\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_LiveRating__ctor_DndMcpAICsharpFun_Features_Encounters_Difficulty_System_Int32_System_Double_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_BandBoundary__DndMcpAICsharpFun_Features_Encounters_Difficulty_System_Int32_System_String_DndMcpAICsharpFun_Features_Encounters_EncounterAssessment_"></a> LiveRating\(Difficulty, int, double, int, IReadOnlyList<BandBoundary\>, Difficulty, int, string, EncounterAssessment\)

The rating of the encounter being built, recomputed on every change: the XP totals, the 2014 group multiplier
(1.0 in 2024), the band, the party's band boundaries and the room left to the target band. Every number comes from
`EncounterMath` through `EncounterAssessor`.

```csharp
public LiveRating(Difficulty Band, int TotalXp, double Multiplier, int AdjustedXp, IReadOnlyList<BandBoundary> Boundaries, Difficulty Target, int XpToTarget, string RoomText, EncounterAssessment Assessment)
```

#### Parameters

`Band` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

`TotalXp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Multiplier` [double](https://learn.microsoft.com/dotnet/api/system.double)

`AdjustedXp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Boundaries` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BandBoundary](DndMcpAICsharpFun.Features.Encounters.BandBoundary.md)\>

`Target` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

`XpToTarget` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`RoomText` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Assessment` [EncounterAssessment](DndMcpAICsharpFun.Features.Encounters.EncounterAssessment.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_LiveRating_AdjustedXp"></a> AdjustedXp

```csharp
public int AdjustedXp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_LiveRating_Assessment"></a> Assessment

```csharp
public EncounterAssessment Assessment { get; init; }
```

#### Property Value

 [EncounterAssessment](DndMcpAICsharpFun.Features.Encounters.EncounterAssessment.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_LiveRating_Band"></a> Band

```csharp
public Difficulty Band { get; init; }
```

#### Property Value

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_LiveRating_Boundaries"></a> Boundaries

```csharp
public IReadOnlyList<BandBoundary> Boundaries { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BandBoundary](DndMcpAICsharpFun.Features.Encounters.BandBoundary.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_LiveRating_BoundaryText"></a> BoundaryText

"Easy 100 · Medium 200 · Hard 300 · Deadly 400": where each band starts for the party (2014), or
"Easy up to 100 · …": the most each takes (2024).

```csharp
public string BoundaryText { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_LiveRating_Multiplier"></a> Multiplier

```csharp
public double Multiplier { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Encounters_LiveRating_OnTarget"></a> OnTarget

Rated as the target band and, in 2024, within its budget.

```csharp
public bool OnTarget { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_LiveRating_RoomText"></a> RoomText

```csharp
public string RoomText { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_LiveRating_Target"></a> Target

```csharp
public Difficulty Target { get; init; }
```

#### Property Value

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_LiveRating_TotalXp"></a> TotalXp

```csharp
public int TotalXp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_LiveRating_XpOverTarget"></a> XpOverTarget

How far a 2024 encounter is over the target band's budget; always 0 in 2014.

```csharp
public int XpOverTarget { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_LiveRating_XpToTarget"></a> XpToTarget

```csharp
public int XpToTarget { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_LiveRating_Compute_System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_MonsterRef__DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Features_Encounters_Difficulty_"></a> Compute\(IReadOnlyList<int\>, IReadOnlyList<MonsterRef\>, DndVersion, Difficulty\)

```csharp
public static LiveRating Compute(IReadOnlyList<int> party, IReadOnlyList<MonsterRef> monsters, DndVersion ed, Difficulty target)
```

#### Parameters

`party` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

One level per hero.

`monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`target` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

The band the builder is aiming for (Deadly counts as Hard in 2024, which has no Deadly).

#### Returns

 [LiveRating](DndMcpAICsharpFun.Features.Encounters.LiveRating.md)

