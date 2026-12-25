# <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpFlow"></a> Class LevelUpFlow

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

The wizard's walk-to-target decision, kept pure so it can be tested without a browser.

```csharp
public static class LevelUpFlow
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LevelUpFlow](DndMcpAICsharpFun.Features.LevelUp.LevelUpFlow.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpFlow_Decide_DndMcpAICsharpFun_Features_LevelUp_StepPlan_System_Int32_"></a> Decide\(StepPlan?, int\)

```csharp
public static FlowAction Decide(StepPlan? plan, int targetLevel)
```

#### Parameters

`plan` [StepPlan](DndMcpAICsharpFun.Features.LevelUp.StepPlan.md)?

The planned next level, or null at level 20.

`targetLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

The level the player wants the hero taken to.

#### Returns

 [FlowAction](DndMcpAICsharpFun.Features.LevelUp.FlowAction.md)

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpFlow_NextTarget_System_Int32_System_Int32_"></a> NextTarget\(int, int\)

The target to show after a level is saved: a target the hero reached or passed moves on to
the next level (capped at the maximum); a higher target the player set is kept.

```csharp
public static int NextTarget(int currentLevel, int targetLevel)
```

#### Parameters

`currentLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`targetLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpFlow_TargetValid_System_Int32_System_Int32_"></a> TargetValid\(int, int\)

The target must lie after the current level and not past level 20.

```csharp
public static bool TargetValid(int currentLevel, int targetLevel)
```

#### Parameters

`currentLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`targetLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_LevelUp_LevelUpFlow_WarningsForLevel_System_Collections_Generic_IEnumerable_System_String__System_Int32_"></a> WarningsForLevel\(IEnumerable<string\>, int\)

Warnings the engine raised for the level just taken ("Level 6: STR is capped at 20.").

```csharp
public static IReadOnlyList<string> WarningsForLevel(IEnumerable<string> warnings, int level)
```

#### Parameters

`warnings` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

