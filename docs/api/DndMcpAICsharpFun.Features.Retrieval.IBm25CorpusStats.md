# <a id="DndMcpAICsharpFun_Features_Retrieval_IBm25CorpusStats"></a> Interface IBm25CorpusStats

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

Persisted, self-correcting corpus-statistics store for BM25 (COR-15 Stage A).
Global aggregates are the exact sum of per-book contributions, so re-ingesting or
deleting a book never double-counts or drifts.

```csharp
public interface IBm25CorpusStats
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_IBm25CorpusStats_ApplyBookAsync_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Int32__System_Int64_System_Int64_System_Threading_CancellationToken_"></a> ApplyBookAsync\(string, IReadOnlyDictionary<string, int\>, long, long, CancellationToken\)

```csharp
Task ApplyBookAsync(string fileHash, IReadOnlyDictionary<string, int> termDocFrequencies, long documentCount, long totalTokenLength, CancellationToken ct = default)
```

#### Parameters

`fileHash` [string](https://learn.microsoft.com/dotnet/api/system.string)

`termDocFrequencies` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`documentCount` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`totalTokenLength` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Retrieval_IBm25CorpusStats_ReadAsync_System_Threading_CancellationToken_"></a> ReadAsync\(CancellationToken\)

```csharp
Task<Bm25GlobalStats> ReadAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Bm25GlobalStats](DndMcpAICsharpFun.Features.Retrieval.Bm25GlobalStats.md)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_IBm25CorpusStats_RebuildAsync_System_Threading_CancellationToken_"></a> RebuildAsync\(CancellationToken\)

```csharp
Task RebuildAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Retrieval_IBm25CorpusStats_RemoveBookAsync_System_String_System_Threading_CancellationToken_"></a> RemoveBookAsync\(string, CancellationToken\)

```csharp
Task RemoveBookAsync(string fileHash, CancellationToken ct = default)
```

#### Parameters

`fileHash` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

