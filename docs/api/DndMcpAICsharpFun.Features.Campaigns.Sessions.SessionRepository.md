# <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository"></a> Class SessionRepository

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Sessions](DndMcpAICsharpFun.Features.Campaigns.Sessions.md)  
Assembly: DndMcpAICsharpFun.dll  

The campaign's sessions and what is linked to them. The Owner and Co-DMs of a live campaign write sessions, everyone
who can see the campaign reads them, and a note is linked by its writer only. Row-level security decides; a refusal
returns null/false and announces nothing.

```csharp
public sealed class SessionRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SessionRepository](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_TimeProvider_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_DndMcpAICsharpFun_Features_Combat_Live_IFightLateHeroes_"></a> SessionRepository\(IDbContextFactory<AppDbContext\>, TimeProvider, CampaignAccess, ILiveAnnouncer?, IFightLateHeroes?\)

The campaign's sessions and what is linked to them. The Owner and Co-DMs of a live campaign write sessions, everyone
who can see the campaign reads them, and a note is linked by its writer only. Row-level security decides; a refusal
returns null/false and announces nothing.

```csharp
public SessionRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, CampaignAccess access, ILiveAnnouncer? live = null, IFightLateHeroes? late = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`access` [CampaignAccess](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess.md)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

`late` [IFightLateHeroes](DndMcpAICsharpFun.Features.Combat.Live.IFightLateHeroes.md)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_PageSize"></a> PageSize

```csharp
public const int PageSize = 20
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_QuietTime"></a> QuietTime

A session in which nothing happened for this long was forgotten: the next run ends it.

```csharp
public static readonly TimeSpan QuietTime
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_TitleMax"></a> TitleMax

```csharp
public const int TitleMax = 120
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_TitleTooLong"></a> TitleTooLong

```csharp
public const string TitleTooLong = "Keep the title to 120 characters."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_AddPastAsync_System_Int64_System_Int64_System_String_System_DateTime_System_Threading_CancellationToken_"></a> AddPastAsync\(long, long, string, DateTime, CancellationToken\)

Adds an evening that was not run here, ended at once. The new id, or null when the title is too long, the start is
in the future, or the caller may not.

```csharp
public Task<long?> AddPastAsync(long userId, long campaignId, string title, DateTime startedAt, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`startedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_DeleteAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> DeleteAsync\(long, long, CancellationToken\)

Deletes the session and its links; everything that was in it stays.

```csharp
public Task<bool> DeleteAsync(long campaignId, long sessionId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sessionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_EndAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> EndAsync\(long, long, CancellationToken\)

False when the session is not open, or the caller may not end it.

```csharp
public Task<bool> EndAsync(long campaignId, long sessionId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sessionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_GetAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> GetAsync\(long, long, CancellationToken\)

One session of the campaign, or null when it is gone or the caller may not see it.

```csharp
public Task<SessionView?> GetAsync(long campaignId, long sessionId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sessionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SessionView](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionView.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_LinkEncounterAsync_System_Int64_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> LinkEncounterAsync\(long, long, long, CancellationToken\)

True also when the encounter is in the session already.

```csharp
public Task<bool> LinkEncounterAsync(long campaignId, long campaignEncounterId, long sessionId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignEncounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sessionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_LinkHistoryAsync_System_Int64_System_Int64_System_Nullable_System_Int64__System_Threading_CancellationToken_"></a> LinkHistoryAsync\(long, long, long?, CancellationToken\)

Puts a history entry into a session, or into none. The database refuses another campaign's session.

```csharp
public Task<bool> LinkHistoryAsync(long campaignId, long entryId, long? sessionId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`entryId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sessionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_LinkNoteAsync_System_Int64_System_Int64_System_Int64_System_Nullable_System_Int64__System_Threading_CancellationToken_"></a> LinkNoteAsync\(long, long, long, long?, CancellationToken\)

As `LinkHistoryAsync`, for a note of the caller's own.

```csharp
public Task<bool> LinkNoteAsync(long userId, long campaignId, long noteId, long? sessionId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`noteId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sessionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_ListPageAsync_System_Int64_DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionCursor_System_Threading_CancellationToken_"></a> ListPageAsync\(long, SessionCursor?, CancellationToken\)

Up to `PageSize` sessions older than <code class="paramref">before</code> (the newest when null).

```csharp
public Task<SessionPage> ListPageAsync(long campaignId, SessionCursor? before, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`before` [SessionCursor](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionCursor.md)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SessionPage](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionPage.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_OpenAsync_System_Int64_System_Threading_CancellationToken_"></a> OpenAsync\(long, CancellationToken\)

The campaign's open session, if any and the caller may see it.

```csharp
public Task<SessionView?> OpenAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SessionView](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionView.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_RenameAsync_System_Int64_System_Int64_System_String_System_Threading_CancellationToken_"></a> RenameAsync\(long, long, string, CancellationToken\)

```csharp
public Task<bool> RenameAsync(long campaignId, long sessionId, string title, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sessionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_RunAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> RunAsync\(long, long, CancellationToken\)

Continues the open session, or starts one; a session quiet for `QuietTime` is first ended at its last
activity. The caller and their heroes are then in it (`AttendanceRepository`). Null when the caller is
not the Owner or a Co-DM of a live campaign.

```csharp
public Task<SessionView?> RunAsync(long userId, long campaignId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SessionView](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionView.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_TakingAsync_System_Int64_System_Threading_CancellationToken_"></a> TakingAsync\(long, CancellationToken\)

The open session while it still takes what happens: null when there is none, when it was forgotten
(`QuietTime`), and for anyone but the Owner and Co-DMs.

```csharp
public Task<SessionView?> TakingAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SessionView](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionView.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_UnlinkEncounterAsync_System_Int64_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> UnlinkEncounterAsync\(long, long, long, CancellationToken\)

False when there was no such link, or the caller may not remove it.

```csharp
public Task<bool> UnlinkEncounterAsync(long campaignId, long campaignEncounterId, long sessionId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignEncounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sessionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionRepository_Validate_System_String_"></a> Validate\(string\)

The sentence telling what to fix, or null when the title is acceptable. It may be empty.

```csharp
public static string? Validate(string title)
```

#### Parameters

`title` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

