# <a id="DndMcpAICsharpFun_Features_PopularBuilds_PickDifference"></a> Class PickDifference

Namespace: [DndMcpAICsharpFun.Features.PopularBuilds](DndMcpAICsharpFun.Features.PopularBuilds.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record PickDifference : IEquatable<PickDifference>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PickDifference](DndMcpAICsharpFun.Features.PopularBuilds.PickDifference.md)

#### Implements

[IEquatable<PickDifference\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PickDifference__ctor_DndMcpAICsharpFun_Features_PopularBuilds_PickKind_System_Collections_Generic_IReadOnlyList_System_String__System_String_"></a> PickDifference\(PickKind, IReadOnlyList<string\>, string\)

```csharp
public PickDifference(PickKind Kind, IReadOnlyList<string> Allowed, string Chosen)
```

#### Parameters

`Kind` [PickKind](DndMcpAICsharpFun.Features.PopularBuilds.PickKind.md)

`Allowed` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

What the build lists for this pick.

`Chosen` [string](https://learn.microsoft.com/dotnet/api/system.string)

What the hero took.

## Properties

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PickDifference_Allowed"></a> Allowed

What the build lists for this pick.

```csharp
public IReadOnlyList<string> Allowed { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PickDifference_Chosen"></a> Chosen

What the hero took.

```csharp
public string Chosen { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PickDifference_Kind"></a> Kind

```csharp
public PickKind Kind { get; init; }
```

#### Property Value

 [PickKind](DndMcpAICsharpFun.Features.PopularBuilds.PickKind.md)

