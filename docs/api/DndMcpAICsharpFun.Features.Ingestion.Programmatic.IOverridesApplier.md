# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_IOverridesApplier"></a> Interface IOverridesApplier

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IOverridesApplier
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_IOverridesApplier_ApplyAsync_System_Int32_System_Threading_CancellationToken_System_Boolean_"></a> ApplyAsync\(int, CancellationToken, bool\)

Null when the book is unknown; throws `NoProgrammaticFileException` without a programmatic canonical file.

```csharp
Task<ApplyOverridesResult?> ApplyAsync(int bookId, CancellationToken ct, bool reingest = true)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`reingest` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

False merges and writes the canonical file only, skipping the (GPU) entity re-ingest.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ApplyOverridesResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ApplyOverridesResult.md)?\>

