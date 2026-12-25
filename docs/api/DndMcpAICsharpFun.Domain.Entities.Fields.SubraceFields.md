# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubraceFields"></a> Class SubraceFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record SubraceFields : IEquatable<SubraceFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SubraceFields](DndMcpAICsharpFun.Domain.Entities.Fields.SubraceFields.md)

#### Implements

[IEquatable<SubraceFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubraceFields__ctor_System_String_System_String_System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Nullable_System_Text_Json_JsonElement__System_Nullable_System_Int32__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Nullable_System_Text_Json_JsonElement__"></a> SubraceFields\(string?, string?, IReadOnlyList<JsonElement\>?, JsonElement?, int?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, IReadOnlyList<string\>?, IReadOnlyList<JsonElement\>?, JsonElement?\)

```csharp
public SubraceFields(string? RaceName, string? RaceSource, IReadOnlyList<JsonElement>? Ability, JsonElement? Speed, int? Darkvision, IReadOnlyList<JsonElement>? SkillProficiencies, IReadOnlyList<JsonElement>? LanguageProficiencies, IReadOnlyList<JsonElement>? WeaponProficiencies, IReadOnlyList<JsonElement>? AdditionalSpells, IReadOnlyList<JsonElement>? Resist, IReadOnlyList<string>? TraitTags, IReadOnlyList<JsonElement>? Entries, JsonElement? HpPerLevel = null)
```

#### Parameters

`RaceName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`RaceSource` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Ability` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Speed` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`Darkvision` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`SkillProficiencies` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`LanguageProficiencies` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`WeaponProficiencies` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`AdditionalSpells` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Resist` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`TraitTags` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`Entries` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`HpPerLevel` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubraceFields_Ability"></a> Ability

```csharp
public IReadOnlyList<JsonElement>? Ability { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubraceFields_AdditionalSpells"></a> AdditionalSpells

```csharp
public IReadOnlyList<JsonElement>? AdditionalSpells { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubraceFields_Darkvision"></a> Darkvision

```csharp
public int? Darkvision { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubraceFields_Entries"></a> Entries

```csharp
public IReadOnlyList<JsonElement>? Entries { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubraceFields_HpPerLevel"></a> HpPerLevel

```csharp
[JsonPropertyName("hpPerLevel")]
public JsonElement? HpPerLevel { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubraceFields_LanguageProficiencies"></a> LanguageProficiencies

```csharp
public IReadOnlyList<JsonElement>? LanguageProficiencies { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubraceFields_RaceName"></a> RaceName

```csharp
public string? RaceName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubraceFields_RaceSource"></a> RaceSource

```csharp
public string? RaceSource { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubraceFields_Resist"></a> Resist

```csharp
public IReadOnlyList<JsonElement>? Resist { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubraceFields_SkillProficiencies"></a> SkillProficiencies

```csharp
public IReadOnlyList<JsonElement>? SkillProficiencies { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubraceFields_Speed"></a> Speed

```csharp
public JsonElement? Speed { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubraceFields_TraitTags"></a> TraitTags

```csharp
public IReadOnlyList<string>? TraitTags { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubraceFields_WeaponProficiencies"></a> WeaponProficiencies

```csharp
public IReadOnlyList<JsonElement>? WeaponProficiencies { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

