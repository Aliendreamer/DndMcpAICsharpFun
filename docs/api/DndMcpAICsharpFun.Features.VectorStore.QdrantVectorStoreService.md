# <a id="DndMcpAICsharpFun_Features_VectorStore_QdrantVectorStoreService"></a> Class QdrantVectorStoreService

Namespace: [DndMcpAICsharpFun.Features.VectorStore](DndMcpAICsharpFun.Features.VectorStore.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
[ExcludeFromCodeCoverage]
public sealed class QdrantVectorStoreService : IVectorStoreService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QdrantVectorStoreService](DndMcpAICsharpFun.Features.VectorStore.QdrantVectorStoreService.md)

#### Implements

[IVectorStoreService](DndMcpAICsharpFun.Features.VectorStore.IVectorStoreService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_VectorStore_QdrantVectorStoreService__ctor_Qdrant_Client_QdrantClient_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantOptions__DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantSparseState_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_VectorStore_QdrantVectorStoreService__"></a> QdrantVectorStoreService\(QdrantClient, IOptions<QdrantOptions\>, QdrantSparseState, ILogger<QdrantVectorStoreService\>\)

```csharp
public QdrantVectorStoreService(QdrantClient client, IOptions<QdrantOptions> options, QdrantSparseState sparseState, ILogger<QdrantVectorStoreService> logger)
```

#### Parameters

`client` [QdrantClient](https://github.com/qdrant/qdrant\-dotnet/blob/999e0ab444c4b92f3bd3edb7ce35bd93613b9ee1/src/Qdrant.Client/QdrantClient.cs)

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[QdrantOptions](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantOptions.md)\>

`sparseState` [QdrantSparseState](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantSparseState.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[QdrantVectorStoreService](DndMcpAICsharpFun.Features.VectorStore.QdrantVectorStoreService.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_VectorStore_QdrantVectorStoreService_DeleteBlocksByHashAsync_System_String_System_Threading_CancellationToken_"></a> DeleteBlocksByHashAsync\(string, CancellationToken\)

```csharp
public Task DeleteBlocksByHashAsync(string fileHash, CancellationToken ct = default)
```

#### Parameters

`fileHash` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_VectorStore_QdrantVectorStoreService_GetSourceBookCountsAsync_System_Threading_CancellationToken_"></a> GetSourceBookCountsAsync\(CancellationToken\)

Counts blocks per `BookCatalog` display name
(the <code>source_book</code> payload field). Every catalog display name is present, even with a 0 count.

```csharp
public Task<IReadOnlyDictionary<string, long>> GetSourceBookCountsAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [long](https://learn.microsoft.com/dotnet/api/system.int64)\>\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_QdrantVectorStoreService_GetSourceKeyCountsAsync_System_Threading_CancellationToken_"></a> GetSourceKeyCountsAsync\(CancellationToken\)

Counts blocks per `BookCatalog` key
(the <code>source_key</code> payload field). Every catalog key is present, even with a 0 count.

```csharp
public Task<IReadOnlyDictionary<string, long>> GetSourceKeyCountsAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [long](https://learn.microsoft.com/dotnet/api/system.int64)\>\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_QdrantVectorStoreService_GetUnknownSourceKeyBooksAsync_System_Threading_CancellationToken_"></a> GetUnknownSourceKeyBooksAsync\(CancellationToken\)

The catalog-drift guard: <code>dnd_blocks</code> points that have no <code>source_key</code>, or one that matches no
`BookCatalog` key, counted per book (<code>source_book</code>).

```csharp
public Task<IReadOnlyDictionary<string, long>> GetUnknownSourceKeyBooksAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [long](https://learn.microsoft.com/dotnet/api/system.int64)\>\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_QdrantVectorStoreService_SetSourceKeyForBookAsync_System_String_System_String_System_Threading_CancellationToken_"></a> SetSourceKeyForBookAsync\(string, string, CancellationToken\)

Sets <code>source_key</code> on every block whose <code>source_book</code> equals <code class="paramref">displayName</code>.
Returns the post-update count of blocks matching that <code>source_book</code>.

```csharp
public Task<long> SetSourceKeyForBookAsync(string displayName, string key, CancellationToken ct = default)
```

#### Parameters

`displayName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_QdrantVectorStoreService_UpsertBlocksAsync_System_Collections_Generic_IList_System_ValueTuple_DndMcpAICsharpFun_Features_VectorStore_BlockChunk_System_Single___DndMcpAICsharpFun_Infrastructure_Search_SparseVector_System_String___System_Threading_CancellationToken_"></a> UpsertBlocksAsync\(IList<\(BlockChunk Chunk, float\[\] Vector, SparseVector Sparse, string FileHash\)\>, CancellationToken\)

```csharp
public Task UpsertBlocksAsync(IList<(BlockChunk Chunk, float[] Vector, SparseVector Sparse, string FileHash)> points, CancellationToken ct = default)
```

#### Parameters

`points` [IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<\([BlockChunk](DndMcpAICsharpFun.Features.VectorStore.BlockChunk.md) [Chunk](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.features.vectorstore.blockchunk,system.single\[\],dndmcpaicsharpfun.infrastructure.search.sparsevector,system.string\-.chunk), [float](https://learn.microsoft.com/dotnet/api/system.single)\[\] [Vector](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.features.vectorstore.blockchunk,system.single\[\],dndmcpaicsharpfun.infrastructure.search.sparsevector,system.string\-.vector), [SparseVector](DndMcpAICsharpFun.Infrastructure.Search.SparseVector.md) [Sparse](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.features.vectorstore.blockchunk,system.single\[\],dndmcpaicsharpfun.infrastructure.search.sparsevector,system.string\-.sparse), [string](https://learn.microsoft.com/dotnet/api/system.string) [FileHash](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.features.vectorstore.blockchunk,system.single\[\],dndmcpaicsharpfun.infrastructure.search.sparsevector,system.string\-.filehash)\)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

