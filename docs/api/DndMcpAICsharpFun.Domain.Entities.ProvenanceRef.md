# <a id="DndMcpAICsharpFun_Domain_Entities_ProvenanceRef"></a> Class ProvenanceRef

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

A reference to the prose chunk a fact derives from (prose stays in Qdrant dnd_blocks).

```csharp
public sealed record ProvenanceRef : IEquatable<ProvenanceRef>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ProvenanceRef](DndMcpAICsharpFun.Domain.Entities.ProvenanceRef.md)

#### Implements

[IEquatable<ProvenanceRef\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_ProvenanceRef__ctor_System_String_System_String_System_Nullable_System_Int32__"></a> ProvenanceRef\(string, string, int?\)

A reference to the prose chunk a fact derives from (prose stays in Qdrant dnd_blocks).

```csharp
public ProvenanceRef(string BlockId, string SourceBook, int? Page)
```

#### Parameters

`BlockId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`SourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Page` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_ProvenanceRef_BlockId"></a> BlockId

```csharp
public string BlockId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_ProvenanceRef_Page"></a> Page

```csharp
public int? Page { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_ProvenanceRef_SourceBook"></a> SourceBook

```csharp
public string SourceBook { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

