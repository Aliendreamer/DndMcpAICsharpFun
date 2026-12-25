# <a id="DndMcpAICsharpFun_Features_Live_LiveHubGuardMiddleware"></a> Class LiveHubGuardMiddleware

Namespace: [DndMcpAICsharpFun.Features.Live](DndMcpAICsharpFun.Features.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Guards <code>/hubs</code>: 401 when not signed in, and 403 when the <code>Origin</code> is not the app's own address
(the cookie is SameSite=Lax; this closes cross-site connections as well).

```csharp
public sealed class LiveHubGuardMiddleware
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LiveHubGuardMiddleware](DndMcpAICsharpFun.Features.Live.LiveHubGuardMiddleware.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Live_LiveHubGuardMiddleware__ctor_Microsoft_AspNetCore_Http_RequestDelegate_"></a> LiveHubGuardMiddleware\(RequestDelegate\)

Guards <code>/hubs</code>: 401 when not signed in, and 403 when the <code>Origin</code> is not the app's own address
(the cookie is SameSite=Lax; this closes cross-site connections as well).

```csharp
public LiveHubGuardMiddleware(RequestDelegate next)
```

#### Parameters

`next` [RequestDelegate](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.requestdelegate)

## Methods

### <a id="DndMcpAICsharpFun_Features_Live_LiveHubGuardMiddleware_InvokeAsync_Microsoft_AspNetCore_Http_HttpContext_"></a> InvokeAsync\(HttpContext\)

```csharp
public Task InvokeAsync(HttpContext ctx)
```

#### Parameters

`ctx` [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

