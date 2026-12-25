# <a id="DndMcpAICsharpFun_Features_Mcp_McpAuthMiddleware"></a> Class McpAuthMiddleware

Namespace: [DndMcpAICsharpFun.Features.Mcp](DndMcpAICsharpFun.Features.Mcp.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class McpAuthMiddleware
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[McpAuthMiddleware](DndMcpAICsharpFun.Features.Mcp.McpAuthMiddleware.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Mcp_McpAuthMiddleware__ctor_Microsoft_AspNetCore_Http_RequestDelegate_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Mcp_McpOptions__DndMcpAICsharpFun_Features_Mcp_McpApiKeyRepository_System_TimeProvider_DndMcpAICsharpFun_Features_Auth_UserStatusCache_Microsoft_Extensions_Configuration_IConfiguration_"></a> McpAuthMiddleware\(RequestDelegate, IOptions<McpOptions\>, McpApiKeyRepository, TimeProvider, UserStatusCache, IConfiguration?\)

```csharp
public McpAuthMiddleware(RequestDelegate next, IOptions<McpOptions> options, McpApiKeyRepository keys, TimeProvider time, UserStatusCache status, IConfiguration? config = null)
```

#### Parameters

`next` [RequestDelegate](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.requestdelegate)

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[McpOptions](DndMcpAICsharpFun.Features.Mcp.McpOptions.md)\>

`keys` [McpApiKeyRepository](DndMcpAICsharpFun.Features.Mcp.McpApiKeyRepository.md)

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`status` [UserStatusCache](DndMcpAICsharpFun.Features.Auth.UserStatusCache.md)

`config` [IConfiguration](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.iconfiguration)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Mcp_McpAuthMiddleware_InvokeAsync_Microsoft_AspNetCore_Http_HttpContext_"></a> InvokeAsync\(HttpContext\)

```csharp
public Task InvokeAsync(HttpContext ctx)
```

#### Parameters

`ctx` [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

