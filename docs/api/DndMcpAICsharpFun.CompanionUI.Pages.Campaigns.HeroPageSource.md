# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource"></a> Class HeroPageSource

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class HeroPageSource : HeroNowSource, IHeroPageSource, IHeroNowSource
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroNowSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowSource.md) ← 
[HeroPageSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageSource.md)

#### Implements

[IHeroPageSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.IHeroPageSource.md), 
[IHeroNowSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.IHeroNowSource.md)

#### Inherited Members

[HeroNowSource.FightRunsAsync\(long, long\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowSource.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowSource\_FightRunsAsync\_System\_Int64\_System\_Int64\_), 
[HeroNowSource.MarkAsync\(long, long, bool, CancellationToken\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowSource.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowSource\_MarkAsync\_System\_Int64\_System\_Int64\_System\_Boolean\_System\_Threading\_CancellationToken\_), 
[HeroNowSource.NowAsync\(long, long, CancellationToken\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowSource.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowSource\_NowAsync\_System\_Int64\_System\_Int64\_System\_Threading\_CancellationToken\_), 
[HeroNowSource.StepAsync\(long, HeroStep, CancellationToken\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowSource.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowSource\_StepAsync\_System\_Int64\_DndMcpAICsharpFun\_Features\_Campaigns\_State\_HeroStep\_System\_Threading\_CancellationToken\_), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource__ctor_DndMcpAICsharpFun_Features_Campaigns_HeroRepository_DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess_DndMcpAICsharpFun_Features_Campaigns_Members_CampaignMemberService_DndMcpAICsharpFun_Features_Bastions_BastionService_DndMcpAICsharpFun_Features_PopularBuilds_BuildFollowService_DndMcpAICsharpFun_Features_LevelUp_ISpellInfoService_DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine_DndMcpAICsharpFun_Features_LevelUp_HeroLevelUpService_DndMcpAICsharpFun_Features_Equipment_IEquipmentCatalog_DndMcpAICsharpFun_Features_LevelUp_ILanguageCatalog_DndMcpAICsharpFun_Features_CharacterAdvice_BuildCritiqueService_DndMcpAICsharpFun_Features_Campaigns_State_HeroStateRepository_DndMcpAICsharpFun_Features_Combat_Live_IFightHeroHp_DndMcpAICsharpFun_Features_Campaigns_Rests_RestRepository_DndMcpAICsharpFun_Features_Campaigns_HeroPlaceRepository_DndMcpAICsharpFun_Features_Campaigns_Gifts_HeroGiftRepository_DndMcpAICsharpFun_Features_StartingGear_IStartingGearSource_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource__"></a> HeroPageSource\(HeroRepository, CampaignRepository, CampaignAccess, CampaignMemberService, BastionService, BuildFollowService, ISpellInfoService, IClassDataSource, LevelUpEngine, HeroLevelUpService, IEquipmentCatalog, ILanguageCatalog, BuildCritiqueService, HeroStateRepository, IFightHeroHp, RestRepository, HeroPlaceRepository, HeroGiftRepository, IStartingGearSource, ILogger<HeroPageSource\>\)

```csharp
public HeroPageSource(HeroRepository heroes, CampaignRepository campaigns, CampaignAccess access, CampaignMemberService members, BastionService bastions, BuildFollowService builds, ISpellInfoService spells, IClassDataSource classData, LevelUpEngine engine, HeroLevelUpService levelUps, IEquipmentCatalog equipment, ILanguageCatalog languages, BuildCritiqueService critiques, HeroStateRepository states, IFightHeroHp fightHp, RestRepository rests, HeroPlaceRepository places, HeroGiftRepository gifts, IStartingGearSource gearBooks, ILogger<HeroPageSource> log)
```

#### Parameters

`heroes` [HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

`campaigns` [CampaignRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignRepository.md)

`access` [CampaignAccess](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess.md)

`members` [CampaignMemberService](DndMcpAICsharpFun.Features.Campaigns.Members.CampaignMemberService.md)

`bastions` [BastionService](DndMcpAICsharpFun.Features.Bastions.BastionService.md)

`builds` [BuildFollowService](DndMcpAICsharpFun.Features.PopularBuilds.BuildFollowService.md)

`spells` [ISpellInfoService](DndMcpAICsharpFun.Features.LevelUp.ISpellInfoService.md)

`classData` [IClassDataSource](DndMcpAICsharpFun.Features.LevelUp.IClassDataSource.md)

`engine` [LevelUpEngine](DndMcpAICsharpFun.Features.LevelUp.LevelUpEngine.md)

`levelUps` [HeroLevelUpService](DndMcpAICsharpFun.Features.LevelUp.HeroLevelUpService.md)

`equipment` [IEquipmentCatalog](DndMcpAICsharpFun.Features.Equipment.IEquipmentCatalog.md)

`languages` [ILanguageCatalog](DndMcpAICsharpFun.Features.LevelUp.ILanguageCatalog.md)

`critiques` [BuildCritiqueService](DndMcpAICsharpFun.Features.CharacterAdvice.BuildCritiqueService.md)

`states` [HeroStateRepository](DndMcpAICsharpFun.Features.Campaigns.State.HeroStateRepository.md)

`fightHp` [IFightHeroHp](DndMcpAICsharpFun.Features.Combat.Live.IFightHeroHp.md)

`rests` [RestRepository](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRepository.md)

`places` [HeroPlaceRepository](DndMcpAICsharpFun.Features.Campaigns.HeroPlaceRepository.md)

`gifts` [HeroGiftRepository](DndMcpAICsharpFun.Features.Campaigns.Gifts.HeroGiftRepository.md)

`gearBooks` [IStartingGearSource](DndMcpAICsharpFun.Features.StartingGear.IStartingGearSource.md)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[HeroPageSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageSource.md)\>

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_Languages"></a> Languages

```csharp
public ILanguageCatalog Languages { get; }
```

#### Property Value

 [ILanguageCatalog](DndMcpAICsharpFun.Features.LevelUp.ILanguageCatalog.md)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_AccessAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> AccessAsync\(long, long, CancellationToken\)

```csharp
public Task<CampaignAccessInfo?> AccessAsync(long campaignId, long userId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_AttuneErrorAsync_DndMcpAICsharpFun_Domain_CharacterSheet_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> AttuneErrorAsync\(CharacterSheet, string, DndVersion, CancellationToken\)

Why the hero may not attune to the item, or null when it may.

```csharp
public Task<string?> AttuneErrorAsync(CharacterSheet sheet, string item, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`item` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_BuildStatusAsync_System_Int64_System_Int64_"></a> BuildStatusAsync\(long, long\)

```csharp
public Task<HeroBuildStatus?> BuildStatusAsync(long heroId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroBuildStatus](DndMcpAICsharpFun.Features.PopularBuilds.HeroBuildStatus.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_CancelShortRestAsync_System_Int64_System_Threading_CancellationToken_"></a> CancelShortRestAsync\(long, CancellationToken\)

```csharp
public Task<RestResult> CancelShortRestAsync(long heroId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_CatalogAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> CatalogAsync\(DndVersion, CancellationToken\)

```csharp
public Task<IReadOnlyList<CatalogItem>> CatalogAsync(DndVersion edition, CancellationToken ct)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_ClassRulesAsync_System_Collections_Generic_IReadOnlyList_System_String__DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> ClassRulesAsync\(IReadOnlyList<string\>, DndVersion, CancellationToken\)

```csharp
public Task<Func<string, MulticlassRules.MulticlassInfo?>> ClassRulesAsync(IReadOnlyList<string> classes, DndVersion edition, CancellationToken ct)
```

#### Parameters

`classes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)?\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_CopyForm_System_Int64_"></a> CopyForm\(long\)

```csharp
public HeroCopyForm CopyForm(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [HeroCopyForm](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroCopyForm.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_CritiqueAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> CritiqueAsync\(long, long, CancellationToken\)

```csharp
public Task<BuildCritique> CritiqueAsync(long snapshotId, long userId, CancellationToken ct)
```

#### Parameters

`snapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BuildCritique](DndMcpAICsharpFun.Features.CharacterAdvice.BuildCritique.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_DeleteAsync_System_Int64_System_Int64_"></a> DeleteAsync\(long, long\)

```csharp
public Task<HeroDeleteResult> DeleteAsync(long heroId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroDeleteResult](DndMcpAICsharpFun.Features.Campaigns.HeroDeleteResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_FinishShortRestAsync_System_Int64_DndMcpAICsharpFun_Features_Campaigns_Rests_ShortRestOptions_System_Threading_CancellationToken_"></a> FinishShortRestAsync\(long, ShortRestOptions, CancellationToken\)

```csharp
public Task<RestResult> FinishShortRestAsync(long heroId, ShortRestOptions options, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`options` [ShortRestOptions](DndMcpAICsharpFun.Features.Campaigns.Rests.ShortRestOptions.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_GiftsAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Int32_System_Threading_CancellationToken_"></a> GiftsAsync\(DndVersion, int, CancellationToken\)

```csharp
public Task<GiftRead> GiftsAsync(DndVersion edition, int level, CancellationToken ct)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[GiftRead](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.GiftRead.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_GiveAsync_System_Int64_System_String_System_Boolean_System_Threading_CancellationToken_"></a> GiveAsync\(long, string, bool, CancellationToken\)

```csharp
public Task<GiftResult> GiveAsync(long heroId, string item, bool secret, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`item` [string](https://learn.microsoft.com/dotnet/api/system.string)

`secret` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[GiftResult](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_HeroAsync_System_Int64_System_Int64_"></a> HeroAsync\(long, long\)

```csharp
public Task<Hero?> HeroAsync(long heroId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Hero](DndMcpAICsharpFun.Domain.Hero.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_LongRestAsync_System_Int64_DndMcpAICsharpFun_Features_Campaigns_Rests_LongRestOptions_System_DateTime_System_Threading_CancellationToken_"></a> LongRestAsync\(long, LongRestOptions, DateTime, CancellationToken\)

```csharp
public Task<RestResult> LongRestAsync(long heroId, LongRestOptions options, DateTime seenStamp, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`options` [LongRestOptions](DndMcpAICsharpFun.Features.Campaigns.Rests.LongRestOptions.md)

`seenStamp` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_MovePicker_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_"></a> MovePicker\(long, DndVersion\)

```csharp
public HeroMovePicker MovePicker(long userId, DndVersion edition)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [HeroMovePicker](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroMovePicker.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_ReadAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> ReadAsync\(long, long, CancellationToken\)

The hero and what is shown beside it, through the ownership check. Null: not found (or not visible).

```csharp
public Task<HeroRead?> ReadAsync(long heroId, long userId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroRead](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroRead.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_RecomputeAsync_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> RecomputeAsync\(CharacterSheet, DndVersion, CancellationToken\)

```csharp
public Task<CharacterSheet> RecomputeAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_RepairSheetAsync_System_Int64_System_Int64_"></a> RepairSheetAsync\(long, long\)

Null when the newest version can be read, so there is nothing to repair.

```csharp
public Task<SheetRepair?> RepairSheetAsync(long userId, long heroId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SheetRepair](DndMcpAICsharpFun.Features.Campaigns.SheetRepair.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_ReplayAsync_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> ReplayAsync\(CharacterSheet, DndVersion, CancellationToken\)

```csharp
public Task<ReplayResult> ReplayAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ReplayResult](DndMcpAICsharpFun.Features.LevelUp.ReplayResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_RestAsync_System_Int64_DndMcpAICsharpFun_Features_Campaigns_Rests_LongRestOptions_System_Threading_CancellationToken_"></a> RestAsync\(long, LongRestOptions, CancellationToken\)

The rest as it would be with these choices. Null: hidden or gone.

```csharp
public Task<HeroRestRead?> RestAsync(long heroId, LongRestOptions options, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`options` [LongRestOptions](DndMcpAICsharpFun.Features.Campaigns.Rests.LongRestOptions.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.HeroRestRead.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_RevealAsync_System_Int64_System_String_System_Threading_CancellationToken_"></a> RevealAsync\(long, string, CancellationToken\)

```csharp
public Task<GiftResult> RevealAsync(long heroId, string item, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`item` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[GiftResult](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_RollHitDieAsync_System_Int64_System_Int32_System_Threading_CancellationToken_"></a> RollHitDieAsync\(long, int, CancellationToken\)

```csharp
public Task<RestResult> RollHitDieAsync(long heroId, int size, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_SaveSheetAsync_System_Int64_System_Int64_System_Int32_System_String_DndMcpAICsharpFun_Domain_CharacterSheet_"></a> SaveSheetAsync\(long, long, int, string, CharacterSheet\)

```csharp
public Task SaveSheetAsync(long userId, long heroId, int sessionNumber, string sessionLabel, CharacterSheet sheet)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sessionNumber` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`sessionLabel` [string](https://learn.microsoft.com/dotnet/api/system.string)

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_SnapshotAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> SnapshotAsync\(long, long, CancellationToken\)

An old sheet, for the hero's owner and whoever runs the campaign. Null: not visible.

```csharp
public Task<HeroSnapshot?> SnapshotAsync(long snapshotId, long userId, CancellationToken ct)
```

#### Parameters

`snapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroSnapshot](DndMcpAICsharpFun.Domain.HeroSnapshot.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_SnapshotsAsync_System_Int64_System_Int64_"></a> SnapshotsAsync\(long, long\)

```csharp
public Task<IReadOnlyList<HeroSnapshotMeta>> SnapshotsAsync(long heroId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[HeroSnapshotMeta](DndMcpAICsharpFun.Domain.HeroSnapshotMeta.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_SpellAsync_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> SpellAsync\(string, DndVersion, CancellationToken\)

The spell of that name in the edition, or null when the books on file do not have it.

```csharp
public Task<SpellInfo?> SpellAsync(string name, DndVersion edition, CancellationToken ct)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SpellInfo](DndMcpAICsharpFun.Features.LevelUp.SpellInfo.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_SpellOptionsAsync_DndMcpAICsharpFun_Features_LevelUp_ChoiceListKind_System_String_System_Int32_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> SpellOptionsAsync\(ChoiceListKind, string, int, DndVersion, CancellationToken\)

```csharp
public Task<IReadOnlyList<CitedOption>> SpellOptionsAsync(ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct)
```

#### Parameters

`kind` [ChoiceListKind](DndMcpAICsharpFun.Features.LevelUp.ChoiceListKind.md)

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)

`spellLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_StartShortRestAsync_System_Int64_System_Threading_CancellationToken_"></a> StartShortRestAsync\(long, CancellationToken\)

```csharp
public Task<RestResult> StartShortRestAsync(long heroId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageSource_UnlinkBuildAsync_System_Int64_System_Int64_"></a> UnlinkBuildAsync\(long, long\)

```csharp
public Task UnlinkBuildAsync(long heroId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

