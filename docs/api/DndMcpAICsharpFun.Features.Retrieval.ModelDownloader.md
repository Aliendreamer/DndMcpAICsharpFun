# <a id="DndMcpAICsharpFun_Features_Retrieval_ModelDownloader"></a> Class ModelDownloader

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class ModelDownloader
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ModelDownloader](DndMcpAICsharpFun.Features.Retrieval.ModelDownloader.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_ModelDownloader_EnsureModelAsync_DndMcpAICsharpFun_Features_Retrieval_RerankerOptions_System_Net_Http_HttpClient_Microsoft_Extensions_Logging_ILogger_System_Threading_CancellationToken_"></a> EnsureModelAsync\(RerankerOptions, HttpClient, ILogger, CancellationToken\)

```csharp
public static Task<bool> EnsureModelAsync(RerankerOptions opts, HttpClient client, ILogger logger, CancellationToken ct)
```

#### Parameters

`opts` [RerankerOptions](DndMcpAICsharpFun.Features.Retrieval.RerankerOptions.md)

`client` [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

