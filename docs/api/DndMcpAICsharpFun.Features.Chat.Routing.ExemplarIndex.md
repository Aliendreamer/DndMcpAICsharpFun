# <a id="DndMcpAICsharpFun_Features_Chat_Routing_ExemplarIndex"></a> Class ExemplarIndex

Namespace: [DndMcpAICsharpFun.Features.Chat.Routing](DndMcpAICsharpFun.Features.Chat.Routing.md)  
Assembly: DndMcpAICsharpFun.dll  

The embedding backstop for the query router: per-group exemplar centroids (mean of the group's
seed-phrase vectors, L2-normalized), computed once on first use and cached. Classify returns the
argmax-cosine group and that cosine as confidence. Registered as a singleton so the exemplars are
embedded exactly once for the process.

```csharp
public sealed class ExemplarIndex : IExemplarIndex
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ExemplarIndex](DndMcpAICsharpFun.Features.Chat.Routing.ExemplarIndex.md)

#### Implements

[IExemplarIndex](DndMcpAICsharpFun.Features.Chat.Routing.IExemplarIndex.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_ExemplarIndex__ctor_Microsoft_Extensions_DependencyInjection_IServiceScopeFactory_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Chat_Routing_QueryRouterOptions__"></a> ExemplarIndex\(IServiceScopeFactory, IOptions<QueryRouterOptions\>\)

The embedding backstop for the query router: per-group exemplar centroids (mean of the group's
seed-phrase vectors, L2-normalized), computed once on first use and cached. Classify returns the
argmax-cosine group and that cosine as confidence. Registered as a singleton so the exemplars are
embedded exactly once for the process.

```csharp
public ExemplarIndex(IServiceScopeFactory scopeFactory, IOptions<QueryRouterOptions> options)
```

#### Parameters

`scopeFactory` [IServiceScopeFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory)

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[QueryRouterOptions](DndMcpAICsharpFun.Features.Chat.Routing.QueryRouterOptions.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_ExemplarIndex_ClassifyAsync_System_Single___System_Threading_CancellationToken_"></a> ClassifyAsync\(float\[\], CancellationToken\)

```csharp
public Task<(string? Group, double Confidence)> ClassifyAsync(float[] queryVector, CancellationToken ct)
```

#### Parameters

`queryVector` [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<\([string](https://learn.microsoft.com/dotnet/api/system.string)? [Group](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.double\-.group), [double](https://learn.microsoft.com/dotnet/api/system.double) [Confidence](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.double\-.confidence)\)\>

