# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery"></a> Class EntitySearchQuery

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities](DndMcpAICsharpFun.Features.Retrieval.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record EntitySearchQuery : IEquatable<EntitySearchQuery>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntitySearchQuery](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySearchQuery.md)

#### Implements

[IEquatable<EntitySearchQuery\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery__ctor_System_String_System_Nullable_DndMcpAICsharpFun_Domain_Entities_EntityType__System_String_System_String_System_String_System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Int32__System_String_System_Int32_System_Nullable_System_Boolean__System_Nullable_System_Boolean__System_Nullable_System_Boolean__System_String_System_String_System_String_System_String_System_String_System_String_"></a> EntitySearchQuery\(string, EntityType?, string?, string?, string?, double?, double?, int?, string?, int, bool?, bool?, bool?, string?, string?, string?, string?, string?, string?\)

```csharp
public EntitySearchQuery(string QueryText, EntityType? Type, string? SourceBook, string? Edition, string? Keyword, double? CrNumericLte, double? CrNumericGte, int? SpellLevel, string? DamageType, int TopK, bool? Srd = null, bool? Srd52 = null, bool? BasicRules2024 = null, string? CastableByClass = null, string? FieldsCategory = null, string? AbilityBonus = null, string? ResistDamage = null, string? ImmuneDamage = null, string? Name = null)
```

#### Parameters

`QueryText` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)?

`SourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Edition` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Keyword` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`CrNumericLte` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`CrNumericGte` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`SpellLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`DamageType` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`TopK` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Srd` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

`Srd52` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

`BasicRules2024` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

`CastableByClass` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`FieldsCategory` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`AbilityBonus` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ResistDamage` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ImmuneDamage` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_AbilityBonus"></a> AbilityBonus

```csharp
public string? AbilityBonus { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_BasicRules2024"></a> BasicRules2024

```csharp
public bool? BasicRules2024 { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_CastableByClass"></a> CastableByClass

```csharp
public string? CastableByClass { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_CrNumericGte"></a> CrNumericGte

```csharp
public double? CrNumericGte { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_CrNumericLte"></a> CrNumericLte

```csharp
public double? CrNumericLte { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_DamageType"></a> DamageType

```csharp
public string? DamageType { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_Edition"></a> Edition

```csharp
public string? Edition { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_FieldsCategory"></a> FieldsCategory

```csharp
public string? FieldsCategory { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_ImmuneDamage"></a> ImmuneDamage

```csharp
public string? ImmuneDamage { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_Keyword"></a> Keyword

```csharp
public string? Keyword { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_Name"></a> Name

```csharp
public string? Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_QueryText"></a> QueryText

```csharp
public string QueryText { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_ResistDamage"></a> ResistDamage

```csharp
public string? ResistDamage { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_SourceBook"></a> SourceBook

```csharp
public string? SourceBook { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_SpellLevel"></a> SpellLevel

```csharp
public int? SpellLevel { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_Srd"></a> Srd

```csharp
public bool? Srd { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_Srd52"></a> Srd52

```csharp
public bool? Srd52 { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_TopK"></a> TopK

```csharp
public int TopK { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_Type"></a> Type

```csharp
public EntityType? Type { get; init; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)?

