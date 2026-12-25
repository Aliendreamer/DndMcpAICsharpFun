# <a id="DndMcpAICsharpFun_Features_Admin_NeedsReviewService"></a> Class NeedsReviewService

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class NeedsReviewService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NeedsReviewService](DndMcpAICsharpFun.Features.Admin.NeedsReviewService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_NeedsReviewService__ctor_DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader_DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_CanonicalJsonWriter_DndMcpAICsharpFun_Features_Ingestion_Entities_IEntityIngestionOrchestrator_DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_DndMcpAICsharpFun_Features_Ingestion_Programmatic_CanonicalBookLocks_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_EntityExtractionOptions__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Admin_NeedsReviewService__"></a> NeedsReviewService\(CanonicalJsonLoader, CanonicalJsonWriter, IEntityIngestionOrchestrator, IIngestionTracker, CanonicalBookLocks, IOptions<EntityExtractionOptions\>, ILogger<NeedsReviewService\>?\)

```csharp
public NeedsReviewService(CanonicalJsonLoader loader, CanonicalJsonWriter writer, IEntityIngestionOrchestrator orchestrator, IIngestionTracker tracker, CanonicalBookLocks locks, IOptions<EntityExtractionOptions> options, ILogger<NeedsReviewService>? logger = null)
```

#### Parameters

`loader` [CanonicalJsonLoader](DndMcpAICsharpFun.Features.Entities.CanonicalJsonLoader.md)

`writer` [CanonicalJsonWriter](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.CanonicalJsonWriter.md)

`orchestrator` [IEntityIngestionOrchestrator](DndMcpAICsharpFun.Features.Ingestion.Entities.IEntityIngestionOrchestrator.md)

`tracker` [IIngestionTracker](DndMcpAICsharpFun.Features.Ingestion.Tracking.IIngestionTracker.md)

`locks` [CanonicalBookLocks](DndMcpAICsharpFun.Features.Ingestion.Programmatic.CanonicalBookLocks.md)

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[EntityExtractionOptions](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.EntityExtractionOptions.md)\>

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[NeedsReviewService](DndMcpAICsharpFun.Features.Admin.NeedsReviewService.md)\>?

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_NeedsReviewService_BulkAcceptAsync_System_String_System_String_System_Threading_CancellationToken_"></a> BulkAcceptAsync\(string?, string?, CancellationToken\)

```csharp
public Task<BulkAcceptResponse> BulkAcceptAsync(string? bookFilter, string? reasonFilter, CancellationToken ct)
```

#### Parameters

`bookFilter` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`reasonFilter` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BulkAcceptResponse](DndMcpAICsharpFun.Features.Admin.BulkAcceptResponse.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_NeedsReviewService_GetAsync_System_String_System_Threading_CancellationToken_"></a> GetAsync\(string, CancellationToken\)

```csharp
public Task<EntityEnvelope?> GetAsync(string entityId, CancellationToken ct)
```

#### Parameters

`entityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)?\>

### <a id="DndMcpAICsharpFun_Features_Admin_NeedsReviewService_ListAsync_System_String_System_String_System_Int32_System_Int32_System_Threading_CancellationToken_"></a> ListAsync\(string?, string?, int, int, CancellationToken\)

```csharp
public Task<NeedsReviewListResponse> ListAsync(string? bookFilter, string? reasonFilter, int offset, int limit, CancellationToken ct)
```

#### Parameters

`bookFilter` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`reasonFilter` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`offset` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`limit` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[NeedsReviewListResponse](DndMcpAICsharpFun.Features.Admin.NeedsReviewListResponse.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_NeedsReviewService_ResolveAsync_System_String_System_String_System_String_System_Nullable_System_Text_Json_JsonElement__System_Threading_CancellationToken_"></a> ResolveAsync\(string, string, string?, JsonElement?, CancellationToken\)

```csharp
public Task<bool> ResolveAsync(string entityId, string action, string? name, JsonElement? fields, CancellationToken ct)
```

#### Parameters

`entityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`action` [string](https://learn.microsoft.com/dotnet/api/system.string)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`fields` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

<code>true</code> on success (including idempotent re-resolve of already-cleared entity);
<code>false</code> when the id is not found in any canonical file.

