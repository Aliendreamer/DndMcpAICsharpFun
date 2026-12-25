# <a id="DndMcpAICsharpFun_Features_Ingestion_IBlockIngestionOrchestrator"></a> Interface IBlockIngestionOrchestrator

Namespace: [DndMcpAICsharpFun.Features.Ingestion](DndMcpAICsharpFun.Features.Ingestion.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IBlockIngestionOrchestrator
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_IBlockIngestionOrchestrator_IngestBlocksAsync_System_Int32_System_Threading_CancellationToken_System_IProgress_DndMcpAICsharpFun_Features_Ingestion_BookJobProgress__"></a> IngestBlocksAsync\(int, CancellationToken, IProgress<BookJobProgress\>?\)

```csharp
Task IngestBlocksAsync(int recordId, CancellationToken cancellationToken = default, IProgress<BookJobProgress>? progress = null)
```

#### Parameters

`recordId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`progress` [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress\-1)<[BookJobProgress](DndMcpAICsharpFun.Features.Ingestion.BookJobProgress.md)\>?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

