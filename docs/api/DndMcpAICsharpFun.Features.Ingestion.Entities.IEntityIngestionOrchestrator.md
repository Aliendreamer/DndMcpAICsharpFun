# <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_IEntityIngestionOrchestrator"></a> Interface IEntityIngestionOrchestrator

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Entities](DndMcpAICsharpFun.Features.Ingestion.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IEntityIngestionOrchestrator
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_IEntityIngestionOrchestrator_IngestEntitiesAsync_System_Int32_System_Threading_CancellationToken_"></a> IngestEntitiesAsync\(int, CancellationToken\)

```csharp
Task<EntityIngestionResult> IngestEntitiesAsync(int bookId, CancellationToken ct = default)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntityIngestionResult](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_IEntityIngestionOrchestrator_ReindexEntityAsync_System_Int32_System_String_System_Threading_CancellationToken_"></a> ReindexEntityAsync\(int, string, CancellationToken\)

Targeted single-entity re-index: loads only the entity with <code class="paramref">entityId</code>
from the book's canonical JSON, runs merge → render → embed, then upserts exactly that
one <code>EntityPoint</code> (using the book's FileHash).

<p>
This method MUST NOT call <code>DeleteByFileHashExceptAsync</code> — it leaves all other
points untouched.
</p>

```csharp
Task ReindexEntityAsync(int bookId, string entityId, CancellationToken ct = default)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`entityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

