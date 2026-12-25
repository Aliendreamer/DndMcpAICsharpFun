# <a id="DndMcpAICsharpFun_Features_LevelUp_HeroSummary"></a> Class HeroSummary

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

A hero at a glance: headline facts, what it is good and bad at, and the popular build it matches.

```csharp
public sealed record HeroSummary : IEquatable<HeroSummary>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroSummary](DndMcpAICsharpFun.Features.LevelUp.HeroSummary.md)

#### Implements

[IEquatable<HeroSummary\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroSummary__ctor_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__DndMcpAICsharpFun_Domain_PopularBuild_"></a> HeroSummary\(IReadOnlyList<string\>, IReadOnlyList<string\>, IReadOnlyList<string\>, PopularBuild?\)

A hero at a glance: headline facts, what it is good and bad at, and the popular build it matches.

```csharp
public HeroSummary(IReadOnlyList<string> Facts, IReadOnlyList<string> Strengths, IReadOnlyList<string> WeakSpots, PopularBuild? MatchingBuild)
```

#### Parameters

`Facts` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Strengths` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`WeakSpots` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`MatchingBuild` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroSummary_Facts"></a> Facts

```csharp
public IReadOnlyList<string> Facts { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroSummary_MatchingBuild"></a> MatchingBuild

```csharp
public PopularBuild? MatchingBuild { get; init; }
```

#### Property Value

 [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroSummary_Strengths"></a> Strengths

```csharp
public IReadOnlyList<string> Strengths { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroSummary_WeakSpots"></a> WeakSpots

```csharp
public IReadOnlyList<string> WeakSpots { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

