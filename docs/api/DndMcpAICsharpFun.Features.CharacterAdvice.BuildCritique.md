# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildCritique"></a> Class BuildCritique

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record BuildCritique : IEquatable<BuildCritique>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildCritique](DndMcpAICsharpFun.Features.CharacterAdvice.BuildCritique.md)

#### Implements

[IEquatable<BuildCritique\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildCritique__ctor_System_Int64_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_CharacterAdvice_CritiqueFinding__System_Collections_Generic_IReadOnlyList_System_String__"></a> BuildCritique\(long, IReadOnlyList<CritiqueFinding\>, IReadOnlyList<string\>\)

```csharp
public BuildCritique(long HeroSnapshotId, IReadOnlyList<CritiqueFinding> Findings, IReadOnlyList<string> Strengths)
```

#### Parameters

`HeroSnapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Findings` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CritiqueFinding](DndMcpAICsharpFun.Features.CharacterAdvice.CritiqueFinding.md)\>

`Strengths` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildCritique_Findings"></a> Findings

```csharp
public IReadOnlyList<CritiqueFinding> Findings { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CritiqueFinding](DndMcpAICsharpFun.Features.CharacterAdvice.CritiqueFinding.md)\>

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildCritique_HeroSnapshotId"></a> HeroSnapshotId

```csharp
public long HeroSnapshotId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_BuildCritique_Strengths"></a> Strengths

```csharp
public IReadOnlyList<string> Strengths { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

