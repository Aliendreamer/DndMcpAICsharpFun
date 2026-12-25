# <a id="DndMcpAICsharpFun_Features_Mcp"></a> Namespace DndMcpAICsharpFun.Features.Mcp

### Classes

 [DndMcpTools](DndMcpAICsharpFun.Features.Mcp.DndMcpTools.md)

 [EditionError](DndMcpAICsharpFun.Features.Mcp.EditionError.md)

The edition is missing (required tool) or invalid; `Message` is the tool-error text.

 [McpApiKeyRepository](DndMcpAICsharpFun.Features.Mcp.McpApiKeyRepository.md)

Stores personal MCP API keys; the plaintext is returned once at creation and never persisted.

 [McpAuthMiddleware](DndMcpAICsharpFun.Features.Mcp.McpAuthMiddleware.md)

 [McpCaller](DndMcpAICsharpFun.Features.Mcp.McpCaller.md)

 [McpCallerInfo](DndMcpAICsharpFun.Features.Mcp.McpCallerInfo.md)

Who is calling the MCP server: the shared service key, or a user's personal key.

 [McpCallerTools](DndMcpAICsharpFun.Features.Mcp.McpCallerTools.md)

The MCP tool surface per caller: the shared key sees the six lookup tools unchanged; a personal key also gets
the chat's companion tools, acting as the key's user, each with an explicit <code>edition</code> argument.
Caller identity is read from the CURRENT request on every list/call, never captured at session initialize.

 [McpEditionRules](DndMcpAICsharpFun.Features.Mcp.McpEditionRules.md)

Which tools need an explicit edition over MCP, how the value is read, and where a missing one may come
from (a campaign the caller has a role in). Chat tool schemas are untouched; this is the MCP-only layer.

 [McpOptions](DndMcpAICsharpFun.Features.Mcp.McpOptions.md)

 [McpRequestEdition](DndMcpAICsharpFun.Features.Mcp.McpRequestEdition.md)

The edition a personal-key MCP call resolved to, for lookup tools whose signature has no edition parameter
(list_entities). Stored on the HTTP request, so it is per request whichever DI scope the tool is built in.
Never set for shared-key or chat callers.

 [NoEdition](DndMcpAICsharpFun.Features.Mcp.NoEdition.md)

No edition was given or found, and the tool does not require one.

 [ResolvedEdition](DndMcpAICsharpFun.Features.Mcp.ResolvedEdition.md)

An edition was resolved for the call.

### Structs

 [EditionResolution](DndMcpAICsharpFun.Features.Mcp.EditionResolution.md)

Result of `ResolveAsync`. Switch over it exhaustively.

### Interfaces

 [ICompanionTools](DndMcpAICsharpFun.Features.Mcp.ICompanionTools.md)

The companion tools bound to one user and edition (the chat's per-user tools).

 [IMcpCaller](DndMcpAICsharpFun.Features.Mcp.IMcpCaller.md)

The caller of the current HTTP request, as established by `McpAuthMiddleware`.

### Enums

 [McpCallerKind](DndMcpAICsharpFun.Features.Mcp.McpCallerKind.md)

