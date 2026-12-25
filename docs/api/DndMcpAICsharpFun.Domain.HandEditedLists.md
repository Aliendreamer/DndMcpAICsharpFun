# <a id="DndMcpAICsharpFun_Domain_HandEditedLists"></a> Class HandEditedLists

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

What a player added to or removed from the lists the level-up engine rebuilds (features, proficiencies,
languages, spells) by hand on the Sheet tab. The replay applies it after rebuilding, so nothing typed is lost.

```csharp
public sealed class HandEditedLists
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HandEditedLists](DndMcpAICsharpFun.Domain.HandEditedLists.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_HandEditedLists_Added"></a> Added

Items added to a string list, keyed "Spells", "Armor", "Weapons", "Tools", "Skills" or "Languages".

```csharp
public Dictionary<string, List<string>> Added { get; set; }
```

#### Property Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

### <a id="DndMcpAICsharpFun_Domain_HandEditedLists_AddedFeatures"></a> AddedFeatures

Features the player added (name and description); a feature is matched by name.

```csharp
public List<CharacterFeature> AddedFeatures { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[CharacterFeature](DndMcpAICsharpFun.Domain.CharacterFeature.md)\>

### <a id="DndMcpAICsharpFun_Domain_HandEditedLists_IsEmpty"></a> IsEmpty

```csharp
public bool IsEmpty { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_HandEditedLists_Removed"></a> Removed

Engine-granted items the player deleted from a string list, same keys as `Added`.

```csharp
public Dictionary<string, List<string>> Removed { get; set; }
```

#### Property Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

### <a id="DndMcpAICsharpFun_Domain_HandEditedLists_RemovedFeatures"></a> RemovedFeatures

Names of features the engine grants that the player deleted.

```csharp
public List<string> RemovedFeatures { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

