# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityFieldFillService"></a> Class EntityFieldFillService

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Per-book 5etools field-fill: for a book with a `FivetoolsSourceKey`, merges
allowlisted (`FieldFillAllowlist`) structured 5etools fields onto each canonical entity via
`Merge` — fill-missing-only, never overwriting an extraction/human field
and never touching a <code>DataSource == "manual"</code> entity. The 5etools roster is indexed by
`Normalize`d name, scoped to elements whose <code>source</code> matches the book's
key, using `FivetoolsSourceRegistry` (file + array key per type) and
`FivetoolsMapperRegistry` (raw 5etools record as <code>Fields</code>). Writes the canonical only if
something actually changed.

```csharp
public sealed class EntityFieldFillService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityFieldFillService](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.EntityFieldFillService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityFieldFillService__ctor_DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader_DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_CanonicalJsonWriter_System_String_System_String_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityFieldFillService__"></a> EntityFieldFillService\(CanonicalJsonLoader, CanonicalJsonWriter, string, string, ILogger<EntityFieldFillService\>?\)

```csharp
public EntityFieldFillService(CanonicalJsonLoader loader, CanonicalJsonWriter writer, string canonicalDirectory, string fivetoolsDirectory, ILogger<EntityFieldFillService>? log = null)
```

#### Parameters

`loader` [CanonicalJsonLoader](DndMcpAICsharpFun.Features.Entities.CanonicalJsonLoader.md)

`writer` [CanonicalJsonWriter](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.CanonicalJsonWriter.md)

`canonicalDirectory` [string](https://learn.microsoft.com/dotnet/api/system.string)

`fivetoolsDirectory` [string](https://learn.microsoft.com/dotnet/api/system.string)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[EntityFieldFillService](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.EntityFieldFillService.md)\>?

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityFieldFillService_FillAsync_DndMcpAICsharpFun_Domain_IngestionRecord_System_Threading_CancellationToken_"></a> FillAsync\(IngestionRecord, CancellationToken\)

Fills allowlisted structured fields onto the book's canonical entities from the 5etools roster
matching `FivetoolsSourceKey`. No source key or no canonical file yet
yields a no-op result (no write). Idempotent: a second run with the same inputs changes nothing.

```csharp
public Task<FieldFillResult> FillAsync(IngestionRecord record, CancellationToken ct)
```

#### Parameters

`record` [IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[FieldFillResult](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FieldFillResult.md)\>

