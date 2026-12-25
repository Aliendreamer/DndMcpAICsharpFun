# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractedEntity"></a> Class ExtractedEntity

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ExtractedEntity : IEquatable<ExtractedEntity>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ExtractedEntity](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ExtractedEntity.md)

#### Implements

[IEquatable<ExtractedEntity\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractedEntity__ctor_System_String_DndMcpAICsharpFun_Domain_Entities_EntityType_System_String_System_Nullable_System_Int32__System_String_System_Text_Json_JsonElement_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityCheck__DndMcpAICsharpFun_Domain_Entities_EntityProvenance_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityNote__"></a> ExtractedEntity\(string, EntityType, string, int?, string, JsonElement, IReadOnlyList<EntityCheck\>, EntityProvenance, IReadOnlyList<EntityNote\>?\)

```csharp
public ExtractedEntity(string Id, EntityType Type, string Name, int? Page, string CanonicalText, JsonElement Fields, IReadOnlyList<EntityCheck> Checks = null, EntityProvenance Provenance = null, IReadOnlyList<EntityNote>? Notes = null)
```

#### Parameters

`Id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Page` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`CanonicalText` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Fields` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

`Checks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityCheck](DndMcpAICsharpFun.Domain.Entities.EntityCheck.md)\>

`Provenance` [EntityProvenance](DndMcpAICsharpFun.Domain.Entities.EntityProvenance.md)

`Notes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityNote](DndMcpAICsharpFun.Domain.Entities.EntityNote.md)\>?

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractedEntity_CanonicalText"></a> CanonicalText

```csharp
public string CanonicalText { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractedEntity_Checks"></a> Checks

```csharp
public IReadOnlyList<EntityCheck> Checks { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityCheck](DndMcpAICsharpFun.Domain.Entities.EntityCheck.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractedEntity_Fields"></a> Fields

```csharp
public JsonElement Fields { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractedEntity_Id"></a> Id

```csharp
public string Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractedEntity_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractedEntity_Notes"></a> Notes

```csharp
public IReadOnlyList<EntityNote>? Notes { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityNote](DndMcpAICsharpFun.Domain.Entities.EntityNote.md)\>?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractedEntity_Page"></a> Page

```csharp
public int? Page { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractedEntity_Provenance"></a> Provenance

```csharp
public EntityProvenance Provenance { get; init; }
```

#### Property Value

 [EntityProvenance](DndMcpAICsharpFun.Domain.Entities.EntityProvenance.md)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractedEntity_Type"></a> Type

```csharp
public EntityType Type { get; init; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

