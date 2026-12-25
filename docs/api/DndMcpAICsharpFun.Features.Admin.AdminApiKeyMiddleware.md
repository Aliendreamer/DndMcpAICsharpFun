# <a id="DndMcpAICsharpFun_Features_Admin_AdminApiKeyMiddleware"></a> Class AdminApiKeyMiddleware

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class AdminApiKeyMiddleware
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AdminApiKeyMiddleware](DndMcpAICsharpFun.Features.Admin.AdminApiKeyMiddleware.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_AdminApiKeyMiddleware__ctor_Microsoft_AspNetCore_Http_RequestDelegate_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Admin_AdminOptions__System_TimeProvider_Microsoft_Extensions_Configuration_IConfiguration_"></a> AdminApiKeyMiddleware\(RequestDelegate, IOptions<AdminOptions\>, TimeProvider, IConfiguration?\)

```csharp
public AdminApiKeyMiddleware(RequestDelegate next, IOptions<AdminOptions> options, TimeProvider time, IConfiguration? config = null)
```

#### Parameters

`next` [RequestDelegate](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.requestdelegate)

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[AdminOptions](DndMcpAICsharpFun.Features.Admin.AdminOptions.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`config` [IConfiguration](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.iconfiguration)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_AdminApiKeyMiddleware_InvokeAsync_Microsoft_AspNetCore_Http_HttpContext_"></a> InvokeAsync\(HttpContext\)

```csharp
public Task InvokeAsync(HttpContext context)
```

#### Parameters

`context` [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

