# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillService"></a> Class EntityBackfillService

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Diffs a book's canonical entities of a given `Type` against the
5etools roster for that type and the book's source key. Its `ComputeAsync` is the recall
check (report only); applying `ToAppend` is the gap-only, idempotent
backfill. The `IFivetoolsBackfillProvider` seam lets one engine serve every backfillable
entity type.

```csharp
public sealed class EntityBackfillService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityBackfillService](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.EntityBackfillService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillService__ctor_DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_IFivetoolsBackfillProvider_DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookSourceRegistry_DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader_System_String_System_String_"></a> EntityBackfillService\(IFivetoolsBackfillProvider, BookSourceRegistry, CanonicalJsonLoader, string, string\)

```csharp
public EntityBackfillService(IFivetoolsBackfillProvider provider, BookSourceRegistry books, CanonicalJsonLoader loader, string canonicalDirectory, string fivetoolsDirectory)
```

#### Parameters

`provider` [IFivetoolsBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.IFivetoolsBackfillProvider.md)

`books` [BookSourceRegistry](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.BookSourceRegistry.md)

`loader` [CanonicalJsonLoader](DndMcpAICsharpFun.Features.Entities.CanonicalJsonLoader.md)

`canonicalDirectory` [string](https://learn.microsoft.com/dotnet/api/system.string)

`fivetoolsDirectory` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityBackfillService_ComputeAsync_DndMcpAICsharpFun_Domain_IngestionRecord_System_Threading_CancellationToken_"></a> ComputeAsync\(IngestionRecord, CancellationToken\)

Diffs the book's canonical entities of `Type` against the
5etools roster of the book's source key, and returns an entity for each roster element whose
normalized name is absent. A book with no `FivetoolsSourceKey` yields
an empty no-op result.

```csharp
public Task<EntityBackfillResult> ComputeAsync(IngestionRecord record, CancellationToken ct)
```

#### Parameters

`record` [IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntityBackfillResult](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.EntityBackfillResult.md)\>

