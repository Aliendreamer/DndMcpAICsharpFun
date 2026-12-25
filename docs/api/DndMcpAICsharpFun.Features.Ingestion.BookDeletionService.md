# <a id="DndMcpAICsharpFun_Features_Ingestion_BookDeletionService"></a> Class BookDeletionService

Namespace: [DndMcpAICsharpFun.Features.Ingestion](DndMcpAICsharpFun.Features.Ingestion.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class BookDeletionService : IBookDeletionService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookDeletionService](DndMcpAICsharpFun.Features.Ingestion.BookDeletionService.md)

#### Implements

[IBookDeletionService](DndMcpAICsharpFun.Features.Ingestion.IBookDeletionService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_BookDeletionService__ctor_DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_DndMcpAICsharpFun_Features_VectorStore_IVectorStoreService_DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_DndMcpAICsharpFun_Features_Retrieval_IBm25CorpusStats_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOptions__DndMcpAICsharpFun_Features_Ingestion_IIngestionQueue_DndMcpAICsharpFun_Features_Ingestion_Programmatic_IProgrammaticExtractionQueue_DndMcpAICsharpFun_Features_Ingestion_Programmatic_CanonicalBookLocks_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Ingestion_BookDeletionService__"></a> BookDeletionService\(IIngestionTracker, IVectorStoreService, IEntityVectorStore, IBm25CorpusStats, IOptions<EntityIngestionOptions\>, IIngestionQueue, IProgrammaticExtractionQueue, CanonicalBookLocks, ILogger<BookDeletionService\>\)

```csharp
public BookDeletionService(IIngestionTracker tracker, IVectorStoreService vectorStore, IEntityVectorStore entityStore, IBm25CorpusStats bm25Stats, IOptions<EntityIngestionOptions> entityIngestionOptions, IIngestionQueue ingestionQueue, IProgrammaticExtractionQueue extractionQueue, CanonicalBookLocks locks, ILogger<BookDeletionService> logger)
```

#### Parameters

`tracker` [IIngestionTracker](DndMcpAICsharpFun.Features.Ingestion.Tracking.IIngestionTracker.md)

`vectorStore` [IVectorStoreService](DndMcpAICsharpFun.Features.VectorStore.IVectorStoreService.md)

`entityStore` [IEntityVectorStore](DndMcpAICsharpFun.Features.VectorStore.Entities.IEntityVectorStore.md)

`bm25Stats` [IBm25CorpusStats](DndMcpAICsharpFun.Features.Retrieval.IBm25CorpusStats.md)

`entityIngestionOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[EntityIngestionOptions](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionOptions.md)\>

`ingestionQueue` [IIngestionQueue](DndMcpAICsharpFun.Features.Ingestion.IIngestionQueue.md)

`extractionQueue` [IProgrammaticExtractionQueue](DndMcpAICsharpFun.Features.Ingestion.Programmatic.IProgrammaticExtractionQueue.md)

`locks` [CanonicalBookLocks](DndMcpAICsharpFun.Features.Ingestion.Programmatic.CanonicalBookLocks.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[BookDeletionService](DndMcpAICsharpFun.Features.Ingestion.BookDeletionService.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_BookDeletionService_DeleteBookAsync_System_Int32_System_Threading_CancellationToken_"></a> DeleteBookAsync\(int, CancellationToken\)

```csharp
public Task<DeleteBookResult> DeleteBookAsync(int id, CancellationToken cancellationToken = default)
```

#### Parameters

`id` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[DeleteBookResult](DndMcpAICsharpFun.Features.Ingestion.DeleteBookResult.md)\>

