# <a id="DndMcpAICsharpFun_Features_Encounters_EncounterGenerator"></a> Class EncounterGenerator

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

Builds an encounter toward a target difficulty band by greedily adding monster candidates and
re-rating the running set with the shared `EncounterAssessor` after every addition,
so a build can never disagree with what `Assess` would report for
the very same monster list. Re-assessing after each addition also folds the 2014 monster-count
multiplier (which can jump the assessed band the moment a new monster is added) into the
stopping condition itself, instead of requiring the caller to reason about it separately.
A 2024 budget is a maximum: there the build goes on while the total stays within the target's budget.

```csharp
public sealed class EncounterGenerator
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EncounterGenerator](DndMcpAICsharpFun.Features.Encounters.EncounterGenerator.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterGenerator__ctor_DndMcpAICsharpFun_Features_Encounters_IEncounterMonsterSource_DndMcpAICsharpFun_Features_Encounters_EncounterAssessor_DndMcpAICsharpFun_Features_Dice_IRandomSource_"></a> EncounterGenerator\(IEncounterMonsterSource, EncounterAssessor, IRandomSource?\)

Builds an encounter toward a target difficulty band by greedily adding monster candidates and
re-rating the running set with the shared `EncounterAssessor` after every addition,
so a build can never disagree with what `Assess` would report for
the very same monster list. Re-assessing after each addition also folds the 2014 monster-count
multiplier (which can jump the assessed band the moment a new monster is added) into the
stopping condition itself, instead of requiring the caller to reason about it separately.
A 2024 budget is a maximum: there the build goes on while the total stays within the target's budget.

```csharp
public EncounterGenerator(IEncounterMonsterSource source, EncounterAssessor assessor, IRandomSource? random = null)
```

#### Parameters

`source` [IEncounterMonsterSource](DndMcpAICsharpFun.Features.Encounters.IEncounterMonsterSource.md)

`assessor` [EncounterAssessor](DndMcpAICsharpFun.Features.Encounters.EncounterAssessor.md)

`random` [IRandomSource](DndMcpAICsharpFun.Features.Dice.IRandomSource.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterGenerator_BuildAsync_System_Collections_Generic_IReadOnlyList_System_Int32__DndMcpAICsharpFun_Features_Encounters_Difficulty_DndMcpAICsharpFun_Domain_DndVersion_System_String_System_Nullable_System_Double__System_Nullable_System_Double__System_Threading_CancellationToken_System_String_System_Boolean_"></a> BuildAsync\(IReadOnlyList<int\>, Difficulty, DndVersion, string?, double?, double?, CancellationToken, string?, bool\)

Builds an encounter for <code class="paramref">partyLevels</code> toward <code class="paramref">target</code>.

```csharp
public Task<BuiltEncounter> BuildAsync(IReadOnlyList<int> partyLevels, Difficulty target, DndVersion ed, string? theme, double? crLte, double? crGte, CancellationToken ct, string? environment = null, bool variety = false)
```

#### Parameters

`partyLevels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`target` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`theme` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`crLte` [double](https://learn.microsoft.com/dotnet/api/system.double)?

Optional CR upper bound for candidates; derived from the target
difficulty band's own XP budget when omitted (see the derivation comment in the body).

`crGte` [double](https://learn.microsoft.com/dotnet/api/system.double)?

Optional CR lower bound for candidates; a fixed low floor when omitted.

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`environment` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`variety` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BuiltEncounter](DndMcpAICsharpFun.Features.Encounters.BuiltEncounter.md)\>

