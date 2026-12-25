# <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules"></a> Class MulticlassRules

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

Deterministic multiclass rules for ANY class combination (caster or not), read from the class data in the
books: the ability-score prerequisites to take a class as a multiclass, and the reduced proficiencies it
grants (PHB "Multiclassing"). The 2014 books carry them in the class's <code>multiclassing</code> field
(<code>requirements</code>, <code>proficienciesGained</code>); the 2024 books give the primary ability in
<code>primaryAbility</code> and the same <code>proficienciesGained</code>. No rule is hard-coded here: a class whose
fields are missing has no rules ("multiclass rules for X aren't in the books on file"). No spellcasting.

```csharp
public static class MulticlassRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_CanMulticlassInto_System_String_DndMcpAICsharpFun_Domain_CharacterSheet_System_Func_System_String_DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo__"></a> CanMulticlassInto\(string, CharacterSheet, Func<string, MulticlassInfo?\>\)

Whether the hero may take a first level in <code class="paramref">class</code>: the ability scores of the new class AND of
every class the hero already has (2014 PHB p.163; 2024: the primary ability of each).

```csharp
public static MulticlassRules.PrereqResult CanMulticlassInto(string @class, CharacterSheet sheet, Func<string, MulticlassRules.MulticlassInfo?> info)
```

#### Parameters

`class` [string](https://learn.microsoft.com/dotnet/api/system.string)

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`info` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)?\>

#### Returns

 [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[PrereqResult](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.PrereqResult.md)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_KnownClassesFor_DndMcpAICsharpFun_Domain_DndVersion_"></a> KnownClassesFor\(DndVersion\)

The class names the app offers for the edition (the hero-editor and creation dropdowns, the data
warm-up). It is a roster only; every rule about a class comes from its book data.

```csharp
public static IReadOnlyList<string> KnownClassesFor(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_LoadAsync_DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_System_Collections_Generic_IEnumerable_System_String__DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> LoadAsync\(IClassDataSource?, IEnumerable<string\>, DndVersion, CancellationToken\)

The rules of each named class, loaded from the class data (a class the books lack maps to null).

```csharp
public static Task<Func<string, MulticlassRules.MulticlassInfo?>> LoadAsync(IClassDataSource? data, IEnumerable<string> classes, DndVersion edition, CancellationToken ct)
```

#### Parameters

`data` [IClassDataSource](DndMcpAICsharpFun.Features.LevelUp.IClassDataSource.md)?

`classes` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)?\>\>

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_Met_DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo_DndMcpAICsharpFun_Domain_CharacterSheet_"></a> Met\(MulticlassInfo, CharacterSheet\)

```csharp
public static bool Met(MulticlassRules.MulticlassInfo info, CharacterSheet sheet)
```

#### Parameters

`info` [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_NotOnFile_System_String_"></a> NotOnFile\(string\)

```csharp
public static string NotOnFile(string @class)
```

#### Parameters

`class` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_Parse_DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_DndMcpAICsharpFun_Domain_DndVersion_"></a> Parse\(ClassFields?, DndVersion\)

The multiclass rules of a class from its entity fields, or null when the books carry no ability
requirement for it.

```csharp
public static MulticlassRules.MulticlassInfo? Parse(ClassFields? fields, DndVersion edition)
```

#### Parameters

`fields` [ClassFields](DndMcpAICsharpFun.Domain.Entities.Fields.ClassFields.md)?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)?

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_Proficiencies_DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo_"></a> Proficiencies\(MulticlassInfo\)

What the class grants as a multiclass, as the rule prints it, picks included ("one skill of your choice").

```csharp
public static IReadOnlyList<string> Proficiencies(MulticlassRules.MulticlassInfo info)
```

#### Parameters

`info` [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_Requirement_DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo_"></a> Requirement\(MulticlassInfo\)

The prerequisite as the rule prints it ("Dexterity 13 and Wisdom 13", "Strength 13 or Dexterity 13").

```csharp
public static string Requirement(MulticlassRules.MulticlassInfo info)
```

#### Parameters

`info` [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_Score_DndMcpAICsharpFun_Domain_CharacterSheet_System_String_"></a> Score\(CharacterSheet, string\)

```csharp
public static int Score(CharacterSheet s, string ability)
```

#### Parameters

`s` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`ability` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

