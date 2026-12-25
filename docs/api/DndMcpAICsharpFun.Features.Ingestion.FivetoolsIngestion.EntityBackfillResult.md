# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillResult"></a> Class EntityBackfillResult

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Result of an entity backfill diff for one book.  `ToAppend` holds the newly-built
entities (gaps not present in the canonical); the caller appends them and writes the file.
The remaining fields form the recall report: how many roster elements are already present,
which are missing/extra, and how many existing entities are grounded vs previously backfilled.

```csharp
public sealed record EntityBackfillResult : IEquatable<EntityBackfillResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityBackfillResult](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.EntityBackfillResult.md)

#### Implements

[IEquatable<EntityBackfillResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillResult__ctor_System_Boolean_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__System_Int32_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__System_Int32_System_Int32_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__System_Boolean_"></a> EntityBackfillResult\(bool, string?, IReadOnlyList<EntityEnvelope\>, int, IReadOnlyList<string\>, IReadOnlyList<string\>, int, int, IReadOnlyList<string\>, IReadOnlyList<string\>, bool\)

Result of an entity backfill diff for one book.  `ToAppend` holds the newly-built
entities (gaps not present in the canonical); the caller appends them and writes the file.
The remaining fields form the recall report: how many roster elements are already present,
which are missing/extra, and how many existing entities are grounded vs previously backfilled.

```csharp
public EntityBackfillResult(bool HasSourceKey, string? CanonicalPath, IReadOnlyList<EntityEnvelope> ToAppend, int AlreadyPresent, IReadOnlyList<string> Missing, IReadOnlyList<string> Extra, int GroundedCount, int BackfilledCount, IReadOnlyList<string> ExtraOtherSource, IReadOnlyList<string> ExtraUnknown, bool SkippedProgrammatic = false)
```

#### Parameters

`HasSourceKey` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`CanonicalPath` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ToAppend` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

`AlreadyPresent` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Missing` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Extra` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`GroundedCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`BackfilledCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ExtraOtherSource` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ExtraUnknown` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`SkippedProgrammatic` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillResult_AlreadyPresent"></a> AlreadyPresent

```csharp
public int AlreadyPresent { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillResult_BackfilledCount"></a> BackfilledCount

```csharp
public int BackfilledCount { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillResult_CanonicalPath"></a> CanonicalPath

```csharp
public string? CanonicalPath { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillResult_Extra"></a> Extra

```csharp
public IReadOnlyList<string> Extra { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillResult_ExtraOtherSource"></a> ExtraOtherSource

```csharp
public IReadOnlyList<string> ExtraOtherSource { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillResult_ExtraUnknown"></a> ExtraUnknown

```csharp
public IReadOnlyList<string> ExtraUnknown { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillResult_GroundedCount"></a> GroundedCount

```csharp
public int GroundedCount { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillResult_HasSourceKey"></a> HasSourceKey

```csharp
public bool HasSourceKey { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillResult_Missing"></a> Missing

```csharp
public IReadOnlyList<string> Missing { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillResult_SkippedProgrammatic"></a> SkippedProgrammatic

```csharp
public bool SkippedProgrammatic { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillResult_ToAppend"></a> ToAppend

```csharp
public IReadOnlyList<EntityEnvelope> ToAppend { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

