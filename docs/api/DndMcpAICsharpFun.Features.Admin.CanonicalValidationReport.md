# <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationReport"></a> Class CanonicalValidationReport

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record CanonicalValidationReport : IEquatable<CanonicalValidationReport>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalValidationReport](DndMcpAICsharpFun.Features.Admin.CanonicalValidationReport.md)

#### Implements

[IEquatable<CanonicalValidationReport\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationReport__ctor_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Admin_CanonicalValidationFailure__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Admin_CanonicalValidationWarning__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Admin_CanonicalNeedsReviewWarning__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Admin_CanonicalCoverageWarning__"></a> CanonicalValidationReport\(int, int, IReadOnlyList<CanonicalValidationFailure\>, IReadOnlyList<CanonicalValidationWarning\>, IReadOnlyList<CanonicalNeedsReviewWarning\>, IReadOnlyList<CanonicalCoverageWarning\>\)

```csharp
public CanonicalValidationReport(int FilesScanned, int TotalEntities, IReadOnlyList<CanonicalValidationFailure> Failures, IReadOnlyList<CanonicalValidationWarning> Warnings, IReadOnlyList<CanonicalNeedsReviewWarning> NeedsReview = null, IReadOnlyList<CanonicalCoverageWarning> Coverage = null)
```

#### Parameters

`FilesScanned` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`TotalEntities` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Failures` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalValidationFailure](DndMcpAICsharpFun.Features.Admin.CanonicalValidationFailure.md)\>

`Warnings` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalValidationWarning](DndMcpAICsharpFun.Features.Admin.CanonicalValidationWarning.md)\>

`NeedsReview` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalNeedsReviewWarning](DndMcpAICsharpFun.Features.Admin.CanonicalNeedsReviewWarning.md)\>

`Coverage` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalCoverageWarning](DndMcpAICsharpFun.Features.Admin.CanonicalCoverageWarning.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationReport_Coverage"></a> Coverage

```csharp
public IReadOnlyList<CanonicalCoverageWarning> Coverage { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalCoverageWarning](DndMcpAICsharpFun.Features.Admin.CanonicalCoverageWarning.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationReport_Failures"></a> Failures

```csharp
public IReadOnlyList<CanonicalValidationFailure> Failures { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalValidationFailure](DndMcpAICsharpFun.Features.Admin.CanonicalValidationFailure.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationReport_FilesScanned"></a> FilesScanned

```csharp
public int FilesScanned { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationReport_NeedsReview"></a> NeedsReview

```csharp
public IReadOnlyList<CanonicalNeedsReviewWarning> NeedsReview { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalNeedsReviewWarning](DndMcpAICsharpFun.Features.Admin.CanonicalNeedsReviewWarning.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationReport_TotalEntities"></a> TotalEntities

```csharp
public int TotalEntities { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationReport_Warnings"></a> Warnings

```csharp
public IReadOnlyList<CanonicalValidationWarning> Warnings { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalValidationWarning](DndMcpAICsharpFun.Features.Admin.CanonicalValidationWarning.md)\>

