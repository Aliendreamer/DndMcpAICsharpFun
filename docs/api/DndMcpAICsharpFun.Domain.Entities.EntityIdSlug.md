# <a id="DndMcpAICsharpFun_Domain_Entities_EntityIdSlug"></a> Class EntityIdSlug

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class EntityIdSlug
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityIdSlug](DndMcpAICsharpFun.Domain.Entities.EntityIdSlug.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityIdSlug_BookKeysFor_System_String_"></a> BookKeysFor\(string\)

The book keys and display names that slug to <code class="paramref">bookSlug</code> (e.g. "phb24" → "XPHB", "Player's Handbook 2024").

```csharp
public static IEnumerable<string> BookKeysFor(string bookSlug)
```

#### Parameters

`bookSlug` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityIdSlug_BookSlug_System_String_"></a> BookSlug\(string\)

The book-slug prefix (e.g. "phb14") for a raw book key (a 5etools source key or a display name).

```csharp
public static string BookSlug(string bookKey)
```

#### Parameters

`bookKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityIdSlug_BookSlug_DndMcpAICsharpFun_Domain_IngestionRecord_"></a> BookSlug\(IngestionRecord\)

The book-slug prefix for an ingestion record: its 5etools source key when present, else its display name.

```csharp
public static string BookSlug(IngestionRecord record)
```

#### Parameters

`record` [IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityIdSlug_For_System_String_DndMcpAICsharpFun_Domain_Entities_EntityType_System_String_"></a> For\(string, EntityType, string\)

```csharp
public static string For(string book, EntityType type, string name)
```

#### Parameters

`book` [string](https://learn.microsoft.com/dotnet/api/system.string)

`type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityIdSlug_Slug_System_String_"></a> Slug\(string\)

The bare name-slug (e.g. "Life Domain" → "life-domain"), for building/matching table id suffixes.

```csharp
public static string Slug(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityIdSlug_Table_System_String_System_String_"></a> Table\(string, string\)

The canonical id for a projected table: "&lt;book-slug&gt;.table.&lt;name-slug&gt;".

```csharp
public static string Table(string bookKey, string name)
```

#### Parameters

`bookKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

