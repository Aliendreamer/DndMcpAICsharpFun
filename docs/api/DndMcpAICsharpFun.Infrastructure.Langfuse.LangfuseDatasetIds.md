# <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseDatasetIds"></a> Class LangfuseDatasetIds

Namespace: [DndMcpAICsharpFun.Infrastructure.Langfuse](DndMcpAICsharpFun.Infrastructure.Langfuse.md)  
Assembly: DndMcpAICsharpFun.dll  

Langfuse's id for a dataset name, cached. When the lookup finds nothing or fails, the name stands in for the id
(cached briefly), so an experiment is still recorded and the turn is never slowed or broken by Langfuse.

```csharp
public sealed class LangfuseDatasetIds
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LangfuseDatasetIds](DndMcpAICsharpFun.Infrastructure.Langfuse.LangfuseDatasetIds.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseDatasetIds__ctor_DndMcpAICsharpFun_Infrastructure_Langfuse_ILangfuseApi_ZiggyCreatures_Caching_Fusion_IFusionCacheProvider_"></a> LangfuseDatasetIds\(ILangfuseApi, IFusionCacheProvider\)

Langfuse's id for a dataset name, cached. When the lookup finds nothing or fails, the name stands in for the id
(cached briefly), so an experiment is still recorded and the turn is never slowed or broken by Langfuse.

```csharp
public LangfuseDatasetIds(ILangfuseApi api, IFusionCacheProvider caches)
```

#### Parameters

`api` [ILangfuseApi](DndMcpAICsharpFun.Infrastructure.Langfuse.ILangfuseApi.md)

`caches` IFusionCacheProvider

## Fields

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseDatasetIds_CacheName"></a> CacheName

```csharp
public const string CacheName = "langfuse-datasets"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseDatasetIds_ResolveAsync_System_String_System_Threading_CancellationToken_"></a> ResolveAsync\(string, CancellationToken\)

```csharp
public Task<string> ResolveAsync(string datasetName, CancellationToken ct)
```

#### Parameters

`datasetName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

