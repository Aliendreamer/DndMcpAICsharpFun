# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_DuplicateReport"></a> Class DuplicateReport

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.md)  
Assembly: DndMcpAICsharpFun.dll  

Corpus-wide duplicate scan result.

```csharp
public sealed record DuplicateReport : IEquatable<DuplicateReport>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DuplicateReport](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.DuplicateReport.md)

#### Implements

[IEquatable<DuplicateReport\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_DuplicateReport__ctor_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_DuplicateGroup__"></a> DuplicateReport\(int, int, IReadOnlyList<DuplicateGroup\>\)

Corpus-wide duplicate scan result.

```csharp
public DuplicateReport(int GroupCount, int LoserCount, IReadOnlyList<DuplicateGroup> Groups)
```

#### Parameters

`GroupCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`LoserCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Groups` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[DuplicateGroup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.DuplicateGroup.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_DuplicateReport_GroupCount"></a> GroupCount

```csharp
public int GroupCount { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_DuplicateReport_Groups"></a> Groups

```csharp
public IReadOnlyList<DuplicateGroup> Groups { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[DuplicateGroup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.DuplicateGroup.md)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_DuplicateReport_LoserCount"></a> LoserCount

```csharp
public int LoserCount { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

