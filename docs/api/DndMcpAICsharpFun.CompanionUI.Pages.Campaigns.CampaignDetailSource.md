# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource"></a> Class CampaignDetailSource

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class CampaignDetailSource : ICampaignDetailSource
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignDetailSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.CampaignDetailSource.md)

#### Implements

[ICampaignDetailSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.ICampaignDetailSource.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource__ctor_DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_DndMcpAICsharpFun_Features_Campaigns_HeroRepository_DndMcpAICsharpFun_Features_Campaigns_Members_CampaignMemberService_DndMcpAICsharpFun_Features_Campaigns_HeroPlaceRepository_"></a> CampaignDetailSource\(CampaignRepository, HeroRepository, CampaignMemberService, HeroPlaceRepository\)

```csharp
public CampaignDetailSource(CampaignRepository campaigns, HeroRepository heroes, CampaignMemberService members, HeroPlaceRepository places)
```

#### Parameters

`campaigns` [CampaignRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignRepository.md)

`heroes` [HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

`members` [CampaignMemberService](DndMcpAICsharpFun.Features.Campaigns.Members.CampaignMemberService.md)

`places` [HeroPlaceRepository](DndMcpAICsharpFun.Features.Campaigns.HeroPlaceRepository.md)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_ActivateHeroAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> ActivateHeroAsync\(long, long, CancellationToken\)

```csharp
public Task<HeroChangeResult> ActivateHeroAsync(long campaignId, long heroId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroChangeResult](DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_AdminDeleteArchivedAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> AdminDeleteArchivedAsync\(long, long, CancellationToken\)

```csharp
public Task<bool> AdminDeleteArchivedAsync(long campaignId, long adminUserId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`adminUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_AnswerRequestAsync_System_Int64_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> AnswerRequestAsync\(long, long, long, bool, CancellationToken\)

```csharp
public Task<HeroChangeResult> AnswerRequestAsync(long campaignId, long userId, long heroId, bool allow, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`allow` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroChangeResult](DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_CancelRequestAsync_System_Int64_System_Threading_CancellationToken_"></a> CancelRequestAsync\(long, CancellationToken\)

```csharp
public Task<bool> CancelRequestAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_ChangeHeroAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> ChangeHeroAsync\(long, long, CancellationToken\)

```csharp
public Task<HeroChangeResult> ChangeHeroAsync(long campaignId, long heroId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroChangeResult](DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_ChangeRoleAsync_System_Int64_System_Int64_System_Int64_DndMcpAICsharpFun_Domain_CampaignRole_System_Threading_CancellationToken_"></a> ChangeRoleAsync\(long, long, long, CampaignRole, CancellationToken\)

```csharp
public Task<bool> ChangeRoleAsync(long campaignId, long ownerId, long memberId, CampaignRole role, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`memberId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_CopyHeroInAsync_System_Int64_System_Int64_System_String_System_Int64_System_Threading_CancellationToken_"></a> CopyHeroInAsync\(long, long, string, long, CancellationToken\)

```csharp
public Task<HeroCopyResult> CopyHeroInAsync(long snapshotId, long campaignId, string name, long userId, CancellationToken ct)
```

#### Parameters

`snapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroCopyResult](DndMcpAICsharpFun.Features.Campaigns.HeroCopyResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_InviteAsync_System_Int64_System_Int64_System_String_DndMcpAICsharpFun_Domain_CampaignRole_System_Threading_CancellationToken_"></a> InviteAsync\(long, long, string, CampaignRole, CancellationToken\)

```csharp
public Task<InviteResult> InviteAsync(long campaignId, long ownerId, string email, CampaignRole role, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`email` [string](https://learn.microsoft.com/dotnet/api/system.string)

`role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[InviteResult](DndMcpAICsharpFun.Features.Campaigns.Members.InviteResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_LeaveAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> LeaveAsync\(long, long, CancellationToken\)

```csharp
public Task<bool> LeaveAsync(long campaignId, long userId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_MembersAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> MembersAsync\(long, long, CancellationToken\)

```csharp
public Task<IReadOnlyList<MemberView>> MembersAsync(long campaignId, long userId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MemberView](DndMcpAICsharpFun.Features.Campaigns.Members.MemberView.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_MovableTargetsAsync_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> MovableTargetsAsync\(long, DndVersion, CancellationToken\)

```csharp
public Task<IReadOnlyList<CampaignSummary>> MovableTargetsAsync(long userId, DndVersion edition, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignSummary](DndMcpAICsharpFun.Domain.CampaignSummary.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_MoveHeroInAsync_System_Int64_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> MoveHeroInAsync\(long, long, long, CancellationToken\)

```csharp
public Task<MoveResult> MoveHeroInAsync(long heroId, long campaignId, long userId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MoveResult](DndMcpAICsharpFun.Features.Campaigns.MoveResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_OwnRequestAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> OwnRequestAsync\(long, long, CancellationToken\)

```csharp
public Task<OwnHeroRequest?> OwnRequestAsync(long campaignId, long userId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[OwnHeroRequest](DndMcpAICsharpFun.Features.Campaigns.OwnHeroRequest.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_PlaceAsync_System_Int64_System_Threading_CancellationToken_"></a> PlaceAsync\(long, CancellationToken\)

```csharp
public Task<HeroPlace> PlaceAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroPlace](DndMcpAICsharpFun.Features.Campaigns.HeroPlace.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_PracticeHeroesAsync_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> PracticeHeroesAsync\(long, DndVersion, CancellationToken\)

```csharp
public Task<IReadOnlyList<Hero>> PracticeHeroesAsync(long userId, DndVersion edition, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Hero](DndMcpAICsharpFun.Domain.Hero.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_RemoveAsync_System_Int64_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> RemoveAsync\(long, long, long, CancellationToken\)

```csharp
public Task<bool> RemoveAsync(long campaignId, long ownerId, long memberId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`memberId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_RequestsAsync_System_Int64_System_Threading_CancellationToken_"></a> RequestsAsync\(long, CancellationToken\)

```csharp
public Task<IReadOnlyList<HeroRequestView>> RequestsAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[HeroRequestView](DndMcpAICsharpFun.Features.Campaigns.HeroRequestView.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_SetBooksAsync_System_Int64_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlyList_System_String__System_Threading_CancellationToken_"></a> SetBooksAsync\(long, long, DndVersion, IReadOnlyList<string\>, CancellationToken\)

```csharp
public Task<OwnerEditResult> SetBooksAsync(long campaignId, long ownerId, DndVersion edition, IReadOnlyList<string> bookKeys, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`bookKeys` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[OwnerEditResult](DndMcpAICsharpFun.Features.Campaigns.OwnerEditResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_SetPublicAsync_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> SetPublicAsync\(long, long, bool, CancellationToken\)

```csharp
public Task<bool> SetPublicAsync(long campaignId, long ownerId, bool isPublic, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`isPublic` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_SetUsesBastionsAsync_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> SetUsesBastionsAsync\(long, long, bool, CancellationToken\)

```csharp
public Task<OwnerEditResult> SetUsesBastionsAsync(long campaignId, long ownerId, bool uses, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`uses` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[OwnerEditResult](DndMcpAICsharpFun.Features.Campaigns.OwnerEditResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignDetailSource_SetUsesEncumbranceAsync_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> SetUsesEncumbranceAsync\(long, long, bool, CancellationToken\)

```csharp
public Task<OwnerEditResult> SetUsesEncumbranceAsync(long campaignId, long ownerId, bool uses, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`uses` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[OwnerEditResult](DndMcpAICsharpFun.Features.Campaigns.OwnerEditResult.md)\>

