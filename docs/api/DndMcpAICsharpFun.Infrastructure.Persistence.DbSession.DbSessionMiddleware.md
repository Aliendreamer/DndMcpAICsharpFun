# <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionMiddleware"></a> Class DbSessionMiddleware

Namespace: [DndMcpAICsharpFun.Infrastructure.Persistence.DbSession](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.md)  
Assembly: DndMcpAICsharpFun.dll  

Runs the rest of the request as the caller: a personal-key MCP user, or the signed-in cookie user.

```csharp
public sealed class DbSessionMiddleware
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DbSessionMiddleware](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionMiddleware.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionMiddleware__ctor_Microsoft_AspNetCore_Http_RequestDelegate_"></a> DbSessionMiddleware\(RequestDelegate\)

Runs the rest of the request as the caller: a personal-key MCP user, or the signed-in cookie user.

```csharp
public DbSessionMiddleware(RequestDelegate next)
```

#### Parameters

`next` [RequestDelegate](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.requestdelegate)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionMiddleware_InvokeAsync_Microsoft_AspNetCore_Http_HttpContext_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_DndMcpAICsharpFun_Features_Mcp_IMcpCaller_"></a> InvokeAsync\(HttpContext, DbSessionContext, IMcpCaller\)

```csharp
public Task InvokeAsync(HttpContext ctx, DbSessionContext session, IMcpCaller caller)
```

#### Parameters

`ctx` [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext)

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

`caller` [IMcpCaller](DndMcpAICsharpFun.Features.Mcp.IMcpCaller.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

