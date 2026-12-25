# <a id="DndMcpAICsharpFun_Features_Ingestion_RegistryReconcileService"></a> Class RegistryReconcileService

Namespace: [DndMcpAICsharpFun.Features.Ingestion](DndMcpAICsharpFun.Features.Ingestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Metadata-only reconcile for <code>IngestionRecords</code>: a past DB reset can wipe tracking rows
while the vector store (<code>dnd_blocks</code> in Qdrant) still holds the ingested blocks. For every
`BookCatalog` entry that has blocks in Qdrant but no matching <code>IngestionRecord</code>
(matched by <code>DisplayName</code>), this creates a best-effort tracking row from the block count
alone — no re-ingest, no re-embed. Existing records are never modified or deleted.

```csharp
public sealed class RegistryReconcileService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RegistryReconcileService](DndMcpAICsharpFun.Features.Ingestion.RegistryReconcileService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_RegistryReconcileService__ctor_DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_DndMcpAICsharpFun_Features_VectorStore_IVectorStoreService_"></a> RegistryReconcileService\(IIngestionTracker, IVectorStoreService\)

Metadata-only reconcile for <code>IngestionRecords</code>: a past DB reset can wipe tracking rows
while the vector store (<code>dnd_blocks</code> in Qdrant) still holds the ingested blocks. For every
`BookCatalog` entry that has blocks in Qdrant but no matching <code>IngestionRecord</code>
(matched by <code>DisplayName</code>), this creates a best-effort tracking row from the block count
alone — no re-ingest, no re-embed. Existing records are never modified or deleted.

```csharp
public RegistryReconcileService(IIngestionTracker tracker, IVectorStoreService vectorStore)
```

#### Parameters

`tracker` [IIngestionTracker](DndMcpAICsharpFun.Features.Ingestion.Tracking.IIngestionTracker.md)

`vectorStore` [IVectorStoreService](DndMcpAICsharpFun.Features.VectorStore.IVectorStoreService.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_RegistryReconcileService_ReconcileAsync_System_Threading_CancellationToken_"></a> ReconcileAsync\(CancellationToken\)

```csharp
public Task<IReadOnlyList<string>> ReconcileAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

