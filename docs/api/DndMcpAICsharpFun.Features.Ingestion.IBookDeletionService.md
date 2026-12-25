# <a id="DndMcpAICsharpFun_Features_Ingestion_IBookDeletionService"></a> Interface IBookDeletionService

Namespace: [DndMcpAICsharpFun.Features.Ingestion](DndMcpAICsharpFun.Features.Ingestion.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IBookDeletionService
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_IBookDeletionService_DeleteBookAsync_System_Int32_System_Threading_CancellationToken_"></a> DeleteBookAsync\(int, CancellationToken\)

```csharp
Task<DeleteBookResult> DeleteBookAsync(int id, CancellationToken cancellationToken = default)
```

#### Parameters

`id` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[DeleteBookResult](DndMcpAICsharpFun.Features.Ingestion.DeleteBookResult.md)\>

