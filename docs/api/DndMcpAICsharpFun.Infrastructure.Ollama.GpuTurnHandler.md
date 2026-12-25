# <a id="DndMcpAICsharpFun_Infrastructure_Ollama_GpuTurnHandler"></a> Class GpuTurnHandler

Namespace: [DndMcpAICsharpFun.Infrastructure.Ollama](DndMcpAICsharpFun.Infrastructure.Ollama.md)  
Assembly: DndMcpAICsharpFun.dll  

Makes a request that loads a model wait for its turn on the graphics card. Register it before the resilience
handler, so the wait is outside the retry, the breaker and the per-try timeout.

```csharp
public sealed class GpuTurnHandler : DelegatingHandler, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler) ← 
[DelegatingHandler](https://learn.microsoft.com/dotnet/api/system.net.http.delegatinghandler) ← 
[GpuTurnHandler](DndMcpAICsharpFun.Infrastructure.Ollama.GpuTurnHandler.md)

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

### <a id="DndMcpAICsharpFun_Infrastructure_Ollama_GpuTurnHandler__ctor_DndMcpAICsharpFun_Infrastructure_Ollama_GpuTurn_"></a> GpuTurnHandler\(GpuTurn\)

Makes a request that loads a model wait for its turn on the graphics card. Register it before the resilience
handler, so the wait is outside the retry, the breaker and the per-try timeout.

```csharp
public GpuTurnHandler(GpuTurn turn)
```

#### Parameters

`turn` [GpuTurn](DndMcpAICsharpFun.Infrastructure.Ollama.GpuTurn.md)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Ollama_GpuTurnHandler_SendAsync_System_Net_Http_HttpRequestMessage_System_Threading_CancellationToken_"></a> SendAsync\(HttpRequestMessage, CancellationToken\)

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

