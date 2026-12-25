# <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionCircuitHandler"></a> Class DbSessionCircuitHandler

Namespace: [DndMcpAICsharpFun.Infrastructure.Persistence.DbSession](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.md)  
Assembly: DndMcpAICsharpFun.dll  

Blazor circuit events do not pass through the HTTP middleware, so each inbound activity runs as the circuit's
signed-in user (read from the circuit's own authentication state).

```csharp
public sealed class DbSessionCircuitHandler : CircuitHandler
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CircuitHandler](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.circuits.circuithandler) ← 
[DbSessionCircuitHandler](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionCircuitHandler.md)

#### Inherited Members

[CircuitHandler.OnCircuitOpenedAsync\(Circuit, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.circuits.circuithandler.oncircuitopenedasync), 
[CircuitHandler.OnConnectionUpAsync\(Circuit, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.circuits.circuithandler.onconnectionupasync), 
[CircuitHandler.OnConnectionDownAsync\(Circuit, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.circuits.circuithandler.onconnectiondownasync), 
[CircuitHandler.OnCircuitClosedAsync\(Circuit, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.circuits.circuithandler.oncircuitclosedasync), 
[CircuitHandler.CreateInboundActivityHandler\(Func<CircuitInboundActivityContext, Task\>\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.circuits.circuithandler.createinboundactivityhandler), 
[CircuitHandler.Order](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.circuits.circuithandler.order), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionCircuitHandler__ctor_Microsoft_AspNetCore_Components_Authorization_AuthenticationStateProvider_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_"></a> DbSessionCircuitHandler\(AuthenticationStateProvider, DbSessionContext\)

Blazor circuit events do not pass through the HTTP middleware, so each inbound activity runs as the circuit's
signed-in user (read from the circuit's own authentication state).

```csharp
public DbSessionCircuitHandler(AuthenticationStateProvider auth, DbSessionContext session)
```

#### Parameters

`auth` [AuthenticationStateProvider](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.authorization.authenticationstateprovider)

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionCircuitHandler_CreateInboundActivityHandler_System_Func_Microsoft_AspNetCore_Components_Server_Circuits_CircuitInboundActivityContext_System_Threading_Tasks_Task__"></a> CreateInboundActivityHandler\(Func<CircuitInboundActivityContext, Task\>\)

Creates a handler that gets invoked when inbound activity on the circuit causes an asynchronous task to be dispatched on the server.

```csharp
public override Func<CircuitInboundActivityContext, Task> CreateInboundActivityHandler(Func<CircuitInboundActivityContext, Task> next)
```

#### Parameters

`next` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[CircuitInboundActivityContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.circuits.circuitinboundactivitycontext), [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)\>

The next handler to invoke.

#### Returns

 [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[CircuitInboundActivityContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.circuits.circuitinboundactivitycontext), [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)\>

A handler function that returns a `Task` that completes when the activity has finished.

