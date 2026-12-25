# <a id="DndMcpAICsharpFun_Features_Chat_ChatRepository"></a> Class ChatRepository

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

Persists and replays chat conversation turns.

```csharp
public sealed class ChatRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ChatRepository](DndMcpAICsharpFun.Features.Chat.ChatRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_ChatRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_TimeProvider_"></a> ChatRepository\(IDbContextFactory<AppDbContext\>, TimeProvider\)

Persists and replays chat conversation turns.

```csharp
public ChatRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_ChatRepository_AddAsync_DndMcpAICsharpFun_Domain_ChatTurn_"></a> AddAsync\(ChatTurn\)

```csharp
public Task AddAsync(ChatTurn turn)
```

#### Parameters

`turn` [ChatTurn](DndMcpAICsharpFun.Domain.ChatTurn.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Chat_ChatRepository_DeleteConversationAsync_System_Int64_System_Nullable_System_Int64__System_Nullable_System_Int64__"></a> DeleteConversationAsync\(long, long?, long?\)

Permanently deletes a user's chat turns and notes for the given conversation scope.

```csharp
public Task DeleteConversationAsync(long userId, long? campaignId = null, long? heroId = null)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Chat_ChatRepository_GetHistoryAsync_System_Int64_System_Nullable_System_Int64__System_Nullable_System_Int64__"></a> GetHistoryAsync\(long, long?, long?\)

```csharp
public Task<List<ChatTurn>> GetHistoryAsync(long userId, long? campaignId = null, long? heroId = null)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[ChatTurn](DndMcpAICsharpFun.Domain.ChatTurn.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Chat_ChatRepository_GetNotesAsync_System_Int64_System_Nullable_System_Int64__System_Nullable_System_Int64__"></a> GetNotesAsync\(long, long?, long?\)

```csharp
public Task<ChatNotes?> GetNotesAsync(long userId, long? campaignId = null, long? heroId = null)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ChatNotes](DndMcpAICsharpFun.Domain.ChatNotes.md)?\>

### <a id="DndMcpAICsharpFun_Features_Chat_ChatRepository_GetRecentHistoryAsync_System_Int64_System_Int32_System_Nullable_System_Int64__System_Nullable_System_Int64__"></a> GetRecentHistoryAsync\(long, int, long?, long?\)

The newest <code class="paramref">take</code> turns of a conversation, oldest first, and how many older ones there are.

```csharp
public Task<RecentHistory> GetRecentHistoryAsync(long userId, int take, long? campaignId = null, long? heroId = null)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`take` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RecentHistory](DndMcpAICsharpFun.Features.Chat.RecentHistory.md)\>

### <a id="DndMcpAICsharpFun_Features_Chat_ChatRepository_SaveNotesAsync_System_Int64_System_String_System_Int32_System_Nullable_System_Int64__System_Nullable_System_Int64__"></a> SaveNotesAsync\(long, string, int, long?, long?\)

Inserts or replaces the scope's single notes row.

```csharp
public Task SaveNotesAsync(long userId, string notes, int coveredMessages, long? campaignId = null, long? heroId = null)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`notes` [string](https://learn.microsoft.com/dotnet/api/system.string)

`coveredMessages` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

