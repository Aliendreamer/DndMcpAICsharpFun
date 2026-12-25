# <a id="DndMcpAICsharpFun_Features_Mcp_ICompanionTools"></a> Interface ICompanionTools

Namespace: [DndMcpAICsharpFun.Features.Mcp](DndMcpAICsharpFun.Features.Mcp.md)  
Assembly: DndMcpAICsharpFun.dll  

The companion tools bound to one user and edition (the chat's per-user tools).

```csharp
public interface ICompanionTools
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Mcp_ICompanionTools_CompanionTools_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_System_Boolean_"></a> CompanionTools\(long, DndVersion, bool\)

```csharp
IReadOnlyList<AITool> CompanionTools(long userId, DndVersion edition, bool explicitEdition = false)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`explicitEdition` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

True when the MCP caller passed <code>edition</code>: it then wins over an owned campaign's.

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<AITool\>

