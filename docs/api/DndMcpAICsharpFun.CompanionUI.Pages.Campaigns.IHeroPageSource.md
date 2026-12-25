# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource"></a> Interface IHeroPageSource

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

What the hero page reads; the real one wraps the repositories and services.

```csharp
public interface IHeroPageSource : IHeroNowSource
```

#### Implements

[IHeroNowSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.IHeroNowSource.md)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_Languages"></a> Languages

```csharp
ILanguageCatalog Languages { get; }
```

#### Property Value

 [ILanguageCatalog](DndMcpAICsharpFun.Features.LevelUp.ILanguageCatalog.md)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_AccessAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> AccessAsync\(long, long, CancellationToken\)

```csharp
Task<CampaignAccessInfo?> AccessAsync(long campaignId, long userId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_AttuneErrorAsync_DndMcpAICsharpFun_Domain_CharacterSheet_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> AttuneErrorAsync\(CharacterSheet, string, DndVersion, CancellationToken\)

Why the hero may not attune to the item, or null when it may.

```csharp
Task<string?> AttuneErrorAsync(CharacterSheet sheet, string item, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`item` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_BuildStatusAsync_System_Int64_System_Int64_"></a> BuildStatusAsync\(long, long\)

```csharp
Task<HeroBuildStatus?> BuildStatusAsync(long heroId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroBuildStatus](DndMcpAICsharpFun.Features.PopularBuilds.HeroBuildStatus.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_CancelShortRestAsync_System_Int64_System_Threading_CancellationToken_"></a> CancelShortRestAsync\(long, CancellationToken\)

```csharp
Task<RestResult> CancelShortRestAsync(long heroId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_CatalogAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> CatalogAsync\(DndVersion, CancellationToken\)

```csharp
Task<IReadOnlyList<CatalogItem>> CatalogAsync(DndVersion edition, CancellationToken ct)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_ClassRulesAsync_System_Collections_Generic_IReadOnlyList_System_String__DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> ClassRulesAsync\(IReadOnlyList<string\>, DndVersion, CancellationToken\)

```csharp
Task<Func<string, MulticlassRules.MulticlassInfo?>> ClassRulesAsync(IReadOnlyList<string> classes, DndVersion edition, CancellationToken ct)
```

#### Parameters

`classes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)?\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_CopyForm_System_Int64_"></a> CopyForm\(long\)

```csharp
HeroCopyForm CopyForm(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [HeroCopyForm](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroCopyForm.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_CritiqueAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> CritiqueAsync\(long, long, CancellationToken\)

```csharp
Task<BuildCritique> CritiqueAsync(long snapshotId, long userId, CancellationToken ct)
```

#### Parameters

`snapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BuildCritique](DndMcpAICsharpFun.Features.CharacterAdvice.BuildCritique.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_DeleteAsync_System_Int64_System_Int64_"></a> DeleteAsync\(long, long\)

```csharp
Task<HeroDeleteResult> DeleteAsync(long heroId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroDeleteResult](DndMcpAICsharpFun.Features.Campaigns.HeroDeleteResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_FinishShortRestAsync_System_Int64_DndMcpAICsharpFun_Features_Campaigns_Rests_ShortRestOptions_System_Threading_CancellationToken_"></a> FinishShortRestAsync\(long, ShortRestOptions, CancellationToken\)

```csharp
Task<RestResult> FinishShortRestAsync(long heroId, ShortRestOptions options, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`options` [ShortRestOptions](DndMcpAICsharpFun.Features.Campaigns.Rests.ShortRestOptions.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_GiftsAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Int32_System_Threading_CancellationToken_"></a> GiftsAsync\(DndVersion, int, CancellationToken\)

```csharp
Task<GiftRead> GiftsAsync(DndVersion edition, int level, CancellationToken ct)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[GiftRead](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.GiftRead.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_GiveAsync_System_Int64_System_String_System_Boolean_System_Threading_CancellationToken_"></a> GiveAsync\(long, string, bool, CancellationToken\)

```csharp
Task<GiftResult> GiveAsync(long heroId, string item, bool secret, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`item` [string](https://learn.microsoft.com/dotnet/api/system.string)

`secret` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[GiftResult](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_HeroAsync_System_Int64_System_Int64_"></a> HeroAsync\(long, long\)

```csharp
Task<Hero?> HeroAsync(long heroId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Hero](DndMcpAICsharpFun.Domain.Hero.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_LongRestAsync_System_Int64_DndMcpAICsharpFun_Features_Campaigns_Rests_LongRestOptions_System_DateTime_System_Threading_CancellationToken_"></a> LongRestAsync\(long, LongRestOptions, DateTime, CancellationToken\)

```csharp
Task<RestResult> LongRestAsync(long heroId, LongRestOptions options, DateTime seenStamp, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`options` [LongRestOptions](DndMcpAICsharpFun.Features.Campaigns.Rests.LongRestOptions.md)

`seenStamp` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_MovePicker_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_"></a> MovePicker\(long, DndVersion\)

```csharp
HeroMovePicker MovePicker(long userId, DndVersion edition)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [HeroMovePicker](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroMovePicker.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_ReadAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> ReadAsync\(long, long, CancellationToken\)

The hero and what is shown beside it, through the ownership check. Null: not found (or not visible).

```csharp
Task<HeroRead?> ReadAsync(long heroId, long userId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroRead](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroRead.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_RecomputeAsync_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> RecomputeAsync\(CharacterSheet, DndVersion, CancellationToken\)

```csharp
Task<CharacterSheet> RecomputeAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_RepairSheetAsync_System_Int64_System_Int64_"></a> RepairSheetAsync\(long, long\)

Null when the newest version can be read, so there is nothing to repair.

```csharp
Task<SheetRepair?> RepairSheetAsync(long userId, long heroId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SheetRepair](DndMcpAICsharpFun.Features.Campaigns.SheetRepair.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_ReplayAsync_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> ReplayAsync\(CharacterSheet, DndVersion, CancellationToken\)

```csharp
Task<ReplayResult> ReplayAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ReplayResult](DndMcpAICsharpFun.Features.LevelUp.ReplayResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_RestAsync_System_Int64_DndMcpAICsharpFun_Features_Campaigns_Rests_LongRestOptions_System_Threading_CancellationToken_"></a> RestAsync\(long, LongRestOptions, CancellationToken\)

The rest as it would be with these choices. Null: hidden or gone.

```csharp
Task<HeroRestRead?> RestAsync(long heroId, LongRestOptions options, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`options` [LongRestOptions](DndMcpAICsharpFun.Features.Campaigns.Rests.LongRestOptions.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.HeroRestRead.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_RevealAsync_System_Int64_System_String_System_Threading_CancellationToken_"></a> RevealAsync\(long, string, CancellationToken\)

```csharp
Task<GiftResult> RevealAsync(long heroId, string item, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`item` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[GiftResult](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_RollHitDieAsync_System_Int64_System_Int32_System_Threading_CancellationToken_"></a> RollHitDieAsync\(long, int, CancellationToken\)

```csharp
Task<RestResult> RollHitDieAsync(long heroId, int size, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_SaveSheetAsync_System_Int64_System_Int64_System_Int32_System_String_DndMcpAICsharpFun_Domain_CharacterSheet_"></a> SaveSheetAsync\(long, long, int, string, CharacterSheet\)

```csharp
Task SaveSheetAsync(long userId, long heroId, int sessionNumber, string sessionLabel, CharacterSheet sheet)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sessionNumber` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`sessionLabel` [string](https://learn.microsoft.com/dotnet/api/system.string)

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_SnapshotAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> SnapshotAsync\(long, long, CancellationToken\)

An old sheet, for the hero's owner and whoever runs the campaign. Null: not visible.

```csharp
Task<HeroSnapshot?> SnapshotAsync(long snapshotId, long userId, CancellationToken ct)
```

#### Parameters

`snapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroSnapshot](DndMcpAICsharpFun.Domain.HeroSnapshot.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_SnapshotsAsync_System_Int64_System_Int64_"></a> SnapshotsAsync\(long, long\)

```csharp
Task<IReadOnlyList<HeroSnapshotMeta>> SnapshotsAsync(long heroId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[HeroSnapshotMeta](DndMcpAICsharpFun.Domain.HeroSnapshotMeta.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_SpellAsync_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> SpellAsync\(string, DndVersion, CancellationToken\)

The spell of that name in the edition, or null when the books on file do not have it.

```csharp
Task<SpellInfo?> SpellAsync(string name, DndVersion edition, CancellationToken ct)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SpellInfo](DndMcpAICsharpFun.Features.LevelUp.SpellInfo.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_SpellOptionsAsync_DndMcpAICsharpFun_Features_LevelUp_ChoiceListKind_System_String_System_Int32_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> SpellOptionsAsync\(ChoiceListKind, string, int, DndVersion, CancellationToken\)

```csharp
Task<IReadOnlyList<CitedOption>> SpellOptionsAsync(ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct)
```

#### Parameters

`kind` [ChoiceListKind](DndMcpAICsharpFun.Features.LevelUp.ChoiceListKind.md)

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)

`spellLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_StartShortRestAsync_System_Int64_System_Threading_CancellationToken_"></a> StartShortRestAsync\(long, CancellationToken\)

```csharp
Task<RestResult> StartShortRestAsync(long heroId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_UnlinkBuildAsync_System_Int64_System_Int64_"></a> UnlinkBuildAsync\(long, long\)

```csharp
Task UnlinkBuildAsync(long heroId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

