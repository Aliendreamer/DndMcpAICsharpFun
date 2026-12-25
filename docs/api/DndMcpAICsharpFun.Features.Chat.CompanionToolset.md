# <a id="DndMcpAICsharpFun_Features_Chat_CompanionToolset"></a> Class CompanionToolset

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

The per-user companion tools (character resolution, encounters, build advice, lore, rules, downtime,
NPCs, session prep, crafting), one class each in <code>Tools/</code>, offered to the chat and the MCP server alike.
Scoped: several of the services the tools use are scoped.

```csharp
public sealed class CompanionToolset : ICompanionTools
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CompanionToolset](DndMcpAICsharpFun.Features.Chat.CompanionToolset.md)

#### Implements

[ICompanionTools](DndMcpAICsharpFun.Features.Mcp.ICompanionTools.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_CompanionToolset__ctor_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Chat_Tools_ICompanionTool__"></a> CompanionToolset\(IEnumerable<ICompanionTool\>\)

The per-user companion tools (character resolution, encounters, build advice, lore, rules, downtime,
NPCs, session prep, crafting), one class each in <code>Tools/</code>, offered to the chat and the MCP server alike.
Scoped: several of the services the tools use are scoped.

```csharp
public CompanionToolset(IEnumerable<ICompanionTool> tools)
```

#### Parameters

`tools` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[ICompanionTool](DndMcpAICsharpFun.Features.Chat.Tools.ICompanionTool.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_CompanionToolset_BuildAsync_System_Collections_Generic_IReadOnlyList_Microsoft_Extensions_AI_AITool__System_Nullable_System_Int64__System_Boolean_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> BuildAsync\(IReadOnlyList<AITool\>, long?, bool, DndVersion, CancellationToken\)

The lookup tools (minus search_lore, and search_web unless allowed) followed, for a signed-in
caller, by the companion tools. Unauthenticated callers get no companion tool.

```csharp
public Task<List<AITool>> BuildAsync(IReadOnlyList<AITool> lookupTools, long? userId, bool allowWebSearch, DndVersion edition, CancellationToken ct)
```

#### Parameters

`lookupTools` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<AITool\>

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`allowWebSearch` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<AITool\>\>

### <a id="DndMcpAICsharpFun_Features_Chat_CompanionToolset_CompanionTools_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_System_Boolean_"></a> CompanionTools\(long, DndVersion, bool\)

Only the companion functions, bound to <code class="paramref">uid</code> and <code class="paramref">edition</code>.

```csharp
public IReadOnlyList<AITool> CompanionTools(long uid, DndVersion edition, bool explicitEdition = false)
```

#### Parameters

`uid` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`explicitEdition` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<AITool\>

