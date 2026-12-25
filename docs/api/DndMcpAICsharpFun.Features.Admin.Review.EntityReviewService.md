# <a id="DndMcpAICsharpFun_Features_Admin_Review_EntityReviewService"></a> Class EntityReviewService

Namespace: [DndMcpAICsharpFun.Features.Admin.Review](DndMcpAICsharpFun.Features.Admin.Review.md)  
Assembly: DndMcpAICsharpFun.dll  

The admin review surface for programmatically extracted entities (canonical files with schema "2").
Every write follows one flow: load overrides, change them, save, re-derive the entity in the canonical file,
rewrite the file, then re-index that one entity (an entity that is not Accepted is removed from dnd_entities).

```csharp
public sealed class EntityReviewService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityReviewService](DndMcpAICsharpFun.Features.Admin.Review.EntityReviewService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Review_EntityReviewService__ctor_DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader_DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_CanonicalJsonWriter_DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverridesStore_DndMcpAICsharpFun_Features_Admin_Review_ReviewReindexQueue_DndMcpAICsharpFun_Features_Ingestion_Programmatic_IBookExtractorClient_DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOptions__Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Infrastructure_Ingestion_IngestionOptions__DndMcpAICsharpFun_Features_Ingestion_Programmatic_CanonicalBookLocks_System_TimeProvider_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Admin_Review_EntityReviewService__"></a> EntityReviewService\(CanonicalJsonLoader, CanonicalJsonWriter, OverridesStore, ReviewReindexQueue, IBookExtractorClient, IIngestionTracker, IOptions<EntityIngestionOptions\>, IOptions<IngestionOptions\>, CanonicalBookLocks, TimeProvider, ILogger<EntityReviewService\>?\)

The admin review surface for programmatically extracted entities (canonical files with schema "2").
Every write follows one flow: load overrides, change them, save, re-derive the entity in the canonical file,
rewrite the file, then re-index that one entity (an entity that is not Accepted is removed from dnd_entities).

```csharp
public EntityReviewService(CanonicalJsonLoader loader, CanonicalJsonWriter writer, OverridesStore overridesStore, ReviewReindexQueue reindexQueue, IBookExtractorClient extractor, IIngestionTracker tracker, IOptions<EntityIngestionOptions> entityOptions, IOptions<IngestionOptions> ingestionOptions, CanonicalBookLocks locks, TimeProvider time, ILogger<EntityReviewService>? logger = null)
```

#### Parameters

`loader` [CanonicalJsonLoader](DndMcpAICsharpFun.Features.Entities.CanonicalJsonLoader.md)

`writer` [CanonicalJsonWriter](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.CanonicalJsonWriter.md)

`overridesStore` [OverridesStore](DndMcpAICsharpFun.Features.Ingestion.Programmatic.OverridesStore.md)

`reindexQueue` [ReviewReindexQueue](DndMcpAICsharpFun.Features.Admin.Review.ReviewReindexQueue.md)

`extractor` [IBookExtractorClient](DndMcpAICsharpFun.Features.Ingestion.Programmatic.IBookExtractorClient.md)

`tracker` [IIngestionTracker](DndMcpAICsharpFun.Features.Ingestion.Tracking.IIngestionTracker.md)

`entityOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[EntityIngestionOptions](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionOptions.md)\>

`ingestionOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[IngestionOptions](DndMcpAICsharpFun.Infrastructure.Ingestion.IngestionOptions.md)\>

`locks` [CanonicalBookLocks](DndMcpAICsharpFun.Features.Ingestion.Programmatic.CanonicalBookLocks.md)

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[EntityReviewService](DndMcpAICsharpFun.Features.Admin.Review.EntityReviewService.md)\>?

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_Review_EntityReviewService_ApproveAsync_System_String_System_String_System_Threading_CancellationToken_"></a> ApproveAsync\(string, string, CancellationToken\)

```csharp
public Task<EntityEnvelope> ApproveAsync(string entityId, string reason, CancellationToken ct)
```

#### Parameters

`entityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`reason` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Review_EntityReviewService_DeclineAsync_System_String_System_String_System_Threading_CancellationToken_"></a> DeclineAsync\(string, string, CancellationToken\)

```csharp
public Task<EntityEnvelope> DeclineAsync(string entityId, string reason, CancellationToken ct)
```

#### Parameters

`entityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`reason` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Review_EntityReviewService_GetAsync_System_String_System_Threading_CancellationToken_"></a> GetAsync\(string, CancellationToken\)

```csharp
public Task<EntityEnvelope?> GetAsync(string entityId, CancellationToken ct)
```

#### Parameters

`entityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)?\>

### <a id="DndMcpAICsharpFun_Features_Admin_Review_EntityReviewService_GetFieldExamplesAsync_DndMcpAICsharpFun_Domain_Entities_EntityType_System_Threading_CancellationToken_"></a> GetFieldExamplesAsync\(EntityType, CancellationToken\)

