# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverridesApplier"></a> Class OverridesApplier

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

Re-applies a book's overrides and approvals to its CURRENT canonical file (no extraction), writes the file and
re-ingests the book into dnd_entities (entities that are not Accepted are removed there).

```csharp
public sealed class OverridesApplier : IOverridesApplier
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OverridesApplier](DndMcpAICsharpFun.Features.Ingestion.Programmatic.OverridesApplier.md)

#### Implements

[IOverridesApplier](DndMcpAICsharpFun.Features.Ingestion.Programmatic.IOverridesApplier.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverridesApplier__ctor_DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader_DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_CanonicalJsonWriter_DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverridesStore_DndMcpAICsharpFun_Features_Ingestion_Entities_IEntityIngestionOrchestrator_DndMcpAICsharpFun_Features_Ingestion_Programmatic_CanonicalBookLocks_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOptions__"></a> OverridesApplier\(IIngestionTracker, CanonicalJsonLoader, CanonicalJsonWriter, OverridesStore, IEntityIngestionOrchestrator, CanonicalBookLocks, IOptions<EntityIngestionOptions\>\)

Re-applies a book's overrides and approvals to its CURRENT canonical file (no extraction), writes the file and
re-ingests the book into dnd_entities (entities that are not Accepted are removed there).

```csharp
public OverridesApplier(IIngestionTracker tracker, CanonicalJsonLoader loader, CanonicalJsonWriter writer, OverridesStore overridesStore, IEntityIngestionOrchestrator ingestion, CanonicalBookLocks locks, IOptions<EntityIngestionOptions> entityOptions)
```

#### Parameters

`tracker` [IIngestionTracker](DndMcpAICsharpFun.Features.Ingestion.Tracking.IIngestionTracker.md)

`loader` [CanonicalJsonLoader](DndMcpAICsharpFun.Features.Entities.CanonicalJsonLoader.md)

`writer` [CanonicalJsonWriter](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.CanonicalJsonWriter.md)

`overridesStore` [OverridesStore](DndMcpAICsharpFun.Features.Ingestion.Programmatic.OverridesStore.md)

`ingestion` [IEntityIngestionOrchestrator](DndMcpAICsharpFun.Features.Ingestion.Entities.IEntityIngestionOrchestrator.md)

`locks` [CanonicalBookLocks](DndMcpAICsharpFun.Features.Ingestion.Programmatic.CanonicalBookLocks.md)

`entityOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[EntityIngestionOptions](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionOptions.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverridesApplier_ApplyAsync_System_Int32_System_Threading_CancellationToken_System_Boolean_"></a> ApplyAsync\(int, CancellationToken, bool\)

Null when the book is unknown; throws `NoProgrammaticFileException` without a programmatic canonical file.

```csharp
public Task<ApplyOverridesResult?> ApplyAsync(int bookId, CancellationToken ct, bool reingest = true)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`reingest` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

False merges and writes the canonical file only, skipping the (GPU) entity re-ingest.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ApplyOverridesResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ApplyOverridesResult.md)?\>

