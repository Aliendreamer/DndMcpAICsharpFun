# <a id="DndMcpAICsharpFun_Features_Live_LiveHubFilter"></a> Class LiveHubFilter

Namespace: [DndMcpAICsharpFun.Features.Live](DndMcpAICsharpFun.Features.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

A long connection does not pass `DbSessionMiddleware` for each call, so every hub call runs as the
connection's own user here, and row-level security answers for that user.

```csharp
public sealed class LiveHubFilter : IHubFilter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LiveHubFilter](DndMcpAICsharpFun.Features.Live.LiveHubFilter.md)

#### Implements

[IHubFilter](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr.ihubfilter)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Live_LiveHubFilter__ctor_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_"></a> LiveHubFilter\(DbSessionContext\)

A long connection does not pass `DbSessionMiddleware` for each call, so every hub call runs as the
connection's own user here, and row-level security answers for that user.

```csharp
public LiveHubFilter(DbSessionContext session)
```

#### Parameters

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Live_LiveHubFilter_InvokeMethodAsync_Microsoft_AspNetCore_SignalR_HubInvocationContext_System_Func_Microsoft_AspNetCore_SignalR_HubInvocationContext_System_Threading_Tasks_ValueTask_System_Object___"></a> InvokeMethodAsync\(HubInvocationContext, Func<HubInvocationContext, ValueTask<object?\>\>\)

Allows handling of all Hub method invocations.

```csharp
public ValueTask<object?> InvokeMethodAsync(HubInvocationContext invocationContext, Func<HubInvocationContext, ValueTask<object?>> next)
```

#### Parameters

`invocationContext` [HubInvocationContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr.hubinvocationcontext)

The context for the method invocation that holds all the important information about the invoke.

`next` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[HubInvocationContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr.hubinvocationcontext), [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask\-1)<[object](https://learn.microsoft.com/dotnet/api/system.object)?\>\>

The next filter to run, and for the final one, the Hub invocation.

#### Returns

 [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask\-1)<[object](https://learn.microsoft.com/dotnet/api/system.object)?\>

Returns the result of the Hub method invoke.

### <a id="DndMcpAICsharpFun_Features_Live_LiveHubFilter_OnConnectedAsync_Microsoft_AspNetCore_SignalR_HubLifetimeContext_System_Func_Microsoft_AspNetCore_SignalR_HubLifetimeContext_System_Threading_Tasks_Task__"></a> OnConnectedAsync\(HubLifetimeContext, Func<HubLifetimeContext, Task\>\)

Allows handling of the `OnConnectedAsync` method.

```csharp
public Task OnConnectedAsync(HubLifetimeContext context, Func<HubLifetimeContext, Task> next)
```

#### Parameters

`context` [HubLifetimeContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr.hublifetimecontext)

The context for OnConnectedAsync.

`next` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[HubLifetimeContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr.hublifetimecontext), [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)\>

The next filter to run, and for the final one, the Hub invocation.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

