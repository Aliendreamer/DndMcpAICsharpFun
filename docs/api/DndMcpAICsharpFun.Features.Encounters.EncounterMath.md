# <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMath"></a> Class EncounterMath

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

Pure, table-driven encounter-building math shared by both D&amp;D editions
(`Edition2014` and `Edition2024`).
No I/O, no DI — everything here is a deterministic function of its inputs so it can be
unit-tested against the published DMG tables without any infrastructure.

```csharp
public static class EncounterMath
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EncounterMath](DndMcpAICsharpFun.Features.Encounters.EncounterMath.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMath_Classify_System_Int32_System_Collections_Generic_IReadOnlyList_System_Int32__System_Int32_DndMcpAICsharpFun_Domain_DndVersion_"></a> Classify\(int, IReadOnlyList<int\>, int, DndVersion\)

Classifies an encounter's total monster XP against the party's budget.
2014: classifies <code>round(totalMonsterXp × Multiplier(...))</code> against [Easy, Medium, Hard, Deadly].
2024: the budgets [Low, Moderate, High] (mapped to Easy/Medium/Hard — there is no 2024 Deadly band) are maxima,
so raw <code class="paramref">totalMonsterXp</code> is rated by the smallest budget that covers it. Above High it stays Hard
(`XpOverBudget` says by how much); no monsters is Trivial.

```csharp
public static Difficulty Classify(int totalMonsterXp, IReadOnlyList<int> levels, int monsterCount, DndVersion ed)
```

#### Parameters

`totalMonsterXp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`levels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`monsterCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMath_CrToXp_System_Double_"></a> CrToXp\(double\)

Looks up the standard XP award for a given Challenge Rating (0, 1/8, 1/4, 1/2, 1..30).

```csharp
public static int CrToXp(double cr)
```

#### Parameters

`cr` [double](https://learn.microsoft.com/dotnet/api/system.double)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMath_HighestCrAtOrBelowXp_System_Int32_"></a> HighestCrAtOrBelowXp\(int\)

Highest defined Challenge Rating (0 through 30) whose `CrToXp` value does not
exceed <code class="paramref">xpBudget</code>. Used to derive a default per-monster CR ceiling from a
target difficulty band's total party XP budget, so a single strong monster can nearly fill
the band without a caller having to reason about the CR→XP table directly. Returns 0 (the
lowest defined CR) if even a CR-0 monster's 10 XP would exceed the budget.

```csharp
public static double HighestCrAtOrBelowXp(int xpBudget)
```

#### Parameters

`xpBudget` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMath_Multiplier_System_Int32_System_Int32_DndMcpAICsharpFun_Domain_DndVersion_"></a> Multiplier\(int, int, DndVersion\)

2014 DMG monster-count XP multiplier, shifted by party size (2024 is always 1.0 —
its budget already accounts for multiple monsters).

```csharp
public static double Multiplier(int monsterCount, int partySize, DndVersion ed)
```

#### Parameters

`monsterCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`partySize` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMath_PartyBudget_System_Collections_Generic_IReadOnlyList_System_Int32__DndMcpAICsharpFun_Domain_DndVersion_"></a> PartyBudget\(IReadOnlyList<int\>, DndVersion\)

Sums the per-character XP thresholds/budgets for the whole party.
2014 returns 4 columns [Easy, Medium, Hard, Deadly]; 2024 returns 3 columns [Low, Moderate, High].

```csharp
public static int[] PartyBudget(IReadOnlyList<int> levels, DndVersion ed)
```

#### Parameters

`levels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterMath_XpOverBudget_System_Int32_System_Collections_Generic_IReadOnlyList_System_Int32__DndMcpAICsharpFun_Domain_DndVersion_"></a> XpOverBudget\(int, IReadOnlyList<int\>, DndVersion\)

How much XP a 2024 encounter is over the party's High budget; 0 within it, and always 0 for 2014,
whose bands have no upper end.

```csharp
public static int XpOverBudget(int totalMonsterXp, IReadOnlyList<int> levels, DndVersion ed)
```

#### Parameters

`totalMonsterXp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`levels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

