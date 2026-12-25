# <a id="DndMcpAICsharpFun_Features_Chat_DndChatService"></a> Class DndChatService

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class DndChatService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DndChatService](DndMcpAICsharpFun.Features.Chat.DndChatService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_DndChatService__ctor_Microsoft_Extensions_AI_IChatClient_DndMcpAICsharpFun_Features_Chat_IMcpToolsProvider_DndMcpAICsharpFun_Features_Chat_ChatRepository_Microsoft_AspNetCore_Http_IHttpContextAccessor_DndMcpAICsharpFun_Features_Chat_ChatRateLimiter_DndMcpAICsharpFun_Features_Chat_PersonaProvider_DndMcpAICsharpFun_Features_Chat_CompanionToolset_DndMcpAICsharpFun_Features_Chat_Routing_QueryRouter_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Chat_DndChatService__DndMcpAICsharpFun_Features_Chat_ConversationNotesWriter_DndMcpAICsharpFun_Features_Chat_IBookVersions_Microsoft_Extensions_Configuration_IConfiguration_System_TimeProvider_"></a> DndChatService\(IChatClient, IMcpToolsProvider, ChatRepository, IHttpContextAccessor, ChatRateLimiter, PersonaProvider, CompanionToolset, QueryRouter, DbSessionContext, ILogger<DndChatService\>?, ConversationNotesWriter?, IBookVersions?, IConfiguration?, TimeProvider?\)

```csharp
public DndChatService(IChatClient chatClient, IMcpToolsProvider toolsProvider, ChatRepository chatRepository, IHttpContextAccessor httpContextAccessor, ChatRateLimiter rateLimiter, PersonaProvider personaProvider, CompanionToolset companionToolset, QueryRouter queryRouter, DbSessionContext session, ILogger<DndChatService>? logger = null, ConversationNotesWriter? notesWriter = null, IBookVersions? bookVersions = null, IConfiguration? configuration = null, TimeProvider? clock = null)
```

#### Parameters

`chatClient` IChatClient

`toolsProvider` [IMcpToolsProvider](DndMcpAICsharpFun.Features.Chat.IMcpToolsProvider.md)

`chatRepository` [ChatRepository](DndMcpAICsharpFun.Features.Chat.ChatRepository.md)

`httpContextAccessor` [IHttpContextAccessor](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.ihttpcontextaccessor)

`rateLimiter` [ChatRateLimiter](DndMcpAICsharpFun.Features.Chat.ChatRateLimiter.md)

`personaProvider` [PersonaProvider](DndMcpAICsharpFun.Features.Chat.PersonaProvider.md)

`companionToolset` [CompanionToolset](DndMcpAICsharpFun.Features.Chat.CompanionToolset.md)

`queryRouter` [QueryRouter](DndMcpAICsharpFun.Features.Chat.Routing.QueryRouter.md)

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[DndChatService](DndMcpAICsharpFun.Features.Chat.DndChatService.md)\>?

`notesWriter` [ConversationNotesWriter](DndMcpAICsharpFun.Features.Chat.ConversationNotesWriter.md)?

`bookVersions` [IBookVersions](DndMcpAICsharpFun.Features.Chat.IBookVersions.md)?

`configuration` [IConfiguration](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.iconfiguration)?

`clock` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Chat_DndChatService_History"></a> History

```csharp
public List<ChatMessage> History { get; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<ChatMessage\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_DndChatService_AddGreeting"></a> AddGreeting\(\)

Opens an empty conversation on screen; the greeting is never saved.

```csharp
public void AddGreeting()
```

### <a id="DndMcpAICsharpFun_Features_Chat_DndChatService_ClearAsync"></a> ClearAsync\(\)

Clears the in-memory conversation and permanently deletes the signed-in user's
persisted chat turns and conversation notes so the conversation does not replay on reload.

```csharp
public Task ClearAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Chat_DndChatService_LoadHistoryAsync_System_Int32_"></a> LoadHistoryAsync\(int\)

Populate `History` from the signed-in user's persisted chat turns,
so the conversation is replayed when the page is (re)opened. No-op if already loaded
or if there is no authenticated user. Caps replay to the most recent turns to bound
the LLM context window.

```csharp
public Task LoadHistoryAsync(int maxTurns = 40)
```

#### Parameters

`maxTurns` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Chat_DndChatService_RunToolAsync_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Object__System_Nullable_System_Int64__System_Threading_CancellationToken_DndMcpAICsharpFun_Domain_DndVersion_"></a> RunToolAsync\(string, IReadOnlyDictionary<string, object?\>, long?, CancellationToken, DndVersion\)

Shown instead of an empty bubble when the model answers nothing twice.

```csharp
public Task<ToolCallTrace?> RunToolAsync(string name, IReadOnlyDictionary<string, object?> arguments, long? userId, CancellationToken ct, DndVersion edition = DndVersion.Edition2014)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`arguments` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [object](https://learn.microsoft.com/dotnet/api/system.object)?\>

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ToolCallTrace](DndMcpAICsharpFun.Features.Chat.ToolCallTrace.md)?\>

### <a id="DndMcpAICsharpFun_Features_Chat_DndChatService_RunTurnAsync_System_Collections_Generic_IReadOnlyList_Microsoft_Extensions_AI_ChatMessage__System_Nullable_System_Int64__System_Boolean_System_Threading_CancellationToken_System_String_System_Int32_"></a> RunTurnAsync\(IReadOnlyList<ChatMessage\>, long?, bool, CancellationToken, string?, int\)

Runs one model turn over <code class="paramref">conversation</code> using the production persona, tool
surface and query router, and returns the reply plus the offered tools and tool-call trace.
Performs no persistence, history mutation or rate limiting; throws on model failure.

```csharp
public Task<ChatTurnResult> RunTurnAsync(IReadOnlyList<ChatMessage> conversation, long? userId, bool allowWebSearch, CancellationToken ct, string? notes = null, int coveredMessages = 0)
```

#### Parameters

`conversation` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<ChatMessage\>

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`allowWebSearch` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`notes` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`coveredMessages` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ChatTurnResult](DndMcpAICsharpFun.Features.Chat.ChatTurnResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Chat_DndChatService_SendAsync_System_String_System_Boolean_System_Threading_CancellationToken_"></a> SendAsync\(string, bool, CancellationToken\)

```csharp
public Task<bool> SendAsync(string userMessage, bool allowWebSearch, CancellationToken ct)
```

#### Parameters

`userMessage` [string](https://learn.microsoft.com/dotnet/api/system.string)

`allowWebSearch` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

#### Remarks

A tools-provider failure is treated like a model failure: SendAsync returns false and the
user message stays in `History` (no assistant message is added).

