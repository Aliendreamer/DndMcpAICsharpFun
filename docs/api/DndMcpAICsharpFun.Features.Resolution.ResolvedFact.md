# <a id="DndMcpAICsharpFun_Features_Resolution_ResolvedFact"></a> Class ResolvedFact

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

The fully resolved value for a character feature, with all contributing components and a
confidence indicator ("ok" or "needsReview").

```csharp
public sealed record ResolvedFact : IEquatable<ResolvedFact>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ResolvedFact](DndMcpAICsharpFun.Features.Resolution.ResolvedFact.md)

#### Implements

[IEquatable<ResolvedFact\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Resolution_ResolvedFact__ctor_System_String_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Resolution_ResolvedComponent__System_String_"></a> ResolvedFact\(string, string, IReadOnlyList<ResolvedComponent\>, string\)

The fully resolved value for a character feature, with all contributing components and a
confidence indicator ("ok" or "needsReview").

```csharp
public ResolvedFact(string Feature, string Value, IReadOnlyList<ResolvedComponent> Components, string Confidence)
```

#### Parameters

`Feature` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Value` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Components` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ResolvedComponent](DndMcpAICsharpFun.Features.Resolution.ResolvedComponent.md)\>

`Confidence` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Resolution_ResolvedFact_Components"></a> Components

```csharp
public IReadOnlyList<ResolvedComponent> Components { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ResolvedComponent](DndMcpAICsharpFun.Features.Resolution.ResolvedComponent.md)\>

### <a id="DndMcpAICsharpFun_Features_Resolution_ResolvedFact_Confidence"></a> Confidence

```csharp
public string Confidence { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Resolution_ResolvedFact_Feature"></a> Feature

```csharp
public string Feature { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Resolution_ResolvedFact_Value"></a> Value

```csharp
public string Value { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

