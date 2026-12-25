# <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession"></a> Namespace DndMcpAICsharpFun.Infrastructure.Persistence.DbSession

### Classes

 [DbRoleGuard](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbRoleGuard.md)

Startup check: the runtime login must be a plain role, or row-level security would not apply to it.

 [DbSessionCircuitHandler](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionCircuitHandler.md)

Blazor circuit events do not pass through the HTTP middleware, so each inbound activity runs as the circuit's
signed-in user (read from the circuit's own authentication state).

 [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

The ambient database identity for the current async flow. `DbSessionInterceptor` copies it onto every
connection it opens, so row-level security policies see the same user the application code runs as.
MCP callers stay non-admin: admin read through MCP is not supported.

 [DbSessionInterceptor](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionInterceptor.md)

Sets the four session settings on every connection EF opens (also on retries), always all four, so a pooled
connection never keeps the previous caller's identity.

 [DbSessionMiddleware](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionMiddleware.md)

Runs the rest of the request as the caller: a personal-key MCP user, or the signed-in cookie user.

 [DbSessionPrincipal](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionPrincipal.md)

 [DbSessionSettings](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionSettings.md)

The session setting names and values the row-level security policies read. The only C# home of these strings.

 [DbSessionState](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionState.md)

Who the database session acts as: a signed-in user, or system mode (background work).

 [LookOnlyCommandInterceptor](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.LookOnlyCommandInterceptor.md)

Turns Postgres' "read-only transaction" refusal (SQLSTATE 25006, from <code>default_transaction_read_only</code>) into a
`LookOnlyException`, for commands and for saves, so pages can show one clear message.

 [LookOnlyException](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.LookOnlyException.md)

A change was tried in a look-only (read-only) database session, such as an admin viewing as another user.

 [LookOnlyInterceptor](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.LookOnlyInterceptor.md)

Lets a `LookOnlyException` raised while saving reach the caller instead of a `DbUpdateException`.

### Enums

 [DbSessionMode](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionMode.md)

