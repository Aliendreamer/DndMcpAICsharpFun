# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommendation"></a> Class BuildRecommendation

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

Grounded build-option package for a concept + chosen class — the assistant composes the
actual build FROM these cited menus (never invents). Not the final recommendation.

```csharp
public sealed record BuildRecommendation : IEquatable<BuildRecommendation>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildRecommendation](DndMcpAICsharpFun.Features.CharacterAdvice.BuildRecommendation.md)

#### Implements

[IEquatable<BuildRecommendation\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommendation__ctor_System_Boolean_System_String_System_String_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_CharacterAdvice_CitedOption__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_CharacterAdvice_CitedOption__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_CharacterAdvice_CitedOption__System_Collections_Generic_IReadOnlyList_System_String__"></a> BuildRecommendation\(bool, string, string?, string?, IReadOnlyList<string\>, string?, IReadOnlyList<CitedOption\>, IReadOnlyList<CitedOption\>, IReadOnlyList<CitedOption\>, IReadOnlyList<string\>\)

Grounded build-option package for a concept + chosen class — the assistant composes the
actual build FROM these cited menus (never invents). Not the final recommendation.

```csharp
public BuildRecommendation(bool ClassInCorpus, string ClassName, string? HitDie, string? SpellcastingAbility, IReadOnlyList<string> SaveProficiencies, string? SubclassTitle, IReadOnlyList<CitedOption> Subclasses, IReadOnlyList<CitedOption> Feats, IReadOnlyList<CitedOption> Spells, IReadOnlyList<string> AvailableClasses)
```

#### Parameters

`ClassInCorpus` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ClassName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`HitDie` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`SpellcastingAbility` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`SaveProficiencies` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`SubclassTitle` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Subclasses` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>

`Feats` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>

`Spells` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>

`AvailableClasses` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommendation_AvailableClasses"></a> AvailableClasses

```csharp
public IReadOnlyList<string> AvailableClasses { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommendation_ClassInCorpus"></a> ClassInCorpus

```csharp
public bool ClassInCorpus { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommendation_ClassName"></a> ClassName

```csharp
public string ClassName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommendation_Feats"></a> Feats

```csharp
public IReadOnlyList<CitedOption> Feats { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommendation_HitDie"></a> HitDie

```csharp
public string? HitDie { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommendation_SaveProficiencies"></a> SaveProficiencies

```csharp
public IReadOnlyList<string> SaveProficiencies { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommendation_SpellcastingAbility"></a> SpellcastingAbility

```csharp
public string? SpellcastingAbility { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommendation_Spells"></a> Spells

```csharp
public IReadOnlyList<CitedOption> Spells { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommendation_SubclassTitle"></a> SubclassTitle

```csharp
public string? SubclassTitle { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommendation_Subclasses"></a> Subclasses

```csharp
public IReadOnlyList<CitedOption> Subclasses { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildRecommendation_NotInCorpus_System_String_System_Collections_Generic_IReadOnlyList_System_String__"></a> NotInCorpus\(string, IReadOnlyList<string\>\)

```csharp
public static BuildRecommendation NotInCorpus(string className, IReadOnlyList<string> available)
```

#### Parameters

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)

`available` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [BuildRecommendation](DndMcpAICsharpFun.Features.CharacterAdvice.BuildRecommendation.md)

