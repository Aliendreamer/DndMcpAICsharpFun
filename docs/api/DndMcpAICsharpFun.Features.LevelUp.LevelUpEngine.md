# <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine"></a> Class LevelUpEngine

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

The deterministic level-up engine: plans one step (the due choices with cited options) and replays a level
history into a sheet. No language model; every option comes from `IClassDataSource`. Replay is pure:
it returns a new sheet and never touches the input or any store.

```csharp
public sealed class LevelUpEngine
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LevelUpEngine](DndMcpAICsharpFun.Features.LevelUp.LevelUpEngine.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine__ctor_DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpPlanner_DndMcpAICsharpFun_Features_Equipment_IEquipmentCatalog_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine__"></a> LevelUpEngine\(IClassDataSource, LevelUpPlanner, IEquipmentCatalog?, ILogger<LevelUpEngine\>?\)

The deterministic level-up engine: plans one step (the due choices with cited options) and replays a level
history into a sheet. No language model; every option comes from `IClassDataSource`. Replay is pure:
it returns a new sheet and never touches the input or any store.

```csharp
public LevelUpEngine(IClassDataSource data, LevelUpPlanner planner, IEquipmentCatalog? equipment = null, ILogger<LevelUpEngine>? log = null)
```

#### Parameters

`data` [IClassDataSource](DndMcpAICsharpFun.Features.LevelUp.IClassDataSource.md)

`planner` [LevelUpPlanner](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpPlanner.md)

`equipment` [IEquipmentCatalog](DndMcpAICsharpFun.Features.Equipment.IEquipmentCatalog.md)?

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[LevelUpEngine](DndMcpAICsharpFun.Features.LevelUp.LevelUpEngine.md)\>?

## Fields

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine_MaxLevel"></a> MaxLevel

```csharp
public const int MaxLevel = 20
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine_AnswerStepAsync_DndMcpAICsharpFun_Domain_CharacterSheet_System_Int32_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> AnswerStepAsync\(CharacterSheet, int, IReadOnlyDictionary<string, string\>, DndVersion, CancellationToken\)

Records answers for the choices a step at <code class="paramref">level</code> still owes and replays. A missing or
refused answer throws `ArgumentException`; the input sheet is never changed.

