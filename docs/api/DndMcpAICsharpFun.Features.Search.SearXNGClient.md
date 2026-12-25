# <a id="DndMcpAICsharpFun_Features_Search_SearXNGClient"></a> Class SearXNGClient

Namespace: [DndMcpAICsharpFun.Features.Search](DndMcpAICsharpFun.Features.Search.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class SearXNGClient
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SearXNGClient](DndMcpAICsharpFun.Features.Search.SearXNGClient.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Search_SearXNGClient__ctor_System_Net_Http_HttpClient_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Search_SearXNGOptions__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Search_SearXNGClient__"></a> SearXNGClient\(HttpClient, IOptions<SearXNGOptions\>, ILogger<SearXNGClient\>\)

```csharp
public SearXNGClient(HttpClient httpClient, IOptions<SearXNGOptions> options, ILogger<SearXNGClient> logger)
```

#### Parameters

`httpClient` [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient)

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[SearXNGOptions](DndMcpAICsharpFun.Features.Search.SearXNGOptions.md)\>

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[SearXNGClient](DndMcpAICsharpFun.Features.Search.SearXNGClient.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Search_SearXNGClient_SearchAsync_System_String_System_Threading_CancellationToken_System_String_"></a> SearchAsync\(string, CancellationToken, string?\)

```csharp
public Task<IReadOnlyList<SearXNGResult>> SearchAsync(string query, CancellationToken ct, string? engines = null)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`engines` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SearXNGResult](DndMcpAICsharpFun.Features.Search.SearXNGResult.md)\>\>

