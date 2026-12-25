# <a id="DndMcpAICsharpFun_Infrastructure_Ollama_OllamaModels"></a> Class OllamaModels

Namespace: [DndMcpAICsharpFun.Infrastructure.Ollama](DndMcpAICsharpFun.Infrastructure.Ollama.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class OllamaModels : IOllamaModels
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OllamaModels](DndMcpAICsharpFun.Infrastructure.Ollama.OllamaModels.md)

#### Implements

[IOllamaModels](DndMcpAICsharpFun.Infrastructure.Ollama.IOllamaModels.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Infrastructure_Ollama_OllamaModels__ctor_System_Net_Http_IHttpClientFactory_System_TimeProvider_"></a> OllamaModels\(IHttpClientFactory, TimeProvider\)

```csharp
public OllamaModels(IHttpClientFactory clients, TimeProvider time)
```

#### Parameters

`clients` [IHttpClientFactory](https://learn.microsoft.com/dotnet/api/system.net.http.ihttpclientfactory)

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

## Fields

### <a id="DndMcpAICsharpFun_Infrastructure_Ollama_OllamaModels_ClientName"></a> ClientName

The HTTP client for this class only; it does not wait for the turn.

```csharp
public const string ClientName = "gpu-turn"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Ollama_OllamaModels_UnloadAllAsync_System_Threading_CancellationToken_"></a> UnloadAllAsync\(CancellationToken\)

Returns when Ollama has no model loaded. <code class="paramref">ct</code> bounds the wait.

```csharp
public Task UnloadAllAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

