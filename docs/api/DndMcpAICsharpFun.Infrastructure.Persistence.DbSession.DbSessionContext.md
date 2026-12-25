# <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext"></a> Class DbSessionContext

Namespace: [DndMcpAICsharpFun.Infrastructure.Persistence.DbSession](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.md)  
Assembly: DndMcpAICsharpFun.dll  

The ambient database identity for the current async flow. `DbSessionInterceptor` copies it onto every
connection it opens, so row-level security policies see the same user the application code runs as.
MCP callers stay non-admin: admin read through MCP is not supported.

```csharp
public sealed class DbSessionContext
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext__ctor_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext__"></a> DbSessionContext\(ILogger<DbSessionContext\>\)

The ambient database identity for the current async flow. `DbSessionInterceptor` copies it onto every
connection it opens, so row-level security policies see the same user the application code runs as.
MCP callers stay non-admin: admin read through MCP is not supported.

```csharp
public DbSessionContext(ILogger<DbSessionContext> log)
```

#### Parameters

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_Current"></a> Current

```csharp
public DbSessionState? Current { get; }
```

#### Property Value

 [DbSessionState](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionState.md)?

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_IsReadOnly"></a> IsReadOnly

True while the session is look-only: the database refuses every change.

```csharp
public bool IsReadOnly { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_EnterSystemMode_System_String_System_Boolean_System_Boolean_"></a> EnterSystemMode\(string, bool, bool\)

Background work only: policies allow system mode. Named and logged, never a default.

```csharp
public IDisposable EnterSystemMode(string reason, bool quiet = false, bool allowWrite = false)
```

#### Parameters

`reason` [string](https://learn.microsoft.com/dotnet/api/system.string)

`quiet` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`allowWrite` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

#### Remarks

Keeps the current read-only flag, so system work inside a view cannot write. Only <code class="paramref">allowWrite</code>
lifts it, and only the code that ends a view may pass it (a test enforces that).

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_RunAsUser_System_Int64_System_Boolean_System_Boolean_"></a> RunAsUser\(long, bool, bool\)

```csharp
public IDisposable RunAsUser(long userId, bool isAdmin = false, bool readOnly = false)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`isAdmin` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`readOnly` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

#### Remarks

Keeps the current read-only flag, as `EnterSystemMode` does: a scope inside a view cannot write.

