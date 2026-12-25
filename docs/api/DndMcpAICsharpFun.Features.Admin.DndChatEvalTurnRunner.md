# <a id="DndMcpAICsharpFun_Features_Admin_DndChatEvalTurnRunner"></a> Class DndChatEvalTurnRunner

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class DndChatEvalTurnRunner : IEvalTurnRunner
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DndChatEvalTurnRunner](DndMcpAICsharpFun.Features.Admin.DndChatEvalTurnRunner.md)

#### Implements

[IEvalTurnRunner](DndMcpAICsharpFun.Features.Admin.IEvalTurnRunner.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_DndChatEvalTurnRunner__ctor_DndMcpAICsharpFun_Features_Chat_DndChatService_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseDatasetIds_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Infrastructure_Chat_ChatModelOptions__Microsoft_Extensions_Configuration_IConfiguration_"></a> DndChatEvalTurnRunner\(DndChatService, DbSessionContext, LangfuseDatasetIds, IOptions<ChatModelOptions\>, IConfiguration?\)

```csharp
public DndChatEvalTurnRunner(DndChatService chat, DbSessionContext session, LangfuseDatasetIds datasetIds, IOptions<ChatModelOptions> chatModel, IConfiguration? configuration = null)
```

#### Parameters

`chat` [DndChatService](DndMcpAICsharpFun.Features.Chat.DndChatService.md)

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

`datasetIds` [LangfuseDatasetIds](DndMcpAICsharpFun.Infrastructure.Langfuse.LangfuseDatasetIds.md)

`chatModel` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[ChatModelOptions](DndMcpAICsharpFun.Infrastructure.Chat.ChatModelOptions.md)\>

`configuration` [IConfiguration](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.iconfiguration)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_DndChatEvalTurnRunner_RunAsync_System_String_System_Int64_System_Boolean_System_Threading_CancellationToken_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Admin_EvalMessage__DndMcpAICsharpFun_Features_Admin_EvalTraceTag_"></a> RunAsync\(string, long, bool, CancellationToken, IReadOnlyList<EvalMessage\>?, EvalTraceTag?\)

```csharp
public Task<ChatTurnResult> RunAsync(string prompt, long userId, bool allowWebSearch, CancellationToken ct, IReadOnlyList<EvalMessage>? history = null, EvalTraceTag? tag = null)
```

#### Parameters

`prompt` [string](https://learn.microsoft.com/dotnet/api/system.string)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`allowWebSearch` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`history` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EvalMessage](DndMcpAICsharpFun.Features.Admin.EvalMessage.md)\>?

`tag` [EvalTraceTag](DndMcpAICsharpFun.Features.Admin.EvalTraceTag.md)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ChatTurnResult](DndMcpAICsharpFun.Features.Chat.ChatTurnResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_DndChatEvalTurnRunner_RunToolAsync_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Object__System_Int64_System_Threading_CancellationToken_"></a> RunToolAsync\(string, IReadOnlyDictionary<string, object?\>, long, CancellationToken\)

Runs one chat tool by name; null when the chat offers no tool of that name.

```csharp
public Task<ToolCallTrace?> RunToolAsync(string name, IReadOnlyDictionary<string, object?> arguments, long userId, CancellationToken ct)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`arguments` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [object](https://learn.microsoft.com/dotnet/api/system.object)?\>

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ToolCallTrace](DndMcpAICsharpFun.Features.Chat.ToolCallTrace.md)?\>

