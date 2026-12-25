# <a id="DndMcpAICsharpFun_Features_VectorStore_IVectorStoreService"></a> Interface IVectorStoreService

Namespace: [DndMcpAICsharpFun.Features.VectorStore](DndMcpAICsharpFun.Features.VectorStore.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IVectorStoreService
```

## Methods

### <a id="DndMcpAICsharpFun_Features_VectorStore_IVectorStoreService_DeleteBlocksByHashAsync_System_String_System_Threading_CancellationToken_"></a> DeleteBlocksByHashAsync\(string, CancellationToken\)

```csharp
Task DeleteBlocksByHashAsync(string fileHash, CancellationToken ct = default)
```

#### Parameters

`fileHash` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_VectorStore_IVectorStoreService_GetSourceBookCountsAsync_System_Threading_CancellationToken_"></a> GetSourceBookCountsAsync\(CancellationToken\)

Counts blocks per `BookCatalog` display name
(the <code>source_book</code> payload field). Every catalog display name is present, even with a 0 count.

```csharp
Task<IReadOnlyDictionary<string, long>> GetSourceBookCountsAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [long](https://learn.microsoft.com/dotnet/api/system.int64)\>\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_IVectorStoreService_GetSourceKeyCountsAsync_System_Threading_CancellationToken_"></a> GetSourceKeyCountsAsync\(CancellationToken\)

Counts blocks per `BookCatalog` key
(the <code>source_key</code> payload field). Every catalog key is present, even with a 0 count.

```csharp
Task<IReadOnlyDictionary<string, long>> GetSourceKeyCountsAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [long](https://learn.microsoft.com/dotnet/api/system.int64)\>\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_IVectorStoreService_GetUnknownSourceKeyBooksAsync_System_Threading_CancellationToken_"></a> GetUnknownSourceKeyBooksAsync\(CancellationToken\)

The catalog-drift guard: <code>dnd_blocks</code> points that have no <code>source_key</code>, or one that matches no
`BookCatalog` key, counted per book (<code>source_book</code>).

```csharp
Task<IReadOnlyDictionary<string, long>> GetUnknownSourceKeyBooksAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [long](https://learn.microsoft.com/dotnet/api/system.int64)\>\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_IVectorStoreService_SetSourceKeyForBookAsync_System_String_System_String_System_Threading_CancellationToken_"></a> SetSourceKeyForBookAsync\(string, string, CancellationToken\)

Sets <code>source_key</code> on every block whose <code>source_book</code> equals <code class="paramref">displayName</code>.
Returns the post-update count of blocks matching that <code>source_book</code>.

```csharp
Task<long> SetSourceKeyForBookAsync(string displayName, string key, CancellationToken ct = default)
```

#### Parameters

`displayName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_IVectorStoreService_UpsertBlocksAsync_System_Collections_Generic_IList_System_ValueTuple_DndMcpAICsharpFun_Features_VectorStore_BlockChunk_System_Single___DndMcpAICsharpFun_Infrastructure_Search_SparseVector_System_String___System_Threading_CancellationToken_"></a> UpsertBlocksAsync\(IList<\(BlockChunk Chunk, float\[\] Vector, SparseVector Sparse, string FileHash\)\>, CancellationToken\)

```csharp
Task UpsertBlocksAsync(IList<(BlockChunk Chunk, float[] Vector, SparseVector Sparse, string FileHash)> points, CancellationToken ct = default)
```

#### Parameters

`points` [IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<\([BlockChunk](DndMcpAICsharpFun.Features.VectorStore.BlockChunk.md) [Chunk](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.features.vectorstore.blockchunk,system.single\[\],dndmcpaicsharpfun.infrastructure.search.sparsevector,system.string\-.chunk), [float](https://learn.microsoft.com/dotnet/api/system.single)\[\] [Vector](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.features.vectorstore.blockchunk,system.single\[\],dndmcpaicsharpfun.infrastructure.search.sparsevector,system.string\-.vector), [SparseVector](DndMcpAICsharpFun.Infrastructure.Search.SparseVector.md) [Sparse](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.features.vectorstore.blockchunk,system.single\[\],dndmcpaicsharpfun.infrastructure.search.sparsevector,system.string\-.sparse), [string](https://learn.microsoft.com/dotnet/api/system.string) [FileHash](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.features.vectorstore.blockchunk,system.single\[\],dndmcpaicsharpfun.infrastructure.search.sparsevector,system.string\-.filehash)\)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

