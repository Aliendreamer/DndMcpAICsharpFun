# <a id="DndMcpAICsharpFun_Infrastructure_Http_ErrorBodyLoggingHandler"></a> Class ErrorBodyLoggingHandler

Namespace: [DndMcpAICsharpFun.Infrastructure.Http](DndMcpAICsharpFun.Infrastructure.Http.md)  
Assembly: DndMcpAICsharpFun.dll  

Logs the body of a failed response before the client throws without it: Ollama names the cause there
({"error":"tool 'search_entities' not found"}) and the exception only says "500 (Internal Server Error)".
The body is put back, so the caller reads the same response.

```csharp
public sealed class ErrorBodyLoggingHandler : DelegatingHandler, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) ← 
[DelegatingHandler](https://learn.microsoft.com/dotnet/api/system.net.http.delegatinghandler) ← 
[ErrorBodyLoggingHandler](DndMcpAICsharpFun.Infrastructure.Http.ErrorBodyLoggingHandler.md)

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

### <a id="DndMcpAICsharpFun_Infrastructure_Http_ErrorBodyLoggingHandler__ctor_Microsoft_Extensions_Logging_ILogger_System_Net_Http_HttpMessageHandler_"></a> ErrorBodyLoggingHandler\(ILogger, HttpMessageHandler?\)

Standalone use: pass the handler to wrap. Leave it out when the HttpClientFactory chains the handler.

```csharp
public ErrorBodyLoggingHandler(ILogger logger, HttpMessageHandler? inner = null)
```

#### Parameters

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)

`inner` [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler)?

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Http_ErrorBodyLoggingHandler_SendAsync_System_Net_Http_HttpRequestMessage_System_Threading_CancellationToken_"></a> SendAsync\(HttpRequestMessage, CancellationToken\)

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

