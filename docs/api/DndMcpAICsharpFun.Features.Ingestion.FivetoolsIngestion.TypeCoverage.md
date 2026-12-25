# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_TypeCoverage"></a> Class TypeCoverage

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Per-type gap report for one modeled catalog type within a book: how many 5etools roster
elements (of the book's source key) exist, how many are matched by name in the canonical
(`Present`), and the NAMED gaps (`MissingNames`). `Present`
counts only roster-matched canonical entities — it deliberately excludes the "Extra" canonical
entries that `EntityBackfillService` tracks separately (OCR garbage / cross-book
contamination not matched by any current roster element), so `RosterCount` and
`Present` stay in the same universe and a type can never read as more than 100% covered.

```csharp
public sealed record TypeCoverage : IEquatable<TypeCoverage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TypeCoverage](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.TypeCoverage.md)

#### Implements

[IEquatable<TypeCoverage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_TypeCoverage__ctor_DndMcpAICsharpFun_Domain_Entities_EntityType_System_Int32_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyList_System_String__"></a> TypeCoverage\(EntityType, int, int, int, IReadOnlyList<string\>\)

Per-type gap report for one modeled catalog type within a book: how many 5etools roster
elements (of the book's source key) exist, how many are matched by name in the canonical
(`Present`), and the NAMED gaps (`MissingNames`). `Present`
counts only roster-matched canonical entities — it deliberately excludes the "Extra" canonical
entries that `EntityBackfillService` tracks separately (OCR garbage / cross-book
contamination not matched by any current roster element), so `RosterCount` and
`Present` stay in the same universe and a type can never read as more than 100% covered.

```csharp
public TypeCoverage(EntityType Type, int RosterCount, int Present, int MissingCount, IReadOnlyList<string> MissingNames)
```

#### Parameters

`Type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

`RosterCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Present` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`MissingCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`MissingNames` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_TypeCoverage_MissingCount"></a> MissingCount

```csharp
public int MissingCount { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_TypeCoverage_MissingNames"></a> MissingNames

```csharp
public IReadOnlyList<string> MissingNames { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_TypeCoverage_Present"></a> Present

```csharp
public int Present { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_TypeCoverage_RosterCount"></a> RosterCount

```csharp
public int RosterCount { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_TypeCoverage_Type"></a> Type

```csharp
public EntityType Type { get; init; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

