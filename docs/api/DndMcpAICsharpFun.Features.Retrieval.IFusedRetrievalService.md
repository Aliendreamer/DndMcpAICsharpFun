# <a id="DndMcpAICsharpFun_Features_Retrieval_IFusedRetrievalService"></a> Interface IFusedRetrievalService

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IFusedRetrievalService
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_IFusedRetrievalService_SearchAsync_System_String_System_Int32_System_Threading_CancellationToken_"></a> SearchAsync\(string, int, CancellationToken\)

```csharp
Task<IReadOnlyList<FusedCandidate>> SearchAsync(string query, int topK, CancellationToken ct = default)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

`topK` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FusedCandidate](DndMcpAICsharpFun.Features.Retrieval.FusedCandidate.md)\>\>

