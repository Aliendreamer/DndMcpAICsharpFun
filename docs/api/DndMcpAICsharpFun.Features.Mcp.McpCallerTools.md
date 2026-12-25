# <a id="DndMcpAICsharpFun_Features_Mcp_McpCallerTools"></a> Class McpCallerTools

Namespace: [DndMcpAICsharpFun.Features.Mcp](DndMcpAICsharpFun.Features.Mcp.md)  
Assembly: DndMcpAICsharpFun.dll  

The MCP tool surface per caller: the shared key sees the six lookup tools unchanged; a personal key also gets
the chat's companion tools, acting as the key's user, each with an explicit <code>edition</code> argument.
Caller identity is read from the CURRENT request on every list/call, never captured at session initialize.

```csharp
public static class McpCallerTools
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[McpCallerTools](DndMcpAICsharpFun.Features.Mcp.McpCallerTools.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Mcp_McpCallerTools_AddCallerSurface_Microsoft_Extensions_DependencyInjection_IMcpServerBuilder_"></a> AddCallerSurface\(IMcpServerBuilder\)

```csharp
public static IMcpServerBuilder AddCallerSurface(this IMcpServerBuilder builder)
```

#### Parameters

`builder` IMcpServerBuilder

#### Returns

 IMcpServerBuilder

