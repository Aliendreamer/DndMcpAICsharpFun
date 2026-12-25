# <a id="DndMcpAICsharpFun_Features_Chat_McpToolsProvider"></a> Class McpToolsProvider

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

Lazily creates the MCP client and lists its tools on first use. In the merged
single-process host the MCP server and client share a process, so creating the
client eagerly at startup would self-deadlock (the server is not yet listening).
A failed init is NOT cached forever — it self-heals: a failure returns an empty tool set and the next
call tries the connection again. The "mcp-loopback" client's circuit breaker is what stops a dead
endpoint from being hammered: while it is open the connect fails at once and the turn goes on without tools.

```csharp
public sealed class McpToolsProvider : IMcpToolsProvider, IAsyncDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[McpToolsProvider](DndMcpAICsharpFun.Features.Chat.McpToolsProvider.md)

#### Implements

[IMcpToolsProvider](DndMcpAICsharpFun.Features.Chat.IMcpToolsProvider.md), 
[IAsyncDisposable](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_McpToolsProvider__ctor_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Chat_McpClientOptions__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Chat_McpToolsProvider__System_Net_Http_IHttpClientFactory_System_Func_System_Threading_CancellationToken_System_Threading_Tasks_Task_System_ValueTuple_System_IAsyncDisposable_System_Collections_Generic_IReadOnlyList_Microsoft_Extensions_AI_AITool_____"></a> McpToolsProvider\(IOptions<McpClientOptions\>, ILogger<McpToolsProvider\>, IHttpClientFactory, Func<CancellationToken, Task<\(IAsyncDisposable? Client, IReadOnlyList<AITool\> Tools\)\>\>?\)

Lazily creates the MCP client and lists its tools on first use. In the merged
single-process host the MCP server and client share a process, so creating the
client eagerly at startup would self-deadlock (the server is not yet listening).
A failed init is NOT cached forever — it self-heals: a failure returns an empty tool set and the next
call tries the connection again. The "mcp-loopback" client's circuit breaker is what stops a dead
endpoint from being hammered: while it is open the connect fails at once and the turn goes on without tools.

```csharp
public McpToolsProvider(IOptions<McpClientOptions> options, ILogger<McpToolsProvider> logger, IHttpClientFactory httpClientFactory, Func<CancellationToken, Task<(IAsyncDisposable? Client, IReadOnlyList<AITool> Tools)>>? connect = null)
```

#### Parameters

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[McpClientOptions](DndMcpAICsharpFun.Features.Chat.McpClientOptions.md)\>

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[McpToolsProvider](DndMcpAICsharpFun.Features.Chat.McpToolsProvider.md)\>

`httpClientFactory` [IHttpClientFactory](https://learn.microsoft.com/dotnet/api/system.net.http.ihttpclientfactory)

`connect` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken), [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<\([IAsyncDisposable](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable)? [Client](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.iasyncdisposable,system.collections.generic.ireadonlylist\-microsoft.extensions.ai.aitool\-\-.client), [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<AITool\> [Tools](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.iasyncdisposable,system.collections.generic.ireadonlylist\-microsoft.extensions.ai.aitool\-\-.tools)\)\>\>?

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_McpToolsProvider_DisposeAsync"></a> DisposeAsync\(\)

Performs application-defined tasks associated with freeing, releasing, or
resetting unmanaged resources asynchronously.

```csharp
public ValueTask DisposeAsync()
```

#### Returns

 [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask)

A task that represents the asynchronous dispose operation.

### <a id="DndMcpAICsharpFun_Features_Chat_McpToolsProvider_GetToolsAsync_System_Threading_CancellationToken_"></a> GetToolsAsync\(CancellationToken\)

```csharp
public Task<IReadOnlyList<AITool>> GetToolsAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<AITool\>\>

