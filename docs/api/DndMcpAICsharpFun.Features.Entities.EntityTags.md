# <a id="DndMcpAICsharpFun_Features_Entities_EntityTags"></a> Class EntityTags

Namespace: [DndMcpAICsharpFun.Features.Entities](DndMcpAICsharpFun.Features.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

The tags a list can filter entries by: a monster's trait tags, and the damage types of a spell or a weapon.

```csharp
public static class EntityTags
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityTags](DndMcpAICsharpFun.Features.Entities.EntityTags.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Entities_EntityTags_DamageTypeKey_System_String_"></a> DamageTypeKey\(string\)

A damage type as it is stored, whatever way it was typed.

```csharp
public static string DamageTypeKey(string typed)
```

#### Parameters

`typed` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Entities_EntityTags_DamageTypeName_System_String_"></a> DamageTypeName\(string?\)

The damage type behind a book's letter ("S" or "S|XPHB"); null for a letter we don't know.

```csharp
public static string? DamageTypeName(string? code)
```

#### Parameters

`code` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Entities_EntityTags_DamageTypes_DndMcpAICsharpFun_Domain_Entities_EntityType_System_Text_Json_JsonElement_"></a> DamageTypes\(EntityType, JsonElement\)

The damage types an entry deals, in lower case; empty when its data names none.

```csharp
public static IReadOnlyList<string> DamageTypes(EntityType type, JsonElement fields)
```

#### Parameters

`type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

`fields` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Entities_EntityTags_KeywordForms_System_String_"></a> KeywordForms\(string\)

The ways a tag may be stored: as typed, and with each word capitalised ("pack tactics" finds "Pack Tactics").

```csharp
public static IReadOnlyList<string> KeywordForms(string typed)
```

#### Parameters

`typed` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Entities_EntityTags_TraitTags_DndMcpAICsharpFun_Domain_Entities_EntityType_System_Text_Json_JsonElement_"></a> TraitTags\(EntityType, JsonElement\)

The trait tags of a monster ("Amphibious", "Pack Tactics").

```csharp
public static IEnumerable<string> TraitTags(EntityType type, JsonElement fields)
```

#### Parameters

`type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

`fields` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

