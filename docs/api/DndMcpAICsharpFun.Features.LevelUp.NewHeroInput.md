# <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput"></a> Class NewHeroInput

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record NewHeroInput : IEquatable<NewHeroInput>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NewHeroInput](DndMcpAICsharpFun.Features.LevelUp.NewHeroInput.md)

#### Implements

[IEquatable<NewHeroInput\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput__ctor_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_String_System_String_System_String_System_String_DndMcpAICsharpFun_Domain_AbilityScores_System_Collections_Generic_Dictionary_System_String_System_Int32__System_Boolean_System_Collections_Generic_Dictionary_System_String_System_String__System_String_System_Collections_Generic_Dictionary_System_String_System_String__System_String_System_Nullable_System_Int32__System_String_System_String_DndMcpAICsharpFun_Features_StartingGear_GearChoice_"></a> NewHeroInput\(string, DndVersion, string, string, string, string, AbilityScores, Dictionary<string, int\>, bool, Dictionary<string, string\>, string?, Dictionary<string, string\>?, string, int?, string?, string?, GearChoice?\)

```csharp
public NewHeroInput(string Name, DndVersion Edition, string Species, string Background, string Class, string ScoreMethod, AbilityScores Scores, Dictionary<string, int> Increases, bool CustomOrigin, Dictionary<string, string> Level1Choices, string? Subrace = null, Dictionary<string, string>? ExtraGrants = null, string Alignment = "", int? BuildId = null, string? SpeciesSource = null, string? BackgroundSource = null, GearChoice? Gear = null)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`Species` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Background` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Class` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ScoreMethod` [string](https://learn.microsoft.com/dotnet/api/system.string)

"pointbuy", "array" or "manual".

`Scores` [AbilityScores](DndMcpAICsharpFun.Domain.AbilityScores.md)

`Increases` [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

Origin ability increases keyed "STR".."CHA" (any case; normalised here). For a 2014 species
that is not a custom origin these are only the player's picks from the species "choose" block: the fixed bonuses
come from the corpus, never from the client.

`CustomOrigin` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Level1Choices` [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

The answers to the level-1 `StepPlan` choices, keyed as in the plan.

`Subrace` [string](https://learn.microsoft.com/dotnet/api/system.string)?

A 2014 subrace of <code class="paramref">Species</code>; null when none.

`ExtraGrants` [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>?

Typed picks for grants the books leave open, keyed "Language", "Tool" or "Skill"
(comma-separated names).

`Alignment` [string](https://learn.microsoft.com/dotnet/api/system.string)

`BuildId` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`SpeciesSource` [string](https://learn.microsoft.com/dotnet/api/system.string)?

The book of the species the player picked (same-named entries exist); null takes the first.

`BackgroundSource` [string](https://learn.microsoft.com/dotnet/api/system.string)?

The same for the background.

`Gear` [GearChoice](DndMcpAICsharpFun.Features.StartingGear.GearChoice.md)?

The starting equipment; null decides it later.

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_Alignment"></a> Alignment

```csharp
public string Alignment { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_Background"></a> Background

```csharp
public string Background { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_BackgroundSource"></a> BackgroundSource

The same for the background.

```csharp
public string? BackgroundSource { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_BuildId"></a> BuildId

```csharp
public int? BuildId { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_Class"></a> Class

```csharp
public string Class { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_CustomOrigin"></a> CustomOrigin

```csharp
public bool CustomOrigin { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_ExtraGrants"></a> ExtraGrants

Typed picks for grants the books leave open, keyed "Language", "Tool" or "Skill"
(comma-separated names).

```csharp
public Dictionary<string, string>? ExtraGrants { get; init; }
```

#### Property Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_Gear"></a> Gear

The starting equipment; null decides it later.

```csharp
public GearChoice? Gear { get; init; }
```

#### Property Value

 [GearChoice](DndMcpAICsharpFun.Features.StartingGear.GearChoice.md)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_Increases"></a> Increases

Origin ability increases keyed "STR".."CHA" (any case; normalised here). For a 2014 species
that is not a custom origin these are only the player's picks from the species "choose" block: the fixed bonuses
come from the corpus, never from the client.

```csharp
public Dictionary<string, int> Increases { get; init; }
```

#### Property Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_Level1Choices"></a> Level1Choices

The answers to the level-1 `StepPlan` choices, keyed as in the plan.

```csharp
public Dictionary<string, string> Level1Choices { get; init; }
```

#### Property Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_ScoreMethod"></a> ScoreMethod

"pointbuy", "array" or "manual".

```csharp
public string ScoreMethod { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_Scores"></a> Scores

```csharp
public AbilityScores Scores { get; init; }
```

#### Property Value

 [AbilityScores](DndMcpAICsharpFun.Domain.AbilityScores.md)

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_Species"></a> Species

```csharp
public string Species { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_SpeciesSource"></a> SpeciesSource

The book of the species the player picked (same-named entries exist); null takes the first.

```csharp
public string? SpeciesSource { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_Subrace"></a> Subrace

A 2014 subrace of <code class="paramref">Species</code>; null when none.

```csharp
public string? Subrace { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

