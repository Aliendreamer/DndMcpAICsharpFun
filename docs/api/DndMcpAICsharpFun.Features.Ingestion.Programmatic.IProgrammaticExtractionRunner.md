# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_IProgrammaticExtractionRunner"></a> Interface IProgrammaticExtractionRunner

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IProgrammaticExtractionRunner
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_IProgrammaticExtractionRunner_RunAsync_System_Int32_System_Threading_CancellationToken_System_IProgress_DndMcpAICsharpFun_Features_Ingestion_BookJobProgress__"></a> RunAsync\(int, CancellationToken, IProgress<BookJobProgress\>?\)

```csharp
Task<ProgrammaticRunResult> RunAsync(int bookId, CancellationToken ct, IProgress<BookJobProgress>? progress = null)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`progress` [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress\-1)<[BookJobProgress](DndMcpAICsharpFun.Features.Ingestion.BookJobProgress.md)\>?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ProgrammaticRunResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ProgrammaticRunResult.md)\>

