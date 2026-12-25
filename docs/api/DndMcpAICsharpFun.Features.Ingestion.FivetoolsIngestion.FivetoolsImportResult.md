# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsImportResult"></a> Class FivetoolsImportResult

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Outcome of a 5etools import: what was written and what was deliberately skipped.

```csharp
public sealed record FivetoolsImportResult : IEquatable<FivetoolsImportResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FivetoolsImportResult](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsImportResult.md)

#### Implements

[IEquatable<FivetoolsImportResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsImportResult__ctor_System_Int32_System_Int32_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyList_System_String__"></a> FivetoolsImportResult\(int, int, int, int, IReadOnlyList<string\>\)

Outcome of a 5etools import: what was written and what was deliberately skipped.

```csharp
public FivetoolsImportResult(int Mapped, int Upserted, int SkippedProgrammaticBook, int SkippedExisting, IReadOnlyList<string> ProgrammaticBooks)
```

#### Parameters

`Mapped` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Upserted` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`SkippedProgrammaticBook` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`SkippedExisting` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ProgrammaticBooks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsImportResult_Mapped"></a> Mapped

```csharp
public int Mapped { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsImportResult_ProgrammaticBooks"></a> ProgrammaticBooks

```csharp
public IReadOnlyList<string> ProgrammaticBooks { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsImportResult_SkippedExisting"></a> SkippedExisting

```csharp
public int SkippedExisting { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsImportResult_SkippedProgrammaticBook"></a> SkippedProgrammaticBook

```csharp
public int SkippedProgrammaticBook { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsImportResult_Upserted"></a> Upserted

```csharp
public int Upserted { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

