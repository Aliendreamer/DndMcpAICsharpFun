# <a id="DndMcpAICsharpFun_Features_Admin_RetrievalBackfillService"></a> Class RetrievalBackfillService

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

One-time backfill for the stable <code>source_key</code> migration: stamps <code>source_key</code>
onto every existing block in <code>dnd_blocks</code> keyed by its <code>source_book</code> display name,
using `BookCatalog` as the mapping. Safe to run repeatedly (idempotent) — each
call re-applies the same key to the same blocks and returns the same per-book counts.

```csharp
public sealed class RetrievalBackfillService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RetrievalBackfillService](DndMcpAICsharpFun.Features.Admin.RetrievalBackfillService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_RetrievalBackfillService__ctor_DndMcpAICsharpFun_Features_VectorStore_IVectorStoreService_"></a> RetrievalBackfillService\(IVectorStoreService\)

One-time backfill for the stable <code>source_key</code> migration: stamps <code>source_key</code>
onto every existing block in <code>dnd_blocks</code> keyed by its <code>source_book</code> display name,
using `BookCatalog` as the mapping. Safe to run repeatedly (idempotent) — each
call re-applies the same key to the same blocks and returns the same per-book counts.

```csharp
public RetrievalBackfillService(IVectorStoreService vectorStore)
```

#### Parameters

`vectorStore` [IVectorStoreService](DndMcpAICsharpFun.Features.VectorStore.IVectorStoreService.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_RetrievalBackfillService_BackfillAsync_System_Threading_CancellationToken_"></a> BackfillAsync\(CancellationToken\)

```csharp
public Task<IReadOnlyDictionary<string, long>> BackfillAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [long](https://learn.microsoft.com/dotnet/api/system.int64)\>\>

