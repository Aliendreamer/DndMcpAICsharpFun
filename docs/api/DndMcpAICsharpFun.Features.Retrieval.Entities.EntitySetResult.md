# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySetResult"></a> Class EntitySetResult

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities](DndMcpAICsharpFun.Features.Retrieval.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

A complete filter-set result. `Total` is the TRUE match count; `Returned`
is how many rows are included (capped). When Total &gt; Returned the set is truncated — callers
must surface that (never present a capped set as complete).

```csharp
public sealed record EntitySetResult : IEquatable<EntitySetResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntitySetResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetResult.md)

#### Implements

[IEquatable<EntitySetResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySetResult__ctor_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySetRow__"></a> EntitySetResult\(int, int, IReadOnlyList<EntitySetRow\>\)

A complete filter-set result. `Total` is the TRUE match count; `Returned`
is how many rows are included (capped). When Total &gt; Returned the set is truncated — callers
must surface that (never present a capped set as complete).

```csharp
public EntitySetResult(int Total, int Returned, IReadOnlyList<EntitySetRow> Rows)
```

#### Parameters

`Total` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Returned` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Rows` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntitySetRow](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetRow.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySetResult_Returned"></a> Returned

```csharp
public int Returned { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySetResult_Rows"></a> Rows

```csharp
public IReadOnlyList<EntitySetRow> Rows { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntitySetRow](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetRow.md)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySetResult_Total"></a> Total

```csharp
public int Total { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

