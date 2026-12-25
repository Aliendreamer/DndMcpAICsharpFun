# <a id="DndMcpAICsharpFun_Features_Campaigns_NoteRepository"></a> Class NoteRepository

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

Notes scoped to a campaign and private to their writer. Row-level security lets only the author, as Owner, Co-DM or
Player, read one (admins included read none) and write it while the campaign is live.

```csharp
public sealed class NoteRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NoteRepository](DndMcpAICsharpFun.Features.Campaigns.NoteRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_NoteRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_TimeProvider_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_"></a> NoteRepository\(IDbContextFactory<AppDbContext\>, TimeProvider, ILiveAnnouncer?\)

Notes scoped to a campaign and private to their writer. Row-level security lets only the author, as Owner, Co-DM or
Player, read one (admins included read none) and write it while the campaign is live.

```csharp
public NoteRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Campaigns_NoteRepository_ContentMax"></a> ContentMax

```csharp
public const int ContentMax = 20000
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_NoteRepository_ContentTooLong"></a> ContentTooLong

```csharp
public const string ContentTooLong = "Keep the note to 20,000 characters."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_NoteRepository_TitleMax"></a> TitleMax

```csharp
public const int TitleMax = 120
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_NoteRepository_TitleTooLong"></a> TitleTooLong

```csharp
public const string TitleTooLong = "Keep the title to 120 characters."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_NoteRepository_CreateAsync_System_Int64_System_Int64_System_String_System_String_DndMcpAICsharpFun_Features_Campaigns_SessionPick_"></a> CreateAsync\(long, long, string, string, SessionPick?\)

The new note's id, or null when the text is too long or the user may not write notes there (Viewer, non-member,
archived).

```csharp
public Task<long?> CreateAsync(long userId, long campaignId, string title, string content, SessionPick? session = null)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`content` [string](https://learn.microsoft.com/dotnet/api/system.string)

`session` [SessionPick](DndMcpAICsharpFun.Features.Campaigns.SessionPick.md)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_NoteRepository_DeleteAsync_System_Int64_System_Int64_System_Int64_"></a> DeleteAsync\(long, long, long\)

Only the author deletes a note; false when nothing was deleted.

```csharp
public Task<bool> DeleteAsync(long id, long campaignId, long userId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_NoteRepository_GetByCampaignAsync_System_Int64_System_Int64_"></a> GetByCampaignAsync\(long, long\)

The user's own notes in the campaign; nobody else's are readable.

```csharp
public Task<List<Note>> GetByCampaignAsync(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[Note](DndMcpAICsharpFun.Domain.Note.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_NoteRepository_UpdateAsync_System_Int64_System_Int64_System_Int64_System_String_System_String_DndMcpAICsharpFun_Features_Campaigns_SessionPick_"></a> UpdateAsync\(long, long, long, string, string, SessionPick?\)

Only the author edits a note; false when the text is too long, the note is not theirs or not visible to them, or the
campaign is frozen.

```csharp
public Task<bool> UpdateAsync(long id, long campaignId, long userId, string title, string content, SessionPick? session = null)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`content` [string](https://learn.microsoft.com/dotnet/api/system.string)

`session` [SessionPick](DndMcpAICsharpFun.Features.Campaigns.SessionPick.md)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_NoteRepository_Validate_System_String_System_String_"></a> Validate\(string, string\)

The sentence telling what to shorten, or null when the lengths are acceptable.

```csharp
public static string? Validate(string title, string content)
```

#### Parameters

`title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`content` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

