# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_EntityDuplicateService"></a> Class EntityDuplicateService

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.md)  
Assembly: DndMcpAICsharpFun.dll  

Scans the whole entity corpus for duplicates (by `EntityDedupKey`) and
can compact them by deleting the losers as chosen by `DuplicateResolver`.

```csharp
public sealed class EntityDuplicateService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityDuplicateService](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.EntityDuplicateService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_EntityDuplicateService__ctor_DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_IBookTypeLookup_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Ingestion_Tracking_IBookListInvalidator__"></a> EntityDuplicateService\(IEntityVectorStore, IBookTypeLookup, IEnumerable<IBookListInvalidator\>?\)

Scans the whole entity corpus for duplicates (by `EntityDedupKey`) and
can compact them by deleting the losers as chosen by `DuplicateResolver`.

```csharp
public EntityDuplicateService(IEntityVectorStore store, IBookTypeLookup bookTypeLookup, IEnumerable<IBookListInvalidator>? invalidators = null)
```

#### Parameters

`store` [IEntityVectorStore](DndMcpAICsharpFun.Features.VectorStore.Entities.IEntityVectorStore.md)

`bookTypeLookup` [IBookTypeLookup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.IBookTypeLookup.md)

`invalidators` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[IBookListInvalidator](DndMcpAICsharpFun.Features.Ingestion.Tracking.IBookListInvalidator.md)\>?

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_EntityDuplicateService_CompactAsync_System_Boolean_System_Threading_CancellationToken_"></a> CompactAsync\(bool, CancellationToken\)

```csharp
public Task<DuplicateReport> CompactAsync(bool apply, CancellationToken ct = default)
```

#### Parameters

`apply` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[DuplicateReport](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.DuplicateReport.md)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_EntityDuplicateService_FindDuplicatesAsync_System_Threading_CancellationToken_"></a> FindDuplicatesAsync\(CancellationToken\)

```csharp
public Task<DuplicateReport> FindDuplicatesAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[DuplicateReport](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.DuplicateReport.md)\>

