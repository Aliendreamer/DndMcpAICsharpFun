# <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalChoiceOption"></a> Class CanonicalChoiceOption

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

One option of a choice-set, pointing at a row of a table.

```csharp
public sealed record CanonicalChoiceOption : IEquatable<CanonicalChoiceOption>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalChoiceOption](DndMcpAICsharpFun.Domain.Entities.CanonicalChoiceOption.md)

#### Implements

[IEquatable<CanonicalChoiceOption\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalChoiceOption__ctor_System_String_System_String_System_Int32_DndMcpAICsharpFun_Domain_Entities_ProvenanceRef_"></a> CanonicalChoiceOption\(string, string, int, ProvenanceRef?\)

One option of a choice-set, pointing at a row of a table.

```csharp
public CanonicalChoiceOption(string Key, string TableId, int RowIndex, ProvenanceRef? Provenance)
```

#### Parameters

`Key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`TableId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`RowIndex` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Provenance` [ProvenanceRef](DndMcpAICsharpFun.Domain.Entities.ProvenanceRef.md)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalChoiceOption_Key"></a> Key

```csharp
public string Key { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalChoiceOption_Provenance"></a> Provenance

```csharp
public ProvenanceRef? Provenance { get; init; }
```

#### Property Value

 [ProvenanceRef](DndMcpAICsharpFun.Domain.Entities.ProvenanceRef.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalChoiceOption_RowIndex"></a> RowIndex

```csharp
public int RowIndex { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalChoiceOption_TableId"></a> TableId

```csharp
public string TableId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

