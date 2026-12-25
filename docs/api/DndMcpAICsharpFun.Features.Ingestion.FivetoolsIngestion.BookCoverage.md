# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookCoverage"></a> Class BookCoverage

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Coverage-against-5etools report for one official book: the per-type gap breakdown
(`PerType`), a small bucket of 5etools content types the book has entries for but no
`EntityType` models yet (`Unmodeled` — e.g. optionalfeatures), and the
aggregate totals/percentage. A book with no `FivetoolsSourceKey` (not
an official 5etools source) yields `Empty`.

```csharp
public sealed record BookCoverage : IEquatable<BookCoverage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookCoverage](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.BookCoverage.md)

#### Implements

[IEquatable<BookCoverage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookCoverage__ctor_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_TypeCoverage__System_Collections_Generic_IReadOnlyList_System_String__System_Int32_System_Int32_System_Double_"></a> BookCoverage\(string, IReadOnlyList<TypeCoverage\>, IReadOnlyList<string\>, int, int, double\)

Coverage-against-5etools report for one official book: the per-type gap breakdown
(`PerType`), a small bucket of 5etools content types the book has entries for but no
`EntityType` models yet (`Unmodeled` — e.g. optionalfeatures), and the
aggregate totals/percentage. A book with no `FivetoolsSourceKey` (not
an official 5etools source) yields `Empty`.

```csharp
public BookCoverage(string SourceKey, IReadOnlyList<TypeCoverage> PerType, IReadOnlyList<string> Unmodeled, int TotalPresent, int TotalRoster, double CoveragePct)
```

#### Parameters

`SourceKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

`PerType` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[TypeCoverage](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.TypeCoverage.md)\>

`Unmodeled` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`TotalPresent` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`TotalRoster` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`CoveragePct` [double](https://learn.microsoft.com/dotnet/api/system.double)

## Fields

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookCoverage_Empty"></a> Empty

```csharp
public static readonly BookCoverage Empty
```

#### Field Value

 [BookCoverage](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.BookCoverage.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookCoverage_CoveragePct"></a> CoveragePct

```csharp
public double CoveragePct { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookCoverage_PerType"></a> PerType

```csharp
public IReadOnlyList<TypeCoverage> PerType { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[TypeCoverage](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.TypeCoverage.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookCoverage_SourceKey"></a> SourceKey

```csharp
public string SourceKey { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookCoverage_TotalPresent"></a> TotalPresent

```csharp
public int TotalPresent { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookCoverage_TotalRoster"></a> TotalRoster

```csharp
public int TotalRoster { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookCoverage_Unmodeled"></a> Unmodeled

```csharp
public IReadOnlyList<string> Unmodeled { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

