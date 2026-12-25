# <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildDrift"></a> Class BuildDrift

Namespace: [DndMcpAICsharpFun.Features.PopularBuilds](DndMcpAICsharpFun.Features.PopularBuilds.md)  
Assembly: DndMcpAICsharpFun.dll  

On build or off build per character level (design rules 1-3). Names compare case-insensitively;
only the character level keys the build row, never <code>ClassLevel</code>.

```csharp
public static class BuildDrift
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildDrift](DndMcpAICsharpFun.Features.PopularBuilds.BuildDrift.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildDrift_AsiMatches_System_String_System_String_"></a> AsiMatches\(string, string\)

Rule 1: a feat entry matches by feat name only; a plain entry matches an ability increase
(not a feat) that raises every ability the entry names.

```csharp
public static bool AsiMatches(string entry, string chosen)
```

#### Parameters

`entry` [string](https://learn.microsoft.com/dotnet/api/system.string)

`chosen` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildDrift_Differences_DndMcpAICsharpFun_Domain_ProgressionStep_System_String_System_String_System_String_"></a> Differences\(ProgressionStep, string, string?, string?\)

Blank or null subclass/asi means unknown, never a difference.

```csharp
public static IReadOnlyList<PickDifference> Differences(ProgressionStep row, string chosenClass, string? subclass, string? asi)
```

#### Parameters

`row` [ProgressionStep](DndMcpAICsharpFun.Domain.ProgressionStep.md)

`chosenClass` [string](https://learn.microsoft.com/dotnet/api/system.string)

`subclass` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`asi` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PickDifference](DndMcpAICsharpFun.Features.PopularBuilds.PickDifference.md)\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildDrift_OffBuildSince_DndMcpAICsharpFun_Domain_PopularBuild_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_LevelStep__"></a> OffBuildSince\(PopularBuild, IReadOnlyList<LevelStep\>\)

The lowest character level that is off build; levels without a build row are skipped.

```csharp
public static int? OffBuildSince(PopularBuild build, IReadOnlyList<LevelStep> levels)
```

#### Parameters

`build` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

`levels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[LevelStep](DndMcpAICsharpFun.Domain.LevelStep.md)\>

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildDrift_RowFor_DndMcpAICsharpFun_Domain_PopularBuild_System_Int32_"></a> RowFor\(PopularBuild, int\)

```csharp
public static ProgressionStep? RowFor(PopularBuild build, int characterLevel)
```

#### Parameters

`build` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

`characterLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [ProgressionStep](DndMcpAICsharpFun.Domain.ProgressionStep.md)?

