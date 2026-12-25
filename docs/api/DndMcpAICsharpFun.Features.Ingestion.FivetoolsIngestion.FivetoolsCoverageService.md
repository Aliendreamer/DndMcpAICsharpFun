# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsCoverageService"></a> Class FivetoolsCoverageService

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Aggregates `ComputeAsync` across every registered provider for
one book, WITHOUT applying any backfill — a read-only gap report (report + warn surfaces consume
this; nothing here ever writes canonical JSON). Also flags 5etools content the book has for a
handful of catalog files that map to no `EntityType` at all (see
`UnmodeledCatalog`), so a gap like the PHB optionalfeatures the backfill engine cannot
yet touch (no <code>OptionalFeature</code> EntityType exists) stays visible instead of silently
vanishing from the coverage picture.

```csharp
public sealed class FivetoolsCoverageService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FivetoolsCoverageService](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsCoverageService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsCoverageService__ctor_System_Collections_Generic_IReadOnlyDictionary_DndMcpAICsharpFun_Domain_Entities_EntityType_DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillService__System_String_"></a> FivetoolsCoverageService\(IReadOnlyDictionary<EntityType, EntityBackfillService\>, string\)

Aggregates `ComputeAsync` across every registered provider for
one book, WITHOUT applying any backfill — a read-only gap report (report + warn surfaces consume
this; nothing here ever writes canonical JSON). Also flags 5etools content the book has for a
handful of catalog files that map to no `EntityType` at all (see
`UnmodeledCatalog`), so a gap like the PHB optionalfeatures the backfill engine cannot
yet touch (no <code>OptionalFeature</code> EntityType exists) stays visible instead of silently
vanishing from the coverage picture.

```csharp
public FivetoolsCoverageService(IReadOnlyDictionary<EntityType, EntityBackfillService> services, string fivetoolsDirectory)
```

#### Parameters

`services` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md), [EntityBackfillService](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.EntityBackfillService.md)\>

`fivetoolsDirectory` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsCoverageService_ComputeAsync_DndMcpAICsharpFun_Domain_IngestionRecord_System_Threading_CancellationToken_"></a> ComputeAsync\(IngestionRecord, CancellationToken\)

Computes the coverage report for <code class="paramref">record</code> by running every registered
provider's `ComputeAsync` (never applying the result), then
aggregating. A non-official book (no `FivetoolsSourceKey`) is a
no-op returning `Empty`.

```csharp
public Task<BookCoverage> ComputeAsync(IngestionRecord record, CancellationToken ct)
```

#### Parameters

`record` [IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BookCoverage](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.BookCoverage.md)\>

