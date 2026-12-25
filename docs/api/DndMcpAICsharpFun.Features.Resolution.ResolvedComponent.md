# <a id="DndMcpAICsharpFun_Features_Resolution_ResolvedComponent"></a> Class ResolvedComponent

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

A resolved sub-value for one dimension of a character feature, including its provenance citation.

```csharp
public sealed record ResolvedComponent : IEquatable<ResolvedComponent>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ResolvedComponent](DndMcpAICsharpFun.Features.Resolution.ResolvedComponent.md)

#### Implements

[IEquatable<ResolvedComponent\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Resolution_ResolvedComponent__ctor_System_String_System_String_DndMcpAICsharpFun_Domain_Entities_ProvenanceRef_"></a> ResolvedComponent\(string, string, ProvenanceRef?\)

A resolved sub-value for one dimension of a character feature, including its provenance citation.

```csharp
public ResolvedComponent(string Label, string Value, ProvenanceRef? Provenance)
```

#### Parameters

`Label` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Value` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Provenance` [ProvenanceRef](DndMcpAICsharpFun.Domain.Entities.ProvenanceRef.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Resolution_ResolvedComponent_Label"></a> Label

```csharp
public string Label { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Resolution_ResolvedComponent_Provenance"></a> Provenance

```csharp
public ProvenanceRef? Provenance { get; init; }
```

#### Property Value

 [ProvenanceRef](DndMcpAICsharpFun.Domain.Entities.ProvenanceRef.md)?

### <a id="DndMcpAICsharpFun_Features_Resolution_ResolvedComponent_Value"></a> Value

```csharp
public string Value { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

