# <a id="DndMcpAICsharpFun_Features_Maps_Generation_ComfyUiClient"></a> Class ComfyUiClient

Namespace: [DndMcpAICsharpFun.Features.Maps.Generation](DndMcpAICsharpFun.Features.Maps.Generation.md)  
Assembly: DndMcpAICsharpFun.dll  

The image server's API. Its answers can hold the description, so none of them is logged or put into an exception.
Every call is bounded by its token only.

```csharp
public sealed class ComfyUiClient
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ComfyUiClient](DndMcpAICsharpFun.Features.Maps.Generation.ComfyUiClient.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_ComfyUiClient__ctor_System_Net_Http_IHttpClientFactory_System_TimeProvider_"></a> ComfyUiClient\(IHttpClientFactory, TimeProvider\)

The image server's API. Its answers can hold the description, so none of them is logged or put into an exception.
Every call is bounded by its token only.

```csharp
public ComfyUiClient(IHttpClientFactory clients, TimeProvider time)
```

#### Parameters

`clients` [IHttpClientFactory](https://learn.microsoft.com/dotnet/api/system.net.http.ihttpclientfactory)

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

## Fields

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_ComfyUiClient_ClientName"></a> ClientName

```csharp
public const string ClientName = "comfyui"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_ComfyUiClient_ForgetAsync_System_String_System_Threading_CancellationToken_"></a> ForgetAsync\(string, CancellationToken\)

Removes the drawing, and with it the description, from the server's history.

```csharp
public Task ForgetAsync(string promptId, CancellationToken ct)
```

#### Parameters

`promptId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_ComfyUiClient_FreeAsync_System_Int64_System_Threading_CancellationToken_"></a> FreeAsync\(long, CancellationToken\)

Tells the server to unload its models and waits, for 10 seconds at most, until the card has about as much free
memory as <code class="paramref">freeBefore</code>. The server only notes the request and answers at once.

```csharp
public Task<bool> FreeAsync(long freeBefore, CancellationToken ct)
```

#### Parameters

`freeBefore` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

False when the memory did not come back in time.

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_ComfyUiClient_FreeMemoryAsync_System_Threading_CancellationToken_"></a> FreeMemoryAsync\(CancellationToken\)

```csharp
public Task<long> FreeMemoryAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_ComfyUiClient_IsUpAsync_System_Threading_CancellationToken_"></a> IsUpAsync\(CancellationToken\)

```csharp
public Task<bool> IsUpAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_ComfyUiClient_QueueAsync_System_String_System_String_System_Int64_System_Int32_System_Int32_System_Threading_CancellationToken_"></a> QueueAsync\(string, string, long, int, int, CancellationToken\)

Queues one drawing under <code class="paramref">promptId</code>, so that it can be taken back even unanswered.

```csharp
public Task<string> QueueAsync(string promptId, string text, long seed, int width, int height, CancellationToken ct)
```

#### Parameters

`promptId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`seed` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`width` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`height` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

The id the server gave it.

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_ComfyUiClient_ReadAsync_DndMcpAICsharpFun_Features_Maps_Generation_ComfyImage_System_Threading_CancellationToken_"></a> ReadAsync\(ComfyImage, CancellationToken\)

The picture's bytes; more than an upload may have is refused.

```csharp
public Task<byte[]> ReadAsync(ComfyImage image, CancellationToken ct)
```

#### Parameters

`image` [ComfyImage](DndMcpAICsharpFun.Features.Maps.Generation.ComfyImage.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\]\>

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_ComfyUiClient_StopAsync_System_String_System_Threading_CancellationToken_"></a> StopAsync\(string, CancellationToken\)

Takes a drawing back, whether it waits or runs.

```csharp
public Task StopAsync(string promptId, CancellationToken ct)
```

#### Parameters

`promptId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_ComfyUiClient_WaitAsync_System_String_System_Threading_CancellationToken_"></a> WaitAsync\(string, CancellationToken\)

Waits until the drawing has ended.

```csharp
public Task<ComfyImage?> WaitAsync(string promptId, CancellationToken ct)
```

#### Parameters

`promptId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ComfyImage](DndMcpAICsharpFun.Features.Maps.Generation.ComfyImage.md)?\>

The picture, or null when the server says the drawing failed.

