# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields"></a> Class ClassFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ClassFields : IEquatable<ClassFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ClassFields](DndMcpAICsharpFun.Domain.Entities.Fields.ClassFields.md)

#### Implements

[IEquatable<ClassFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields__ctor_DndMcpAICsharpFun_Domain_Entities_Fields_HitDice_System_Collections_Generic_IReadOnlyList_System_String__System_Nullable_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Nullable_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_String_System_String_System_Nullable_System_Text_Json_JsonElement__System_Nullable_System_Text_Json_JsonElement__System_Nullable_System_Text_Json_JsonElement__System_Nullable_System_Text_Json_JsonElement__System_Nullable_System_Text_Json_JsonElement__System_Nullable_System_Text_Json_JsonElement__"></a> ClassFields\(HitDice?, IReadOnlyList<string\>?, JsonElement?, IReadOnlyList<JsonElement\>?, JsonElement?, IReadOnlyList<JsonElement\>?, string?, string?, JsonElement?, JsonElement?, JsonElement?, JsonElement?, JsonElement?, JsonElement?\)

```csharp
public ClassFields(HitDice? Hd, IReadOnlyList<string>? Proficiency, JsonElement? StartingProficiencies, IReadOnlyList<JsonElement>? ClassFeatures, JsonElement? Multiclassing, IReadOnlyList<JsonElement>? Entries, string? SubclassTitle, string? CasterProgression = null, JsonElement? CantripProgression = null, JsonElement? SpellsKnownProgression = null, JsonElement? SubclassTableGroups = null, JsonElement? PrimaryAbility = null, JsonElement? ClassTableGroups = null, JsonElement? OptionalfeatureProgression = null)
```

#### Parameters

`Hd` [HitDice](DndMcpAICsharpFun.Domain.Entities.Fields.HitDice.md)?

`Proficiency` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`StartingProficiencies` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`ClassFeatures` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Multiclassing` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`Entries` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`SubclassTitle` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`CasterProgression` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`CantripProgression` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`SpellsKnownProgression` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`SubclassTableGroups` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`PrimaryAbility` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`ClassTableGroups` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`OptionalfeatureProgression` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_CantripProgression"></a> CantripProgression

```csharp
[JsonPropertyName("cantripProgression")]
public JsonElement? CantripProgression { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_CasterProgression"></a> CasterProgression

```csharp
[JsonPropertyName("casterProgression")]
public string? CasterProgression { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_ClassFeatures"></a> ClassFeatures

```csharp
[JsonPropertyName("classFeatures")]
public IReadOnlyList<JsonElement>? ClassFeatures { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_ClassTableGroups"></a> ClassTableGroups

```csharp
[JsonPropertyName("classTableGroups")]
public JsonElement? ClassTableGroups { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_Entries"></a> Entries

```csharp
[JsonPropertyName("entries")]
public IReadOnlyList<JsonElement>? Entries { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_Hd"></a> Hd

```csharp
[JsonPropertyName("hd")]
public HitDice? Hd { get; init; }
```

#### Property Value

 [HitDice](DndMcpAICsharpFun.Domain.Entities.Fields.HitDice.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_Multiclassing"></a> Multiclassing

```csharp
[JsonPropertyName("multiclassing")]
public JsonElement? Multiclassing { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_OptionalfeatureProgression"></a> OptionalfeatureProgression

```csharp
[JsonPropertyName("optionalfeatureProgression")]
public JsonElement? OptionalfeatureProgression { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_PrimaryAbility"></a> PrimaryAbility

```csharp
[JsonPropertyName("primaryAbility")]
public JsonElement? PrimaryAbility { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_Proficiency"></a> Proficiency

```csharp
[JsonPropertyName("proficiency")]
public IReadOnlyList<string>? Proficiency { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_SpellsKnownProgression"></a> SpellsKnownProgression

```csharp
[JsonPropertyName("spellsKnownProgression")]
public JsonElement? SpellsKnownProgression { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_StartingProficiencies"></a> StartingProficiencies

```csharp
[JsonPropertyName("startingProficiencies")]
public JsonElement? StartingProficiencies { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_SubclassTableGroups"></a> SubclassTableGroups

```csharp
[JsonPropertyName("subclassTableGroups")]
public JsonElement? SubclassTableGroups { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_SubclassTitle"></a> SubclassTitle

```csharp
[JsonPropertyName("subclassTitle")]
public string? SubclassTitle { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

