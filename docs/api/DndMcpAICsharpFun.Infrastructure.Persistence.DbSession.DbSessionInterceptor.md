# <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionInterceptor"></a> Class DbSessionInterceptor

Namespace: [DndMcpAICsharpFun.Infrastructure.Persistence.DbSession](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.md)  
Assembly: DndMcpAICsharpFun.dll  

Sets the four session settings on every connection EF opens (also on retries), always all four, so a pooled
connection never keeps the previous caller's identity.

```csharp
public sealed class DbSessionInterceptor : DbConnectionInterceptor, IDbConnectionInterceptor, IInterceptor
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DbConnectionInterceptor](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor) ← 
[DbSessionInterceptor](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionInterceptor.md)

#### Implements

[IDbConnectionInterceptor](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.idbconnectioninterceptor), 
[IInterceptor](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.iinterceptor)

#### Inherited Members

[DbConnectionInterceptor.ConnectionCreating\(ConnectionCreatingEventData, InterceptionResult<DbConnection\>\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectioncreating), 
[DbConnectionInterceptor.ConnectionCreated\(ConnectionCreatedEventData, DbConnection\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectioncreated), 
[DbConnectionInterceptor.ConnectionOpening\(DbConnection, ConnectionEventData, InterceptionResult\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectionopening), 
[DbConnectionInterceptor.ConnectionOpeningAsync\(DbConnection, ConnectionEventData, InterceptionResult, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectionopeningasync), 
[DbConnectionInterceptor.ConnectionOpened\(DbConnection, ConnectionEndEventData\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectionopened), 
[DbConnectionInterceptor.ConnectionOpenedAsync\(DbConnection, ConnectionEndEventData, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectionopenedasync), 
[DbConnectionInterceptor.ConnectionClosing\(DbConnection, ConnectionEventData, InterceptionResult\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectionclosing), 
[DbConnectionInterceptor.ConnectionClosingAsync\(DbConnection, ConnectionEventData, InterceptionResult\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectionclosingasync), 
[DbConnectionInterceptor.ConnectionClosed\(DbConnection, ConnectionEndEventData\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectionclosed), 
[DbConnectionInterceptor.ConnectionClosedAsync\(DbConnection, ConnectionEndEventData\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectionclosedasync), 
[DbConnectionInterceptor.ConnectionDisposing\(DbConnection, ConnectionEventData, InterceptionResult\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectiondisposing), 
[DbConnectionInterceptor.ConnectionDisposingAsync\(DbConnection, ConnectionEventData, InterceptionResult\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectiondisposingasync), 
[DbConnectionInterceptor.ConnectionDisposed\(DbConnection, ConnectionEndEventData\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectiondisposed), 
[DbConnectionInterceptor.ConnectionDisposedAsync\(DbConnection, ConnectionEndEventData\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectiondisposedasync), 
[DbConnectionInterceptor.ConnectionFailed\(DbConnection, ConnectionErrorEventData\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectionfailed), 
[DbConnectionInterceptor.ConnectionFailedAsync\(DbConnection, ConnectionErrorEventData, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectionfailedasync), 
[DbConnectionInterceptor.ConnectionCanceled\(DbConnection, ConnectionEndEventData\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectioncanceled), 
[DbConnectionInterceptor.ConnectionCanceledAsync\(DbConnection, ConnectionEndEventData, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbconnectioninterceptor.connectioncanceledasync), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionInterceptor__ctor_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_"></a> DbSessionInterceptor\(DbSessionContext\)

Sets the four session settings on every connection EF opens (also on retries), always all four, so a pooled
connection never keeps the previous caller's identity.

```csharp
public DbSessionInterceptor(DbSessionContext session)
```

#### Parameters

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionInterceptor_ConnectionOpened_System_Data_Common_DbConnection_Microsoft_EntityFrameworkCore_Diagnostics_ConnectionEndEventData_"></a> ConnectionOpened\(DbConnection, ConnectionEndEventData\)

Called just after EF has called `Open`.

```csharp
public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
```

#### Parameters

`connection` [DbConnection](https://learn.microsoft.com/dotnet/api/system.data.common.dbconnection)

The connection.

`eventData` [ConnectionEndEventData](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.connectionendeventdata)

Contextual information about the connection.

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionInterceptor_ConnectionOpenedAsync_System_Data_Common_DbConnection_Microsoft_EntityFrameworkCore_Diagnostics_ConnectionEndEventData_System_Threading_CancellationToken_"></a> ConnectionOpenedAsync\(DbConnection, ConnectionEndEventData, CancellationToken\)

Called just after EF has called `OpenAsync`.

```csharp
public override Task ConnectionOpenedAsync(DbConnection connection, ConnectionEndEventData eventData, CancellationToken cancellationToken = default)
```

#### Parameters

`connection` [DbConnection](https://learn.microsoft.com/dotnet/api/system.data.common.dbconnection)

The connection.

`eventData` [ConnectionEndEventData](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.connectionendeventdata)

Contextual information about the connection.

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

A `CancellationToken` to observe while waiting for the task to complete.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` representing the asynchronous operation.

#### Exceptions

 [OperationCanceledException](https://learn.microsoft.com/dotnet/api/system.operationcanceledexception)

If the `CancellationToken` is canceled.

