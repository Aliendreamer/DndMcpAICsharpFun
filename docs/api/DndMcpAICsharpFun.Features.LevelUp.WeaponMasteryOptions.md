# <a id="DndMcpAICsharpFun_Features_LevelUp_WeaponMasteryOptions"></a> Class WeaponMasteryOptions

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

The weapons a class may pick a mastery for: weapons with a mastery property that the class's weapon
proficiencies allow (a category, optionally narrowed to weapons with certain properties, like the Rogue's finesse or
light martial weapons), and melee only when the class's Weapon Mastery feature says so (the Barbarian). Both are read
from the class data: the tagged form (<code>{@filter ...|items|type=martial weapon|property=finesse;light}</code>) and the
plain prose the canonical books keep.

```csharp
public static class WeaponMasteryOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[WeaponMasteryOptions](DndMcpAICsharpFun.Features.LevelUp.WeaponMasteryOptions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_WeaponMasteryOptions_FeatureText_System_Collections_Generic_IEnumerable_System_Text_Json_JsonElement__System_String_"></a> FeatureText\(IEnumerable<JsonElement\>?, string\)

The text of the named feature among a class's <code>entries</code> (all nested strings), or null.

```csharp
public static string? FeatureText(IEnumerable<JsonElement>? entries, string featureName)
```

#### Parameters

`entries` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

`featureName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_WeaponMasteryOptions_For_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Equipment_CatalogItem__System_Nullable_System_Text_Json_JsonElement__System_String_System_Collections_Generic_IEnumerable_System_String__"></a> For\(IEnumerable<CatalogItem\>, JsonElement?, string?, IEnumerable<string\>\)

```csharp
public static IReadOnlyList<string> For(IEnumerable<CatalogItem> items, JsonElement? startingProficiencies, string? masteryFeatureText, IEnumerable<string> known)
```

#### Parameters

`items` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>

`startingProficiencies` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

`masteryFeatureText` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`known` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_WeaponMasteryOptions_KindsIn_System_String_"></a> KindsIn\(string?\)

How many kinds of weapons the feature's text grants ("the mastery properties of two kinds of ..."), for the
classes whose table has no Weapon Mastery column (Paladin, Ranger, Rogue); null when the text does not say.

```csharp
public static int? KindsIn(string? masteryFeatureText)
```

#### Parameters

`masteryFeatureText` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

