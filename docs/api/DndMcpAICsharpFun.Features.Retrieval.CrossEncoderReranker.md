# <a id="DndMcpAICsharpFun_Features_Retrieval_CrossEncoderReranker"></a> Class CrossEncoderReranker

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class CrossEncoderReranker : IReranker, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CrossEncoderReranker](DndMcpAICsharpFun.Features.Retrieval.CrossEncoderReranker.md)

#### Implements

[IReranker](DndMcpAICsharpFun.Features.Retrieval.IReranker.md), 
[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_CrossEncoderReranker__ctor_DndMcpAICsharpFun_Features_Retrieval_RerankerOptions_System_Net_Http_IHttpClientFactory_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Retrieval_CrossEncoderReranker__"></a> CrossEncoderReranker\(RerankerOptions, IHttpClientFactory, ILogger<CrossEncoderReranker\>\)

```csharp
public CrossEncoderReranker(RerankerOptions opts, IHttpClientFactory httpClientFactory, ILogger<CrossEncoderReranker> logger)
```

#### Parameters

`opts` [RerankerOptions](DndMcpAICsharpFun.Features.Retrieval.RerankerOptions.md)

`httpClientFactory` [IHttpClientFactory](https://learn.microsoft.com/dotnet/api/system.net.http.ihttpclientfactory)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[CrossEncoderReranker](DndMcpAICsharpFun.Features.Retrieval.CrossEncoderReranker.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_CrossEncoderReranker_Enabled"></a> Enabled

```csharp
public bool Enabled { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_CrossEncoderReranker_Dispose"></a> Dispose\(\)

Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.

```csharp
public void Dispose()
```

### <a id="DndMcpAICsharpFun_Features_Retrieval_CrossEncoderReranker_InitializeAsync_System_Threading_CancellationToken_"></a> InitializeAsync\(CancellationToken\)

```csharp
public Task InitializeAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Retrieval_CrossEncoderReranker_RerankAsync_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_Threading_CancellationToken_"></a> RerankAsync\(string, IReadOnlyList<string\>, CancellationToken\)

```csharp
public Task<float[]> RerankAsync(string query, IReadOnlyList<string> passages, CancellationToken ct)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

`passages` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[float](https://learn.microsoft.com/dotnet/api/system.single)\[\]\>

