# <a id="DndMcpAICsharpFun_Features_Admin_Books_BookMaintenanceOperations"></a> Class BookMaintenanceOperations

Namespace: [DndMcpAICsharpFun.Features.Admin.Books](DndMcpAICsharpFun.Features.Admin.Books.md)  
Assembly: DndMcpAICsharpFun.dll  

The per-book canonical-file operations behind both the <code>/admin/books</code> routes and the Books tab, so the slug and
path build, the lock ordering and the work itself live in one place.

```csharp
public static class BookMaintenanceOperations
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookMaintenanceOperations](DndMcpAICsharpFun.Features.Admin.Books.BookMaintenanceOperations.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookMaintenanceOperations_ProjectStructuredAsync_DndMcpAICsharpFun_Domain_IngestionRecord_System_String_DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader_DndMcpAICsharpFun_Features_Resolution_StructuredFactProjector_System_Threading_CancellationToken_"></a> ProjectStructuredAsync\(IngestionRecord, string, CanonicalJsonLoader, StructuredFactProjector, CancellationToken\)

Rebuilds the structured rule tables from the book's canonical file.

```csharp
public static Task<CanonicalOutcome<ProjectionCounts>> ProjectStructuredAsync(IngestionRecord record, string canonicalDirectory, CanonicalJsonLoader loader, StructuredFactProjector projector, CancellationToken ct)
```

#### Parameters

`record` [IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)

`canonicalDirectory` [string](https://learn.microsoft.com/dotnet/api/system.string)

`loader` [CanonicalJsonLoader](DndMcpAICsharpFun.Features.Entities.CanonicalJsonLoader.md)

`projector` [StructuredFactProjector](DndMcpAICsharpFun.Features.Resolution.StructuredFactProjector.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[CanonicalOutcome](DndMcpAICsharpFun.Features.Admin.Books.CanonicalOutcome\-1.md)<[ProjectionCounts](DndMcpAICsharpFun.Features.Admin.Books.ProjectionCounts.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookMaintenanceOperations_SyncRelatedLoreAsync_DndMcpAICsharpFun_Domain_IngestionRecord_System_String_DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader_DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_DndMcpAICsharpFun_Features_Ingestion_Programmatic_CanonicalBookLocks_System_Threading_CancellationToken_"></a> SyncRelatedLoreAsync\(IngestionRecord, string, CanonicalJsonLoader, IEntityVectorStore, CanonicalBookLocks, CancellationToken\)

Pushes each non-Lore entity's relatedLore, trait tags and damage types from the canonical file to its vector payload (no re-embedding).

```csharp
public static Task<CanonicalOutcome<int>> SyncRelatedLoreAsync(IngestionRecord record, string canonicalDirectory, CanonicalJsonLoader loader, IEntityVectorStore store, CanonicalBookLocks locks, CancellationToken ct)
```

#### Parameters

`record` [IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)

`canonicalDirectory` [string](https://learn.microsoft.com/dotnet/api/system.string)

`loader` [CanonicalJsonLoader](DndMcpAICsharpFun.Features.Entities.CanonicalJsonLoader.md)

`store` [IEntityVectorStore](DndMcpAICsharpFun.Features.VectorStore.Entities.IEntityVectorStore.md)

`locks` [CanonicalBookLocks](DndMcpAICsharpFun.Features.Ingestion.Programmatic.CanonicalBookLocks.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[CanonicalOutcome](DndMcpAICsharpFun.Features.Admin.Books.CanonicalOutcome\-1.md)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>\>

