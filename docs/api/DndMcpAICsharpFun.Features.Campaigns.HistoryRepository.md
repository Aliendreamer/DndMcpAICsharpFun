# <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryRepository"></a> Class HistoryRepository

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The campaign's history: session write-ups the Owner and Co-DMs write and everyone who can see the campaign reads.
Row-level security decides who reads and writes; a refusal returns null/false and announces nothing.

```csharp
public sealed class HistoryRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HistoryRepository](DndMcpAICsharpFun.Features.Campaigns.HistoryRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_TimeProvider_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_"></a> HistoryRepository\(IDbContextFactory<AppDbContext\>, TimeProvider, ILiveAnnouncer?\)

The campaign's history: session write-ups the Owner and Co-DMs write and everyone who can see the campaign reads.
Row-level security decides who reads and writes; a refusal returns null/false and announces nothing.

```csharp
public HistoryRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryRepository_BodyMax"></a> BodyMax

```csharp
public const int BodyMax = 20000
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryRepository_BodyTooLong"></a> BodyTooLong

```csharp
public const string BodyTooLong = "Keep the text to 20,000 characters."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryRepository_PageSize"></a> PageSize

```csharp
public const int PageSize = 20
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryRepository_TitleMax"></a> TitleMax

```csharp
public const int TitleMax = 120
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryRepository_TitleMissing"></a> TitleMissing

```csharp
public const string TitleMissing = "Give the entry a title."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryRepository_TitleTooLong"></a> TitleTooLong

```csharp
public const string TitleTooLong = "Keep the title to 120 characters."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryRepository_AddAsync_System_Int64_System_Int64_System_String_System_DateOnly_System_String_DndMcpAICsharpFun_Features_Campaigns_SessionPick_"></a> AddAsync\(long, long, string, DateOnly, string, SessionPick?\)

The new entry's id, or null when the text is invalid or the user may not write history there.

```csharp
public Task<long?> AddAsync(long userId, long campaignId, string title, DateOnly sessionDate, string body, SessionPick? session = null)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`sessionDate` [DateOnly](https://learn.microsoft.com/dotnet/api/system.dateonly)

`body` [string](https://learn.microsoft.com/dotnet/api/system.string)

`session` [SessionPick](DndMcpAICsharpFun.Features.Campaigns.SessionPick.md)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryRepository_DeleteAsync_System_Int64_System_Int64_"></a> DeleteAsync\(long, long\)

False when nothing was deleted (not visible, or the user may not delete it).

```csharp
public Task<bool> DeleteAsync(long id, long campaignId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryRepository_GetAsync_System_Int64_System_Int64_"></a> GetAsync\(long, long\)

The entry as it is now, or null when it is gone or not visible.

```csharp
public Task<CampaignHistoryEntry?> GetAsync(long id, long campaignId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[CampaignHistoryEntry](DndMcpAICsharpFun.Domain.CampaignHistoryEntry.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryRepository_ListPageAsync_System_Int64_DndMcpAICsharpFun_Features_Campaigns_HistoryCursor_"></a> ListPageAsync\(long, HistoryCursor?\)

Up to `PageSize` entries older than <code class="paramref">before</code> (the newest when null).

```csharp
public Task<HistoryPage> ListPageAsync(long campaignId, HistoryCursor? before)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`before` [HistoryCursor](DndMcpAICsharpFun.Features.Campaigns.HistoryCursor.md)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HistoryPage](DndMcpAICsharpFun.Features.Campaigns.HistoryPage.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryRepository_UpdateAsync_System_Int64_System_Int64_System_DateTime_System_String_System_DateOnly_System_String_DndMcpAICsharpFun_Features_Campaigns_SessionPick_"></a> UpdateAsync\(long, long, DateTime, string, DateOnly, string, SessionPick?\)

Saves over the version the form was opened with (<code class="paramref">openedAt</code>, its <code>UpdatedAt</code> as read). An
entry saved by someone else since is `Stale` and nothing is written.

```csharp
public Task<HistorySave> UpdateAsync(long id, long campaignId, DateTime openedAt, string title, DateOnly sessionDate, string body, SessionPick? session = null)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`openedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`sessionDate` [DateOnly](https://learn.microsoft.com/dotnet/api/system.dateonly)

`body` [string](https://learn.microsoft.com/dotnet/api/system.string)

`session` [SessionPick](DndMcpAICsharpFun.Features.Campaigns.SessionPick.md)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HistorySave](DndMcpAICsharpFun.Features.Campaigns.HistorySave.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryRepository_Validate_System_String_System_String_"></a> Validate\(string, string\)

The sentence telling what to fix, or null when the title and text are acceptable.

```csharp
public static string? Validate(string title, string body)
```

#### Parameters

`title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`body` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

