# <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildCompare"></a> Class BuildCompare

Namespace: [DndMcpAICsharpFun.Features.PopularBuilds](DndMcpAICsharpFun.Features.PopularBuilds.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record BuildCompare : IEquatable<BuildCompare>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildCompare](DndMcpAICsharpFun.Features.PopularBuilds.BuildCompare.md)

#### Implements

[IEquatable<BuildCompare\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildCompare__ctor_System_Boolean_System_Nullable_System_Int32__"></a> BuildCompare\(bool, int?\)

```csharp
public BuildCompare(bool EditionMatches, int? OffSince)
```

#### Parameters

`EditionMatches` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`OffSince` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildCompare_EditionMatches"></a> EditionMatches

```csharp
public bool EditionMatches { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildCompare_OffSince"></a> OffSince

```csharp
public int? OffSince { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