```csharp
public Task<ReplayResult> AnswerStepAsync(CharacterSheet sheet, int level, IReadOnlyDictionary<string, string> answers, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`answers` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ReplayResult](DndMcpAICsharpFun.Features.LevelUp.ReplayResult.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine_ApplyStepAsync_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_LevelStep_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> ApplyStepAsync\(CharacterSheet, LevelStep, DndVersion, CancellationToken\)

```csharp
public Task<ReplayResult> ApplyStepAsync(CharacterSheet sheet, LevelStep step, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`step` [LevelStep](DndMcpAICsharpFun.Domain.LevelStep.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ReplayResult](DndMcpAICsharpFun.Features.LevelUp.ReplayResult.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine_AttuneAsync_DndMcpAICsharpFun_Domain_CharacterSheet_System_String_System_Boolean_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> AttuneAsync\(CharacterSheet, string, bool, DndVersion, CancellationToken\)

Attunes the hero to (or releases it from) an equipment item and replays. A refused attunement throws
`ArgumentException` with the reason.

```csharp
public Task<ReplayResult> AttuneAsync(CharacterSheet sheet, string item, bool attuned, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`item` [string](https://learn.microsoft.com/dotnet/api/system.string)

`attuned` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ReplayResult](DndMcpAICsharpFun.Features.LevelUp.ReplayResult.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine_AttuneErrorAsync_DndMcpAICsharpFun_Domain_CharacterSheet_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> AttuneErrorAsync\(CharacterSheet, string, DndVersion, CancellationToken\)

Why the hero cannot attune to <code class="paramref">item</code> now (not carried, not a magic item on file, needs no
attunement, or already attuned to three items); null when it can. An item the hero is attuned to already is fine.

```csharp
public Task<string?> AttuneErrorAsync(CharacterSheet sheet, string item, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`item` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine_ChangeStepClassAsync_DndMcpAICsharpFun_Domain_CharacterSheet_System_Int32_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> ChangeStepClassAsync\(CharacterSheet, int, string, DndVersion, CancellationToken\)

Makes the level-up step at <code class="paramref">level</code> a level of <code class="paramref">newClass</code> and replays.
Only levels in the history can be edited, never the levels a hero was imported with. Pure: returns a new sheet.

```csharp
public Task<ReplayResult> ChangeStepClassAsync(CharacterSheet sheet, int level, string newClass, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`newClass` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ReplayResult](DndMcpAICsharpFun.Features.LevelUp.ReplayResult.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine_ClassOptionsAsync_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> ClassOptionsAsync\(CharacterSheet, DndVersion, CancellationToken\)

Every class of the edition, and whether the hero may take a level in it now: a class the hero already
has is always open; any other needs the ability scores of the new class and of every current class.

```csharp
public Task<IReadOnlyList<ClassOption>> ClassOptionsAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ClassOption](DndMcpAICsharpFun.Features.LevelUp.ClassOption.md)\>\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine_ClassOptionsAtAsync_DndMcpAICsharpFun_Domain_CharacterSheet_System_Int32_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> ClassOptionsAtAsync\(CharacterSheet, int, DndVersion, CancellationToken\)

The classes the step at <code class="paramref">level</code> could be taken in, judged on the hero as it stood just
before that level (what a class edit of that level is checked against).

```csharp
public Task<IReadOnlyList<ClassOption>> ClassOptionsAtAsync(CharacterSheet sheet, int level, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ClassOption](DndMcpAICsharpFun.Features.LevelUp.ClassOption.md)\>\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine_PlanExistingStepAsync_DndMcpAICsharpFun_Domain_CharacterSheet_System_Int32_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_System_String_"></a> PlanExistingStepAsync\(CharacterSheet, int, DndVersion, CancellationToken, string?\)

The choices a recorded step at <code class="paramref">level</code> still owes (due at its class level, no answer
recorded), planned from the hero as it stood just before that level. Pure; saves nothing.

```csharp
public Task<StepPlan> PlanExistingStepAsync(CharacterSheet sheet, int level, DndVersion edition, CancellationToken ct, string? chosenSubclass = null)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`chosenSubclass` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[StepPlan](DndMcpAICsharpFun.Features.LevelUp.StepPlan.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine_PlanStepAsync_DndMcpAICsharpFun_Domain_CharacterSheet_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_System_String_"></a> PlanStepAsync\(CharacterSheet, string, DndVersion, CancellationToken, string?\)

```csharp
public Task<StepPlan> PlanStepAsync(CharacterSheet sheet, string className, DndVersion edition, CancellationToken ct, string? chosenSubclass = null)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`chosenSubclass` [string](https://learn.microsoft.com/dotnet/api/system.string)?

The subclass already picked for this step, when the page re-plans after that pick.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[StepPlan](DndMcpAICsharpFun.Features.LevelUp.StepPlan.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine_RemoveClassAsync_DndMcpAICsharpFun_Domain_CharacterSheet_System_String_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> RemoveClassAsync\(CharacterSheet, string, string, DndVersion, CancellationToken\)

Gives every level taken in <code class="paramref">removed</code> to <code class="paramref">reassignTo</code> and replays. Choices
still due at the new (class, class level) are kept; the others are listed as dropped or pending.

```csharp
public Task<ReplayResult> RemoveClassAsync(CharacterSheet sheet, string removed, string reassignTo, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`removed` [string](https://learn.microsoft.com/dotnet/api/system.string)

`reassignTo` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ReplayResult](DndMcpAICsharpFun.Features.LevelUp.ReplayResult.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine_ReplayAsync_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> ReplayAsync\(CharacterSheet, DndVersion, CancellationToken\)

```csharp
public Task<ReplayResult> ReplayAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ReplayResult](DndMcpAICsharpFun.Features.LevelUp.ReplayResult.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine_SetHpRollAsync_DndMcpAICsharpFun_Domain_CharacterSheet_System_Int32_System_Func_System_Int32_System_Int32__DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> SetHpRollAsync\(CharacterSheet, int, Func<int, int\>?, DndVersion, CancellationToken\)

Uses a hit die roll for the step at <code class="paramref">level</code>, or the fixed value when <code class="paramref">roll</code>
(die size to face) is null, and replays. A level is rolled once: its earlier roll is used again while it fits the die.
A roll for the hero's first level is refused. Returns a new sheet.

```csharp
public Task<ReplayResult> SetHpRollAsync(CharacterSheet sheet, int level, Func<int, int>? roll, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`roll` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ReplayResult](DndMcpAICsharpFun.Features.LevelUp.ReplayResult.md)\>

