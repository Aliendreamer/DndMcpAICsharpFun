# <a id="DndMcpAICsharpFun_Features_PopularBuilds_ScoreNeed"></a> Class ScoreNeed

Namespace: [DndMcpAICsharpFun.Features.PopularBuilds](DndMcpAICsharpFun.Features.PopularBuilds.md)  
Assembly: DndMcpAICsharpFun.dll  

The multiclass ability score a build asks of a hero for one class: <code>Groups</code> are any-of groups of
all-of scores, as `MulticlassInfo` keeps them.

```csharp
public sealed record ScoreNeed : IEquatable<ScoreNeed>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ScoreNeed](DndMcpAICsharpFun.Features.PopularBuilds.ScoreNeed.md)

#### Implements

[IEquatable<ScoreNeed\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_ScoreNeed__ctor_System_String_System_Int32_System_Collections_Generic_IReadOnlyList_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Resolution_MulticlassRules_AbilityRequirement___"></a> ScoreNeed\(string, int, IReadOnlyList<IReadOnlyList<AbilityRequirement\>\>\)

The multiclass ability score a build asks of a hero for one class: <code>Groups</code> are any-of groups of
all-of scores, as `MulticlassInfo` keeps them.

```csharp
public ScoreNeed(string Class, int FirstLevel, IReadOnlyList<IReadOnlyList<MulticlassRules.AbilityRequirement>> Groups)
```

#### Parameters

`Class` [string](https://learn.microsoft.com/dotnet/api/system.string)

`FirstLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Groups` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[AbilityRequirement](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.AbilityRequirement.md)\>\>

## Properties

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_ScoreNeed_Class"></a> Class

```csharp
public string Class { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_ScoreNeed_FirstLevel"></a> FirstLevel

```csharp
public int FirstLevel { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_ScoreNeed_Groups"></a> Groups

```csharp
public IReadOnlyList<IReadOnlyList<MulticlassRules.AbilityRequirement>> Groups { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[AbilityRequirement](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.AbilityRequirement.md)\>\>

