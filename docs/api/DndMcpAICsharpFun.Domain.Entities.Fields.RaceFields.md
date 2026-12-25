# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields"></a> Class RaceFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record RaceFields : IEquatable<RaceFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RaceFields](DndMcpAICsharpFun.Domain.Entities.Fields.RaceFields.md)

#### Implements

[IEquatable<RaceFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields__ctor_System_Collections_Generic_IReadOnlyList_System_String__System_Nullable_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Nullable_System_Int32__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_String_System_Nullable_System_Text_Json_JsonElement__"></a> RaceFields\(IReadOnlyList<string\>?, JsonElement?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, int?, IReadOnlyList<string\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, string?, JsonElement?\)

```csharp
public RaceFields(IReadOnlyList<string>? Size, JsonElement? Speed, IReadOnlyList<JsonElement>? Ability, IReadOnlyList<JsonElement>? LanguageProficiencies, IReadOnlyList<JsonElement>? SkillProficiencies, IReadOnlyList<JsonElement>? ToolProficiencies, IReadOnlyList<JsonElement>? WeaponProficiencies, IReadOnlyList<JsonElement>? ArmorProficiencies, int? Darkvision, IReadOnlyList<string>? TraitTags, IReadOnlyList<JsonElement>? AdditionalSpells, IReadOnlyList<JsonElement>? Resist, IReadOnlyList<JsonElement>? Immune, IReadOnlyList<JsonElement>? Entries, string? Lineage, JsonElement? HpPerLevel = null)
```

#### Parameters

`Size` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`Speed` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`Ability` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`LanguageProficiencies` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`SkillProficiencies` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`ToolProficiencies` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`WeaponProficiencies` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`ArmorProficiencies` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Darkvision` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`TraitTags` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`AdditionalSpells` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Resist` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Immune` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Entries` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Lineage` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`HpPerLevel` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_Ability"></a> Ability

```csharp
public IReadOnlyList<JsonElement>? Ability { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_AdditionalSpells"></a> AdditionalSpells

```csharp
public IReadOnlyList<JsonElement>? AdditionalSpells { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_ArmorProficiencies"></a> ArmorProficiencies

```csharp
public IReadOnlyList<JsonElement>? ArmorProficiencies { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_Darkvision"></a> Darkvision

```csharp
public int? Darkvision { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_Entries"></a> Entries

```csharp
public IReadOnlyList<JsonElement>? Entries { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_HpPerLevel"></a> HpPerLevel

```csharp
[JsonPropertyName("hpPerLevel")]
public JsonElement? HpPerLevel { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_Immune"></a> Immune

```csharp
public IReadOnlyList<JsonElement>? Immune { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_LanguageProficiencies"></a> LanguageProficiencies

```csharp
public IReadOnlyList<JsonElement>? LanguageProficiencies { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_Lineage"></a> Lineage

```csharp
public string? Lineage { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_Resist"></a> Resist

```csharp
public IReadOnlyList<JsonElement>? Resist { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_Size"></a> Size

```csharp
public IReadOnlyList<string>? Size { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_SkillProficiencies"></a> SkillProficiencies

```csharp
public IReadOnlyList<JsonElement>? SkillProficiencies { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_Speed"></a> Speed

```csharp
public JsonElement? Speed { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_ToolProficiencies"></a> ToolProficiencies

```csharp
public IReadOnlyList<JsonElement>? ToolProficiencies { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_TraitTags"></a> TraitTags

```csharp
public IReadOnlyList<string>? TraitTags { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_RaceFields_WeaponProficiencies"></a> WeaponProficiencies

```csharp
public IReadOnlyList<JsonElement>? WeaponProficiencies { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

