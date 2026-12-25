# <a id="DndMcpAICsharpFun_Features_Auth_KeycloakBackchannelHandler"></a> Class KeycloakBackchannelHandler

Namespace: [DndMcpAICsharpFun.Features.Auth](DndMcpAICsharpFun.Features.Auth.md)  
Assembly: DndMcpAICsharpFun.dll  

Sends the app's server-to-server Keycloak calls (discovery, JWKS, token) to the internal
<code>Keycloak:BackchannelUrl</code> while Keycloak advertises its public origin. A request whose scheme, host and port
equal the public origin is re-addressed to the backchannel origin (path and query kept, Host header set to the
backchannel authority); every other request passes through untouched.

```csharp
public sealed class KeycloakBackchannelHandler : DelegatingHandler, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) ← 
[DelegatingHandler](https://learn.microsoft.com/dotnet/api/system.net.http.delegatinghandler) ← 
[KeycloakBackchannelHandler](DndMcpAICsharpFun.Features.Auth.KeycloakBackchannelHandler.md)

#### Implements

[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

#### Inherited Members

[DelegatingHandler.InnerHandler](https://learn.microsoft.com/dotnet/api/system.net.http.delegatinghandler.innerhandler), 
[HttpMessageHandler.Dispose\(\)](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler.dispose\#system\-net\-http\-httpmessagehandler\-dispose), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakBackchannelHandler__ctor_System_Uri_System_Uri_"></a> KeycloakBackchannelHandler\(Uri, Uri\)

Sends the app's server-to-server Keycloak calls (discovery, JWKS, token) to the internal
<code>Keycloak:BackchannelUrl</code> while Keycloak advertises its public origin. A request whose scheme, host and port
equal the public origin is re-addressed to the backchannel origin (path and query kept, Host header set to the
backchannel authority); every other request passes through untouched.

```csharp
public KeycloakBackchannelHandler(Uri publicOrigin, Uri backchannelOrigin)
```

#### Parameters

`publicOrigin` [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

`backchannelOrigin` [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakBackchannelHandler_BackchannelUrlError_System_String_"></a> BackchannelUrlError\(string?\)

```csharp
public static string BackchannelUrlError(string? value)
```

#### Parameters

`value` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakBackchannelHandler_CreateOrNull_DndMcpAICsharpFun_Features_Auth_KeycloakOptions_"></a> CreateOrNull\(KeycloakOptions\)

Null when `BackchannelUrl` is unset or blank (no rewrite), else the rewriting handler.

```csharp
public static HttpMessageHandler? CreateOrNull(KeycloakOptions o)
```

#### Parameters

`o` [KeycloakOptions](DndMcpAICsharpFun.Features.Auth.KeycloakOptions.md)

#### Returns

 [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler)?

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakBackchannelHandler_IsValid_System_String_"></a> IsValid\(string?\)

True for null or blank (no backchannel), or an absolute http(s) origin with path <code>/</code>.

```csharp
public static bool IsValid(string? backchannelUrl)
```

#### Parameters

`backchannelUrl` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakBackchannelHandler_SendAsync_System_Net_Http_HttpRequestMessage_System_Threading_CancellationToken_"></a> SendAsync\(HttpRequestMessage, CancellationToken\)

Sends an HTTP request to the inner handler to send to the server as an asynchronous operation.

```csharp
protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
```

#### Parameters

`request` [HttpRequestMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httprequestmessage)

The HTTP request message to send to the server.

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

A cancellation token to cancel operation.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HttpResponseMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httpresponsemessage)\>

The task object representing the asynchronous operation.

#### Exceptions

 [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The <code class="paramref">request</code> was <a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null">null</a>.

 [OperationCanceledException](https://learn.microsoft.com/dotnet/api/system.operationcanceledexception)

The cancellation token was canceled. This exception is stored into the returned task.

