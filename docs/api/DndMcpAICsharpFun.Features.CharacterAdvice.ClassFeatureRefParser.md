# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_ClassFeatureRefParser"></a> Class ClassFeatureRefParser

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

Parses 5etools classFeatures/subclassFeatures refs ("Name|Class|Source|Level",
string or { key: "..." } object) into (name, source, level). Malformed refs are skipped.

```csharp
public static class ClassFeatureRefParser
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ClassFeatureRefParser](DndMcpAICsharpFun.Features.CharacterAdvice.ClassFeatureRefParser.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_ClassFeatureRefParser_Parse_System_Collections_Generic_IReadOnlyList_System_Text_Json_JsonElement__System_String_"></a> Parse\(IReadOnlyList<JsonElement\>?, string\)

```csharp
public static IReadOnlyList<FeatureRef> Parse(IReadOnlyList<JsonElement>? refs, string key)
```

#### Parameters

`refs` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FeatureRef](DndMcpAICsharpFun.Features.CharacterAdvice.FeatureRef.md)\>

