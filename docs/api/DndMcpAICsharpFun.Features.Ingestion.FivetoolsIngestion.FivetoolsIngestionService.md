# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsIngestionService"></a> Class FivetoolsIngestionService

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class FivetoolsIngestionService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FivetoolsIngestionService](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsIngestionService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsIngestionService__ctor_DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_DndMcpAICsharpFun_Features_Embedding_IEmbeddingService_DndMcpAICsharpFun_Features_Entities_CanonicalText_EntityCanonicalTextDispatcher_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOptions__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsIngestionService__System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Ingestion_Tracking_IBookListInvalidator__"></a> FivetoolsIngestionService\(IEntityVectorStore, IEmbeddingService, EntityCanonicalTextDispatcher, IOptions<EntityIngestionOptions\>, ILogger<FivetoolsIngestionService\>, IEnumerable<IBookListInvalidator\>?\)

```csharp
public FivetoolsIngestionService(IEntityVectorStore store, IEmbeddingService embeddings, EntityCanonicalTextDispatcher dispatcher, IOptions<EntityIngestionOptions> entityOptions, ILogger<FivetoolsIngestionService> logger, IEnumerable<IBookListInvalidator>? invalidators = null)
```

#### Parameters

`store` [IEntityVectorStore](DndMcpAICsharpFun.Features.VectorStore.Entities.IEntityVectorStore.md)

`embeddings` [IEmbeddingService](DndMcpAICsharpFun.Features.Embedding.IEmbeddingService.md)

`dispatcher` [EntityCanonicalTextDispatcher](DndMcpAICsharpFun.Features.Entities.CanonicalText.EntityCanonicalTextDispatcher.md)

`entityOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[EntityIngestionOptions](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionOptions.md)\>

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[FivetoolsIngestionService](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsIngestionService.md)\>

`invalidators` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[IBookListInvalidator](DndMcpAICsharpFun.Features.Ingestion.Tracking.IBookListInvalidator.md)\>?

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsIngestionService_ImportAllAsync_System_Threading_CancellationToken_"></a> ImportAllAsync\(CancellationToken\)

```csharp
public Task<FivetoolsImportResult> ImportAllAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[FivetoolsImportResult](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsImportResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsIngestionService_IngestEnvelopesAsync_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__System_Threading_CancellationToken_"></a> IngestEnvelopesAsync\(IReadOnlyList<EntityEnvelope\>, CancellationToken\)

```csharp
public Task<FivetoolsImportResult> IngestEnvelopesAsync(IReadOnlyList<EntityEnvelope> envelopes, CancellationToken ct = default)
```

#### Parameters

`envelopes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[FivetoolsImportResult](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsImportResult.md)\>

