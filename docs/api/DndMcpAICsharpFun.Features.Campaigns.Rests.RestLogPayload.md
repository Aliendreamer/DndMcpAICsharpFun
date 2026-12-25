# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLogPayload"></a> Class RestLogPayload

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

The payload of a <code>Rest</code> log entry. The database's <code>app_rest_log_add</code> knows its property names.

```csharp
public sealed record RestLogPayload : IEquatable<RestLogPayload>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RestLogPayload](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLogPayload.md)

#### Implements

[IEquatable<RestLogPayload\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLogPayload__ctor_DndMcpAICsharpFun_Features_Campaigns_Rests_RestKind_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_Rests_RestLogHero__"></a> RestLogPayload\(RestKind, IReadOnlyList<RestLogHero\>\)

The payload of a <code>Rest</code> log entry. The database's <code>app_rest_log_add</code> knows its property names.

```csharp
public RestLogPayload(RestKind Kind, IReadOnlyList<RestLogHero> Heroes)
```

#### Parameters

`Kind` [RestKind](DndMcpAICsharpFun.Features.Campaigns.Rests.RestKind.md)

`Heroes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RestLogHero](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLogHero.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLogPayload_Heroes"></a> Heroes

```csharp
public IReadOnlyList<RestLogHero> Heroes { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RestLogHero](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLogHero.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLogPayload_Kind"></a> Kind

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<RestKind>))]
public RestKind Kind { get; init; }
```

#### Property Value

 [RestKind](DndMcpAICsharpFun.Features.Campaigns.Rests.RestKind.md)

