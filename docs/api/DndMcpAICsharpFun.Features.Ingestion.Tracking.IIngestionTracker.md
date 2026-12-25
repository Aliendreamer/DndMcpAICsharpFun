# <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker"></a> Interface IIngestionTracker

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Tracking](DndMcpAICsharpFun.Features.Ingestion.Tracking.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IIngestionTracker
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_CreateAsync_DndMcpAICsharpFun_Domain_IngestionRecord_System_Threading_CancellationToken_"></a> CreateAsync\(IngestionRecord, CancellationToken\)

```csharp
Task<IngestionRecord> CreateAsync(IngestionRecord record, CancellationToken ct = default)
```

#### Parameters

`record` [IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_DeleteAsync_System_Int32_System_Threading_CancellationToken_"></a> DeleteAsync\(int, CancellationToken\)

```csharp
Task<bool> DeleteAsync(int id, CancellationToken ct = default)
```

#### Parameters

`id` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_FailInterruptedAsync_System_Threading_CancellationToken_"></a> FailInterruptedAsync\(CancellationToken\)

Fails every record still Processing: the run that set it is gone. Returns how many.

```csharp
Task<int> FailInterruptedAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_FailWaitingAsync_System_Threading_CancellationToken_"></a> FailWaitingAsync\(CancellationToken\)

For startup: records every book's waiting work as failed, its queue being gone. Returns how many.

```csharp
Task<int> FailWaitingAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_GetAllAsync_System_Int32_System_Int32_System_Threading_CancellationToken_"></a> GetAllAsync\(int, int, CancellationToken\)

```csharp
Task<List<IngestionRecord>> GetAllAsync(int limit = 100, int offset = 0, CancellationToken ct = default)
```

#### Parameters

`limit` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`offset` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_GetByHashAsync_System_String_System_Threading_CancellationToken_"></a> GetByHashAsync\(string, CancellationToken\)

```csharp
Task<IngestionRecord?> GetByHashAsync(string hash, CancellationToken ct = default)
```

#### Parameters

`hash` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)?\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_GetByIdAsync_System_Int32_System_Threading_CancellationToken_"></a> GetByIdAsync\(int, CancellationToken\)

```csharp
Task<IngestionRecord?> GetByIdAsync(int id, CancellationToken ct = default)
```

#### Parameters

`id` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)?\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_GetPageAsync_DndMcpAICsharpFun_Features_Ingestion_Tracking_BookListQuery_System_Threading_CancellationToken_"></a> GetPageAsync\(BookListQuery, CancellationToken\)

```csharp
Task<BookRecordPage> GetPageAsync(BookListQuery query, CancellationToken ct = default)
```

#### Parameters

`query` [BookListQuery](DndMcpAICsharpFun.Features.Ingestion.Tracking.BookListQuery.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BookRecordPage](DndMcpAICsharpFun.Features.Ingestion.Tracking.BookRecordPage.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_GetPendingAndFailedAsync_System_Threading_CancellationToken_"></a> GetPendingAndFailedAsync\(CancellationToken\)

```csharp
Task<IList<IngestionRecord>> GetPendingAndFailedAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_MarkDuplicateAsync_System_Int32_System_Threading_CancellationToken_"></a> MarkDuplicateAsync\(int, CancellationToken\)

```csharp
Task MarkDuplicateAsync(int id, CancellationToken ct = default)
```

#### Parameters

`id` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_MarkEntitiesIngestedAsync_System_Int32_System_Int32_System_Threading_CancellationToken_"></a> MarkEntitiesIngestedAsync\(int, int, CancellationToken\)

```csharp
Task MarkEntitiesIngestedAsync(int id, int entityCount, CancellationToken ct = default)
```

#### Parameters

`id` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`entityCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_MarkFailedAsync_System_Int32_System_String_System_Threading_CancellationToken_"></a> MarkFailedAsync\(int, string, CancellationToken\)

```csharp
Task MarkFailedAsync(int id, string error, CancellationToken ct = default)
```

#### Parameters

`id` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`error` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_MarkHashAsync_System_Int32_System_String_System_Threading_CancellationToken_"></a> MarkHashAsync\(int, string, CancellationToken\)

```csharp
Task MarkHashAsync(int id, string fileHash, CancellationToken ct = default)
```

#### Parameters

`id` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`fileHash` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_MarkJsonIngestedAsync_System_Int32_System_Int32_System_Threading_CancellationToken_"></a> MarkJsonIngestedAsync\(int, int, CancellationToken\)

```csharp
Task MarkJsonIngestedAsync(int id, int chunkCount, CancellationToken ct = default)
```

#### Parameters

`id` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`chunkCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_RecordLastActionAsync_System_Int32_DndMcpAICsharpFun_Domain_BookAction_System_Boolean_System_String_System_Threading_CancellationToken_"></a> RecordLastActionAsync\(int, BookAction, bool, string, CancellationToken\)

```csharp
Task RecordLastActionAsync(int id, BookAction action, bool ok, string message, CancellationToken ct = default)
```

#### Parameters

`id` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`action` [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)

`ok` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`message` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_SetWaitingActionAsync_System_Int32_System_Nullable_DndMcpAICsharpFun_Domain_BookAction__System_Threading_CancellationToken_"></a> SetWaitingActionAsync\(int, BookAction?, CancellationToken\)

Writes the work waiting for a book, or null when none waits.

```csharp
Task SetWaitingActionAsync(int id, BookAction? action, CancellationToken ct = default)
```

#### Parameters

`id` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`action` [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

