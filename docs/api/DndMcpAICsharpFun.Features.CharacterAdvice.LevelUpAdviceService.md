# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpAdviceService"></a> Class LevelUpAdviceService

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

Ownership-gated orchestrator for level-up advice: resolves the caller-owned snapshot, builds the
candidate class list (existing classes to advance, plus — when requested — legal multiclass dips),
grounds each candidate against the typed <code>dnd_entities</code> store, runs the deterministic
`LevelUpPlanner`, and fills every open choice with real cited options. A candidate whose
class entity cannot be found in the typed store is skipped rather than fabricated — the grounding
contract. An illegal multiclass dip (failing `CanMulticlassInto`) is
simply never added as a candidate; it is neither recommended nor silently invented.

```csharp
public sealed class LevelUpAdviceService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LevelUpAdviceService](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpAdviceService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpAdviceService__ctor_DndMcpAICsharpFun_Features_Campaigns_HeroRepository_DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpPlanner_DndMcpAICsharpFun_Features_CharacterAdvice_EntityOptionProvider_DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_"></a> LevelUpAdviceService\(HeroRepository, LevelUpPlanner, EntityOptionProvider, IClassDataSource?\)

Ownership-gated orchestrator for level-up advice: resolves the caller-owned snapshot, builds the
candidate class list (existing classes to advance, plus — when requested — legal multiclass dips),
grounds each candidate against the typed <code>dnd_entities</code> store, runs the deterministic
`LevelUpPlanner`, and fills every open choice with real cited options. A candidate whose
class entity cannot be found in the typed store is skipped rather than fabricated — the grounding
contract. An illegal multiclass dip (failing `CanMulticlassInto`) is
simply never added as a candidate; it is neither recommended nor silently invented.

```csharp
public LevelUpAdviceService(HeroRepository heroes, LevelUpPlanner planner, EntityOptionProvider options, IClassDataSource? classData = null)
```

#### Parameters

`heroes` [HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

`planner` [LevelUpPlanner](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpPlanner.md)

`options` [EntityOptionProvider](DndMcpAICsharpFun.Features.CharacterAdvice.EntityOptionProvider.md)

`classData` [IClassDataSource](DndMcpAICsharpFun.Features.LevelUp.IClassDataSource.md)?

## Fields

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpAdviceService_HerolessDipNote"></a> HerolessDipNote

```csharp
public const string HerolessDipNote = "Multiclass options need your ability scores: save a hero to see them"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpAdviceService_HerolessHpNote"></a> HerolessHpNote

```csharp
public const string HerolessHpNote = "HP gain shown without your Constitution modifier: add it."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpAdviceService_PlanForClassAsync_System_String_System_Int32_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_String_System_Boolean_System_Threading_CancellationToken_System_String_"></a> PlanForClassAsync\(string, int, string?, DndVersion, string?, bool, CancellationToken, string?\)

Plans from a class and level when the caller has no saved hero: a synthetic one-class sheet (every
ability score 10) goes through the same grounded path as a hero's sheet. No dips are offered.

```csharp
public Task<LevelUpAdvice> PlanForClassAsync(string className, int currentLevel, string? subclass, DndVersion edition, string? targetClass, bool considerDip, CancellationToken ct, string? extraNote = null)
```

#### Parameters

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)

`currentLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`subclass` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`targetClass` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`considerDip` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`extraNote` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[LevelUpAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpAdvice.md)\>

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpAdviceService_PlanForUserAsync_System_Int64_System_Int64_System_String_System_Boolean_System_Threading_CancellationToken_"></a> PlanForUserAsync\(long, long, string?, bool, CancellationToken\)

```csharp
public Task<LevelUpAdvice> PlanForUserAsync(long heroSnapshotId, long userId, string? targetClass, bool considerDip, CancellationToken ct)
```

#### Parameters

`heroSnapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`targetClass` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`considerDip` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[LevelUpAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpAdvice.md)\>

