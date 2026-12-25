# <a id="DndMcpAICsharpFun_Features_Admin_IEvalTurnRunner"></a> Interface IEvalTurnRunner

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

Seam over `RunTurnAsync` so the endpoint is testable without the chat stack.

```csharp
public interface IEvalTurnRunner
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_IEvalTurnRunner_RunAsync_System_String_System_Int64_System_Boolean_System_Threading_CancellationToken_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Admin_EvalMessage__DndMcpAICsharpFun_Features_Admin_EvalTraceTag_"></a> RunAsync\(string, long, bool, CancellationToken, IReadOnlyList<EvalMessage\>?, EvalTraceTag?\)

```csharp
Task<ChatTurnResult> RunAsync(string prompt, long userId, bool allowWebSearch, CancellationToken ct, IReadOnlyList<EvalMessage>? history = null, EvalTraceTag? tag = null)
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

### <a id="DndMcpAICsharpFun_Features_Admin_IEvalTurnRunner_RunToolAsync_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Object__System_Int64_System_Threading_CancellationToken_"></a> RunToolAsync\(string, IReadOnlyDictionary<string, object?\>, long, CancellationToken\)

Runs one chat tool by name; null when the chat offers no tool of that name.

```csharp
Task<ToolCallTrace?> RunToolAsync(string name, IReadOnlyDictionary<string, object?> arguments, long userId, CancellationToken ct)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`arguments` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [object](https://learn.microsoft.com/dotnet/api/system.object)?\>

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ToolCallTrace](DndMcpAICsharpFun.Features.Chat.ToolCallTrace.md)?\>

