# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor"></a> Class HeroEditor

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The copy of the sheet being edited, the lists the editor offers and the save prompt. `HeroPageModel` says
when it opens, saves and closes.

```csharp
public sealed class HeroEditor
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroEditor](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroEditor.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor__ctor_DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_Microsoft_Extensions_Logging_ILogger_"></a> HeroEditor\(IHeroPageSource, ILogger\)

The copy of the sheet being edited, the lists the editor offers and the save prompt. `HeroPageModel` says
when it opens, saves and closes.

```csharp
public HeroEditor(IHeroPageSource source, ILogger log)
```

#### Parameters

`source` [IHeroPageSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.IHeroPageSource.md)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_ArmorNames"></a> ArmorNames

```csharp
public IReadOnlyList<string> ArmorNames { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_ArmorOptions"></a> ArmorOptions

```csharp
public IReadOnlyList<string> ArmorOptions { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_AttuneError"></a> AttuneError

```csharp
public string AttuneError { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_BasicsManaged"></a> BasicsManaged

```csharp
public bool BasicsManaged { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_Catalog"></a> Catalog

```csharp
public IReadOnlyList<CatalogItem> Catalog { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_Managed"></a> Managed

```csharp
public bool Managed { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_Opening"></a> Opening

```csharp
public bool Opening { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_PromptOpen"></a> PromptOpen

```csharp
public bool PromptOpen { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_Rules"></a> Rules

The multiclass rules of the edition's classes, from the class data in the books (empty when it can't be read).

```csharp
public Func<string, MulticlassRules.MulticlassInfo?> Rules { get; }
```

#### Property Value

 [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_SessionLabel"></a> SessionLabel

```csharp
public string SessionLabel { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_SessionNumber"></a> SessionNumber

```csharp
public int SessionNumber { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_Sheet"></a> Sheet

```csharp
public CharacterSheet Sheet { get; }
```

#### Property Value

 [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_ShieldLocked"></a> ShieldLocked

```csharp
public bool ShieldLocked { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_SpellGroups"></a> SpellGroups

The spells the hero's classes can take.

```csharp
public IReadOnlyList<SpellOptionGroup> SpellGroups { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SpellOptionGroup](DndMcpAICsharpFun.Features.LevelUp.SpellOptionGroup.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_ToolOptions"></a> ToolOptions

```csharp
public IReadOnlyList<string> ToolOptions { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_WeaponOptions"></a> WeaponOptions

```csharp
public IReadOnlyList<string> WeaponOptions { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_AddClass_DndMcpAICsharpFun_Domain_DndVersion_"></a> AddClass\(DndVersion\)

```csharp
public void AddClass(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_AddFeature"></a> AddFeature\(\)

```csharp
public void AddFeature()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_BeginOpening"></a> BeginOpening\(\)

```csharp
public void BeginOpening()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_Close"></a> Close\(\)

The editor was left. The session number and label being typed stay.

```csharp
public void Close()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_EndOpening"></a> EndOpening\(\)

```csharp
public void EndOpening()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_FinishAsync_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_DndVersion_"></a> FinishAsync\(CharacterSheet?, DndVersion\)

The sheet as it is to be saved, against the saved one. A practice hero's equipment and attunement change here, so
every worked-out value (magic item bonuses included) is recomputed before the snapshot is saved.

```csharp
public Task<CharacterSheet> FinishAsync(CharacterSheet? saved, DndVersion edition)
```

#### Parameters

`saved` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_FollowArmor"></a> FollowArmor\(\)

The armour or the shield changed: the armour class and speed fields move with what the app works out, so
what was typed over them stays a difference, and a change of armour alone is no hand edit.

```csharp
public void FollowArmor()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_Forget"></a> Forget\(\)

Another hero: an opening still running is no longer wanted.

```csharp
public void Forget()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_HidePrompt"></a> HidePrompt\(\)

```csharp
public void HidePrompt()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_PrepareAsync_DndMcpAICsharpFun_Domain_CharacterSheet_System_Func_System_String_DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo__DndMcpAICsharpFun_Domain_DndVersion_System_Int64_"></a> PrepareAsync\(CharacterSheet?, Func<string, MulticlassInfo?\>, DndVersion, long\)

A copy of the saved sheet with what the editor offers for it.

```csharp
public Task<EditorCopy> PrepareAsync(CharacterSheet? saved, Func<string, MulticlassRules.MulticlassInfo?> rules, DndVersion edition, long heroId)
```

#### Parameters

`saved` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)?

`rules` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)?\>

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EditorCopy](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.EditorCopy.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_ReadRulesAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Int64_"></a> ReadRulesAsync\(DndVersion, long\)

```csharp
public Task<Func<string, MulticlassRules.MulticlassInfo?>> ReadRulesAsync(DndVersion edition, long heroId)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)?\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_RemoveClass_System_Int32_"></a> RemoveClass\(int\)

```csharp
public void RemoveClass(int index)
```

#### Parameters

`index` [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_ShowPrompt"></a> ShowPrompt\(\)

```csharp
public void ShowPrompt()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_Take_DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_EditorCopy_"></a> Take\(EditorCopy\)

```csharp
public void Take(EditorCopy copy)
```

#### Parameters

`copy` [EditorCopy](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.EditorCopy.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroEditor_ToggleAttuneAsync_System_String_DndMcpAICsharpFun_Domain_DndVersion_"></a> ToggleAttuneAsync\(string, DndVersion\)

```csharp
public Task ToggleAttuneAsync(string item, DndVersion edition)
```

#### Parameters

`item` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

