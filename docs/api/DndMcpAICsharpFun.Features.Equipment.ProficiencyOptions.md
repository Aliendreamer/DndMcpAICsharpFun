# <a id="DndMcpAICsharpFun_Features_Equipment_ProficiencyOptions"></a> Class ProficiencyOptions

Namespace: [DndMcpAICsharpFun.Features.Equipment](DndMcpAICsharpFun.Features.Equipment.md)  
Assembly: DndMcpAICsharpFun.dll  

The proficiency pick lists, derived from the catalog: nothing is named in code but the group names the books
give their item types and the weapon categories.

```csharp
public static class ProficiencyOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ProficiencyOptions](DndMcpAICsharpFun.Features.Equipment.ProficiencyOptions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Equipment_ProficiencyOptions_Armor_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Equipment_CatalogItem__"></a> Armor\(IEnumerable<CatalogItem\>\)

Armor kinds: the armor type groups of the books (Light Armor, ..., Shield).

```csharp
public static IReadOnlyList<string> Armor(IEnumerable<CatalogItem> items)
```

#### Parameters

`items` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Equipment_ProficiencyOptions_Tools_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Equipment_CatalogItem__"></a> Tools\(IEnumerable<CatalogItem\>\)

```csharp
public static IReadOnlyList<string> Tools(IEnumerable<CatalogItem> items)
```

#### Parameters

`items` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Equipment_ProficiencyOptions_Weapons_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Equipment_CatalogItem__"></a> Weapons\(IEnumerable<CatalogItem\>\)

"Simple weapons" / "Martial weapons" from the weapon categories of the data, then every weapon by name.

```csharp
public static IReadOnlyList<string> Weapons(IEnumerable<CatalogItem> items)
```

#### Parameters

`items` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

