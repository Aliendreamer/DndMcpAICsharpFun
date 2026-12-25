# <a id="DndMcpAICsharpFun_Features_Search_SearchWebTool"></a> Class SearchWebTool

Namespace: [DndMcpAICsharpFun.Features.Search](DndMcpAICsharpFun.Features.Search.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
[McpServerToolType]
public sealed class SearchWebTool
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SearchWebTool](DndMcpAICsharpFun.Features.Search.SearchWebTool.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Search_SearchWebTool__ctor_DndMcpAICsharpFun_Features_Search_SearXNGClient_"></a> SearchWebTool\(SearXNGClient\)

```csharp
public SearchWebTool(SearXNGClient searxng)
```

#### Parameters

`searxng` [SearXNGClient](DndMcpAICsharpFun.Features.Search.SearXNGClient.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Search_SearchWebTool_search_web_System_String_System_Threading_CancellationToken_"></a> search\_web\(string, CancellationToken\)

```csharp
[McpServerTool]
public Task<string> search_web(string query, CancellationToken ct = default)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

