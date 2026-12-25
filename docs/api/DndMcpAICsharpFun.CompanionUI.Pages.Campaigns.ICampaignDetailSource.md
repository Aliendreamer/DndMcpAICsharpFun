# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource"></a> Interface ICampaignDetailSource

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

What the campaign page, the hero move-in list and the Party tab read and change; the real one wraps the repositories and the member service.

```csharp
public interface ICampaignDetailSource
```

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_ActivateHeroAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> ActivateHeroAsync\(long, long, CancellationToken\)

```csharp
Task<HeroChangeResult> ActivateHeroAsync(long campaignId, long heroId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroChangeResult](DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_AdminDeleteArchivedAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> AdminDeleteArchivedAsync\(long, long, CancellationToken\)

```csharp
Task<bool> AdminDeleteArchivedAsync(long campaignId, long adminUserId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`adminUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_AnswerRequestAsync_System_Int64_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> AnswerRequestAsync\(long, long, long, bool, CancellationToken\)

```csharp
Task<HeroChangeResult> AnswerRequestAsync(long campaignId, long userId, long heroId, bool allow, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`allow` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroChangeResult](DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_CancelRequestAsync_System_Int64_System_Threading_CancellationToken_"></a> CancelRequestAsync\(long, CancellationToken\)

```csharp
Task<bool> CancelRequestAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_ChangeHeroAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> ChangeHeroAsync\(long, long, CancellationToken\)

```csharp
Task<HeroChangeResult> ChangeHeroAsync(long campaignId, long heroId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroChangeResult](DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_ChangeRoleAsync_System_Int64_System_Int64_System_Int64_DndMcpAICsharpFun_Domain_CampaignRole_System_Threading_CancellationToken_"></a> ChangeRoleAsync\(long, long, long, CampaignRole, CancellationToken\)

```csharp
Task<bool> ChangeRoleAsync(long campaignId, long ownerId, long memberId, CampaignRole role, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`memberId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_CopyHeroInAsync_System_Int64_System_Int64_System_String_System_Int64_System_Threading_CancellationToken_"></a> CopyHeroInAsync\(long, long, string, long, CancellationToken\)

```csharp
Task<HeroCopyResult> CopyHeroInAsync(long snapshotId, long campaignId, string name, long userId, CancellationToken ct)
```

#### Parameters

`snapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroCopyResult](DndMcpAICsharpFun.Features.Campaigns.HeroCopyResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_InviteAsync_System_Int64_System_Int64_System_String_DndMcpAICsharpFun_Domain_CampaignRole_System_Threading_CancellationToken_"></a> InviteAsync\(long, long, string, CampaignRole, CancellationToken\)

```csharp
Task<InviteResult> InviteAsync(long campaignId, long ownerId, string email, CampaignRole role, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`email` [string](https://learn.microsoft.com/dotnet/api/system.string)

`role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[InviteResult](DndMcpAICsharpFun.Features.Campaigns.Members.InviteResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_LeaveAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> LeaveAsync\(long, long, CancellationToken\)

```csharp
Task<bool> LeaveAsync(long campaignId, long userId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_MembersAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> MembersAsync\(long, long, CancellationToken\)

```csharp
Task<IReadOnlyList<MemberView>> MembersAsync(long campaignId, long userId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MemberView](DndMcpAICsharpFun.Features.Campaigns.Members.MemberView.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_MovableTargetsAsync_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> MovableTargetsAsync\(long, DndVersion, CancellationToken\)

```csharp
Task<IReadOnlyList<CampaignSummary>> MovableTargetsAsync(long userId, DndVersion edition, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignSummary](DndMcpAICsharpFun.Domain.CampaignSummary.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_MoveHeroInAsync_System_Int64_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> MoveHeroInAsync\(long, long, long, CancellationToken\)

```csharp
Task<MoveResult> MoveHeroInAsync(long heroId, long campaignId, long userId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MoveResult](DndMcpAICsharpFun.Features.Campaigns.MoveResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_OwnRequestAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> OwnRequestAsync\(long, long, CancellationToken\)

```csharp
Task<OwnHeroRequest?> OwnRequestAsync(long campaignId, long userId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[OwnHeroRequest](DndMcpAICsharpFun.Features.Campaigns.OwnHeroRequest.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_PlaceAsync_System_Int64_System_Threading_CancellationToken_"></a> PlaceAsync\(long, CancellationToken\)

```csharp
Task<HeroPlace> PlaceAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroPlace](DndMcpAICsharpFun.Features.Campaigns.HeroPlace.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_PracticeHeroesAsync_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> PracticeHeroesAsync\(long, DndVersion, CancellationToken\)

```csharp
Task<IReadOnlyList<Hero>> PracticeHeroesAsync(long userId, DndVersion edition, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Hero](DndMcpAICsharpFun.Domain.Hero.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_RemoveAsync_System_Int64_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> RemoveAsync\(long, long, long, CancellationToken\)

```csharp
Task<bool> RemoveAsync(long campaignId, long ownerId, long memberId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`memberId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_RequestsAsync_System_Int64_System_Threading_CancellationToken_"></a> RequestsAsync\(long, CancellationToken\)

```csharp
Task<IReadOnlyList<HeroRequestView>> RequestsAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[HeroRequestView](DndMcpAICsharpFun.Features.Campaigns.HeroRequestView.md)\>\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_SetBooksAsync_System_Int64_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlyList_System_String__System_Threading_CancellationToken_"></a> SetBooksAsync\(long, long, DndVersion, IReadOnlyList<string\>, CancellationToken\)

```csharp
Task<OwnerEditResult> SetBooksAsync(long campaignId, long ownerId, DndVersion edition, IReadOnlyList<string> bookKeys, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`bookKeys` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[OwnerEditResult](DndMcpAICsharpFun.Features.Campaigns.OwnerEditResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_SetPublicAsync_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> SetPublicAsync\(long, long, bool, CancellationToken\)

```csharp
Task<bool> SetPublicAsync(long campaignId, long ownerId, bool isPublic, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`isPublic` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_SetUsesBastionsAsync_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> SetUsesBastionsAsync\(long, long, bool, CancellationToken\)

```csharp
Task<OwnerEditResult> SetUsesBastionsAsync(long campaignId, long ownerId, bool uses, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`uses` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[OwnerEditResult](DndMcpAICsharpFun.Features.Campaigns.OwnerEditResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_SetUsesEncumbranceAsync_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> SetUsesEncumbranceAsync\(long, long, bool, CancellationToken\)

```csharp
Task<OwnerEditResult> SetUsesEncumbranceAsync(long campaignId, long ownerId, bool uses, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ownerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`uses` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[OwnerEditResult](DndMcpAICsharpFun.Features.Campaigns.OwnerEditResult.md)\>

