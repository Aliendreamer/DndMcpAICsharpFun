# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_EditorCopy"></a> Class EditorCopy

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

Everything made ready before the editor opens, so a copy that is no longer wanted changes nothing.

```csharp
public sealed record EditorCopy : IEquatable<EditorCopy>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EditorCopy](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.EditorCopy.md)

#### Implements

[IEquatable<EditorCopy\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_EditorCopy__ctor_DndMcpAICsharpFun_Domain_CharacterSheet_System_Func_System_String_DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_LevelUp_SpellOptionGroup__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Equipment_CatalogItem__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__"></a> EditorCopy\(CharacterSheet, Func<string, MulticlassInfo?\>, IReadOnlyList<SpellOptionGroup\>, IReadOnlyList<CatalogItem\>, IReadOnlyList<string\>, IReadOnlyList<string\>, IReadOnlyList<string\>\)

Everything made ready before the editor opens, so a copy that is no longer wanted changes nothing.

```csharp
public EditorCopy(CharacterSheet Sheet, Func<string, MulticlassRules.MulticlassInfo?> Rules, IReadOnlyList<SpellOptionGroup> SpellGroups, IReadOnlyList<CatalogItem> Catalog, IReadOnlyList<string> ArmorOptions, IReadOnlyList<string> WeaponOptions, IReadOnlyList<string> ToolOptions)
```

#### Parameters

`Sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`Rules` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)?\>

`SpellGroups` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SpellOptionGroup](DndMcpAICsharpFun.Features.LevelUp.SpellOptionGroup.md)\>

`Catalog` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>

`ArmorOptions` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`WeaponOptions` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ToolOptions` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_EditorCopy_ArmorOptions"></a> ArmorOptions

```csharp
public IReadOnlyList<string> ArmorOptions { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_EditorCopy_Catalog"></a> Catalog

```csharp
public IReadOnlyList<CatalogItem> Catalog { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_EditorCopy_Rules"></a> Rules

```csharp
public Func<string, MulticlassRules.MulticlassInfo?> Rules { get; init; }
```

#### Property Value

 [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_EditorCopy_Sheet"></a> Sheet

```csharp
public CharacterSheet Sheet { get; init; }
```

#### Property Value

 [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_EditorCopy_SpellGroups"></a> SpellGroups

```csharp
public IReadOnlyList<SpellOptionGroup> SpellGroups { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SpellOptionGroup](DndMcpAICsharpFun.Features.LevelUp.SpellOptionGroup.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_EditorCopy_ToolOptions"></a> ToolOptions

```csharp
public IReadOnlyList<string> ToolOptions { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_EditorCopy_WeaponOptions"></a> WeaponOptions

```csharp
public IReadOnlyList<string> WeaponOptions { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

