# <a id="DndMcpAICsharpFun_Features_Auth_FailedKeyBudget"></a> Class FailedKeyBudget

Namespace: [DndMcpAICsharpFun.Features.Auth](DndMcpAICsharpFun.Features.Auth.md)  
Assembly: DndMcpAICsharpFun.dll  

How many wrong keys one address may send in a minute. An attempt is reserved before the key is looked at, so
parallel guesses cannot pass the limit, and given back when the key is right, so good requests cost nothing.
Keyed on the connection's address only, never on a header. One instance per guarded surface.

```csharp
public sealed class FailedKeyBudget
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FailedKeyBudget](DndMcpAICsharpFun.Features.Auth.FailedKeyBudget.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_FailedKeyBudget__ctor_Microsoft_Extensions_Configuration_IConfiguration_System_TimeProvider_"></a> FailedKeyBudget\(IConfiguration?, TimeProvider\)

How many wrong keys one address may send in a minute. An attempt is reserved before the key is looked at, so
parallel guesses cannot pass the limit, and given back when the key is right, so good requests cost nothing.
Keyed on the connection's address only, never on a header. One instance per guarded surface.

```csharp
public FailedKeyBudget(IConfiguration? config, TimeProvider time)
```

#### Parameters

`config` [IConfiguration](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.iconfiguration)?

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_FailedKeyBudget_TryReserve_Microsoft_AspNetCore_Http_HttpContext_"></a> TryReserve\(HttpContext\)

Null when the address has no attempts left. Otherwise the action that gives the attempt back: call it once,
only when the key is right. An attempt never given back counts as failed.

```csharp
public Action? TryReserve(HttpContext context)
```

#### Parameters

`context` [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext)

#### Returns

 [Action](https://learn.microsoft.com/dotnet/api/system.action)?

