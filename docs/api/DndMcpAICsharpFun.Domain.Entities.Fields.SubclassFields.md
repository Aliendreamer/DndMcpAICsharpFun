# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubclassFields"></a> Class SubclassFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record SubclassFields : IEquatable<SubclassFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SubclassFields](DndMcpAICsharpFun.Domain.Entities.Fields.SubclassFields.md)

#### Implements

[IEquatable<SubclassFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubclassFields__ctor_System_String_System_String_System_String_System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_String_System_String_System_Nullable_System_Text_Json_JsonElement__System_Nullable_System_Text_Json_JsonElement__System_Nullable_System_Text_Json_JsonElement__System_Nullable_System_Text_Json_JsonElement__System_Nullable_System_Text_Json_JsonElement__"></a> SubclassFields\(string, string?, string?, IReadOnlyList<JsonElement\>?, IReadOnlyList<JsonElement\>?, string?, string?, JsonElement?, JsonElement?, JsonElement?, JsonElement?, JsonElement?\)

```csharp
public SubclassFields(string ClassName, string? ClassSource, string? ShortName, IReadOnlyList<JsonElement>? SubclassFeatures, IReadOnlyList<JsonElement>? Entries, string? Source = null, string? CasterProgression = null, JsonElement? CantripProgression = null, JsonElement? SpellsKnownProgression = null, JsonElement? SubclassTableGroups = null, JsonElement? HpPerLevel = null, JsonElement? OptionalfeatureProgression = null)
```

#### Parameters

`ClassName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ClassSource` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ShortName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`SubclassFeatures` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Entries` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`Source` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`CasterProgression` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`CantripProgression` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`SpellsKnownProgression` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`SubclassTableGroups` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`HpPerLevel` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`OptionalfeatureProgression` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubclassFields_CantripProgression"></a> CantripProgression

```csharp
[JsonPropertyName("cantripProgression")]
public JsonElement? CantripProgression { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubclassFields_CasterProgression"></a> CasterProgression

```csharp
[JsonPropertyName("casterProgression")]
public string? CasterProgression { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubclassFields_ClassName"></a> ClassName

```csharp
[JsonPropertyName("className")]
public string ClassName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubclassFields_ClassSource"></a> ClassSource

```csharp
[JsonPropertyName("classSource")]
public string? ClassSource { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubclassFields_Entries"></a> Entries

```csharp
[JsonPropertyName("entries")]
public IReadOnlyList<JsonElement>? Entries { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubclassFields_HpPerLevel"></a> HpPerLevel

```csharp
[JsonPropertyName("hpPerLevel")]
public JsonElement? HpPerLevel { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubclassFields_OptionalfeatureProgression"></a> OptionalfeatureProgression

```csharp
[JsonPropertyName("optionalfeatureProgression")]
public JsonElement? OptionalfeatureProgression { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubclassFields_ShortName"></a> ShortName

```csharp
[JsonPropertyName("shortName")]
public string? ShortName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubclassFields_Source"></a> Source

```csharp
[JsonPropertyName("source")]
public string? Source { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubclassFields_SpellsKnownProgression"></a> SpellsKnownProgression

```csharp
[JsonPropertyName("spellsKnownProgression")]
public JsonElement? SpellsKnownProgression { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubclassFields_SubclassFeatures"></a> SubclassFeatures

```csharp
[JsonPropertyName("subclassFeatures")]
public IReadOnlyList<JsonElement>? SubclassFeatures { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_SubclassFields_SubclassTableGroups"></a> SubclassTableGroups

```csharp
[JsonPropertyName("subclassTableGroups")]
public JsonElement? SubclassTableGroups { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

