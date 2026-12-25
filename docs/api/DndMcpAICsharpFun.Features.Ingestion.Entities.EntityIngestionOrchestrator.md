# <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOrchestrator"></a> Class EntityIngestionOrchestrator

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Entities](DndMcpAICsharpFun.Features.Ingestion.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class EntityIngestionOrchestrator : IEntityIngestionOrchestrator
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityIngestionOrchestrator](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionOrchestrator.md)

#### Implements

[IEntityIngestionOrchestrator](DndMcpAICsharpFun.Features.Ingestion.Entities.IEntityIngestionOrchestrator.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOrchestrator__ctor_DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader_DndMcpAICsharpFun_Features_Entities_CanonicalText_EntityCanonicalTextDispatcher_DndMcpAICsharpFun_Features_Entities_EntityReferenceResolver_DndMcpAICsharpFun_Features_Embedding_IEmbeddingService_DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOptions__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOrchestrator__System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Ingestion_Tracking_IBookListInvalidator__"></a> EntityIngestionOrchestrator\(IIngestionTracker, CanonicalJsonLoader, EntityCanonicalTextDispatcher, EntityReferenceResolver, IEmbeddingService, IEntityVectorStore, IOptions<EntityIngestionOptions\>, ILogger<EntityIngestionOrchestrator\>, IEnumerable<IBookListInvalidator\>?\)

```csharp
public EntityIngestionOrchestrator(IIngestionTracker tracker, CanonicalJsonLoader loader, EntityCanonicalTextDispatcher textDispatcher, EntityReferenceResolver refResolver, IEmbeddingService embeddings, IEntityVectorStore store, IOptions<EntityIngestionOptions> options, ILogger<EntityIngestionOrchestrator> logger, IEnumerable<IBookListInvalidator>? invalidators = null)
```

#### Parameters

`tracker` [IIngestionTracker](DndMcpAICsharpFun.Features.Ingestion.Tracking.IIngestionTracker.md)

`loader` [CanonicalJsonLoader](DndMcpAICsharpFun.Features.Entities.CanonicalJsonLoader.md)

`textDispatcher` [EntityCanonicalTextDispatcher](DndMcpAICsharpFun.Features.Entities.CanonicalText.EntityCanonicalTextDispatcher.md)

`refResolver` [EntityReferenceResolver](DndMcpAICsharpFun.Features.Entities.EntityReferenceResolver.md)

`embeddings` [IEmbeddingService](DndMcpAICsharpFun.Features.Embedding.IEmbeddingService.md)

`store` [IEntityVectorStore](DndMcpAICsharpFun.Features.VectorStore.Entities.IEntityVectorStore.md)

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[EntityIngestionOptions](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionOptions.md)\>

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[EntityIngestionOrchestrator](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionOrchestrator.md)\>

`invalidators` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[IBookListInvalidator](DndMcpAICsharpFun.Features.Ingestion.Tracking.IBookListInvalidator.md)\>?

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOrchestrator_IngestEntitiesAsync_System_Int32_System_Threading_CancellationToken_"></a> IngestEntitiesAsync\(int, CancellationToken\)

```csharp
public Task<EntityIngestionResult> IngestEntitiesAsync(int bookId, CancellationToken ct = default)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntityIngestionResult](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOrchestrator_ReindexEntityAsync_System_Int32_System_String_System_Threading_CancellationToken_"></a> ReindexEntityAsync\(int, string, CancellationToken\)

Targeted single-entity re-index: loads only the entity with <code class="paramref">entityId</code>
from the book's canonical JSON, runs merge → render → embed, then upserts exactly that
one <code>EntityPoint</code> (using the book's FileHash).

<p>
This method MUST NOT call <code>DeleteByFileHashExceptAsync</code> — it leaves all other
points untouched.
</p>

```csharp
public Task ReindexEntityAsync(int bookId, string entityId, CancellationToken ct = default)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`entityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

