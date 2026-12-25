# <a id="DndMcpAICsharpFun_Features_LevelUp_HeroLevelUpService"></a> Class HeroLevelUpService

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

Runs the level-up wizard against a saved hero: plans the next step and commits one level at a time,
each as its own snapshot. Every call is scoped by the owner; another user's hero id behaves as unauthorized.
Nothing is saved unless the engine accepts the step.

```csharp
public sealed class HeroLevelUpService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroLevelUpService](DndMcpAICsharpFun.Features.LevelUp.HeroLevelUpService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroLevelUpService__ctor_DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine_DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_DndMcpAICsharpFun_Features_Campaigns_HeroRepository_DndMcpAICsharpFun_Features_Dice_IRandomSource_"></a> HeroLevelUpService\(LevelUpEngine, IClassDataSource, HeroRepository, IRandomSource?\)

Runs the level-up wizard against a saved hero: plans the next step and commits one level at a time,
each as its own snapshot. Every call is scoped by the owner; another user's hero id behaves as unauthorized.
Nothing is saved unless the engine accepts the step.

```csharp
public HeroLevelUpService(LevelUpEngine engine, IClassDataSource classes, HeroRepository heroes, IRandomSource? random = null)
```

#### Parameters

`engine` [LevelUpEngine](DndMcpAICsharpFun.Features.LevelUp.LevelUpEngine.md)

`classes` [IClassDataSource](DndMcpAICsharpFun.Features.LevelUp.IClassDataSource.md)

`heroes` [HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

`random` [IRandomSource](DndMcpAICsharpFun.Features.Dice.IRandomSource.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroLevelUpService_AnswerStepAsync_System_Int64_System_Int64_System_Int32_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Int32_System_Threading_CancellationToken_"></a> AnswerStepAsync\(long, long, int, IReadOnlyDictionary<string, string\>, int, CancellationToken\)

Answers the owed choices of the saved step at <code class="paramref">level</code>, replays, and saves one snapshot
labelled "Answered level N". A refused answer throws `ArgumentException` and saves nothing.

```csharp
public Task<ReplayResult> AnswerStepAsync(long heroId, long userId, int level, IReadOnlyDictionary<string, string> answers, int expectedLevel, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`answers` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

`expectedLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ReplayResult](DndMcpAICsharpFun.Features.LevelUp.ReplayResult.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroLevelUpService_ChangeStepClassAsync_System_Int64_System_Int64_System_Int32_System_String_System_Int32_System_Threading_CancellationToken_"></a> ChangeStepClassAsync\(long, long, int, string, int, CancellationToken\)

Makes the step at <code class="paramref">level</code> a level of <code class="paramref">newClass</code>, replays, and saves one
snapshot labelled "Edited classes". An edit the engine refuses throws `ArgumentException` and saves nothing.

```csharp
public Task<ReplayResult> ChangeStepClassAsync(long heroId, long userId, int level, string newClass, int expectedLevel, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`newClass` [string](https://learn.microsoft.com/dotnet/api/system.string)

`expectedLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ReplayResult](DndMcpAICsharpFun.Features.LevelUp.ReplayResult.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroLevelUpService_ClassOptionsAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> ClassOptionsAsync\(long, long, CancellationToken\)

The classes the hero may take its next level in, with the reason a closed one is closed.

```csharp
public Task<IReadOnlyList<ClassOption>> ClassOptionsAsync(long heroId, long userId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ClassOption](DndMcpAICsharpFun.Features.LevelUp.ClassOption.md)\>\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroLevelUpService_ClassOptionsAtAsync_System_Int64_System_Int64_System_Int32_System_Threading_CancellationToken_"></a> ClassOptionsAtAsync\(long, long, int, CancellationToken\)

The classes the step at <code class="paramref">level</code> could be taken in, judged on the hero as it stood just
before that level (not the next-level reasons of `ClassOptionsAsync`).

```csharp
public Task<IReadOnlyList<ClassOption>> ClassOptionsAtAsync(long heroId, long userId, int level, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ClassOption](DndMcpAICsharpFun.Features.LevelUp.ClassOption.md)\>\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroLevelUpService_CommitStepAsync_System_Int64_System_Int64_System_Int32_DndMcpAICsharpFun_Domain_LevelStep_System_Threading_CancellationToken_"></a> CommitStepAsync\(long, long, int, LevelStep, CancellationToken\)

Applies one step through the engine, then saves one snapshot labelled "Level N (Class M)". The engine
throws `ArgumentException` for a refused pick; in that case nothing is saved.

```csharp
public Task<ReplayResult> CommitStepAsync(long heroId, long userId, int expectedLevel, LevelStep step, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`expectedLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

The hero's level the player planned from; a different saved level (another tab
took a level meanwhile) is refused.

`step` [LevelStep](DndMcpAICsharpFun.Domain.LevelStep.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ReplayResult](DndMcpAICsharpFun.Features.LevelUp.ReplayResult.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroLevelUpService_NextAsync_System_Int64_System_Int64_System_Threading_CancellationToken_System_String_System_String_"></a> NextAsync\(long, long, CancellationToken, string?, string?\)

The plan for the hero's next level in <code class="paramref">className</code> (default: the class last taken);
null when the hero is already level 20.

```csharp
public Task<StepPlan?> NextAsync(long heroId, long userId, CancellationToken ct, string? className = null, string? subclass = null)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`subclass` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[StepPlan](DndMcpAICsharpFun.Features.LevelUp.StepPlan.md)?\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroLevelUpService_PendingAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> PendingAsync\(long, long, CancellationToken\)

The choices the hero's saved steps still owe an answer for (after a class edit, for instance).

```csharp
public Task<IReadOnlyList<PendingChoice>> PendingAsync(long heroId, long userId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PendingChoice](DndMcpAICsharpFun.Features.LevelUp.PendingChoice.md)\>\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroLevelUpService_PlanPendingAsync_System_Int64_System_Int64_System_Int32_System_Threading_CancellationToken_System_String_"></a> PlanPendingAsync\(long, long, int, CancellationToken, string?\)

The unanswered choices of the saved step at <code class="paramref">level</code>, with their options.

```csharp
public Task<StepPlan> PlanPendingAsync(long heroId, long userId, int level, CancellationToken ct, string? subclass = null)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`subclass` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[StepPlan](DndMcpAICsharpFun.Features.LevelUp.StepPlan.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroLevelUpService_RecomputeAsync_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> RecomputeAsync\(CharacterSheet, DndVersion, CancellationToken\)

A practice hero's edited sheet (its equipment or attunement changed) replayed, so every value the engine works
out, magic item bonuses included, is current. Hand edits the sheet carries are kept. Nothing is saved.

```csharp
public Task<CharacterSheet> RecomputeAsync(CharacterSheet edited, DndVersion edition, CancellationToken ct)
```

#### Parameters

`edited` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroLevelUpService_RemoveClassAsync_System_Int64_System_Int64_System_String_System_String_System_Int32_System_Threading_CancellationToken_"></a> RemoveClassAsync\(long, long, string, string, int, CancellationToken\)

Gives the levels of <code class="paramref">removed</code> to <code class="paramref">reassignTo</code>, replays, and saves one
snapshot labelled "Edited classes".

```csharp
public Task<ReplayResult> RemoveClassAsync(long heroId, long userId, string removed, string reassignTo, int expectedLevel, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`removed` [string](https://learn.microsoft.com/dotnet/api/system.string)

`reassignTo` [string](https://learn.microsoft.com/dotnet/api/system.string)

`expectedLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ReplayResult](DndMcpAICsharpFun.Features.LevelUp.ReplayResult.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroLevelUpService_RollHitDie_System_Int32_"></a> RollHitDie\(int\)

One roll of a hit die, for a level that is being planned.

```csharp
public int RollHitDie(int faces)
```

#### Parameters

`faces` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroLevelUpService_SetHpRollAsync_System_Int64_System_Int64_System_Int32_System_Boolean_System_Int32_System_Threading_CancellationToken_"></a> SetHpRollAsync\(long, long, int, bool, int, CancellationToken\)

Uses the app's hit die roll for the step at <code class="paramref">level</code> (rolled once and kept) or the fixed value,
replays, and saves one snapshot labelled "Edited HP roll". A level the engine refuses throws
`ArgumentException` and saves nothing.

```csharp
public Task<ReplayResult> SetHpRollAsync(long heroId, long userId, int level, bool rolled, int expectedLevel, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`rolled` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`expectedLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ReplayResult](DndMcpAICsharpFun.Features.LevelUp.ReplayResult.md)\>