For each type, one example value per field, taken from accepted entities of that type in any programmatic
book. Read once per page session (every book file is parsed), so the caller loads it off the critical path.

```csharp
public Task<IReadOnlyDictionary<string, string>> GetFieldExamplesAsync(EntityType type, CancellationToken ct)
```

#### Parameters

`type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

### <a id="DndMcpAICsharpFun_Features_Admin_Review_EntityReviewService_GetOverridesAsync_System_String_System_Threading_CancellationToken_"></a> GetOverridesAsync\(string, CancellationToken\)

The overrides currently saved for one entity (so the page can offer to remove them).

```csharp
public Task<IReadOnlyList<FieldOverride>> GetOverridesAsync(string entityId, CancellationToken ct)
```

#### Parameters

`entityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FieldOverride](DndMcpAICsharpFun.Features.Ingestion.Programmatic.FieldOverride.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Admin_Review_EntityReviewService_GetPageImageDataUriAsync_System_String_System_Int32_System_Threading_CancellationToken_"></a> GetPageImageDataUriAsync\(string, int, CancellationToken\)

```csharp
public Task<string> GetPageImageDataUriAsync(string entityId, int page, CancellationToken ct)
```

#### Parameters

`entityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`page` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Review_EntityReviewService_ListAsync_System_String_System_Boolean_System_Threading_CancellationToken_"></a> ListAsync\(string?, bool, CancellationToken\)

```csharp
public Task<IReadOnlyList<ReviewListItem>> ListAsync(string? bookSlug, bool flaggedOnly, CancellationToken ct)
```

#### Parameters

`bookSlug` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`flaggedOnly` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ReviewListItem](DndMcpAICsharpFun.Features.Admin.Review.ReviewListItem.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Admin_Review_EntityReviewService_ListBooksAsync_System_Threading_CancellationToken_"></a> ListBooksAsync\(CancellationToken\)

```csharp
public Task<ReviewBooks> ListBooksAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ReviewBooks](DndMcpAICsharpFun.Features.Admin.Review.ReviewBooks.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Review_EntityReviewService_OverrideAsync_System_String_System_String_System_Text_Json_JsonElement_System_String_System_Threading_CancellationToken_"></a> OverrideAsync\(string, string, JsonElement, string, CancellationToken\)

```csharp
public Task<EntityEnvelope> OverrideAsync(string entityId, string field, JsonElement value, string reason, CancellationToken ct)
```

#### Parameters

`entityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`field` [string](https://learn.microsoft.com/dotnet/api/system.string)

`value` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

`reason` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Review_EntityReviewService_OverrideManyAsync_System_String_System_Collections_Generic_IReadOnlyList_System_ValueTuple_System_String_System_Text_Json_JsonElement___System_String_System_Threading_CancellationToken_"></a> OverrideManyAsync\(string, IReadOnlyList<\(string Field, JsonElement Value\)\>, string, CancellationToken\)

Applies several field overrides as one all-or-nothing write: every change is validated first, and nothing
is saved if any is invalid. One reindex follows.

```csharp
public Task<EntityEnvelope> OverrideManyAsync(string entityId, IReadOnlyList<(string Field, JsonElement Value)> changes, string reason, CancellationToken ct)
```

#### Parameters

`entityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`changes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<\([string](https://learn.microsoft.com/dotnet/api/system.string) [Field](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.text.json.jsonelement\-.field), [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) [Value](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.text.json.jsonelement\-.value)\)\>

`reason` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Review_EntityReviewService_RemoveOverrideAsync_System_String_System_String_System_Threading_CancellationToken_"></a> RemoveOverrideAsync\(string, string, CancellationToken\)

Drops one override and puts the extractor's value back. This is how an <code>override-unapplied</code> override,
which approval cannot waive, is cleared.

```csharp
public Task<EntityEnvelope> RemoveOverrideAsync(string entityId, string field, CancellationToken ct)
```

#### Parameters

`entityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`field` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Review_EntityReviewService_TryGetPngSize_System_String_System_Int32__System_Int32__"></a> TryGetPngSize\(string, out int, out int\)

Pixel size of a PNG data URI (read from its IHDR), so the page can scale provenance boxes to the image.

```csharp
public static bool TryGetPngSize(string dataUri, out int width, out int height)
```

#### Parameters

`dataUri` [string](https://learn.microsoft.com/dotnet/api/system.string)

`width` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`height` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Admin_Review_EntityReviewService_VisibleChecks_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_"></a> VisibleChecks\(EntityEnvelope\)

Checks worth showing the admin: every failed check, plus passed checks that carry a reason
(machine repairs such as <code>ability-repaired</code> / <code>name-repaired</code>), so no repair is invisible.

```csharp
public static IReadOnlyList<EntityCheck> VisibleChecks(EntityEnvelope e)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityCheck](DndMcpAICsharpFun.Domain.Entities.EntityCheck.md)\>

