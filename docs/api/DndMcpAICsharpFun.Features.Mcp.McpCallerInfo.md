# <a id="DndMcpAICsharpFun_Features_Mcp_McpCallerInfo"></a> Class McpCallerInfo

Namespace: [DndMcpAICsharpFun.Features.Mcp](DndMcpAICsharpFun.Features.Mcp.md)  
Assembly: DndMcpAICsharpFun.dll  

Who is calling the MCP server: the shared service key, or a user's personal key.

```csharp
public sealed record McpCallerInfo : IEquatable<McpCallerInfo>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[McpCallerInfo](DndMcpAICsharpFun.Features.Mcp.McpCallerInfo.md)

#### Implements

[IEquatable<McpCallerInfo\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Mcp_McpCallerInfo__ctor_DndMcpAICsharpFun_Features_Mcp_McpCallerKind_System_Nullable_System_Int64__"></a> McpCallerInfo\(McpCallerKind, long?\)

Who is calling the MCP server: the shared service key, or a user's personal key.

```csharp
public McpCallerInfo(McpCallerKind Kind, long? UserId)
```

#### Parameters

`Kind` [McpCallerKind](DndMcpAICsharpFun.Features.Mcp.McpCallerKind.md)

`UserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Mcp_McpCallerInfo_Kind"></a> Kind

```csharp
public McpCallerKind Kind { get; init; }
```

#### Property Value

 [McpCallerKind](DndMcpAICsharpFun.Features.Mcp.McpCallerKind.md)

### <a id="DndMcpAICsharpFun_Features_Mcp_McpCallerInfo_UserId"></a> UserId

```csharp
public long? UserId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

