# <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_IQdrantSearchClient"></a> Interface IQdrantSearchClient

Namespace: [DndMcpAICsharpFun.Infrastructure.Qdrant](DndMcpAICsharpFun.Infrastructure.Qdrant.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IQdrantSearchClient
```

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_IQdrantSearchClient_QueryAsync_System_String_System_ReadOnlyMemory_System_Single__DndMcpAICsharpFun_Infrastructure_Search_SparseVector_Qdrant_Client_Grpc_Filter_System_UInt64_System_Threading_CancellationToken_"></a> QueryAsync\(string, ReadOnlyMemory<float\>, SparseVector, Filter?, ulong, CancellationToken\)

```csharp
Task<IReadOnlyList<ScoredPoint>> QueryAsync(string collectionName, ReadOnlyMemory<float> denseVector, SparseVector sparseVector, Filter? filter = null, ulong limit = 10, CancellationToken cancellationToken = default)
```

#### Parameters

`collectionName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`denseVector` [ReadOnlyMemory](https://learn.microsoft.com/dotnet/api/system.readonlymemory\-1)<[float](https://learn.microsoft.com/dotnet/api/system.single)\>

`sparseVector` [SparseVector](DndMcpAICsharpFun.Infrastructure.Search.SparseVector.md)

`filter` [Filter](https://github.com/qdrant/qdrant\-dotnet/blob/999e0ab444c4b92f3bd3edb7ce35bd93613b9ee1/src/Qdrant.Client/Grpc/Filter.cs)?

`limit` [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ScoredPoint](https://github.com/qdrant/qdrant\-dotnet/blob/999e0ab444c4b92f3bd3edb7ce35bd93613b9ee1/src/Qdrant.Client/obj/Release/net6.0/Points.cs)\>\>

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_IQdrantSearchClient_SearchAsync_System_String_System_ReadOnlyMemory_System_Single__Qdrant_Client_Grpc_Filter_System_UInt64_System_Nullable_System_Single__System_Threading_CancellationToken_"></a> SearchAsync\(string, ReadOnlyMemory<float\>, Filter?, ulong, float?, CancellationToken\)

```csharp
Task<IReadOnlyList<ScoredPoint>> SearchAsync(string collectionName, ReadOnlyMemory<float> vector, Filter? filter = null, ulong limit = 10, float? scoreThreshold = null, CancellationToken cancellationToken = default)
```

#### Parameters

`collectionName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`vector` [ReadOnlyMemory](https://learn.microsoft.com/dotnet/api/system.readonlymemory\-1)<[float](https://learn.microsoft.com/dotnet/api/system.single)\>

`filter` [Filter](https://github.com/qdrant/qdrant\-dotnet/blob/999e0ab444c4b92f3bd3edb7ce35bd93613b9ee1/src/Qdrant.Client/Grpc/Filter.cs)?

`limit` [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

`scoreThreshold` [float](https://learn.microsoft.com/dotnet/api/system.single)?

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ScoredPoint](https://github.com/qdrant/qdrant\-dotnet/blob/999e0ab444c4b92f3bd3edb7ce35bd93613b9ee1/src/Qdrant.Client/obj/Release/net6.0/Points.cs)\>\>

