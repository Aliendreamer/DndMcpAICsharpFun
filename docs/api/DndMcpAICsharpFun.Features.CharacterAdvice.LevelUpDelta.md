# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpDelta"></a> Class LevelUpDelta

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

Rule-grounded "what changes" for advancing one class by one level.

```csharp
public sealed record LevelUpDelta : IEquatable<LevelUpDelta>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LevelUpDelta](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpDelta.md)

#### Implements

[IEquatable<LevelUpDelta\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpDelta__ctor_System_String_System_Int32_System_Int32_System_Int32_System_String_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_CharacterAdvice_FeatureGain__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_CharacterAdvice_OpenChoice__System_Boolean_"></a> LevelUpDelta\(string, int, int, int, string, int, int, IReadOnlyList<int\>, IReadOnlyList<int\>, IReadOnlyList<FeatureGain\>, IReadOnlyList<OpenChoice\>, bool\)

Rule-grounded "what changes" for advancing one class by one level.

```csharp
public LevelUpDelta(string ClassName, int NewClassLevel, int NewTotalLevel, int HpAverageGain, string HpRollFormula, int ProficiencyBonusBefore, int ProficiencyBonusAfter, IReadOnlyList<int> SpellSlotsBefore, IReadOnlyList<int> SpellSlotsAfter, IReadOnlyList<FeatureGain> FeaturesGained, IReadOnlyList<OpenChoice> OpenChoices, bool IsSubclassSelectionLevel)
```

#### Parameters

`ClassName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`NewClassLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`NewTotalLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`HpAverageGain` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`HpRollFormula` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ProficiencyBonusBefore` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ProficiencyBonusAfter` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`SpellSlotsBefore` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`SpellSlotsAfter` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`FeaturesGained` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FeatureGain](DndMcpAICsharpFun.Features.CharacterAdvice.FeatureGain.md)\>

`OpenChoices` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[OpenChoice](DndMcpAICsharpFun.Features.CharacterAdvice.OpenChoice.md)\>

`IsSubclassSelectionLevel` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpDelta_ClassName"></a> ClassName

```csharp
public string ClassName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpDelta_FeaturesGained"></a> FeaturesGained

```csharp
public IReadOnlyList<FeatureGain> FeaturesGained { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FeatureGain](DndMcpAICsharpFun.Features.CharacterAdvice.FeatureGain.md)\>

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpDelta_HpAverageGain"></a> HpAverageGain

```csharp
public int HpAverageGain { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpDelta_HpRollFormula"></a> HpRollFormula

```csharp
public string HpRollFormula { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpDelta_IsSubclassSelectionLevel"></a> IsSubclassSelectionLevel

```csharp
public bool IsSubclassSelectionLevel { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpDelta_NewClassLevel"></a> NewClassLevel

```csharp
public int NewClassLevel { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpDelta_NewTotalLevel"></a> NewTotalLevel

```csharp
public int NewTotalLevel { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpDelta_OpenChoices"></a> OpenChoices

```csharp
public IReadOnlyList<OpenChoice> OpenChoices { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[OpenChoice](DndMcpAICsharpFun.Features.CharacterAdvice.OpenChoice.md)\>

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpDelta_ProficiencyBonusAfter"></a> ProficiencyBonusAfter

```csharp
public int ProficiencyBonusAfter { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpDelta_ProficiencyBonusBefore"></a> ProficiencyBonusBefore

```csharp
public int ProficiencyBonusBefore { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpDelta_SpellSlotsAfter"></a> SpellSlotsAfter

```csharp
public IReadOnlyList<int> SpellSlotsAfter { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpDelta_SpellSlotsBefore"></a> SpellSlotsBefore

```csharp
public IReadOnlyList<int> SpellSlotsBefore { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

