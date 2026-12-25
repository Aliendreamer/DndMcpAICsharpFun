# <a id="DndMcpAICsharpFun_Features_Retrieval_IRagRetrievalService"></a> Interface IRagRetrievalService

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IRagRetrievalService
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_IRagRetrievalService_SearchAsync_DndMcpAICsharpFun_Features_Retrieval_RetrievalQuery_System_Threading_CancellationToken_"></a> SearchAsync\(RetrievalQuery, CancellationToken\)

```csharp
Task<IList<RetrievalResult>> SearchAsync(RetrievalQuery query, CancellationToken ct = default)
```

#### Parameters

`query` [RetrievalQuery](DndMcpAICsharpFun.Features.Retrieval.RetrievalQuery.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[RetrievalResult](DndMcpAICsharpFun.Features.Retrieval.RetrievalResult.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_IRagRetrievalService_SearchDiagnosticAsync_DndMcpAICsharpFun_Features_Retrieval_RetrievalQuery_System_Threading_CancellationToken_"></a> SearchDiagnosticAsync\(RetrievalQuery, CancellationToken\)

```csharp
Task<IList<RetrievalDiagnosticResult>> SearchDiagnosticAsync(RetrievalQuery query, CancellationToken ct = default)
```

#### Parameters

`query` [RetrievalQuery](DndMcpAICsharpFun.Features.Retrieval.RetrievalQuery.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[RetrievalDiagnosticResult](DndMcpAICsharpFun.Features.Retrieval.RetrievalDiagnosticResult.md)\>\>

