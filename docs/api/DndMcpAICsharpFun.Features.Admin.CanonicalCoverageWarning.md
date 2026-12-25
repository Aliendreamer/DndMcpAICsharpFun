# <a id="DndMcpAICsharpFun_Features_Admin_CanonicalCoverageWarning"></a> Class CanonicalCoverageWarning

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

Non-blocking 5etools coverage summary for one canonical file (Task 6, surface b): a book below
full coverage against its 5etools source is reported here — never as a `CanonicalValidationFailure`,
so it can never turn <code>POST /admin/canonical/validate</code> into a 422.

```csharp
public sealed record CanonicalCoverageWarning : IEquatable<CanonicalCoverageWarning>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalCoverageWarning](DndMcpAICsharpFun.Features.Admin.CanonicalCoverageWarning.md)

#### Implements

[IEquatable<CanonicalCoverageWarning\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalCoverageWarning__ctor_System_String_System_String_System_Double_System_Int32_"></a> CanonicalCoverageWarning\(string, string, double, int\)

Non-blocking 5etools coverage summary for one canonical file (Task 6, surface b): a book below
full coverage against its 5etools source is reported here — never as a `CanonicalValidationFailure`,
so it can never turn <code>POST /admin/canonical/validate</code> into a 422.

```csharp
public CanonicalCoverageWarning(string File, string SourceKey, double CoveragePct, int TotalMissing)
```

#### Parameters

`File` [string](https://learn.microsoft.com/dotnet/api/system.string)

`SourceKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

`CoveragePct` [double](https://learn.microsoft.com/dotnet/api/system.double)

`TotalMissing` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalCoverageWarning_CoveragePct"></a> CoveragePct

```csharp
public double CoveragePct { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalCoverageWarning_File"></a> File

```csharp
public string File { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalCoverageWarning_SourceKey"></a> SourceKey

```csharp
public string SourceKey { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalCoverageWarning_TotalMissing"></a> TotalMissing

```csharp
public int TotalMissing { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

