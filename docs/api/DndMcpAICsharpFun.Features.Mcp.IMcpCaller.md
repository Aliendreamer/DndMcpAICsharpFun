# <a id="DndMcpAICsharpFun_Features_Mcp_IMcpCaller"></a> Interface IMcpCaller

Namespace: [DndMcpAICsharpFun.Features.Mcp](DndMcpAICsharpFun.Features.Mcp.md)  
Assembly: DndMcpAICsharpFun.dll  

The caller of the current HTTP request, as established by `McpAuthMiddleware`.

```csharp
public interface IMcpCaller
```

## Properties

### <a id="DndMcpAICsharpFun_Features_Mcp_IMcpCaller_Current"></a> Current

```csharp
McpCallerInfo? Current { get; }
```

#### Property Value

 [McpCallerInfo](DndMcpAICsharpFun.Features.Mcp.McpCallerInfo.md)?

