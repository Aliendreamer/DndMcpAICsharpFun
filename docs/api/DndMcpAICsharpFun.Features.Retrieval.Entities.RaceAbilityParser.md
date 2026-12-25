# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_RaceAbilityParser"></a> Class RaceAbilityParser

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities](DndMcpAICsharpFun.Features.Retrieval.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

The set of ability codes (str/dex/con/int/wis/cha) a race boosts, parsed from its raw entity
<code>Fields</code> — fixed bonuses (a numeric ability key) AND choosable bonuses (each `choose.from`
entry). Reads the raw JsonElement (the typed DeserialiseFields throws on drift); case-tolerant on
the `ability` key; ValueKind-guarded; never throws. Empty when there is no ability data.

```csharp
public static class RaceAbilityParser
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RaceAbilityParser](DndMcpAICsharpFun.Features.Retrieval.Entities.RaceAbilityParser.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_RaceAbilityParser_BoostedAbilities_System_Text_Json_JsonElement_"></a> BoostedAbilities\(JsonElement\)

```csharp
public static IReadOnlySet<string> BoostedAbilities(JsonElement fields)
```

#### Parameters

`fields` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

