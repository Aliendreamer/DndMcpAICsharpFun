# <a id="DndMcpAICsharpFun_Features_Retrieval_Bm25CorpusStatsStore"></a> Class Bm25CorpusStatsStore

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

EF Core implementation of `IBm25CorpusStats` over `AppDbContext`.
The global `Bm25TermStat` / `Bm25CorpusStat` aggregates are kept in lockstep
with the per-book `Bm25BookStat` rows: applying a book first subtracts any prior
contribution recorded for its <code>FileHash</code>, then adds the new one (self-correcting).

```csharp
public sealed class Bm25CorpusStatsStore : IBm25CorpusStats
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Bm25CorpusStatsStore](DndMcpAICsharpFun.Features.Retrieval.Bm25CorpusStatsStore.md)

#### Implements

[IBm25CorpusStats](DndMcpAICsharpFun.Features.Retrieval.IBm25CorpusStats.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Bm25CorpusStatsStore__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__"></a> Bm25CorpusStatsStore\(IDbContextFactory<AppDbContext\>\)

EF Core implementation of `IBm25CorpusStats` over `AppDbContext`.
The global `Bm25TermStat` / `Bm25CorpusStat` aggregates are kept in lockstep
with the per-book `Bm25BookStat` rows: applying a book first subtracts any prior
contribution recorded for its <code>FileHash</code>, then adds the new one (self-correcting).

```csharp
public Bm25CorpusStatsStore(IDbContextFactory<AppDbContext> dbf)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_Bm25CorpusStatsStore_ApplyBookAsync_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Int32__System_Int64_System_Int64_System_Threading_CancellationToken_"></a> ApplyBookAsync\(string, IReadOnlyDictionary<string, int\>, long, long, CancellationToken\)

```csharp
public Task ApplyBookAsync(string fileHash, IReadOnlyDictionary<string, int> termDocFrequencies, long documentCount, long totalTokenLength, CancellationToken ct = default)
```

#### Parameters

`fileHash` [string](https://learn.microsoft.com/dotnet/api/system.string)

`termDocFrequencies` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`documentCount` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`totalTokenLength` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Bm25CorpusStatsStore_ReadAsync_System_Threading_CancellationToken_"></a> ReadAsync\(CancellationToken\)

```csharp
public Task<Bm25GlobalStats> ReadAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Bm25GlobalStats](DndMcpAICsharpFun.Features.Retrieval.Bm25GlobalStats.md)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Bm25CorpusStatsStore_RebuildAsync_System_Threading_CancellationToken_"></a> RebuildAsync\(CancellationToken\)

```csharp
public Task RebuildAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Bm25CorpusStatsStore_RemoveBookAsync_System_String_System_Threading_CancellationToken_"></a> RemoveBookAsync\(string, CancellationToken\)

```csharp
public Task RemoveBookAsync(string fileHash, CancellationToken ct = default)
```

#### Parameters

`fileHash` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

