# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageRules"></a> Class HeroPageRules

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

What the hero page shows. Delete, move and build link/unlink have owner-only server paths, so only the hero's
owner sees them; a Co-DM editing the Owner's hero keeps edit and level-up only.

```csharp
public static class HeroPageRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroPageRules](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageRules_ReviewHeroChangedText"></a> ReviewHeroChangedText

```csharp
public const string ReviewHeroChangedText = "The hero changed while the review ran, so its result was dropped. Review again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageRules_CanEditHero_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_System_Int64_System_Int64_"></a> CanEditHero\(CampaignAccessInfo?, long, long\)

May the viewer edit this hero of a campaign? The viewer's own, the Owner's (for a Co-DM) or another member's,
by the permission matrix; false when the campaign is archived or the viewer sees nothing.

```csharp
public static bool CanEditHero(CampaignAccessInfo? access, long heroUserId, long viewerId)
```

#### Parameters

`access` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)?

`heroUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`viewerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageRules_CanWriteLoadouts_System_Boolean_System_Boolean_"></a> CanWriteLoadouts\(bool, bool\)

Loadouts are written only by the owner and only against the latest sheet, never while an old snapshot is shown.

```csharp
public static bool CanWriteLoadouts(bool ownerButtons, bool viewingOldSnapshot)
```

#### Parameters

`ownerButtons` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`viewingOldSnapshot` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageRules_LoadoutKnownSpells_DndMcpAICsharpFun_Domain_CharacterSheet_"></a> LoadoutKnownSpells\(CharacterSheet?\)

The spells the loadouts panel offers: always the latest sheet's, also while an old snapshot is viewed.

```csharp
public static IReadOnlyList<string> LoadoutKnownSpells(CharacterSheet? latest)
```

#### Parameters

`latest` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)?

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageRules_RepairText_DndMcpAICsharpFun_Features_Campaigns_SheetRepair_"></a> RepairText\(SheetRepair?\)

What a repair did; null: someone else had repaired the hero already.

```csharp
public static string RepairText(SheetRepair? repair)
```

#### Parameters

`repair` [SheetRepair](DndMcpAICsharpFun.Features.Campaigns.SheetRepair.md)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageRules_ReviewOutcomeFor_System_Nullable_System_Int64__System_Nullable_System_Int64__System_Boolean_"></a> ReviewOutcomeFor\(long?, long?, bool\)

What a finished build review does: show, say it was dropped because the hero changed, or say it failed.

```csharp
public static ReviewOutcome ReviewOutcomeFor(long? startedFor, long? current, bool failed)
```

#### Parameters

`startedFor` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`current` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`failed` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [ReviewOutcome](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.ReviewOutcome.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageRules_ShowOwnerOnlyButtons_System_Int64_System_Int64_System_Boolean_"></a> ShowOwnerOnlyButtons\(long, long, bool\)

```csharp
public static bool ShowOwnerOnlyButtons(long heroUserId, long viewerId, bool canEdit)
```

#### Parameters

`heroUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`viewerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`canEdit` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageRules_TakesOutsideChange_System_Boolean_System_Boolean_System_Boolean_"></a> TakesOutsideChange\(bool, bool, bool\)

A change by someone else (a rename, a move, the edition) is taken into the page only when nothing is open.

```csharp
public static bool TakesOutsideChange(bool editing, bool planning, bool saving)
```

#### Parameters

`editing` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`planning` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`saving` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

