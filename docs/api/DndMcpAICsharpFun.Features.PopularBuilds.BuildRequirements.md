# <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildRequirements"></a> Class BuildRequirements

Namespace: [DndMcpAICsharpFun.Features.PopularBuilds](DndMcpAICsharpFun.Features.PopularBuilds.md)  
Assembly: DndMcpAICsharpFun.dll  

The minimum ability scores a build needs to reach level 20, worked out from the books' multiclass rules.

```csharp
public static class BuildRequirements
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildRequirements](DndMcpAICsharpFun.Features.PopularBuilds.BuildRequirements.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildRequirements_Missing_DndMcpAICsharpFun_Domain_PopularBuild_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_PopularBuilds_ScoreNeed__DndMcpAICsharpFun_Domain_CharacterSheet_"></a> Missing\(PopularBuild, IReadOnlyList<ScoreNeed\>, CharacterSheet\)

One message per distinct unmet requirement, anchored at the build's first multiclass step (the first row
whose class differs from the level-1 class). A later class names itself; the starting class's need is reported
only when no identical requirement was already reported.

```csharp
public static IReadOnlyList<string> Missing(PopularBuild build, IReadOnlyList<ScoreNeed> needs, CharacterSheet sheet)
```

#### Parameters

`build` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

`needs` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ScoreNeed](DndMcpAICsharpFun.Features.PopularBuilds.ScoreNeed.md)\>

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildRequirements_Needs_DndMcpAICsharpFun_Domain_PopularBuild_System_Func_System_String_DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo__"></a> Needs\(PopularBuild, Func<string, MulticlassInfo?\>\)

One need per distinct class of the progression, in order of first appearance, but only when the build
has two or more classes. A class without rules, or with no ability requirement, is skipped.

```csharp
public static IReadOnlyList<ScoreNeed> Needs(PopularBuild build, Func<string, MulticlassRules.MulticlassInfo?> info)
```

#### Parameters

`build` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

`info` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)?\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ScoreNeed](DndMcpAICsharpFun.Features.PopularBuilds.ScoreNeed.md)\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildRequirements_PlaceStandardArray_System_Collections_Generic_IReadOnlyList_System_String__"></a> PlaceStandardArray\(IReadOnlyList<string\>?\)

The standard array placed by a build's ability order: the highest value to the first ability, and so on.
Unknown or repeated entries are ignored; abilities not listed take the remaining values in STR..CHA order.

```csharp
public static IReadOnlyDictionary<string, int> PlaceStandardArray(IReadOnlyList<string>? order)
```

#### Parameters

`order` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

#### Returns

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildRequirements_Text_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_PopularBuilds_ScoreNeed__"></a> Text\(IReadOnlyList<ScoreNeed\>\)

The "Needs ..." line, identical requirements merged ("Needs Charisma 13 (Sorcerer, Warlock)"); empty for none.

```csharp
public static string Text(IReadOnlyList<ScoreNeed> needs)
```

#### Parameters

`needs` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ScoreNeed](DndMcpAICsharpFun.Features.PopularBuilds.ScoreNeed.md)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

