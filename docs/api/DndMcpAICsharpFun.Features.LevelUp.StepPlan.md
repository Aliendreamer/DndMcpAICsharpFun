# <a id="DndMcpAICsharpFun_Features_LevelUp_StepPlan"></a> Class StepPlan

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

What the next level of a class gives and asks for.

```csharp
public sealed record StepPlan : IEquatable<StepPlan>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StepPlan](DndMcpAICsharpFun.Features.LevelUp.StepPlan.md)

#### Implements

[IEquatable<StepPlan\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepPlan__ctor_System_Int32_System_String_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_CharacterAdvice_FeatureGain__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_LevelUp_StepChoice__System_Collections_Generic_IReadOnlyList_System_String__System_Int32_"></a> StepPlan\(int, string, int, int, IReadOnlyList<FeatureGain\>, IReadOnlyList<StepChoice\>, IReadOnlyList<string\>, int\)

What the next level of a class gives and asks for.

```csharp
public StepPlan(int Level, string Class, int ClassLevel, int HpGain, IReadOnlyList<FeatureGain> Features, IReadOnlyList<StepChoice> Choices, IReadOnlyList<string> Notes, int HitDie = 0)
```

#### Parameters

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Class` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ClassLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`HpGain` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Features` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FeatureGain](DndMcpAICsharpFun.Features.CharacterAdvice.FeatureGain.md)\>

`Choices` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[StepChoice](DndMcpAICsharpFun.Features.LevelUp.StepChoice.md)\>

`Notes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`HitDie` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepPlan_Choices"></a> Choices

```csharp
public IReadOnlyList<StepChoice> Choices { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[StepChoice](DndMcpAICsharpFun.Features.LevelUp.StepChoice.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepPlan_Class"></a> Class

```csharp
public string Class { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepPlan_ClassLevel"></a> ClassLevel

```csharp
public int ClassLevel { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepPlan_Features"></a> Features

```csharp
public IReadOnlyList<FeatureGain> Features { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FeatureGain](DndMcpAICsharpFun.Features.CharacterAdvice.FeatureGain.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepPlan_HitDie"></a> HitDie

```csharp
public int HitDie { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepPlan_HpGain"></a> HpGain

```csharp
public int HpGain { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepPlan_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_StepPlan_Notes"></a> Notes

```csharp
public IReadOnlyList<string> Notes { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

