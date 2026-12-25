# <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_LookOnlyCommandInterceptor"></a> Class LookOnlyCommandInterceptor

Namespace: [DndMcpAICsharpFun.Infrastructure.Persistence.DbSession](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.md)  
Assembly: DndMcpAICsharpFun.dll  

Turns Postgres' "read-only transaction" refusal (SQLSTATE 25006, from <code>default_transaction_read_only</code>) into a
`LookOnlyException`, for commands and for saves, so pages can show one clear message.

```csharp
public sealed class LookOnlyCommandInterceptor : DbCommandInterceptor, IDbCommandInterceptor, IInterceptor
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DbCommandInterceptor](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor) ← 
[LookOnlyCommandInterceptor](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.LookOnlyCommandInterceptor.md)

#### Implements

[IDbCommandInterceptor](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.idbcommandinterceptor), 
[IInterceptor](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.iinterceptor)

#### Inherited Members

[DbCommandInterceptor.CommandCreating\(CommandCorrelatedEventData, InterceptionResult<DbCommand\>\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.commandcreating), 
[DbCommandInterceptor.CommandCreated\(CommandEndEventData, DbCommand\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.commandcreated), 
[DbCommandInterceptor.CommandInitialized\(CommandEndEventData, DbCommand\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.commandinitialized), 
[DbCommandInterceptor.ReaderExecuting\(DbCommand, CommandEventData, InterceptionResult<DbDataReader\>\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.readerexecuting), 
[DbCommandInterceptor.ScalarExecuting\(DbCommand, CommandEventData, InterceptionResult<object\>\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.scalarexecuting), 
[DbCommandInterceptor.NonQueryExecuting\(DbCommand, CommandEventData, InterceptionResult<int\>\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.nonqueryexecuting), 
[DbCommandInterceptor.ReaderExecutingAsync\(DbCommand, CommandEventData, InterceptionResult<DbDataReader\>, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.readerexecutingasync), 
[DbCommandInterceptor.ScalarExecutingAsync\(DbCommand, CommandEventData, InterceptionResult<object\>, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.scalarexecutingasync), 
[DbCommandInterceptor.NonQueryExecutingAsync\(DbCommand, CommandEventData, InterceptionResult<int\>, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.nonqueryexecutingasync), 
[DbCommandInterceptor.ReaderExecuted\(DbCommand, CommandExecutedEventData, DbDataReader\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.readerexecuted), 
[DbCommandInterceptor.ScalarExecuted\(DbCommand, CommandExecutedEventData, object?\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.scalarexecuted), 
[DbCommandInterceptor.NonQueryExecuted\(DbCommand, CommandExecutedEventData, int\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.nonqueryexecuted), 
[DbCommandInterceptor.ReaderExecutedAsync\(DbCommand, CommandExecutedEventData, DbDataReader, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.readerexecutedasync), 
[DbCommandInterceptor.ScalarExecutedAsync\(DbCommand, CommandExecutedEventData, object?, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.scalarexecutedasync), 
[DbCommandInterceptor.NonQueryExecutedAsync\(DbCommand, CommandExecutedEventData, int, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.nonqueryexecutedasync), 
[DbCommandInterceptor.CommandCanceled\(DbCommand, CommandEndEventData\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.commandcanceled), 
[DbCommandInterceptor.CommandCanceledAsync\(DbCommand, CommandEndEventData, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.commandcanceledasync), 
[DbCommandInterceptor.CommandFailed\(DbCommand, CommandErrorEventData\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.commandfailed), 
[DbCommandInterceptor.CommandFailedAsync\(DbCommand, CommandErrorEventData, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.commandfailedasync), 
[DbCommandInterceptor.DataReaderClosing\(DbCommand, DataReaderClosingEventData, InterceptionResult\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.datareaderclosing), 
[DbCommandInterceptor.DataReaderClosingAsync\(DbCommand, DataReaderClosingEventData, InterceptionResult\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.datareaderclosingasync), 
[DbCommandInterceptor.DataReaderDisposing\(DbCommand, DataReaderDisposingEventData, InterceptionResult\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcommandinterceptor.datareaderdisposing), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_LookOnlyCommandInterceptor_CommandFailed_System_Data_Common_DbCommand_Microsoft_EntityFrameworkCore_Diagnostics_CommandErrorEventData_"></a> CommandFailed\(DbCommand, CommandErrorEventData\)

Called when execution of a command has failed with an exception.

```csharp
public override void CommandFailed(DbCommand command, CommandErrorEventData eventData)
```

#### Parameters

`command` [DbCommand](https://learn.microsoft.com/dotnet/api/system.data.common.dbcommand)

The command.

`eventData` [CommandErrorEventData](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.commanderroreventdata)

Contextual information about the command and execution.

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_LookOnlyCommandInterceptor_CommandFailedAsync_System_Data_Common_DbCommand_Microsoft_EntityFrameworkCore_Diagnostics_CommandErrorEventData_System_Threading_CancellationToken_"></a> CommandFailedAsync\(DbCommand, CommandErrorEventData, CancellationToken\)

Called when execution of a command has failed with an exception.

```csharp
public override Task CommandFailedAsync(DbCommand command, CommandErrorEventData eventData, CancellationToken cancellationToken = default)
```

#### Parameters

`command` [DbCommand](https://learn.microsoft.com/dotnet/api/system.data.common.dbcommand)

The command.

`eventData` [CommandErrorEventData](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.commanderroreventdata)

Contextual information about the command and execution.

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

A `CancellationToken` to observe while waiting for the task to complete.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` representing the asynchronous operation.

#### Exceptions

 [OperationCanceledException](https://learn.microsoft.com/dotnet/api/system.operationcanceledexception)

If the `CancellationToken` is canceled.

