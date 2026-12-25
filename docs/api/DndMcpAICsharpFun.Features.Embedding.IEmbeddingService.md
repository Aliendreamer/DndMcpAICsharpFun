# <a id="DndMcpAICsharpFun_Features_Embedding_IEmbeddingService"></a> Interface IEmbeddingService

Namespace: [DndMcpAICsharpFun.Features.Embedding](DndMcpAICsharpFun.Features.Embedding.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IEmbeddingService
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Embedding_IEmbeddingService_EmbedAsync_System_Collections_Generic_IList_System_String__System_Threading_CancellationToken_"></a> EmbedAsync\(IList<string\>, CancellationToken\)

```csharp
Task<IList<float[]>> EmbedAsync(IList<string> texts, CancellationToken ct = default)
```

#### Parameters

`texts` [IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[float](https://learn.microsoft.com/dotnet/api/system.single)\[\]\>\>

