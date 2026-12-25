# <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildPickValidator"></a> Class BuildPickValidator

Namespace: [DndMcpAICsharpFun.Features.PopularBuilds](DndMcpAICsharpFun.Features.PopularBuilds.md)  
Assembly: DndMcpAICsharpFun.dll  

Checks the allowed subclasses and feats of each progression row against the corpus option lists.

```csharp
public sealed class BuildPickValidator
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildPickValidator](DndMcpAICsharpFun.Features.PopularBuilds.BuildPickValidator.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildPickValidator__ctor_DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_"></a> BuildPickValidator\(IClassDataSource\)

Checks the allowed subclasses and feats of each progression row against the corpus option lists.

```csharp
public BuildPickValidator(IClassDataSource data)
```

#### Parameters

`data` [IClassDataSource](DndMcpAICsharpFun.Features.LevelUp.IClassDataSource.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildPickValidator_AbilityAbbreviations"></a> AbilityAbbreviations

The six ability abbreviations a build's ability order may use.

```csharp
public static readonly IReadOnlyList<string> AbilityAbbreviations
```

#### Field Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildPickValidator_AbilityOrderErrors_DndMcpAICsharpFun_Domain_PopularBuild_"></a> AbilityOrderErrors\(PopularBuild\)

Errors for a build's stored ability order; upper-cases its entries in place when they are valid.

```csharp
public static IReadOnlyList<string> AbilityOrderErrors(PopularBuild build)
```

#### Parameters

`build` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildPickValidator_TryParseAbilityOrder_System_String_System_Collections_Generic_List_System_String___System_String__"></a> TryParseAbilityOrder\(string?, out List<string\>?, out string?\)

Reads an ability order typed as text ("cha, con, dex"): upper-cased, 1 to 6 of the six abbreviations,
no duplicates. Empty text is no order (null, no error). An error names the value it refused.

```csharp
public static bool TryParseAbilityOrder(string? text, out List<string>? order, out string? error)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`order` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`error` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildPickValidator_ValidateAsync_DndMcpAICsharpFun_Domain_PopularBuild_System_Threading_CancellationToken_"></a> ValidateAsync\(PopularBuild, CancellationToken\)

One error per bad value, each naming it. Empty when the build has no picks. An empty option list
(store outage) is one error and nothing is accepted blindly.

```csharp
public Task<IReadOnlyList<string>> ValidateAsync(PopularBuild build, CancellationToken ct)
```

#### Parameters

`build` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

