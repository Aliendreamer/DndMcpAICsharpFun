# <a id="DndMcpAICsharpFun_Features_Chat_IMcpToolsProvider"></a> Interface IMcpToolsProvider

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

Supplies the MCP tool set to the chat service.

```csharp
public interface IMcpToolsProvider
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_IMcpToolsProvider_GetToolsAsync_System_Threading_CancellationToken_"></a> GetToolsAsync\(CancellationToken\)

```csharp
Task<IReadOnlyList<AITool>> GetToolsAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<AITool\>\>

