# <a id="DndMcpAICsharpFun_Infrastructure_Search_SparseVector"></a> Class SparseVector

Namespace: [DndMcpAICsharpFun.Infrastructure.Search](DndMcpAICsharpFun.Infrastructure.Search.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record SparseVector : IEquatable<SparseVector>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SparseVector](DndMcpAICsharpFun.Infrastructure.Search.SparseVector.md)

#### Implements

[IEquatable<SparseVector\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Infrastructure_Search_SparseVector__ctor_System_Int32___System_Single___"></a> SparseVector\(int\[\], float\[\]\)

```csharp
public SparseVector(int[] Indices, float[] Values)
```

#### Parameters

`Indices` [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]

`Values` [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

## Properties

### <a id="DndMcpAICsharpFun_Infrastructure_Search_SparseVector_Indices"></a> Indices

```csharp
public int[] Indices { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]

### <a id="DndMcpAICsharpFun_Infrastructure_Search_SparseVector_Values"></a> Values

```csharp
public float[] Values { get; init; }
```

#### Property Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

