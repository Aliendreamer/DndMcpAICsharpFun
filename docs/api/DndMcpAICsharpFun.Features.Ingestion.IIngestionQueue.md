# <a id="DndMcpAICsharpFun_Features_Ingestion_IIngestionQueue"></a> Interface IIngestionQueue

Namespace: [DndMcpAICsharpFun.Features.Ingestion](DndMcpAICsharpFun.Features.Ingestion.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IIngestionQueue
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_IIngestionQueue_IsBusy_System_Int32_"></a> IsBusy\(int\)

Whether the book is enqueued or being processed.

```csharp
bool IsBusy(int bookId)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_IIngestionQueue_TryEnqueue_DndMcpAICsharpFun_Features_Ingestion_IngestionWorkItem_"></a> TryEnqueue\(IngestionWorkItem\)

Enqueues <code class="paramref">item</code> for background processing. Returns <code>false</code> (without
enqueueing) when the same `BookId` is already enqueued or
currently being processed — callers should treat this as a duplicate-request conflict.

```csharp
bool TryEnqueue(IngestionWorkItem item)
```

#### Parameters

`item` [IngestionWorkItem](DndMcpAICsharpFun.Features.Ingestion.IngestionWorkItem.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

