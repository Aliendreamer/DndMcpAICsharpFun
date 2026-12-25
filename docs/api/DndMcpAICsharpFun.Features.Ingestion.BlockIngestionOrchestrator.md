# <a id="DndMcpAICsharpFun_Features_Ingestion_BlockIngestionOrchestrator"></a> Class BlockIngestionOrchestrator

Namespace: [DndMcpAICsharpFun.Features.Ingestion](DndMcpAICsharpFun.Features.Ingestion.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class BlockIngestionOrchestrator : IBlockIngestionOrchestrator
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BlockIngestionOrchestrator](DndMcpAICsharpFun.Features.Ingestion.BlockIngestionOrchestrator.md)

#### Implements

[IBlockIngestionOrchestrator](DndMcpAICsharpFun.Features.Ingestion.IBlockIngestionOrchestrator.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_BlockIngestionOrchestrator__ctor_DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_DndMcpAICsharpFun_Features_Ingestion_Pdf_IPdfBookmarkReader_DndMcpAICsharpFun_Features_Ingestion_Pdf_IPdfBlockExtractor_DndMcpAICsharpFun_Features_Embedding_IEmbeddingService_DndMcpAICsharpFun_Features_VectorStore_IVectorStoreService_DndMcpAICsharpFun_Features_Retrieval_IBm25CorpusStats_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Ingestion_BlockIngestionOrchestrator__"></a> BlockIngestionOrchestrator\(IIngestionTracker, IPdfBookmarkReader, IPdfBlockExtractor, IEmbeddingService, IVectorStoreService, IBm25CorpusStats, ILogger<BlockIngestionOrchestrator\>\)

```csharp
public BlockIngestionOrchestrator(IIngestionTracker tracker, IPdfBookmarkReader bookmarkReader, IPdfBlockExtractor blockExtractor, IEmbeddingService embedding, IVectorStoreService vectorStore, IBm25CorpusStats bm25Stats, ILogger<BlockIngestionOrchestrator> logger)
```

#### Parameters

`tracker` [IIngestionTracker](DndMcpAICsharpFun.Features.Ingestion.Tracking.IIngestionTracker.md)

`bookmarkReader` [IPdfBookmarkReader](DndMcpAICsharpFun.Features.Ingestion.Pdf.IPdfBookmarkReader.md)

`blockExtractor` [IPdfBlockExtractor](DndMcpAICsharpFun.Features.Ingestion.Pdf.IPdfBlockExtractor.md)

`embedding` [IEmbeddingService](DndMcpAICsharpFun.Features.Embedding.IEmbeddingService.md)

`vectorStore` [IVectorStoreService](DndMcpAICsharpFun.Features.VectorStore.IVectorStoreService.md)

`bm25Stats` [IBm25CorpusStats](DndMcpAICsharpFun.Features.Retrieval.IBm25CorpusStats.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[BlockIngestionOrchestrator](DndMcpAICsharpFun.Features.Ingestion.BlockIngestionOrchestrator.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_BlockIngestionOrchestrator_IngestBlocksAsync_System_Int32_System_Threading_CancellationToken_System_IProgress_DndMcpAICsharpFun_Features_Ingestion_BookJobProgress__"></a> IngestBlocksAsync\(int, CancellationToken, IProgress<BookJobProgress\>?\)

```csharp
public Task IngestBlocksAsync(int recordId, CancellationToken cancellationToken = default, IProgress<BookJobProgress>? progress = null)
```

#### Parameters

`recordId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`progress` [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress\-1)<[BookJobProgress](DndMcpAICsharpFun.Features.Ingestion.BookJobProgress.md)\>?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Ingestion_BlockIngestionOrchestrator_SplitLongBlock_System_String_"></a> SplitLongBlock\(string\)

Splits a block's text into overlapping windows so each window fits comfortably
in the embedding model's context. Blocks shorter than `MaxBlockChars`
pass through unchanged.

```csharp
public static IEnumerable<string> SplitLongBlock(string text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

