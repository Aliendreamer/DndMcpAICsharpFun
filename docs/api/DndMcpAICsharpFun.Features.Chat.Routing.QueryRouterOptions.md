# <a id="DndMcpAICsharpFun_Features_Chat_Routing_QueryRouterOptions"></a> Class QueryRouterOptions

Namespace: [DndMcpAICsharpFun.Features.Chat.Routing](DndMcpAICsharpFun.Features.Chat.Routing.md)  
Assembly: DndMcpAICsharpFun.dll  

Options for the chat query router (bound from the "ChatQueryRouter" config section; appsettings
are git-crypt-masked, so live overrides come via <code>ChatQueryRouter__*</code> env). Code defaults
are the source of truth.

```csharp
public sealed class QueryRouterOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QueryRouterOptions](DndMcpAICsharpFun.Features.Chat.Routing.QueryRouterOptions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_QueryRouterOptions_AlwaysSafeToolNames"></a> AlwaysSafeToolNames

Tools always offered, in every narrowed set, so the model is never stranded: the fused
search, the entity lookups and the calculator the persona names for any question. A hidden tool
the persona names is called anyway, and Ollama drops that call, leaving an empty reply.

```csharp
public string[] AlwaysSafeToolNames { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_QueryRouterOptions_Enabled"></a> Enabled

Master toggle. When false the router is a no-op (full tool set, pre-router behavior).

```csharp
public bool Enabled { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_QueryRouterOptions_Exemplars"></a> Exemplars

Per-group seed phrases; embedded once into centroids for the backstop classifier.
Editable to tune routing without a code change.

```csharp
public Dictionary<string, string[]> Exemplars { get; init; }
```

#### Property Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]\>

### <a id="DndMcpAICsharpFun_Features_Chat_Routing_QueryRouterOptions_Threshold"></a> Threshold

Minimum classifier confidence to narrow the tool set. Below this → offer all tools.
Deterministic signal hits report confidence 1.0 and always clear this bar; the threshold
governs only the embedding backstop.

```csharp
public double Threshold { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

