# <a id="DndMcpAICsharpFun_Features_Mcp_McpRequestEdition"></a> Class McpRequestEdition

Namespace: [DndMcpAICsharpFun.Features.Mcp](DndMcpAICsharpFun.Features.Mcp.md)  
Assembly: DndMcpAICsharpFun.dll  

The edition a personal-key MCP call resolved to, for lookup tools whose signature has no edition parameter
(list_entities). Stored on the HTTP request, so it is per request whichever DI scope the tool is built in.
Never set for shared-key or chat callers.

```csharp
public sealed class McpRequestEdition
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[McpRequestEdition](DndMcpAICsharpFun.Features.Mcp.McpRequestEdition.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Mcp_McpRequestEdition__ctor_Microsoft_AspNetCore_Http_IHttpContextAccessor_"></a> McpRequestEdition\(IHttpContextAccessor\)

The edition a personal-key MCP call resolved to, for lookup tools whose signature has no edition parameter
(list_entities). Stored on the HTTP request, so it is per request whichever DI scope the tool is built in.
Never set for shared-key or chat callers.

```csharp
public McpRequestEdition(IHttpContextAccessor accessor)
```

#### Parameters

`accessor` [IHttpContextAccessor](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.ihttpcontextaccessor)

## Properties

### <a id="DndMcpAICsharpFun_Features_Mcp_McpRequestEdition_Edition"></a> Edition

```csharp
public DndVersion? Edition { get; set; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

