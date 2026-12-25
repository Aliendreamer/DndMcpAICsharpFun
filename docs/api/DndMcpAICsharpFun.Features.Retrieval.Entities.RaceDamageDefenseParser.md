# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_RaceDamageDefenseParser"></a> Class RaceDamageDefenseParser

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities](DndMcpAICsharpFun.Features.Retrieval.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

The set of damage-type codes a race resists / is immune to, from its raw entity <code>Fields</code> —
direct string entries AND each <code>choose.from</code> entry, under the given key (<code>resist</code> or
<code>immune</code>). Reads the raw JsonElement (the typed DeserialiseFields throws on drift); case-tolerant
on the key; ValueKind-guarded; never throws. Empty when there is no data for that key.
Sibling of RaceAbilityParser (which reads numeric ability keys; here the entries are damage-type strings).

```csharp
public static class RaceDamageDefenseParser
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RaceDamageDefenseParser](DndMcpAICsharpFun.Features.Retrieval.Entities.RaceDamageDefenseParser.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_RaceDamageDefenseParser_DamageTypes_System_Text_Json_JsonElement_System_String_"></a> DamageTypes\(JsonElement, string\)

```csharp
public static IReadOnlySet<string> DamageTypes(JsonElement fields, string key)
```

#### Parameters

`fields` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

