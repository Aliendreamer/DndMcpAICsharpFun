# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySetRow"></a> Class EntitySetRow

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities](DndMcpAICsharpFun.Features.Retrieval.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

A compact row in a filter-set result (entity-set-query): identifying + discriminating fields only,
NO canonical text or full field payload — a set answers "which ones", and the caller drills into a
specific entity via <code>get_entity</code>. The discriminators are best-effort from the entity's fields.

```csharp
public sealed record EntitySetRow : IEquatable<EntitySetRow>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntitySetRow](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetRow.md)

#### Implements

[IEquatable<EntitySetRow\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySetRow__ctor_System_String_DndMcpAICsharpFun_Domain_Entities_EntityType_System_String_System_String_System_Nullable_System_Int32__System_String_System_Nullable_System_Int32__System_String_"></a> EntitySetRow\(string, EntityType, string, string, int?, string?, int?, string?\)

A compact row in a filter-set result (entity-set-query): identifying + discriminating fields only,
NO canonical text or full field payload — a set answers "which ones", and the caller drills into a
specific entity via <code>get_entity</code>. The discriminators are best-effort from the entity's fields.

```csharp
public EntitySetRow(string Id, EntityType Type, string Name, string SourceBook, int? Page, string? Cr, int? SpellLevel, string? DamageType)
```

#### Parameters

`Id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`SourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Page` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Cr` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`SpellLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`DamageType` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySetRow_Cr"></a> Cr

```csharp
public string? Cr { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySetRow_DamageType"></a> DamageType

```csharp
public string? DamageType { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySetRow_Id"></a> Id

```csharp
public string Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySetRow_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySetRow_Page"></a> Page

```csharp
public int? Page { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySetRow_SourceBook"></a> SourceBook

```csharp
public string SourceBook { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySetRow_SpellLevel"></a> SpellLevel

```csharp
public int? SpellLevel { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySetRow_Type"></a> Type

```csharp
public EntityType Type { get; init; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

