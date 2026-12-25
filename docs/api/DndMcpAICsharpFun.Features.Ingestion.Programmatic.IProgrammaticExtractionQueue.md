# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_IProgrammaticExtractionQueue"></a> Interface IProgrammaticExtractionQueue

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IProgrammaticExtractionQueue
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_IProgrammaticExtractionQueue_IsBusy_System_Int32_"></a> IsBusy\(int\)

Whether the book is queued or being extracted.

```csharp
bool IsBusy(int bookId)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_IProgrammaticExtractionQueue_TryEnqueue_System_Int32_"></a> TryEnqueue\(int\)

Enqueues a programmatic extraction; false when that book is already queued or running.

```csharp
bool TryEnqueue(int bookId)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

