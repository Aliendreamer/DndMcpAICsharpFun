# <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalCell"></a> Class CanonicalCell

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

One table cell: a value plus optional provenance.

```csharp
public sealed record CanonicalCell : IEquatable<CanonicalCell>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalCell](DndMcpAICsharpFun.Domain.Entities.CanonicalCell.md)

#### Implements

[IEquatable<CanonicalCell\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalCell__ctor_System_String_DndMcpAICsharpFun_Domain_Entities_ProvenanceRef_"></a> CanonicalCell\(string, ProvenanceRef?\)

One table cell: a value plus optional provenance.

```csharp
public CanonicalCell(string Value, ProvenanceRef? Provenance)
```

#### Parameters

`Value` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Provenance` [ProvenanceRef](DndMcpAICsharpFun.Domain.Entities.ProvenanceRef.md)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalCell_Provenance"></a> Provenance

```csharp
public ProvenanceRef? Provenance { get; init; }
```

#### Property Value

 [ProvenanceRef](DndMcpAICsharpFun.Domain.Entities.ProvenanceRef.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalCell_Value"></a> Value

```csharp
public string Value { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

